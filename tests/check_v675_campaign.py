"""Host contracts: visible order is separate from stable map and delta identity."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[1]
g=root/'Assets/BIOFIT/GeomeTry'
rt=(g/'BiofitStereoLocalRuntime.cs').read_text(encoding='utf-8-sig')
ui=(g/'BiofitGeometryUX.cs').read_text(encoding='utf-8-sig')
ed=(g/'Editor/BiofitLevelEditor.cs').read_text(encoding='utf-8-sig')
build=(g/'Editor/BiofitThreeModesBuild.cs').read_text(encoding='utf-8-sig')
session=(g/'BiofitV65EditorSession.cs').read_text(encoding='utf-8-sig')
clock=(g/'BiofitPlayback.cs').read_text(encoding='utf-8-sig')
slots=tuple(map(int,re.search(r'CampaignSlots=\{([^}]+)\}',rt)[1].split(',')))
assert slots==(1,3,5)
assert 'CampaignSlots[index]' in rt and 'Array.IndexOf(CampaignSlots,slot)' in rt
assert 'IsCampaignSlot(level.Id)' in rt and 'if(!IsCampaignSlot(slot))throw' in rt
assert 'int slot=SourceSlotAt(index);' in rt
assert 'ValidateInstalled(slot-1);' in rt and 'Campaign(slot)+"Level"' in rt
assert 'i==CampaignCount?BiofitPlayback.EnduranceMap():BiofitStereoLocalRuntime.SelectMap(i)' in ui
assert 'index==CampaignCount?"MODO RESISTENCIA":MapTitles[index]' in ui
assert 'CampaignIndexOf(slot)' in ui and 'if(index>=0)StartLevel(index)' in ui
assert 'StartLevel(slot-1)' not in ui and 'OpenSpeedSelection(5)' not in ui
assert 'GameObject oldContainer = GameObject.Find("Level Container")' in ui
assert 'oldContainer.SetActive(false)' in ui
selector=ui[ui.index('private void BuildV67Selector('):ui.index('private void BuildLevelSelection()')]
assert 'for(int j=0;j<CampaignCount;j++)' in selector
assert 'root+"level"+(j+1)' in selector
assert 'new Vector2(CampaignCardX(j),CampaignCardY)' in selector
assert 'new Vector2(.5f,.275f),new Vector2(700,200),Vector2.zero,()=>OpenSpeedSelection(CampaignCount)' in selector
assert 'root+"endurance"' in selector
assert 'MapTitles[' not in selector
assert 'CampaignCardWidth=350f, CampaignCardHeight=322f, CampaignCardY=.585f' in ui
assert '(index+1f)/(CampaignCount+1f)' in ui
# Design stage 1600x900: positive space between cards and resistance.
bounds=[((i+1)*1600/4-175,(i+1)*1600/4+175) for i in range(3)]
assert bounds[0][0]>0 and bounds[-1][1]<1600
assert all(b[0]-a[1]>=50 for a,b in zip(bounds,bounds[1:]))
assert .585*900-322/2>.275*900+200/2
assert .585*900+322/2<.80*900
assert '1 · Stereo Madness","2 · Polargeist","3 · Base After Base' in ed
assert 'CurrentSourceSlot=>SourceSlot(slot)' in ed
assert 'CampaignFolder(CurrentSourceSlot),CurrentSourceSlot.ToString()' in ed
assert 'WorkFolder(CurrentSourceSlot),CurrentSourceSlot.ToString()' in ed
assert 'int sourceSlot=SourceSlot(n)' in ed
assert 'CampaignFolder(sourceSlot),sourceSlot.ToString()' in ed
assert 'WorkFolder(sourceSlot),sourceSlot.ToString()' in ed
assert 'int k=SourceSlot(index)' in ed
assert 'Configure(CurrentSourceSlot,Draft,' in ed
assert 'SetInt("BIOFIT_EDITOR_TEST_SLOT",CurrentSourceSlot)' in ed
assert '{"slot",CurrentSourceSlot.ToString()}' in ed
assert '"BIOFIT_level_"+CurrentSourceSlot+"_"' in ed
assert 'slot=n;requestedSlot=n;lastDelta="";' in ed
assert 'sourceSlot!=CurrentSourceSlot' in ed
assert 'slot+1' not in ed and 'n+1' not in ed
assert 'IsCampaignSlot(slot)' in session
assert 'ValidateInstalled(BiofitStereoLocalRuntime.SourceSlotAt(index)-1)' in build
assert 'level.Id==6' in clock and 'SpikeSpacing=9.75f' in clock
assert 'number>0 && number%2==0' in clock
# Stable source folder and publisher paths: 1/3 remain CampaignV5, 5 remains V672.
import importlib.util
spec=importlib.util.spec_from_file_location('delta',root/'tools/level_editor/level_delta.py')
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
assert m.ACTIVE_CAMPAIGN_SLOTS==slots
for slot,folder in [(1,'CampaignV5'),(3,'CampaignV5'),(5,'CampaignV672')]:
    assert m.map_path(root,slot).parts[-3:]==(folder,str(slot),'Active.json')
print('PASS V6.7.5: visible levels 1/2/3 map to source slots 1/3/5; editor, publisher, build and unchanged endurance aligned')
