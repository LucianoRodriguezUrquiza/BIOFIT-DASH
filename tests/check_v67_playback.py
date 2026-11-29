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
assert 'slider.minValue=5;slider.maxValue=10;slider.wholeNumbers=true' in ui
assert 'BiofitPlayback.Configure(speedDialog!=null?speedChoice:10)' in ui
assert 'BiofitPlayback.OnSpawn();' in bridge
assert 'Time.timeScale=SimulationScale;' in clock
assert 'Time.fixedDeltaTime=' not in clock
assert 'music.pitch=Factor' in clock
assert 'BiofitPlayback.LeaveLevel()' in ui
assert 'CampaignV67' in rt and '1444,4863' in rt
assert 'window-3' in rt and 'number%enduranceGroups.Count' in rt
assert 'public const float SpikeSpacing=9.75f;' in clock
assert 'public const float DoubleSpikeOffset=1f;' in clock
assert 'public const int EndurancePoolGroups=16;' in clock
assert 'number>0 && number%2==0' in clock
assert 'group.second.SetActive(doubled)' in rt
assert 'start+BiofitPlayback.DoubleSpikeOffset' in rt
assert 'CreateEnduranceSpike(spike,' in rt
hud=(g/'BiofitV2Hud.cs').read_text(encoding='utf-8-sig')
assert 'BiofitPlayback.EnduranceSpikesPassed(player.position.x-Character.InitialPosition)' in hud
# Fidelity 2 preserves source records; only Ship and yellow-orb identities change.
assert 'if(active.editorRevision==0) ValidateFidelityStructure(slot,original,active);' in rt
assert 'active.objects.Length!=count' in rt
assert 'a.rotationGD!=b.rotationGD || a.flipX!=b.flipX || a.flipY!=b.flipY' in rt
assert 'clutterFidelity=(slot==4 || slot==5) && d.fidelityVersion==2' in rt
assert 'id==85||id==86||id==87||id==97||id==88||id==89||id==98' in rt
assert 'Time.time-clutterAnimationStart' in rt
assert 'clutterBackgroundTiles.Add(Visual(transform,backgroundFrame,-1000))' in rt
assert 'if(clutterFidelity && o.id==104)clutterLine.items.Add(o);' in rt
assert 'BuildClutterCeilings(d,slot);' in rt
assert 'p.index!=855' in rt
assert 'BiofitLevelEditorFidelity2' in editor
assert 'b.id!=900003 || b.kind!="redOrb"' in rt
for slot, count, ships, red, pads, prefix in ((4,1444,1,2,5,'do'),(5,4863,2,35,19,'cf')):
    campaign=root/'Assets/BIOFIT/Resources/BiofitStereoLocal/CampaignV67'/str(slot)
    if not (campaign/'Original.json').is_file() and not (campaign/'Active.json').is_file():
        continue # private resources deliberately not in CI
    assert (campaign/'Original.json').is_file() and (campaign/'Active.json').is_file()
    original=json.loads((campaign/'Original.json').read_text(encoding='utf-8-sig'))
    active=json.loads((campaign/'Active.json').read_text(encoding='utf-8-sig'))
    assert active.get('fidelityVersion')==2, 'Install Fidelity 2 resources for slot '+str(slot)
    if active.get('editorRevision',0)!=0:
        continue # edited drafts have separate editor validation
    assert len(original['objects'])==len(active['objects'])==count
    aidx={o['index']:o for o in active['objects']}
    assert len(aidx)==count
    for a in original['objects']:
        c=aidx[a['index']]
        assert all(a[k]==c[k] for k in ('xGD','yGD','rotationGD','flipX','flipY','raw'))
        identity=(a['id'],a['kind'])
        expected=(1331,'spiderPortal') if identity==(13,'shipPortal') else (900003,'redOrb') if identity==(36,'orb') else identity
        assert (c['id'],c['kind'])==expected
        for frame in c['frames']:
            assert (campaign.parent.parent/'Sprites'/(frame+'.png')).is_file()
    assert sum(o['kind']=='redOrb' for o in active['objects'])==red
    assert sum(o['kind']=='spiderPortal' for o in active['objects'])==ships
    assert sum(o['kind']=='pad' for o in active['objects'])==pads
    assert not any(o['kind'] in ('orb','shipPortal') for o in active['objects'])
    assert sum(o['kind']=='coin' for o in active['objects'])==3
    if slot==5:
        assert sum(o['id']==104 for o in active['objects'])==4
        assert sum(o['id'] in (85,86,87,97,88,89,98) for o in active['objects'])==365
    assert all((campaign.parent.parent/'Sprites'/(prefix+'_'+name+'.png')).is_file() for name in ('background','ground'))
    print('PASS fidelity map',slot,count,'records',red,'red orbs')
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
    assert isclose(9.75/speed,1/f)
    assert isclose((13.5**2)/(2*g0),2.322247706422018,rel_tol=.0001)
from math import floor
def passed(distance):
    group=max(0,floor(distance/9.75))
    if group==0:return 0
    return group+(group-1)//2+int(group%2==0 and distance>=group*9.75+1)
assert passed(-1)==passed(0)==passed(9.74)==0
assert [passed(x) for x in (9.75,19.5,20.49,20.5,29.25,39,40)]==[1,2,2,3,4,5,6]
for window in range(10000):
    first=max(1,window-3)
    nums=list(range(first,first+16))
    assert len({n%16 for n in nums})==16
    assert all(b-a==1 for a,b in zip(nums,nums[1:]))
    positions=[n*9.75+j for n in nums for j in range(1+int(n%2==0))]
    assert len(positions)==24
    assert all(b-a in (1,8.75,9.75) for a,b in zip(positions,positions[1:]))
    n=window+1
    x=n*9.75
    assert passed(x)-passed(x-.01)==1
    assert passed(x+1)-passed(x)==int(n%2==0)
    assert passed(x+1)==n+n//2
print('PASS endurance: half spacing, alternating 1/2 spikes, pool and counter')
print('PASS V6.7 playback model, six rates, bounded spike window and lifecycle source contracts')
