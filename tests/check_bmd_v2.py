"""Source contracts, not a substitute for real Android/ESP32 testing."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
def read(p): return (root/p).read_text(encoding='utf-8-sig')
b=read('Assets/BIOFIT/Scripts/BiofitBLEMonitor.Bmd.cs')
m=read('Assets/BIOFIT/Scripts/BiofitBLEMonitor.cs')
u=read('Assets/BIOFIT/GeomeTry/BiofitGeometryUX.cs')
assert 'RequiredProfile=15' in b and 'FixedProfileReady' in u
assert 'RequestBmd("profile",RequiredProfile)' in b
assert 'diagnosticResearchMode&&PlayerPrefs.GetInt("BIOFIT_GFA_AUTO",0)==1' in b
assert 'if(diagnosticResearchMode&&BmdAutoPending&&autoOwner==expected)' in m
assert 'if(diagnosticResearchMode)BeginAutoSession();' in m
assert 'BuildBmd()' not in u and 'Abrir BMD' not in u
assert 'CooldownOptionsMs = { 900, 800, 700, 600, 500, 400 }' in u
assert 'GFA requiere ambos trackers FW231 conectados' in b
assert 'GFA: esperar sincronizacion de relojes' in b
assert 'autoOwner!=expected' in b
x=m[m.index('private async Task FinishAndExportAsync'):m.index('public void OnBiofitExportResult')]
assert x.index('await CaptureCompletion')<x.index('await DownloadCurrentGfa(expected)')<x.index('await RequestExportAsync(false,expected)')
assert 'RetryCurrentGfaExport' in m and 'REINTENTAR GFA' not in u
assert 'Task.WhenAll(DownloadFoot(0),DownloadFoot(1))' in b
assert 'downloaded=new[]{await DownloadFoot(0),await DownloadFoot(1)}' in b
assert 'GfaCaptureIssue="GFA parcial:' in b
assert 'if(diagnosticResearchMode)' in m and 'PERFIL 15 AUTOMÁTICO' in u
assert 'viewportExtension.uvRect=new Rect(-x/stageWidth,-y/stageHeight,width/stageWidth,height/stageHeight)' in u
for w,h in [(1280,720),(2400,1080),(1536,691),(800,600),(1080,2400)]:
    for inset in (0,20):
        aw,ah=w-2*inset,h-2*inset
        sw=min(aw,ah*1600/900);sh=sw*900/1600
        assert sw<=aw+1e-6 and sh<=ah+1e-6
        assert abs(sw/sh-16/9)<1e-8
java=read('Assets/BIOFIT/AndroidPlugins/BiofitExportBridge.java')
assert 'hasIdenticalDownload(resolver, path)' in java and 'Arrays.equals(expected, digestStream(input))' in java
assert java.index('if (hasIdenticalDownload(resolver, path))')<java.index('resolver.insert(MediaStore.Downloads.EXTERNAL_CONTENT_URI, meta)')
assert 'MediaStore.MediaColumns.IS_PENDING + "=0"' in java
assert 'files.length > 64' in java
print('PASS BMD V2 source contracts: GFA owner, guard, unified export, retry, concurrent fallback, safe area, idempotent Downloads')
