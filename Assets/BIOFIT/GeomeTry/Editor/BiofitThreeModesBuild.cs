#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Biofit.GeomeTryOriginal.Editor
{
    public static class BiofitThreeModesBuild
    {
        private const string Prefix = "Assets/GeomeTryOriginal/Assets/";
        private static readonly string[] Scenes = {
            "Main Menu", "Level", "Level Editor", "Customisation",
            "Level Selection", "Success", "Settings", "Stats", "Profile", "Credits"
        };
        public static void VerifyMaps()
        {
            for(int index=0;index<BiofitStereoLocalRuntime.CampaignCount;index++)
                BiofitStereoLocalRuntime.ValidateInstalled(BiofitStereoLocalRuntime.SourceSlotAt(index)-1);
            Debug.Log("BIOFIT: Stereo Madness, Polargeist y Base After Base verificados por estructura. Resistencia sin cambios.");
        }

        [MenuItem("BIOFIT/Compilar APK", false, 112)]
        public static void BuildAndroid()
        {
            if (EditorApplication.isPlaying)
                throw new InvalidOperationException("Salí de Play antes de compilar.");
            BiofitGeomeTryOriginalBuild.Verify(); // Originals remain byte-identical.
            VerifyMaps();
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new InvalidOperationException("Activa Android en File > Build Profiles.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var urp = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(
                Prefix + "Settings/UniversalRP.asset");
            if (urp == null) throw new InvalidOperationException("Falta URP original.");

            var oldPipeline = GraphicsSettings.defaultRenderPipeline;
            string oldId = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
            string oldName = PlayerSettings.productName;
            bool oldBundle = EditorUserBuildSettings.buildAppBundle;
            string builds = Path.Combine(Directory.GetCurrentDirectory(), "Builds");
            Directory.CreateDirectory(builds);
            string output = Path.Combine(builds, "BIOFIT_TRES_MODOS_BILATERAL_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".apk");
            try
            {
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,
                    "com.biofitgame.threemodeslab");
                PlayerSettings.productName = "BIOFIT TRES MODOS";
                EditorUserBuildSettings.buildAppBundle = false;
                GraphicsSettings.defaultRenderPipeline = urp;
                string[] scenePaths = Array.ConvertAll(Scenes,
                    name => Prefix + "Scenes/" + name + ".unity");
                BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenePaths,
                    locationPathName = output,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("Falló el build: " + report.summary.result);
                Debug.Log("BIOFIT 3 MODOS: APK experimental generada en " + output);
                EditorUtility.RevealInFinder(output);
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = oldBundle;
                GraphicsSettings.defaultRenderPipeline = oldPipeline;
                PlayerSettings.productName = oldName;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, oldId);
            }
        }
    }
}
#endif
