using UnityEngine;
namespace Biofit.GeomeTryOriginal
{
    // No changes to velocity, impulses, fixedDeltaTime, gravity or BLE time bases.
    public static class BiofitPlayback
    {
        public const float BaselineScale=1.5f;
        // Distance between the FIRST spikes of successive groups.
        public const float SpikeSpacing=9.75f;
        public const float DoubleSpikeOffset=1f;
        public const int EndurancePoolGroups=16;
        public static bool IsDoubleSpikeGroup(int number)=>number>0 && number%2==0;
        public static int EnduranceSpikesPassed(float distance)
        {
            int group=Mathf.Max(0,Mathf.FloorToInt(distance/SpikeSpacing));
            if(group==0)return 0;
            int count=group+(group-1)/2;
            if(IsDoubleSpikeGroup(group) && distance>=group*SpikeSpacing+DoubleSpikeOffset)count++;
            return count;
        }
        public const string EnduranceMarker="biofitEnduranceAnchor";
        public static float Factor {get;private set;}=1f;
        public static float SimulationScale=>BaselineScale*Factor;
        private static bool session;
        public static void Configure(int tenths){Factor=Mathf.Clamp(tenths,5,10)/10f;session=true;}
        public static bool IsEndurance(Level level)=>level!=null&&level.Id==6&&level.Map.Count==1&&level.Map[0].Type==EnduranceMarker;
        public static TextAsset EnduranceMap()
        {
            var map=new TextAsset("{\"id\":6,\"name\":\"Modo resistencia\",\"difficulty\":1,\"music\":\"BiofitLocalV5/StereoMadness\",\"map\":[{\"type\":\""+EnduranceMarker+"\",\"x\":256,\"y\":0}]}");
            map.name="BIOFIT_RESISTENCIA";
            return map;
        }
        public static void OnSpawn()
        {
            if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name!="Level")return;
            Time.timeScale=SimulationScale;
            var game=Object.FindFirstObjectByType<Game>();
            var music=game==null?null:game.GetComponent<AudioSource>();
            if(music!=null){music.pitch=Factor;if(IsEndurance(GameManager.Instance?.SelectedLevel))music.loop=true;}
        }
        public static void LeaveLevel()
        {
            if(session){Time.timeScale=BaselineScale;session=false;}
            Factor=1f;
        }
    }
}
