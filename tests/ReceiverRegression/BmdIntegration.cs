using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UniBLE;

static class BmdIntegration
{
    static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static void Check(bool ok,string why){if(!ok)throw new Exception("BMD integration: "+why);}
    sealed class TrackerConfig : IBleCharacteristic
    {
        readonly byte id;
        public int Active,Token,Target;public bool FailProfile,Silent;
        public bool Axes=true,Reference=true,Raw=true,WrongRevision,RejectAxes,Paired,RejectPair,WrongPairReadback,RebootOnFinalReadback;public int Rate=100,Revision=1,NonceReads;
        public readonly List<string> Commands=new List<string>();
        public int Writes,AutoToken;public bool Armed,FailSecondMark,FailBlocks;
        public int BlockRequests;
        public readonly List<(int id,uint target)> Marks=new List<(int,uint)>();
        static void Put16(byte[] b,int p,int v){b[p]=(byte)v;b[p+1]=(byte)(v>>8);}
        static void Put32(byte[] b,int p,uint v){for(int i=0;i<4;i++)b[p+i]=(byte)(v>>(8*i));}
        byte[] Page(int gen,int row,int pg){var b=new byte[20];b[0]=0xd3;b[1]=id;b[2]=(byte)pg;b[3]=1;Put16(b,4,gen);Put16(b,6,row);return b;}
        Action<byte[]> callback;
        public TrackerConfig(byte id){this.id=id;}
        public Task SubscribeAsync(Action<byte[]> cb,CancellationToken cancellationToken=default){callback=cb;return Task.CompletedTask;}
        public Task UnsubscribeAsync(CancellationToken cancellationToken=default){callback=null;return Task.CompletedTask;}
        void Emit(string s)=>callback?.Invoke(Encoding.ASCII.GetBytes(s));
        public Task WriteAsync(byte[] data,bool withResponse=true,CancellationToken cancellationToken=default)
        {
            cancellationToken.ThrowIfCancellationRequested();Writes++;
            if(Silent)return Task.CompletedTask;
            string command=Encoding.ASCII.GetString(data);Commands.Add(command);
            if(command=="AXREV")Emit("AXREV,300,"+(WrongRevision?3:Revision));
            else if(command=="AXCAP")Emit("AXCAP,300,20,50,100");
            else if(command=="AXSTREAM,0"){if(RejectAxes)Emit("ERR,AX,STOP");else{Axes=false;Emit("OK,"+command);}}
            else if(command=="AXPAIR,0"){if(Revision!=2||Axes||RejectPair)Emit("ERR,AXPAIR,STATE");else{Paired=false;Emit("OK,"+command);}}
            else if(command=="AXPAIR"){if(Revision!=2)Emit("ERR,AXPAIR,STATE");else Emit("AXPAIR,"+(Paired||WrongPairReadback?1:0));}
            else if(command=="AXRATE,20"){Rate=20;Reference=false;Paired=false;Emit("OK,"+command);}
            else if(command=="AXREF,0"){Reference=false;Emit("OK,"+command);}
            else if(command=="STREAM,0"){Raw=false;Emit("OK,"+command);}
            else if(command=="AXSTREAM")Emit("AXSTREAM,"+(Axes?1:0));
            else if(command=="AXRATE")Emit("AXRATE,"+Rate);
            else if(command=="AXREF")Emit("AXREF,"+(Reference?1:0));
            else if(command=="D,GET")Emit("P,"+Active+","+Target+","+Token+",0");
            else if(command.StartsWith("D,P,"))
            {
                if(FailProfile)Emit("ERR,D,PROFILE");
                else {var fields=command.Split(',');Active=Target=int.Parse(fields[2]);Token=int.Parse(fields[3]);Emit("D,Q,"+Token);}
            }
            else if(command=="D,T,1")Emit("T,1,2,3");
            else if(command=="D,T,0"||command=="D,T")Emit("T,2,2,3");
            else if(command=="D,N"){NonceReads++;Emit("N,"+(100+id+(RebootOnFinalReadback&&NonceReads>=3?1000:0)));}
            else if(command=="D,A"||command.StartsWith("D,A,"))
            {
                if(command!="D,A"){int token=int.Parse(command.Substring(4));if(token==0)Armed=false;else{AutoToken=token;Armed=true;Marks.Clear();}}
                Emit("A,"+AutoToken+","+Marks.Count+","+(Armed?1:0));
            }
            else if(command.StartsWith("D,M,"))
            {
                var f=command.Split(',');int fid=int.Parse(f[2]);
                if(!Armed||(FailSecondMark&&fid==2))Emit("ERR,D,MARK");
                else{Marks.Add((fid,uint.Parse(f[3])));Emit("M,"+fid+","+(Marks.Count-1));}
            }
            else if(command.StartsWith("D,I,"))
            {
                int slot=int.Parse(command.Substring(4));var mark=Marks[slot];var b=new byte[20];b[0]=0xd5;b[1]=id;b[2]=(byte)slot;b[3]=3;
                Put16(b,4,32768+slot+1);Put16(b,6,mark.id);Put32(b,8,mark.target);Put32(b,12,mark.target+50);Put16(b,16,2);callback?.Invoke(b);
            }
            else if(command.StartsWith("D,B,"))
            {
                BlockRequests++;
                if(FailBlocks){Emit("ERR,D,TEST");return Task.CompletedTask;}
                var f=command.Split(',');int gen=int.Parse(f[2]),start=int.Parse(f[3]),count=int.Parse(f[4]);uint crc=0xffffffff;
                for(int row=start;row<start+count;row++)for(int pg=0;pg<3;pg++){
                    byte[] page=Page(gen,row,pg);crc=BiofitBmdProtocol.CrcUpdate(crc,page);
                    if(row!=start||pg!=1)callback?.Invoke(page); // repair one missing page
                }
                var b=new byte[20];b[0]=0xd4;b[1]=id;b[2]=(byte)count;b[3]=1;Put16(b,4,gen);Put16(b,6,start);Put32(b,8,crc^0xffffffff);callback?.Invoke(b);
            }
            else if(command.StartsWith("D,R,"))
            {
                var f=command.Split(',');callback?.Invoke(Page(int.Parse(f[2]),int.Parse(f[3]),int.Parse(f[4])));
            }
            else Emit("ERR,D,CMD");
            return Task.CompletedTask;
        }
    }
    static async Task Idle(BiofitBLEMonitor m)
    {
        var timeout=System.Diagnostics.Stopwatch.StartNew();
        while(m.BmdBusy&&timeout.Elapsed.TotalSeconds<10)await Task.Delay(5);
        Check(!m.BmdBusy,"operation completion");
    }
    static BiofitBLEMonitor Research()
    {
        var m=new BiofitBLEMonitor();
        typeof(BiofitBLEMonitor).GetField("diagnosticResearchMode",Private).SetValue(m,true);
        return m;
    }
    public static async Task Run()
    {
        await FixedProfile();
        await Fw300(1);
        await Fw300(2);
        var m=Research();var l=new TrackerConfig(1);var r=new TrackerConfig(2);
        Attach(m,l,r,230);
        await Legacy(m,l,r);
        await Automatic();
        await Unified();
    }
    static void Attach(BiofitBLEMonitor m,TrackerConfig l,TrackerConfig r,int version)
    {
        foreach(var side in new[]{"left","right"})
        {
            var tracker=typeof(BiofitBLEMonitor).GetField(side,Private).GetValue(m);
            tracker.GetType().GetField("connection").SetValue(tracker,"CONECTADO - NOTIFICACIONES ACTIVAS");
            tracker.GetType().GetField("firmwareVersion").SetValue(tracker,version);
            typeof(BiofitBLEMonitor).GetField(side+"Bmd",Private).SetValue(m,new BiofitBmdLink(side=="left"?l:r));
        }
    }
    static async Task Fw300(int revision)
    {
        var m=new BiofitBLEMonitor();var l=new TrackerConfig(1){Revision=revision,Paired=revision==2};var r=new TrackerConfig(2){Revision=revision,Paired=revision==2,WrongRevision=true};Attach(m,l,r,300);
        var update=typeof(BiofitBLEMonitor).GetMethod("BmdAutoQuery",Private);
        update.Invoke(m,null);await Idle(m);
        Check(!m.FixedProfileReady&&m.BmdControlBlocked,"FW300 wrong AXREV blocked");
        Check(!l.Commands.Contains("AXSTREAM,0")&&!r.Commands.Contains("AXSTREAM,0"),"unknown revision blocked before configuration");
        r.WrongRevision=false;r.Revision=revision==1?2:1;
        typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
        update.Invoke(m,null);await Idle(m);
        Check(!m.FixedProfileReady&&m.BmdStatus.Contains("revisiones distintas")&&!l.Commands.Contains("AXSTREAM,0"),"mixed revisions blocked before configuration");
        r.Revision=revision;r.RejectAxes=true;
        typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
        update.Invoke(m,null);await Idle(m);
        Check(!m.FixedProfileReady&&m.BmdControlBlocked,"FW300 stream stop failure blocked");
        r.RejectAxes=false;
        if(revision==2)
        {
            r.RejectPair=true;
            typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
            update.Invoke(m,null);await Idle(m);
            Check(!m.FixedProfileReady&&m.BmdControlBlocked,"pair disable rejected");
            r.RejectPair=false;r.WrongPairReadback=true;
            typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
            update.Invoke(m,null);await Idle(m);
            Check(!m.FixedProfileReady&&m.BmdControlBlocked,"pair ACK alone insufficient");
            r.WrongPairReadback=false;l.NonceReads=r.NonceReads=0;r.RebootOnFinalReadback=true;
            typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
            update.Invoke(m,null);await Idle(m);
            Check(!m.FixedProfileReady&&m.BmdControlBlocked&&m.BmdStatus.Contains("reinicio"),"reboot before final readback blocked");
            r.RebootOnFinalReadback=false;l.NonceReads=r.NonceReads=0;
        }
        typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
        update.Invoke(m,null);await Idle(m);
        Check(m.FixedProfileReady&&m.BmdControlBlocked&&m.CanStartCapture&&l.Active==15&&r.Active==15,"FW300 profile confirmed: diagnostic capture available, gameplay requires fresh status");
        Check(!l.Axes&&!r.Axes&&!l.Raw&&!r.Raw&&!l.Reference&&!r.Reference&&l.Rate==20&&r.Rate==20,"FW300 both streams disabled");
        Check(m.ConfirmedFw300Revision==revision,"confirmed revision retained");
        foreach(var foot in new[]{l,r})
        {
            Check(!foot.Commands.Contains("AXPAIR,1")&&!foot.Commands.Contains("AXSTREAM,1")&&!foot.Commands.Contains("AXMTU"),"DASH never starts AXPAIR or requires MTU");
            if(revision==1)Check(!foot.Commands.Any(c=>c.StartsWith("AXPAIR")),"AXREV1 no unknown AXPAIR commands");
            else Check(!foot.Paired&&foot.Commands.IndexOf("AXSTREAM,0")<foot.Commands.IndexOf("AXPAIR,0")&&foot.Commands.Contains("AXPAIR"),"AXREV2 pair OFF and readback after stream OFF");
        }
        await Task.Delay(300);Sync(m);
        void Status(byte flagsL,byte flagsR)
        {
            double now=System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
            foreach(var side in new[]{"left","right"})
            {
                var tracker=typeof(BiofitBLEMonitor).GetField(side,Private).GetValue(m);
                byte id=(byte)tracker.GetType().GetField("id").GetValue(tracker);
                var status=new byte[20];status[0]=2;status[1]=id;status[2]=id==1?flagsL:flagsR;status[6]=1;
                ((BiofitTrackerReadiness)tracker.GetType().GetField("readiness").GetValue(tracker)).Observe(status,id,now);
                tracker.GetType().GetField("lastStatusCallback").SetValue(tracker,now);
            }
        }
        Status(0x8c,0xcc); // Real FW300 flags: CAL + IMU, XYZ absent, armed optional.
        Check(!m.BmdControlBlocked&&m.CanStartCapture,"DASH FW300 vertical only works without XYZ");
        Status(0x8c,0xec);
        Check(!m.BmdControlBlocked,"one tracker with XYZ and one without works");
        Status(0x8c,0x98);
        Check(m.BmdControlBlocked&&m.CanStartCapture&&m.FixedProfileStatus.Contains("IMU/CAL"),"calibrating blocks gameplay but permits event CSV");
        Check(m.StartGameCapture(),"capture while FW300 control blocked");
        Check(m.StopGameCapture(),"finish blocked diagnostic capture");await m.CaptureCompletion;
        Check(BiofitCaptureArchive.VerifyFileStreaming(m.SavedCapturePath)&&System.IO.File.ReadAllText(m.SavedCapturePath).Contains("FW300_CAPTURE controlBlocked=True"),"blocked diagnostic CSV saved");
        Status(0x84,0x8c);
        Check(m.BmdControlBlocked,"missing IMU blocks");
        Status(0x88,0x8c);
        Check(m.BmdControlBlocked,"missing vertical CAL blocks");
        Status(0x8c,0x8c);
        Check(!m.BmdControlBlocked,"restored vertical calibration opens gate");
        var right=typeof(BiofitBLEMonitor).GetField("right",Private).GetValue(m);
        right.GetType().GetField("generation").SetValue(right,1);
        Check(!m.FixedProfileReady&&m.BmdControlBlocked,"FW300 stale generation blocks immediately");
        right.GetType().GetField("firmwareVersion").SetValue(right,231);
        Check(!m.BmdFirmwareReady&&m.BmdControlBlocked,"mixed versions blocked");
        Console.WriteLine("PASS FW300 AXREV"+revision+": revision and pair negotiation, stream failure, bilateral readback, vertical-only CAL, diagnostic CSV, generation, mixed versions");
    }
    static async Task FixedProfile()
    {
        var m=new BiofitBLEMonitor();var l=new TrackerConfig(1){Active=6,Target=6,Armed=true,AutoToken=123};var r=new TrackerConfig(2){FailProfile=true};Attach(m,l,r,231);
        var update=typeof(BiofitBLEMonitor).GetMethod("BmdAutoQuery",Private);
        update.Invoke(m,null);await Idle(m);
        Check(m.BmdControlBlocked&&!m.FixedProfileReady&&!m.CanStartCapture,"fixed profile partial fails closed");
        r.FailProfile=false;
        typeof(BiofitBLEMonitor).GetField("nextProfileRetry",Private).SetValue(m,0d);
        update.Invoke(m,null);await Idle(m);
        Check(m.FixedProfileReady&&l.Active==15&&r.Active==15&&!m.BmdControlBlocked,"automatic bilateral 15 readback");
        m.ToggleBmdAuto();m.RequestBmd("profile",0);m.RequestBmd("start");
        Check(!m.BmdAutoEnabled&&!m.BmdBusy&&l.Active==15,"research controls inaccessible");
        Sync(m);Check(m.StartGameCapture(),"fixed capture begins");
        m.GfaAttempt("test");m.GfaDeath("test","Cube",1,1,2,false,0);
        Check(m.FinishAndExportCapture(),"fixed capture finish");await m.FinishAndExportCompletion;
        Check(!m.ExportBusy&&m.ExportStatus.StartsWith("EDITOR: 1")&&BiofitCaptureArchive.VerifyFileStreaming(m.SavedCapturePath),"only master exported");
        Check(l.BlockRequests==0&&r.BlockRequests==0&&!l.Armed&&l.AutoToken==123&&l.Marks.Count==0,"previous bank frozen without deletion; no firmware download");
        // Existing companion archives must not be silently reexported.
        string folder=System.IO.Path.Combine(UnityEngine.Application.persistentDataPath,"BMD");
        System.IO.Directory.CreateDirectory(folder);
        string previous=System.IO.Path.Combine(folder,System.IO.Path.GetFileNameWithoutExtension(m.SavedCapturePath)+"_TRACE_GFA_previous.csv");
        System.IO.File.Copy(m.SavedCapturePath,previous,true);
        var export=typeof(BiofitBLEMonitor).GetMethod("RequestExportAsync",Private);
        await (Task)export.Invoke(m,new object[]{false,m.SavedCapturePath});
        Check(m.ExportStatus.StartsWith("EDITOR: 1")&&System.IO.File.Exists(previous),"reexport only master; previous archive retained");
        Check(System.IO.File.ReadAllText(m.SavedCapturePath).Contains("GAMEPLAY_FAILURE"),"death diagnostic retained");
        Console.WriteLine("PASS fixed profile 15: partial apply recovery, conventional CSV only, old bank preserved");
    }
    static async Task Legacy(BiofitBLEMonitor m,TrackerConfig l,TrackerConfig r)
    {
        Check(m.BmdFirmwareReady&&m.BmdControlBlocked,"unverified FW230 blocked");
        m.RequestBmd("query");await Idle(m);Check(m.BmdMask==0&&!m.BmdControlBlocked,"both profile 0 readback");
        m.RequestBmd("profile",6);await Idle(m);Check(l.Active==6&&r.Active==6&&m.BmdMask==6&&!m.BmdControlBlocked,"two real client links");
        r.FailProfile=true;m.RequestBmd("profile",1);await Idle(m);
        Check(l.Active==1&&r.Active==6&&m.BmdControlBlocked&&m.BmdMask==-1,"partial bilateral apply fails closed");
        m.RequestBmd("query");await Idle(m);Check(m.BmdControlBlocked,"readback mismatch stays blocked");
        r.FailProfile=false;m.RequestBmd("profile",0);await Idle(m);Check(l.Active==0&&r.Active==0&&!m.BmdControlBlocked,"restore from mismatch");
        m.RequestBmd("start");await Idle(m);Check(m.BmdTraceArmed,"trace armed");
        m.RequestBmd("freeze");await Idle(m);Check(!m.BmdTraceArmed,"trace frozen");
        m.RequestBmd("download");await Idle(m);Check(BiofitCaptureArchive.VerifyFileStreaming(m.BmdTracePath),"trace from both links and actual archive");
        string csv=System.IO.File.ReadAllText(m.BmdTracePath);
        Check(csv.Contains("1;3;0;")&&csv.Contains("2;3;1;")&&csv.Contains("# filas_total=4;"),"both sides included");
        l.Silent=true;m.RequestBmd("query");await Task.Delay(10);m.CancelBmd();await Idle(m);Check(m.BmdControlBlocked,"cancelled readback blocks control");
        l.Silent=false;m.RequestBmd("query");await Idle(m);Check(!m.BmdControlBlocked,"verified recovery after cancellation");
        var left=typeof(BiofitBLEMonitor).GetField("left",Private).GetValue(m);
        typeof(BiofitBLEMonitor).GetMethod("BmdDisconnected",Private).Invoke(m,new[]{left});
        Check(m.BmdControlBlocked&&!m.BmdFirmwareReady,"disconnect invalidates verification");
        Check(m.StartGameCapture(),"GFA recording start");
        m.GfaAttempt("test");m.GfaAction("NO_JUMP","NO_SUPPORT");m.GfaDeath("test","Cube",12,1,10,false,0);
        Check(m.GfaSummary=="GFA intentos=1 muertes=1","GFA counts active only");
        Check(m.StopGameCapture(),"GFA capture stop");await m.CaptureCompletion;
        Check(BiofitCaptureArchive.VerifyFileStreaming(m.SavedCapturePath)&&System.IO.File.ReadAllText(m.SavedCapturePath).Contains("GAMEPLAY_FAILURE"),"GFA persisted with SHA");
        m.GfaDeath("test","Cube",12,1,10,false,0);Check(m.GfaSummary=="GFA intentos=1 muertes=1","GFA inactive ignored");
        Console.WriteLine("PASS BMD real monitor integration: bilateral apply, partial failure, restore, two-foot trace, cancellation, disconnect");
    }
    static Task AutoTask(BiofitBLEMonitor m)=>(Task)typeof(BiofitBLEMonitor).GetField("autoOperation",Private).GetValue(m);
    static void Sync(BiofitBLEMonitor m)
    {
        var align=(BiofitClockAligner)typeof(BiofitBLEMonitor).GetField("timeAligner",Private).GetValue(m);
        double now=System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
        for(int i=0;i<10;i++)for(byte foot=1;foot<=2;foot++)align.ObserveStatus(foot,(uint)(1000+i*100),now-.9+i*.1);
        Check(m.ClockAlignmentReady,"both clocks ready");
    }
    static async Task Unified()
    {
        var m=Research();var l=new TrackerConfig(1);var r=new TrackerConfig(2);Attach(m,l,r,231);
        m.RequestBmd("query");await Idle(m);m.ToggleBmdAuto();Sync(m);
        Check(m.StartGameCapture(),"unified start");await AutoTask(m);
        Check(m.GfaReadyForGameplay,"unified armed");
        m.GfaAttempt("test");m.GfaDeath("test","Cube",1,1,2,false,0);await AutoTask(m);
        r.FailBlocks=true;
        Check(m.FinishAndExportCapture(),"unified finish");await m.FinishAndExportCompletion;
        Check(!m.ExportBusy&&m.GfaRetryCurrent&&!m.CanStartCapture&&m.ExportStatus.StartsWith("ERROR")&&BiofitCaptureArchive.VerifyFileStreaming(m.SavedCapturePath),"failed download preserves master and retry");
        int leftRequests=l.BlockRequests;
        r.FailBlocks=false;
        Check(m.RetryCurrentGfaExport(),"retry");await m.FinishAndExportCompletion;
        Check(!m.ExportBusy&&!m.BmdAutoPending&&m.ExportStatus.StartsWith("EDITOR: 2")&&BiofitCaptureArchive.VerifyFileStreaming(m.BmdTracePath),"one master and one verified GFA exported: "+m.ExportStatus);
        Check(BiofitCaptureArchive.Verify(System.IO.File.ReadAllText(m.BmdTracePath)),"legacy verifier accepts strict GFA schema");
        string copy=System.IO.Path.Combine(UnityEngine.Application.persistentDataPath,"BiofitEditorExports",System.IO.Path.GetFileName(m.BmdTracePath));
        Check(BiofitCaptureArchive.VerifyFileStreaming(copy),"exported GFA copy integrity");
        Check(l.BlockRequests==leftRequests,"retry reuses verified left cache");
        Check(System.IO.Path.GetFileName(m.BmdTracePath).StartsWith(System.IO.Path.GetFileNameWithoutExtension(m.SavedCapturePath)+"_TRACE_GFA_"),"current owner only");
        Console.WriteLine("PASS unified GFA: clock guard, failure, cache-preserving retry, paired export");
    }
    static async Task Automatic()
    {
        var m=Research();var l=new TrackerConfig(1);var r=new TrackerConfig(2){FailSecondMark=true};Attach(m,l,r,231);
        m.RequestBmd("query");await Idle(m);Check(m.BmdFastTrace&&!m.BmdControlBlocked,"FW231 ready");
        m.ToggleBmdAuto();
        Check(!m.CanStartCapture&&!m.StartGameCapture(),"GFA rejects unsynchronized start");
        Sync(m);Check(m.StartGameCapture(),"start automatic");await AutoTask(m);
        Check(l.Armed&&r.Armed&&l.AutoToken==r.AutoToken&&!m.BmdControlBlocked&&m.GfaReadyForGameplay,"automatic leaves live control active");
        m.GfaAttempt("test");m.GfaDeath("test","Cube",1,1,2,false,0);m.GfaAttempt("test");m.GfaDeath("test","Cube",2,1,4,false,0);
        await AutoTask(m);Check(l.Marks.Count==2&&r.Marks.Count==1,"marker failure is visible");
        Check(m.StopGameCapture(),"stop automatic");await m.CaptureCompletion;
        Check(!l.Armed&&!r.Armed&&m.BmdAutoPending,"bank retained");
        // Restart simulation: never overwrite the unsaved bank.
        var restart=Research();Attach(restart,l,r,231);restart.RequestBmd("query");await Idle(restart);
        restart.ToggleBmdAuto();Sync(restart);Check(restart.StartGameCapture(),"restart capture");await AutoTask(restart);
        Check(l.Marks.Count==2&&r.Marks.Count==1&&!l.Armed&&!r.Armed,"preflight preserves old bank");
        Check(restart.StopGameCapture(),"stop restart");await restart.CaptureCompletion;
        m.RequestBmd("autoDownload");await Idle(m);
        Check(BiofitCaptureArchive.VerifyFileStreaming(m.BmdTracePath),"auto trace SHA");
        var rows=System.IO.File.ReadAllLines(m.BmdTracePath);
        Check(rows.Count(x=>x.EndsWith(";SAMPLE"))==6&&rows.Count(x=>x.EndsWith(";SNAPSHOT"))==3&&rows.Count(x=>x.EndsWith(";MISSING_SNAPSHOT"))==1,"exact partial bilateral archive");
        Check(m.BmdStatus.Contains("faltantes=1")&&!m.BmdAutoPending,"partial explicit");
        restart.RequestBmd("autoDownload");await Idle(restart);Check(BiofitCaptureArchive.VerifyFileStreaming(restart.BmdTracePath),"recover bank after restart");
        Console.WriteLine("PASS FW231 GFA automatic integration: arm, clock, marks, stop, partial bank, repair, SHA, restart recovery");
    }
}
