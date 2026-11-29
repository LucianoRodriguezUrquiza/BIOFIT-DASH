"""Host contracts; no claim of Unity execution."""
from pathlib import Path
from math import isclose
import re, json
root=Path(__file__).resolve().parents[1]
g=root/'Assets/BIOFIT/GeomeTry'
ui=(g/'BiofitGeometryUX.cs').read_text(encoding='utf-8-sig')
clock=(g/'BiofitPlayback.cs').read_text(encoding='utf-8-sig')
rt=(g/'BiofitStereoLocalRuntime.cs').read_text(encoding='utf-8-sig')
bridge=(g/'BiofitGeomeTryLegacyBridge.cs').read_text(encoding='utf-8-sig')
# Unity can reject a script asset before the C# compiler sees it.
meta=(g/'BiofitPlayback.cs.meta').read_text(encoding='utf-8-sig')
assert re.search(r'^guid: [0-9a-f]{32}$',meta,re.M), 'Invalid Unity GUID for BiofitPlayback'
assert 'namespace Biofit.GeomeTryOriginal' in clock and 'public static class BiofitPlayback' in clock
# Editor namespace differs from runtime namespace; alias must resolve the three folder references.
editor=(g/'Editor/BiofitLevelEditor.cs').read_text(encoding='utf-8-sig')
assert 'namespace Biofit.LevelEditing' in editor
assert 'using BiofitStereoLocalRuntime = Biofit.GeomeTryOriginal.BiofitStereoLocalRuntime;' in editor
assert editor.count('BiofitStereoLocalRuntime.CampaignFolder(')==3
assert 'public static string CampaignFolder(int slot)' in rt
# Check actual private local map when installed and not edited.
campaign=root/'Assets/BIOFIT/Resources/BiofitStereoLocal/CampaignV67/5'
if (campaign/'Original.json').is_file() and (campaign/'Active.json').is_file():
    original=json.loads((campaign/'Original.json').read_text(encoding='utf-8-sig'))
    active=json.loads((campaign/'Active.json').read_text(encoding='utf-8-sig'))
    if active.get('editorRevision',0)==0:
        ships=[o['xGD'] for o in original['objects'] if o['kind']=='shipPortal']
        spiders=[o['xGD'] for o in active['objects'] if o['kind']=='spiderPortal']
        assert sorted(ships)==sorted(spiders) and len(ships)==2
        assert not any(o['kind']=='shipPortal' for o in active['objects'])
        assert [o['xGD'] for o in original['objects'] if o['kind']=='ballPortal']==[o['xGD'] for o in active['objects'] if o['kind']=='ballPortal']
assert 'slider.minValue=5;slider.maxValue=10;slider.wholeNumbers=true' in ui
assert 'BiofitPlayback.Configure(speedDialog!=null?speedChoice:10)' in ui
assert 'BiofitPlayback.OnSpawn();' in bridge
assert 'Time.timeScale=SimulationScale;' in clock
assert 'Time.fixedDeltaTime=' not in clock
assert 'music.pitch=Factor' in clock
assert 'BiofitPlayback.LeaveLevel()' in ui
assert 'CampaignV67' in rt and '1444,4863' in rt
assert 'window-3' in rt and 'number%enduranceSpikes.Count' in rt
# CF1 is an isolated runtime import, not a new campaign geometry generator.
assert 'if(active.editorRevision==0) ValidateClutterStructure(original,active);' in rt
assert 'active.objects.Length!=4863' in rt
assert 'a.rotationGD!=b.rotationGD || a.flipX!=b.flipX || a.flipY!=b.flipY' in rt
assert 'clutterFidelity=slot==5 && d.fidelityVersion==1' in rt
assert 'id==85||id==86||id==87||id==97||id==88||id==89||id==98' in rt
assert 'Time.time-clutterAnimationStart' in rt
assert 'clutterBackgroundTiles.Add(Visual(transform,"cf_background",-1000))' in rt
assert 'if(clutterFidelity && o.id==104)clutterLine.items.Add(o);' in rt
assert 'BuildClutterCeilings(d);' in rt
assert 'BiofitLevelEditorCF1' in editor
if (campaign/'Original.json').is_file() and (campaign/'Active.json').is_file():
    if active.get('fidelityVersion')==1 and active.get('editorRevision',0)==0:
        assert len(original['objects'])==len(active['objects'])==4863
        aidx={o['index']:o for o in active['objects']}
        assert len(aidx)==4863
        for a in original['objects']:
            c=aidx[a['index']]
            assert all(a[k]==c[k] for k in ('xGD','yGD','rotationGD','flipX','flipY','raw'))
            assert (c['id'],c['kind'])==((1331,'spiderPortal') if a['kind']=='shipPortal' else (a['id'],a['kind']))
            for frame in c['frames']:
                assert (campaign.parent.parent/'Sprites'/(frame+'.png')).is_file()
        assert sum(o['id']==104 for o in active['objects'])==4
        assert sum(o['id'] in (85,86,87,97,88,89,98) for o in active['objects'])==365
        assert all((campaign.parent.parent/'Sprites'/(name+'.png')).is_file() for name in ('cf_background','cf_ground'))
# Red orb is the GD-yellow equivalent; do not couple it to the red pad.
interaction=(g/'BiofitV5Interaction.cs').read_text(encoding='utf-8-sig')
assert 'RedOrbImpulse=13.5f' in interaction
assert 'return RedOrbImpulse*.7f;' in interaction
assert 'return BiofitModeMotor.MiniJump;' in interaction
assert 'kind=="pinkOrb"?PinkOrbImpulse:RedOrbImpulseFor(motor.Mode)' in interaction
assert 'kind=="redPad"?9.5f:kind=="pinkPad"?12.5f:20f' in interaction
assert 'case "redPad":return 9.5f;' in editor
assert 'case "redOrb":return Biofit.GeomeTryOriginal.BiofitV5Interaction.RedOrbImpulse;' in editor
assert 'OrbPhysics.RedOrbImpulseFor(BiofitMode.MiniCube)' in editor
assert 'OrbPhysics.RedOrbImpulseFor(BiofitMode.Ball)' in editor
g0=39.24
for i in range(5,11):
    f=i/10
    speed=6.5*1.5*f
    flight=2*13.5/g0/(1.5*f)
    assert isclose(speed*flight,6.5*2*13.5/g0)
    assert isclose(19.5/speed,2/f)
    assert isclose((13.5**2)/(2*g0),2.322247706422018,rel_tol=.0001)
for window in range(10000):
    first=max(1,window-3)
    nums=list(range(first,first+16))
    assert len({n%16 for n in nums})==16
    assert all(b-a==1 for a,b in zip(nums,nums[1:]))
print('PASS V6.7 playback model, six rates, bounded spike window and lifecycle source contracts')
