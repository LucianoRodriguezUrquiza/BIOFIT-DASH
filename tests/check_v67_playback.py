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
assert 'CampaignV67' in rt and 'CampaignV672' in rt and '1444,2146' in rt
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
assert 'p.index!=855 : p.index!=1068' in rt
assert 'BaseAfterBaseSource' in rt and 'original.endGD!=25785f' in rt
assert 'BiofitLevelEditorBaseAfterBase' in editor
assert '"BASE AFTER BASE"' in ui and '"CLUTTERFUNK"' not in ui
assert 'portalMinGD!=0 || b.portalMaxGD!=300' in rt
publisher=(root/'tools/level_editor/level_delta.py').read_text(encoding='utf-8-sig')
assert 'CampaignV672' in publisher and 'BiofitLevelEditorBaseAfterBase' in publisher
# Dry Out's work folder is deliberately no longer an editor dependency.
assert 'BiofitLevelEditorFidelity2' not in editor
assert 'BiofitLevelEditorFidelity2' in publisher # historical path stays documented
assert 'b.id!=900003 || b.kind!="redOrb"' in rt
# Only playable Fidelity 2 slot; retired Dry Out is not a build dependency.
for slot, count, ships, red, pads, prefix in ((5,2146,1,7,6,'bab'),):
    campaign=root/'Assets/BIOFIT/Resources/BiofitStereoLocal'/('CampaignV672' if slot==5 else 'CampaignV67')/str(slot)
    if slot==5 and not campaign.exists():
        assert not (campaign.parent.parent/'CampaignV67/5').exists(), 'Install Base After Base V6.7.2 resources (old Clutterfunk still present)'
    if not (campaign/'Original.json').is_file() and not (campaign/'Active.json').is_file():
        continue # private resources deliberately not in CI
    assert (campaign/'Original.json').is_file() and (campaign/'Active.json').is_file()
    original=json.loads((campaign/'Original.json').read_text(encoding='utf-8-sig'))
    active=json.loads((campaign/'Active.json').read_text(encoding='utf-8-sig'))
    assert active.get('fidelityVersion')==2, 'Install Fidelity 2 resources for slot '+str(slot)
    if slot==5:
        import hashlib
        assert original['sourceSha256']==active['sourceSha256']=='a4d6c6faf925054ad3466805293efa369b1072df26b50417af6338fc09ea2e64'
        assert len(original['objects'])==2146 and original['endGD']==25785
        assert original['initialBackground']==[40,125,255] and original['initialGround']==[0,102,255]
        level=json.loads((campaign/'Level.json').read_text(encoding='utf-8-sig'))
        assert level['id']==5 and level['name']=='Base After Base' and level['music']=='BiofitLocalV5/BaseAfterBase'
        music=root/'Assets/BIOFIT/Resources/Songs/Musics/BiofitLocalV5/BaseAfterBase.mp3'
        assert hashlib.sha256(music.read_bytes()).hexdigest()=='32cb477c3cddf168fd556d2d27fbfb6d324bc49f1333442470c3039cd75ccd59'
        assert not (campaign.parent.parent/'CampaignV67/5').exists(), 'Old slot must be archived outside Assets'
        for frame in ('background','ground'):
            assert (campaign.parent.parent/'Sprites'/('bab_'+frame+'.png')).is_file()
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
        assert sum(o['kind']=='backgroundColor' for o in active['objects'])==6
        assert sum(o['kind']=='groundColor' for o in active['objects'])==6
        assert sum(o['kind']=='enterEffect' for o in active['objects'])==8
        assert sum(o['kind'] in ('gravityUp','gravityDown') for o in active['objects'])==4
        assert aidx[1068]['xGD']==13793 and aidx[1068]['kind']=='spiderPortal'
        assert aidx[1679]['xGD']==17985 and aidx[1679]['kind']=='cubePortal'
        for i in (1068,1679):
            assert aidx[i]['portalMinGD']==0 and aidx[i]['portalMaxGD']==300
        assert aidx[475]['frames']==['bab_square_b_01']
    assert all((campaign.parent.parent/'Sprites'/(prefix+'_'+name+'.png')).is_file() for name in ('background','ground'))
    print('PASS fidelity map',slot,count,'records',red,'red orbs')
# Red orb is the GD-yellow equivalent; do not couple it to the red pad.
interaction=(g/'BiofitV5Interaction.cs').read_text(encoding='utf-8-sig')
assert 'RedOrbImpulse=13.5f' in interaction
assert 'return RedOrbImpulse*.7f;' in interaction
assert 'return BiofitModeMotor.MiniJump;' in interaction
assert 'kind=="pinkOrb"?PinkOrbImpulse:RedOrbImpulseFor(motor.Mode)' in interaction
assert 'kind=="redPad"?9.5f:kind=="pinkPad"?12.5f:kind=="violetPad"?VioletPadImpulse:20f' in interaction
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
