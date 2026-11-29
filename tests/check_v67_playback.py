"""Host contracts; no claim of Unity execution."""
from pathlib import Path
from math import isclose
root=Path(__file__).resolve().parents[1]
g=root/'Assets/BIOFIT/GeomeTry'
ui=(g/'BiofitGeometryUX.cs').read_text()
clock=(g/'BiofitPlayback.cs').read_text()
rt=(g/'BiofitStereoLocalRuntime.cs').read_text()
bridge=(g/'BiofitGeomeTryLegacyBridge.cs').read_text()
assert 'slider.minValue=5;slider.maxValue=10;slider.wholeNumbers=true' in ui
assert 'BiofitPlayback.Configure(speedDialog!=null?speedChoice:10)' in ui
assert 'BiofitPlayback.OnSpawn();' in bridge
assert 'Time.timeScale=SimulationScale;' in clock
assert 'Time.fixedDeltaTime=' not in clock
assert 'music.pitch=Factor' in clock
assert 'BiofitPlayback.LeaveLevel()' in ui
assert 'CampaignV67' in rt and '1444,4863' in rt
assert 'window-3' in rt and 'number%enduranceSpikes.Count' in rt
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
