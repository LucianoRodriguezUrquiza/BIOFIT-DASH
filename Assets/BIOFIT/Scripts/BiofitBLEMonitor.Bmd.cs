using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// All state/control transitions run on the Unity main synchronization context.
// Native CONFIG callbacks only complete a TaskCompletionSource in BiofitBmdLink.
public sealed partial class BiofitBLEMonitor
{
    private BiofitBmdLink leftBmd,rightBmd;
    private readonly BiofitBmdShadow bmdShadow=new BiofitBmdShadow();
    private CancellationTokenSource bmdCancel;
    private bool bmdVerified,bmdUncertain;
    // Research-only code remains available to the host regression harness.
    // Not serialized, no player preference or UI can enable it in the app.
    private bool diagnosticResearchMode;
    public const int RequiredProfile=15;
    private double nextProfileRetry;
    public bool FixedProfileReady=>BmdFirmwareReady&&bmdVerified&&!bmdUncertain&&bmdMask==RequiredProfile&&!BmdBusy&&Fw300Configured;
    public string FixedProfileStatus=>FixedProfileReady?(UsesFw300?(Fw300ControlReady?"FW300 AXREV"+fw300Revision+" · PERFIL 15 CONFIRMADO":Fw300BlockedReason):"PERFIL 15 CONFIRMADO"):
        !BothTrackersConnected?"ESPERANDO AMBOS TRACKERS":
        !BmdFirmwareReady?"ESPERANDO FW230/231 O FW300 AXREV1/2 IGUALES":
        BmdBusy?"APLICANDO PERFIL 15 · QUEDATE QUIETO":BmdStatus;
    private double bmdResumeAfter;
    private int bmdMask=-1;
    private int fw300GenL=-1,fw300GenR=-1;
    private int fw300Revision;
    public int ConfirmedFw300Revision=>UsesFw300&&FixedProfileReady?fw300Revision:0;
    private bool fw300WasReady;
    private bool UsesFw300=>left.firmwareVersion==300||right.firmwareVersion==300;
    private bool Fw300Configured=>!UsesFw300||(fw300Revision>=1&&fw300Revision<=2&&fw300GenL==left.generation&&fw300GenR==right.generation);
    // DASH UP uses the gravity vertical, not the optional anatomical XY map.
    // FW300 STATUS bit 5 (axisReady) is for AXES/Runner; CAL, IMU and !calibrating
    // are sufficient for DASH. Never require UP armed bit 6 (normal rearms).
    private static bool DashVerticalReady(byte flags)=>(flags&0x1c)==0x0c;
    private bool Fw300ControlReady=>!UsesFw300||(FixedProfileReady&&ClockAlignmentReady&&
        left.lastStatusCallback>=bmdResumeAfter&&right.lastStatusCallback>=bmdResumeAfter&&
        DashVerticalReady(left.readiness.Flags)&&DashVerticalReady(right.readiness.Flags));
    private string Fw300BlockedReason
    {
        get
        {
            if(!ClockAlignmentReady)return "FW300: ESPERANDO RELOJES";
            if(left.lastStatusCallback<bmdResumeAfter||right.lastStatusCallback<bmdResumeAfter)
                return "FW300: ESPERANDO STATUS DE NUEVA SESION";
            string feet=(!DashVerticalReady(left.readiness.Flags)?" I":"")+(!DashVerticalReady(right.readiness.Flags)?" D":"");
            return "FW300: IMU/CAL PENDIENTE"+feet;
        }
    }
    private void InvalidateFw300Session()
    {
        fw300GenL=fw300GenR=-1;fw300Revision=0;bmdVerified=false;bmdUncertain=true;
        fw300WasReady=false;CancelBmd();InvalidateControl();
    }
    private void RefreshFw300Boundary()
    {
        bool ready=UsesFw300&&Fw300ControlReady;
        if(fw300WasReady&&!ready)InvalidateControl();
        fw300WasReady=ready;
    }
    public bool BmdBusy=>bmdCancel!=null;
    private static bool DiagnosticFirmware(int v)=>v==230||v==231||v==300;
    private static bool FastTraceFirmware(int v)=>v==231||v==300;
    public bool BmdFirmwareReady=>BothTrackersConnected&&DiagnosticFirmware(left.firmwareVersion)&&left.firmwareVersion==right.firmwareVersion&&leftBmd!=null&&rightBmd!=null;
    public bool BmdFastTrace=>BmdFirmwareReady&&FastTraceFirmware(left.firmwareVersion);
    public int BmdTraceSeconds {get;private set;}=0; // 0 = compatible legacy ring
    public string BmdPlacement {get;private set;}="TOBILLOS";
    public bool BmdAutoEnabled {get;private set;} // OFF by default; normal play remains compatible
    public bool BmdParallelDownload {get;private set;}=true;
    public string GfaCaptureIssue {get;private set;}="";
    public bool GfaReadyForGameplay=>!GameCaptureActive||!BmdAutoEnabled||
        (autoAcceptMarkers&&autoArmedL&&autoArmedR&&left.generation==autoGenL&&right.generation==autoGenR&&BothTrackersConnected&&ClockAlignmentReady);
    public bool GfaRetryCurrent=>diagnosticResearchMode&&BmdAutoPending&&!string.IsNullOrEmpty(SavedCapturePath)&&autoOwner==SavedCapturePath;
    public string GfaStartBlockReason
    {
        get
        {
            if(!diagnosticResearchMode)return "";
            if(BmdAutoPending)return "GFA anterior pendiente: recuperar datos antes de iniciar";
            if(!BmdAutoEnabled)return "";
            if(!BmdFastTrace)return "GFA requiere ambos trackers FW231 conectados o ambos FW300 AXREV1/2";
            if(!bmdVerified||bmdUncertain)return "GFA: confirmar perfil de ambos trackers";
            if(!ClockAlignmentReady)return "GFA: esperar sincronizacion de relojes";
            if(BmdTraceArmed)return "GFA: congelar TRACE manual primero";
            if(rawActive||rawMayBeStreaming||!RawOperation.IsCompleted)return "GFA: desactivar RAW y esperar confirmacion";
            if(!autoOperation.IsCompleted)return "GFA: esperar operacion anterior";
            return "";
        }
    }
    public string GfaDisplayStatus=>GameCaptureActive&&BmdAutoEnabled&&!GfaReadyForGameplay
        ? "NO JUGAR: "+(!BothTrackersConnected?"tracker desconectado":!ClockAlignmentReady?"relojes pendientes":BmdAutoStatus)
        : BmdAutoPending&&!GameCaptureActive ? "GFA pendiente: "+BmdAutoStatus
        : !BmdAutoEnabled ? "GFA OFF · solo eventos"
        : GameCaptureActive ? BmdAutoStatus : !string.IsNullOrEmpty(GfaStartBlockReason)?GfaStartBlockReason:"GFA listo para iniciar";
    public void ToggleBmdParallel(){if(!GameCaptureActive&&!CaptureSaving&&!ExportBusy&&!BmdBusy){BmdParallelDownload=!BmdParallelDownload;PlayerPrefs.SetInt("BIOFIT_GFA_PARALLEL",BmdParallelDownload?1:0);PlayerPrefs.Save();}}
    public float BmdProgress {get;private set;}
    public string BmdAutoStatus {get;private set;}="GFA auto OFF";
    private bool autoAcceptMarkers,autoSaved=true;
    private int autoToken,autoSavedToken,autoExpectedFailures;
    public bool BmdAutoPending=>autoToken!=0&&!autoSaved;
    private string autoOwner="";
    private uint autoBootL,autoBootR,autoSavedBootL,autoSavedBootR;
    private bool autoArmedL,autoArmedR;
    private double autoLastMarkerAt=-10000;
    private void LoadBmdPreferences()
    {
        BmdAutoEnabled=diagnosticResearchMode&&PlayerPrefs.GetInt("BIOFIT_GFA_AUTO",0)==1;
        BmdParallelDownload=PlayerPrefs.GetInt("BIOFIT_GFA_PARALLEL",1)==1;
        BmdAutoStatus=BmdAutoEnabled?"GFA esperando trackers":"GFA auto OFF";
    }
    private int autoGenL,autoGenR;
    private Task autoOperation=Task.CompletedTask;
    public bool BmdAutoSession=>autoAcceptMarkers||!autoOperation.IsCompleted;
    public void ToggleBmdAuto(){if(!diagnosticResearchMode)return;if(!BmdBusy&&!GameCaptureActive&&!CaptureSaving&&!ExportBusy&&!BmdAutoSession&&!BmdTraceArmed){BmdAutoEnabled=!BmdAutoEnabled;PlayerPrefs.SetInt("BIOFIT_GFA_AUTO",BmdAutoEnabled?1:0);PlayerPrefs.Save();BmdAutoStatus=BmdAutoEnabled?"GFA auto listo (FW231/FW300)":"GFA auto OFF";}}
    private string bmdTraceOwner="";
    private int bmdQueryLeft=-1,bmdQueryRight=-1;
    public void CycleBmdDuration(){if(!BmdBusy&&!GameCaptureActive&&!BmdTraceArmed)BmdTraceSeconds=BmdTraceSeconds==0?5:BmdTraceSeconds==5?15:BmdTraceSeconds==15?30:BmdTraceSeconds==30?60:0;}
    public void CycleBmdPlacement(){if(!GameCaptureActive&&!BmdBusy)BmdPlacement=BmdPlacement=="SIN_ETIQUETAR"?"BANCO":BmdPlacement=="BANCO"?"MANOS":BmdPlacement=="MANOS"?"TOBILLOS":BmdPlacement=="TOBILLOS"?"MIXTO":"SIN_ETIQUETAR";}
    private void BmdAutoQuery()
    {
        if(!diagnosticResearchMode)
        {
            if(FixedProfileReady||!BmdFirmwareReady||BmdBusy||busy||GameCaptureActive||CaptureSaving||ExportBusy||
                !RawOperation.IsCompleted||rawActive||rawMayBeStreaming||MonotonicNow<nextProfileRetry)return;
            nextProfileRetry=MonotonicNow+3;
            RequestBmd("profile",RequiredProfile);
            return;
        }
        if(!BmdFirmwareReady||bmdVerified||BmdBusy||busy||!RawOperation.IsCompleted||!autoOperation.IsCompleted||rawActive||rawMayBeStreaming||CaptureSaving||ExportBusy)return;
        if(bmdQueryLeft==left.generation&&bmdQueryRight==right.generation)return;
        bmdQueryLeft=left.generation;bmdQueryRight=right.generation;
        RequestBmd("query");
    }
    public bool BmdControlBlocked=>!diagnosticResearchMode?(BmdBusy||bmdUncertain||
        (ConnectedTrackerCount>0&&(!FixedProfileReady||!Fw300ControlReady))):BmdBusy||bmdUncertain||
        ((DiagnosticFirmware(left.firmwareVersion)||DiagnosticFirmware(right.firmwareVersion))&&(!BmdFirmwareReady||!bmdVerified));
    private bool BmdEventAllowed(double callback)=>!BmdControlBlocked&&callback>=bmdResumeAfter;
    public string BmdStatus {get;private set;}="BMD: consultar ambos trackers";
    public string BmdTracePath {get;private set;}="";
    public string BmdShadowSummary=>bmdShadow.Summary();
    public string BmdTrackerSummary=>"I FW "+left.firmwareVersion+" | D FW "+right.firmwareVersion+
        " | perfil confirmado: "+(bmdVerified?bmdMask.ToString():"--");
    private int gfaAttempts,gfaDeaths;
    private double gfaStarted,gfaAttemptAt,gfaDecisionAt=-10000,gfaOutcomeAt=-10000;
    private string gfaDecision="",gfaOutcome="";
    public string GfaSummary=>"GFA intentos="+gfaAttempts+" muertes="+gfaDeaths;
    private void GfaBegin(){gfaAttempts=gfaDeaths=0;gfaStarted=MonotonicNow;gfaAttemptAt=gfaStarted;gfaDecisionAt=gfaOutcomeAt=-10000;gfaDecision=gfaOutcome="";}
    public void GfaAttempt(string level)
    {
        if(!GameCaptureActive)return;
        ++gfaAttempts;gfaAttemptAt=MonotonicNow;gfaDecisionAt=gfaOutcomeAt=-10000;gfaDecision=gfaOutcome="";
        RecordControlDiagnostic("GFA_ATTEMPT attempt="+gfaAttempts+" level="+GfaSafe(level));
    }
    private static string GfaSafe(string s)=>(s??"").Replace(';',',').Replace('\r',' ').Replace('\n',' ').Replace(' ','_');
    private void GfaObserve(string decision){if(GameCaptureActive){gfaDecision=decision;gfaDecisionAt=MonotonicNow;}}
    public void GfaAction(string outcome,string reason)
    {
        if(!GameCaptureActive)return;
        gfaOutcome=outcome+"/"+reason;gfaOutcomeAt=MonotonicNow;
        RecordControlDiagnostic("GFA_ACTION outcome="+GfaSafe(outcome)+" reason="+GfaSafe(reason)+" "+CurrentEventTrace);
    }
    public void GfaDeath(string level,string mode,float x,float y,float progress,bool practice,float vy)
    {
        if(!GameCaptureActive)return;
        if(gfaAttempts==0){gfaAttempts=1;gfaAttemptAt=gfaStarted;RecordControlDiagnostic("GFA_ATTEMPT attempt=1 partial=True level="+GfaSafe(level));}
        ++gfaDeaths;
        if(autoAcceptMarkers)autoExpectedFailures=Math.Min(gfaDeaths,BiofitBmdProtocol.MaxAutoSlots);
        double now=MonotonicNow,da=now-gfaDecisionAt,oa=now-gfaOutcomeAt;
        string decision=da<=1.5?gfaDecision:"NO_RECENT_DECISION",outcome=oa<=1.5?gfaOutcome:"NO_RECENT_ACTION";
        // Evidence label only: a death never proves an intended physical action.
        string suspect="UNDETERMINED";
        if(oa<=.65&&outcome.StartsWith("NO_",StringComparison.Ordinal))suspect="ACTION_NOT_EXECUTED";
        else if(da<=.65)switch(decision){
            case "BelowThreshold":suspect="BELOW_THRESHOLD";break;
            case "OutsideWindow":suspect="OUTSIDE_WINDOW";break;
            case "SameAnkleRefractory":suspect="REFRACTORY_REJECTED";break;
            case "PairCooldown":suspect="COOLDOWN_REJECTED";break;
            case "ClockNotReady":case "BMD_BLOCKED":suspect="BLE_OR_CONTROL_BLOCKED";break;
        }
        RecordControlDiagnostic(FormattableString.Invariant($"GAMEPLAY_FAILURE id={gfaDeaths} attempt={gfaAttempts} sessionS={now-gfaStarted:F6} attemptS={now-gfaAttemptAt:F6} monoS={now:F6} level={GfaSafe(level)} mode={GfaSafe(mode)} x={x:F3} y={y:F3} progressPct={progress:F2} vy={vy:F3} practice={practice} profile={BmdMask} cooldownMs={PairCooldownMilliseconds} evidence={suspect} decision={decision} decisionAgeMs={(da<=1.5?da*1000:-1):F1} outcome={GfaSafe(outcome)} outcomeAgeMs={(oa<=1.5?oa*1000:-1):F1} physicalIntent=UNKNOWN"));
        QueueAutoMarker(gfaDeaths,now);
    }
    public string BmdDetectorSummary=>"I UP="+left.upImpulses+" D UP="+right.upImpulses+
        " | pares="+TotalPairs+" | "+(BmdControlBlocked?"CONTROL BLE BLOQUEADO":"CONTROL BLE HABILITADO");
    public int BmdMask=>bmdVerified?bmdMask:-1;
    public bool BmdTraceArmed {get;private set;}
    public void CancelBmd(){bmdCancel?.Cancel();}
    private void BmdDisconnected(Tracker tracker)
    {
        if(tracker.id==1)leftBmd=null;else rightBmd=null;
        fw300GenL=fw300GenR=-1;fw300Revision=0;fw300WasReady=false;
        if(bmdVerified||bmdUncertain||DiagnosticFirmware(tracker.firmwareVersion)){bmdUncertain=true;bmdVerified=false;}
        BmdTraceArmed=false;bmdQueryLeft=bmdQueryRight=-1;
        if(tracker.id==1)autoArmedL=false;else autoArmedR=false;
        if(!FastTraceFirmware(tracker.firmwareVersion))ClearBmdDownloadCache(); // extended cache includes boot nonce
        CancelBmd();
    }
    private void BmdResetBoundary()
    {
        InvalidateControl();
        bmdResumeAfter=MonotonicNow+.25;
    }
    private bool BmdCanOperate(string op)
    {
        if(BmdBusy||busy||!RawOperation.IsCompleted||rawActive||rawMayBeStreaming||CaptureSaving||ExportBusy)
        {BmdStatus="BMD: esperar BLE/RAW/exportación; RAW debe estar OFF";return false;}
        if(!BmdFirmwareReady){BmdStatus="BMD: conectar dos FW230, FW231 o FW300 AXREV1/2 iguales";return false;}
        if(BmdAutoSession&&op!="query"){BmdStatus="GFA: finalizar sesión automática antes de operar";return false;}
        if((op=="profile"||op=="download"||op=="autoDownload")&&GameCaptureActive)
        {BmdStatus="BMD: FINALIZÁ el CSV antes de cambiar perfil o descargar";return false;}
        return true;
    }
    public void RequestBmd(string op,int mask=0)
    {
        if(!diagnosticResearchMode&&(op!="profile"||mask!=RequiredProfile))return;
        bool autoExport=op=="downloadExport"||op=="autoDownloadExport";
        if(op=="downloadExport")op="download";
        if(op=="autoDownloadExport")op="autoDownload";
        if(op!="query"&&op!="profile"&&op!="start"&&op!="freeze"&&op!="download"&&op!="autoDownload")return;
        if(mask<0||mask>15||!BmdCanOperate(op))return;
        if(op=="autoDownload"&&!BmdFastTrace){BmdStatus="GFA automático requiere ambos FW231 o FW300 AXREV1/2";return;}
        if((op=="start"||op=="freeze"||op=="download"||op=="autoDownload")&&!bmdVerified)
        {BmdStatus="BMD: consultá y confirmá perfiles primero";return;}
        bmdCancel=new CancellationTokenSource();
        _=RunBmd(op,mask,bmdCancel,autoExport);
    }
    private readonly Dictionary<string,List<string>> bmdDownloadCache=new Dictionary<string,List<string>>();
    private void ClearBmdDownloadCache()=>bmdDownloadCache.Clear();
    private async Task RunBmd(string op,int mask,CancellationTokenSource operation,bool autoExport)
    {
        bool acquired=false,downloaded=false;
        var l=leftBmd;var r=rightBmd;int lg=left.generation,rg=right.generation;
        var token=operation.Token;
        try
        {
            await rawTransition.WaitAsync(token);acquired=true;
            BmdResetBoundary();
            BmdStatus="BMD "+op+" en curso";BmdProgress=0;
            if(op=="query"||op=="profile")
            {
                bmdVerified=false;bmdUncertain=true;
                BiofitBmdProtocol.Profile lp=default,rp=default;
                bool fw300=left.firmwareVersion==300;
                uint nonceL=0,nonceR=0;
                int revisionL=0,revisionR=0;
                if(fw300)
                {
                    fw300GenL=fw300GenR=-1;fw300Revision=0;
                    // Check BOTH revisions before making any configuration writes.
                    await l.Batch(async x=>revisionL=await x.GetFw300Revision(token),token);
                    CheckBmdConnection(l,r,lg,rg,token);
                    await r.Batch(async x=>revisionR=await x.GetFw300Revision(token),token);
                    CheckBmdConnection(l,r,lg,rg,token);
                    if(revisionL!=revisionR)throw new InvalidOperationException("FW300: revisiones distintas I="+revisionL+" D="+revisionR);
                    await l.Batch(async x=>nonceL=await x.ConfigureFw300Dash(revisionL,token),token);
                    CheckBmdConnection(l,r,lg,rg,token);
                    await r.Batch(async x=>nonceR=await x.ConfigureFw300Dash(revisionR,token),token);
                    CheckBmdConnection(l,r,lg,rg,token);
                }
                if(!diagnosticResearchMode)
                {
                    // Freeze any recording left by a previous APK. Retain the old
                    // session token and samples; never arm, erase or download it.
                    bool fast=BmdFastTrace;
                    foreach(var link in new[]{l,r})
                    {
                        await link.Batch(async x=>{
                            if(fast)
                            {
                                var old=await x.AutoCommand("D,A",token);
                                if(old.Armed)
                                {
                                    var stopped=await x.AutoCommand("D,A,0",token);
                                    if(stopped.Armed||stopped.Token!=old.Token)
                                        throw new IOException("No se pudo detener GFA previo");
                                }
                            }
                            var trace=await x.TraceCommand("D,T",token,fast);
                            if(trace.State==1)
                            {
                                var stopped=await x.TraceCommand("D,T,0",token,fast);
                                if(stopped.State==1)throw new IOException("No se pudo detener TRACE previo");
                            }
                        },token);
                        CheckBmdConnection(l,r,lg,rg,token);
                    }
                }
                // Read both first. Unique token per tracker; never overwrite a pending request.
                await l.Batch(async x=>lp=await x.GetProfile(token),token);
                await r.Batch(async x=>rp=await x.GetProfile(token),token);
                if(op=="profile"&&(diagnosticResearchMode||!lp.Applied(mask)||!rp.Applied(mask)))
                {
                    if(lp.State==1||rp.State==1)throw new InvalidOperationException("Orden anterior pendiente; consultar nuevamente");
                    int lt=lp.Token%65535+1,rt=rp.Token%65535+1;
                    await l.Batch(x=>x.RequestProfile(mask,lt,token),token);
                    await r.Batch(x=>x.RequestProfile(mask,rt,token),token);
                    await l.Batch(async x=>lp=await x.WaitApplied(mask,lt,token),token);
                    await r.Batch(async x=>rp=await x.WaitApplied(mask,rt,token),token);
                    // Final readback after BOTH applied; not merely write ACK.
                    await l.Batch(async x=>lp=await x.GetProfile(token),token);
                    await r.Batch(async x=>rp=await x.GetProfile(token),token);
                    if(lp.Token!=lt||rp.Token!=rt||!lp.Applied(mask)||!rp.Applied(mask))
                        throw new InvalidOperationException("Readback incorrecto");
                }
                if(!lp.Applied(lp.Active)||!rp.Applied(lp.Active)||lp.Active!=rp.Active||(!diagnosticResearchMode&&lp.Active!=RequiredProfile))throw new InvalidOperationException("Perfiles distintos o pendientes: I "+lp+" D "+rp);
                if(fw300)
                {
                    await l.Batch(x=>x.VerifyFw300Dash(revisionL,nonceL,token),token);
                    CheckBmdConnection(l,r,lg,rg,token);
                    await r.Batch(x=>x.VerifyFw300Dash(revisionR,nonceR,token),token);
                }
                CheckBmdConnection(l,r,lg,rg,token);
                if(fw300)
                {
                    fw300GenL=lg;fw300GenR=rg;fw300Revision=revisionL;
                    timeAligner.Reset(1);timeAligner.Reset(2);
                    left.readiness.Reset();right.readiness.Reset();
                    left.lastStatusCallback=right.lastStatusCallback=0;
                    RecordControlDiagnostic("FW300_AXREV"+fw300Revision+" AXES=OFF AXREF=OFF RAW=OFF AXPAIR="+(fw300Revision==2?"OFF":"NA")+" nonceI="+nonceL+" nonceD="+nonceR);
                }
                bmdMask=lp.Active;bmdVerified=true;bmdUncertain=false;
                BmdStatus="Ambos confirmados: perfil "+bmdMask+(fw300?" · FW300 AXREV"+fw300Revision:"");
                RecordControlDiagnostic("BMD_PROFILE mask="+bmdMask+" left="+lp+" right="+rp);
            }
            else if(op=="start"||op=="freeze")
            {
                bool fast=BmdFastTrace;
                if(op=="start"&&BmdTraceSeconds!=0&&!fast)throw new InvalidOperationException("Duración ampliada requiere FW231 o FW300 AXREV1/2");
                string cmd=op=="start"?(BmdTraceSeconds==0?"D,T,1":"D,S,"+BmdTraceSeconds):"D,T,0";
                if(op=="start"){
                    if(!BmdTraceArmed){ClearBmdDownloadCache();BmdTracePath="";bmdTraceOwner=GameCaptureActive&&sessionFile!=null?sessionFile.Path:"";}
                    BmdTraceArmed=true; // partial delivery: freeze remains available
                }
                BiofitBmdProtocol.Trace a=default,b=default;
                await l.Batch(async x=>a=await x.TraceCommand(cmd,token,fast),token);
                await r.Batch(async x=>b=await x.TraceCommand(cmd,token,fast),token);
                CheckBmdConnection(l,r,lg,rg,token);
                if(op=="freeze"&&(a.State!=2||b.State!=2))throw new InvalidOperationException("No hay dos trazas congeladas");
                BmdTraceArmed=op=="start";
                BmdStatus="Trace I "+a+" | D "+b;
                RecordControlDiagnostic("BMD_TRACE "+op+" I "+a+" D "+b);
            }
            else if(op=="autoDownload")
            {
                BmdTracePath="";
                await DownloadAutoBank(l,r,lg,rg,token);
                downloaded=true;
            }
            else
            {
                BmdTracePath=""; // never export an earlier trace as the result of this download
                bool fast=BmdFastTrace;
                var rows=new List<string>(fast?2*BiofitBmdProtocol.MaxTrace:2048);
                var watch=System.Diagnostics.Stopwatch.StartNew();
                int newRows=0,side=0;
                foreach(var link in new[]{l,r})
                {
                    byte foot=(byte)(++side);
                    await link.Batch(async x=>{
                        var t=await x.TraceCommand("D,T",token,fast);
                        if(t.State!=2||t.Count<1)throw new InvalidOperationException("Congelar ambas trazas primero");
                        uint nonce=fast?await x.GetNonce(token):0;
                        string key=foot+":"+nonce+":"+t.Generation+":"+t.Count;
                        if(!bmdDownloadCache.TryGetValue(key,out var cached)){cached=new List<string>(t.Count);bmdDownloadCache[key]=cached;}
                        while(cached.Count<t.Count)
                        {
                            token.ThrowIfCancellationRequested();
                            CheckBmdConnection(l,r,lg,rg,token);
                            int i=cached.Count;
                            var block=fast?await x.GetBlock(foot,t.Generation,i,Math.Min(BiofitBmdProtocol.MaxBlock,t.Count-i),token):
                                new[]{await x.GetRow(foot,t.Generation,i,token)};
                            CheckBmdConnection(l,r,lg,rg,token);
                            cached.AddRange(block);newRows+=block.Length;
                            double rate=newRows/Math.Max(.001,watch.Elapsed.TotalSeconds);
                            BmdProgress=((foot-1)+cached.Count/(float)t.Count)/2f;
                            BmdStatus=FormattableString.Invariant($"Descarga {foot}/2: {cached.Count}/{t.Count} muestras | {rate:F1} m/s | resta pie ~{(t.Count-cached.Count)/rate:F0}s");
                        }
                        rows.AddRange(cached);
                    },token);
                }
                CheckBmdConnection(l,r,lg,rg,token);
                string stem=string.IsNullOrEmpty(bmdTraceOwner)?"BIOFIT_BMD_"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss"):Path.GetFileNameWithoutExtension(bmdTraceOwner)+"_TRACE";
                string path=Path.Combine(Application.persistentDataPath,"BMD",stem+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".csv");
                var file=new BiofitSessionFile(path,BiofitBmdProtocol.TraceHeader,Math.Max(8192,rows.Count+1));
                foreach(string row in rows)if(!file.Add(row)){await file.Finish();throw new IOException("Cola TRACE: "+file.Error);}
                await file.Finish();
                if(file.Error.Length!=0||!BiofitCaptureArchive.VerifyFileStreaming(path))throw new IOException("Trace no verificado: "+file.Error);
                BmdTracePath=path;downloaded=true;BmdProgress=1;ClearBmdDownloadCache();BmdStatus="Trace guardado y SHA256 OK: "+rows.Count+" muestras";
            }
        }
        catch(Exception ex)
        {
            if(op=="query"||op=="profile"){bmdVerified=false;bmdUncertain=true;}
            BmdStatus="BMD "+(token.IsCancellationRequested?"cancelado":ex.Message)+
                ((bmdUncertain)?(diagnosticResearchMode?". Consultar/restaurar ambos a 0 antes de jugar.":". Quedate quieto; reintento automatico."):"");
            RecordControlDiagnostic("BMD_ERROR "+op+" "+BmdStatus);
        }
        finally
        {
            if(acquired)rawTransition.Release();
            BmdResetBoundary();bmdCancel=null;operation.Dispose();
        }
        if(downloaded&&autoExport)ExportBmdTrace(); // recovery: export only this trace
    }
    // GFA operations use CONFIG serialization but deliberately do not set BmdBusy,
    // reset pending jumps, change profile, or block the live EVENT path.
    private void AutoLog(string detail)
    {
        if(gameCaptureActive)RecordControlDiagnostic(detail);
        else if(sessionFile!=null&&sessionFile.Path==autoOwner)
            sessionFile.Add("DIAG;FINAL;"+Time.realtimeSinceStartup.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+";0;"+detail.Replace(';',',').Replace('\n',' ').Replace('\r',' ')+";;;;;;;;;;");
    }
    private void BeginAutoSession()
    {
        if(!diagnosticResearchMode||!BmdAutoEnabled)return;
        string reason=GfaStartBlockReason;
        if(!string.IsNullOrEmpty(reason)){
            BmdAutoStatus=GfaCaptureIssue=reason;AutoLog("GFA_AUTO_SKIPPED "+reason);return;
        }
        autoToken=(Guid.NewGuid().GetHashCode()&65535);if(autoToken==0)autoToken=1;
        if(autoToken==autoSavedToken)autoToken=autoToken%65535+1;
        autoLastMarkerAt=-10000;
        autoExpectedFailures=0;autoOwner=sessionFile.Path;autoSaved=false;autoAcceptMarkers=true;autoArmedL=autoArmedR=false;autoBootL=autoBootR=0;
        autoGenL=left.generation;autoGenR=right.generation;
        ClearBmdDownloadCache();BmdTracePath="";
        AutoLog("GFA_AUTO_BEGIN token="+autoToken+" preMs=3000 postMs=1000 maxSlots=16");
        BmdAutoStatus="GFA armando ambos...";
        autoOperation=ArmAutoSession(leftBmd,rightBmd,autoToken);
    }
    private async Task ArmAutoSession(BiofitBmdLink l,BiofitBmdLink r,int id)
    {
        await rawTransition.WaitAsync();
        try
        {
            // Read BOTH banks before arming either. An app restart must not destroy
            // a previous unsaved capture, even if the other tracker is empty.
            var links=new[]{l,r};var nonces=new uint[2];
            try{
                for(int side=0;side<2;side++){
                    int k=side;
                    await links[k].Batch(async x=>{
                        nonces[k]=await x.GetNonce(default);
                        var old=await x.AutoCommand("D,A",default);
                        uint savedBoot=k==0?autoSavedBootL:autoSavedBootR;
                        if(old.Armed||old.Count>0&&(old.Token!=autoSavedToken||nonces[k]!=savedBoot))
                            throw new InvalidOperationException("Banco anterior sin recuperar pie="+(k+1));
                    },default);
                }
                CheckBmdConnection(l,r,autoGenL,autoGenR,default);
            }catch(Exception ex){
                BmdAutoStatus=GfaCaptureIssue="GFA: "+ex.Message+"; recuperar banco anterior en avanzadas";
                AutoLog("GFA_AUTO_PREFLIGHT_ERROR "+ex.Message);
                autoAcceptMarkers=false;autoSaved=true;autoToken=0;autoOwner="";
                autoBootL=autoBootR=0;autoExpectedFailures=0;return;
            }
            autoBootL=nonces[0];autoBootR=nonces[1];
            for(int side=1;side<=2;side++)
            {
                int foot=side;var link=links[foot-1];
                try{
                    await link.Batch(async x=>{
                        uint nonce=await x.GetNonce(default);
                        if(nonce!=nonces[foot-1])throw new InvalidOperationException("Tracker reiniciado");
                        var state=await x.AutoCommand("D,A,"+id,default);
                        if(state.Token!=id||!state.Armed)throw new InvalidOperationException("Armado no confirmado");
                        if(foot==1&&leftBmd==l&&left.generation==autoGenL)autoArmedL=true;
                        if(foot==2&&rightBmd==r&&right.generation==autoGenR)autoArmedR=true;
                        AutoLog("GFA_AUTO_ARM foot="+foot+" token="+id+" boot="+nonce);
                    },default);
                }catch(Exception ex){AutoLog("GFA_AUTO_ARM_ERROR foot="+foot+" "+ex.Message);}
            }
            if(autoArmedL&&autoArmedR)BmdAutoStatus="GFA AUTO armado 2/2 · máx 16 fallos";
            else BmdAutoStatus=GfaCaptureIssue="GFA AUTO parcial I="+autoArmedL+" D="+autoArmedR;
            AutoLog("GFA_AUTO_READY token="+id+" bootI="+autoBootL+" bootD="+autoBootR+" armedI="+autoArmedL+" armedD="+autoArmedR);
        }
        finally{rawTransition.Release();}
    }
    private void QueueAutoMarker(int id,double now)
    {
        if(!autoAcceptMarkers)return;
        if(id>BiofitBmdProtocol.MaxAutoSlots){AutoLog("GFA_AUTO_LIMIT failure="+id);return;}
        autoLastMarkerAt=now;
        bool okL=timeAligner.TryMapPhoneTime(1,now,out uint msL),okR=timeAligner.TryMapPhoneTime(2,now,out uint msR);
        AutoLog("GFA_AUTO_TARGET failure="+id+" I="+(okL?msL.ToString():"UNKNOWN")+" D="+(okR?msR.ToString():"UNKNOWN")+" clock=ESTIMATED");
        autoOperation=SendAutoMarker(autoOperation,id,okL,msL,okR,msR);
    }
    private async Task SendAutoMarker(Task previous,int id,bool okL,uint msL,bool okR,uint msR)
    {
        try{await previous;}catch(Exception ex){AutoLog("GFA_AUTO_PREVIOUS "+ex.Message);}
        await rawTransition.WaitAsync();
        try
        {
            for(int side=1;side<=2;side++)
            {
                int foot=side;bool ok=foot==1?okL&&autoArmedL&&left.generation==autoGenL:okR&&autoArmedR&&right.generation==autoGenR;
                var link=foot==1?leftBmd:rightBmd;
                if(!ok||link==null){AutoLog("GFA_AUTO_MARK_MISSING failure="+id+" foot="+foot);continue;}
                try{
                    using(var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(4)))
                        await link.Batch(x=>x.MarkFailure(id,foot==1?msL:msR,deadline.Token),deadline.Token);
                    AutoLog("GFA_AUTO_MARK_OK failure="+id+" foot="+foot);
                }catch(Exception ex){AutoLog("GFA_AUTO_MARK_ERROR failure="+id+" foot="+foot+" "+ex.Message);}
            }
        }
        finally{rawTransition.Release();}
    }
    private async Task FinishAutoSession()
    {
        if(sessionFile==null||sessionFile.Path!=autoOwner||autoToken==0||autoSaved)return;
        autoAcceptMarkers=false;
        try{await autoOperation;}catch(Exception ex){AutoLog("GFA_AUTO_PENDING_ERROR "+ex.Message);}
        // Preserve the last one-second post-failure window before freezing.
        double tail=1.1-(MonotonicNow-autoLastMarkerAt);
        if(tail>0)await Task.Delay(TimeSpan.FromSeconds(Math.Min(1.1,tail)));
        await rawTransition.WaitAsync();
        try
        {
            for(int side=1;side<=2;side++)
            {
                int foot=side;var link=foot==1?leftBmd:rightBmd;uint expected=foot==1?autoBootL:autoBootR;
                if(link==null||expected==0){AutoLog("GFA_AUTO_STOP_MISSING foot="+foot);continue;}
                try{
                    await link.Batch(async x=>{
                        if(await x.GetNonce(default)!=expected)throw new InvalidOperationException("tracker reiniciado");
                        var before=await x.AutoCommand("D,A",default);
                        if(before.Token!=autoToken)throw new InvalidOperationException("token de sesión distinto");
                        var after=await x.AutoCommand("D,A,0",default);
                        AutoLog("GFA_AUTO_STOP foot="+foot+" token="+after.Token+" snapshots="+after.Count);
                    },default);
                }catch(Exception ex){AutoLog("GFA_AUTO_STOP_ERROR foot="+foot+" "+ex.Message);}
            }
        }
        finally{autoArmedL=autoArmedR=false;rawTransition.Release();}
        BmdAutoStatus="GFA: banco retenido · DESCARGAR GFA";
    }
    // Called by the combined stop/export while it owns ExportBusy.
    private async Task DownloadCurrentGfa(string expected)
    {
        if(!BmdAutoPending||autoOwner!=expected)return;
        if(!BmdFastTrace||!bmdVerified)throw new IOException("GFA: reconectar ambos FW231 o FW300 AXREV1/2 y confirmar perfil para reintentar");
        var operation=new CancellationTokenSource();
        bmdCancel=operation;bool acquired=false;
        try
        {
            await rawTransition.WaitAsync(operation.Token);acquired=true;
            BmdResetBoundary();BmdProgress=0;
            BmdStatus="GFA: preparando descarga de la sesion actual";
            BmdTracePath="";
            await DownloadAutoBank(leftBmd,rightBmd,left.generation,right.generation,operation.Token);
            if(autoOwner!=expected||string.IsNullOrEmpty(BmdTracePath)||
                !BiofitCaptureArchive.VerifyFileStreaming(BmdTracePath))
                throw new IOException("GFA de la sesion actual no verificado");
        }
        finally
        {
            if(acquired)rawTransition.Release();
            BmdResetBoundary();bmdCancel=null;operation.Dispose();
        }
    }
    private async Task DownloadAutoBank(BiofitBmdLink l,BiofitBmdLink r,int lg,int rg,CancellationToken token)
    {
        int target=autoToken;uint[] boot=new uint[2];
        var states=new BiofitBmdProtocol.AutoState[2];var links=new[]{l,r};
        for(int s=0;s<2;s++){
            int k=s;
            await links[k].Batch(async x=>{boot[k]=await x.GetNonce(token);states[k]=await x.AutoCommand("D,A",token);},token);
        }
        CheckBmdConnection(l,r,lg,rg,token);
        // Recovery after an app restart: only accept an unambiguous shared
        // token or a single bank. Never merge different sessions silently.
        if(target==0){
            bool hasL=states[0].Armed||states[0].Count>0,hasR=states[1].Armed||states[1].Count>0;
            if(hasL&&hasR&&states[0].Token!=states[1].Token)
                throw new InvalidOperationException("Bancos GFA de sesiones distintas; no mezclar");
            target=hasL?states[0].Token:hasR?states[1].Token:states[0].Token!=0?states[0].Token:states[1].Token;
        }
        if(target==0)throw new InvalidOperationException("No existe banco GFA");
        if(!(states[0].Token==target&&(autoBootL==0||autoBootL==boot[0]))&&
           !(states[1].Token==target&&(autoBootR==0||autoBootR==boot[1])))
            throw new InvalidOperationException("Ningún banco corresponde a la sesión solicitada; no se generó archivo");
        var seen=new[]{new HashSet<int>(),new HashSet<int>()};
        var rows=new List<string>(2*BiofitBmdProtocol.MaxAutoSlots*1025);
        var snapshots=new[]{new List<BiofitBmdProtocol.Snapshot>(),new List<BiofitBmdProtocol.Snapshot>()};
        var eligible=new bool[2];
        bool both=true;int sampleTotal=0,completeSnapshots=0,partialSnapshots=0;
        for(int k=0;k<2;k++)
        {
            byte foot=(byte)(k+1);uint known=k==0?autoBootL:autoBootR;
            eligible[k]=states[k].Token==target&&(known==0||known==boot[k]);
            if(!eligible[k]){both=false;rows.Add(BiofitBmdProtocol.AutoMetadata(foot,default,"MISSING_BANK"));continue;}
            await links[k].Batch(async x=>{
                if(states[k].Armed)states[k]=await x.AutoCommand("D,A,0",token);
                if(states[k].Token!=target||states[k].Armed)throw new IOException("Banco GFA no congelado");
                if(states[k].Count==0)rows.Add(BiofitBmdProtocol.AutoMetadata(foot,default,"EMPTY_BANK"));
                for(int slot=0;slot<states[k].Count;slot++){
                    CheckBmdConnection(l,r,lg,rg,token);
                    var snap=await x.GetSnapshot(foot,slot,token);
                    if(!seen[k].Add(snap.FailureId))throw new InvalidOperationException("ID de fallo duplicado");
                    snapshots[k].Add(snap);
                    if(snap.State!=3||snap.Flags!=0)partialSnapshots++;else completeSnapshots++;
                    sampleTotal+=snap.Count;
                }
            },token);
        }
        var watch=System.Diagnostics.Stopwatch.StartNew();int transferred=0;
        var done=new int[2];
        var progressLock=new object();
        async Task<List<string>> DownloadFoot(int k)
        {
            var result=new List<string>();
            if(!eligible[k])return result;
            byte foot=(byte)(k+1);lock(progressLock)done[k]=0;
            await links[k].Batch(async x=>{
                foreach(var snap in snapshots[k]){
                    result.Add(BiofitBmdProtocol.AutoMetadata(foot,snap,"SNAPSHOT"));
                    string key=foot+":"+boot[k]+":"+snap.Generation+":"+snap.Count;
                    List<string> cached;
                    lock(bmdDownloadCache)
                    {
                        if(!bmdDownloadCache.TryGetValue(key,out cached)){cached=new List<string>(snap.Count);bmdDownloadCache[key]=cached;}
                    }
                    lock(progressLock)done[k]+=cached.Count;
                    while(cached.Count<snap.Count){
                        token.ThrowIfCancellationRequested();CheckBmdConnection(l,r,lg,rg,token);
                        var block=await x.GetBlock(foot,snap.Generation,cached.Count,Math.Min(BiofitBmdProtocol.MaxBlock,snap.Count-cached.Count),token);
                        CheckBmdConnection(l,r,lg,rg,token);
                        cached.AddRange(block);
                        lock(progressLock)
                        {
                            transferred+=block.Length;done[k]+=block.Length;
                            int totalDone=done[0]+done[1];
                            double rate=transferred/Math.Max(.001,watch.Elapsed.TotalSeconds);
                            BmdProgress=sampleTotal==0?1f:Math.Max(0f,Math.Min(1f,totalDone/(float)sampleTotal));
                            string eta=rate>0?Math.Ceiling(Math.Max(0,sampleTotal-totalDone)/rate).ToString("F0")+" s":"--";
                            BmdStatus=FormattableString.Invariant($"GFA {totalDone}/{sampleTotal} muestras | {rate:F1} muestras/s | resta aprox. {eta}");
                        }
                    }
                    string suffix=BiofitBmdProtocol.AutoSuffix(snap,"SAMPLE");
                    foreach(string line in cached)result.Add(line+suffix);
                }
            },token);
            return result;
        }
        List<string>[] downloaded;
        if(BmdParallelDownload&&eligible[0]&&eligible[1]&&snapshots[0].Count>0&&snapshots[1].Count>0)
        {
            try {downloaded=await Task.WhenAll(DownloadFoot(0),DownloadFoot(1));}
            catch(Exception) when(!token.IsCancellationRequested)
            {
                // Both tasks ended; retry serially using only CRC-verified cached blocks.
                CheckBmdConnection(l,r,lg,rg,token);
                BmdStatus="GFA: modo paralelo no disponible; reintento secuencial";
                downloaded=new[]{await DownloadFoot(0),await DownloadFoot(1)};
            }
        }
        else downloaded=new[]{await DownloadFoot(0),await DownloadFoot(1)};
        foreach(var side in downloaded)rows.AddRange(side);
        CheckBmdConnection(l,r,lg,rg,token);
        var expected=new SortedSet<int>(seen[0]);expected.UnionWith(seen[1]);
        for(int id=1;id<=autoExpectedFailures;id++)expected.Add(id);
        int missing=0;
        foreach(int id in expected)for(int k=0;k<2;k++)if(!seen[k].Contains(id)){
            ++missing;both=false;
            rows.Add(BiofitBmdProtocol.AutoMetadata((byte)(k+1),new BiofitBmdProtocol.Snapshot{FailureId=id},"MISSING_SNAPSHOT"));
        }
        if(rows.Count==0)throw new InvalidOperationException("Banco GFA sin metadatos");
        string stem=string.IsNullOrEmpty(autoOwner)?"BIOFIT_GFA_"+target:Path.GetFileNameWithoutExtension(autoOwner)+"_TRACE_GFA_"+target;
        string path=Path.Combine(Application.persistentDataPath,"BMD",stem+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".csv");
        var file=new BiofitSessionFile(path,BiofitBmdProtocol.AutoHeader,Math.Max(8192,rows.Count+1));
        foreach(string row in rows)if(!file.Add(row)){await file.Finish();throw new IOException("Cola GFA: "+file.Error);}
        await file.Finish();
        if(file.Error.Length!=0||!BiofitCaptureArchive.VerifyFileStreaming(path))throw new IOException("GFA no verificado: "+file.Error);
        BmdTracePath=path;BmdProgress=1;autoSaved=true;autoSavedToken=target;autoSavedBootL=boot[0];autoSavedBootR=boot[1];
        autoToken=target;ClearBmdDownloadCache();
        BmdStatus="GFA SHA256 OK: "+sampleTotal+" muestras | ventanas completas="+completeSnapshots+" parciales="+partialSnapshots+" faltantes="+missing+(both?"":" | BANCO BILATERAL INCOMPLETO");
        BmdAutoStatus=BmdStatus;
        if(autoOwner==SavedCapturePath&&(missing>0||partialSnapshots>0||!both))
            GfaCaptureIssue="GFA parcial: "+partialSnapshots+" ventanas parciales, "+missing+" faltantes";
    }
    private void CheckBmdConnection(BiofitBmdLink l,BiofitBmdLink r,int lg,int rg,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if(!BmdFirmwareReady||l!=leftBmd||r!=rightBmd||lg!=left.generation||rg!=right.generation)
            throw new InvalidOperationException("Conexión cambió durante la operación");
    }
    public void ExportBmdTrace()
    {
        if(!diagnosticResearchMode)return;
        if(!BmdBusy&&!GameCaptureActive&&!CaptureSaving&&string.IsNullOrEmpty(BmdTracePath)&&!string.IsNullOrEmpty(SavedCapturePath))
        {
            string folder=Path.Combine(Application.persistentDataPath,"BMD");
            if(Directory.Exists(folder))
                foreach(string candidate in Directory.GetFiles(folder,Path.GetFileNameWithoutExtension(SavedCapturePath)+"_TRACE_*.csv"))
                    if(BiofitCaptureArchive.VerifyFileStreaming(candidate))BmdTracePath=candidate;
        }
        if(BmdBusy||ExportBusy||GameCaptureActive||CaptureSaving||string.IsNullOrEmpty(BmdTracePath))
        {BmdStatus="BMD: descargar trace y finalizar registro primero";return;}
        ExportBusy=true;
        try
        {
            if(!BiofitCaptureArchive.VerifyFileStreaming(BmdTracePath))throw new IOException("SHA256 incorrecto");
#if UNITY_ANDROID && !UNITY_EDITOR
            using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
            using(var bridge=new AndroidJavaClass("com.biofit.game.BiofitExportBridge"))
                bridge.CallStatic("startDownloads",activity,new[]{BmdTracePath},gameObject.name);
            ExportStatus="BMD: copiando trace a Descargas";
#else
            if(!BiofitAndroidExport.Open(BmdTracePath))throw new IOException(BiofitAndroidExport.LastError);
            ExportStatus="BMD: trace abierto";ExportBusy=false;
#endif
        }
        catch(Exception ex){ExportStatus="ERROR BMD export: "+ex.Message;ExportBusy=false;}
    }
}
