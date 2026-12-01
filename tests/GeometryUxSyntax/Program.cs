using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

string[] sources = {
    "Assets/BIOFIT/Editor/BiofitBuildAndroidPhaseExp.cs",
    "Assets/BIOFIT/Editor/BiofitPrepararDash.cs",
    "Assets/BIOFIT/Editor/BiofitPrepararEscenaBLE.cs",
    "Assets/BIOFIT/Editor/BiofitPrepararLaboratorio.cs",
    "Assets/BIOFIT/Editor/BiofitVerificarDash.cs",
    "Assets/BIOFIT/Editor/BiofitVerificarInputEngine.cs",
    "Assets/BIOFIT/Editor/BiofitVerificarSaltoBilateral.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitGeomeTryOriginalBuild.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitMenuV6Installer.cs",
    "Assets/BIOFIT/GeomeTry/BiofitGeometryUX.cs",
    "Assets/BIOFIT/GeomeTry/BiofitPlayback.cs",
    "Assets/BIOFIT/Scripts/BiofitBilateralJumpDetector.cs",
    "Assets/BIOFIT/Scripts/BiofitCooldownConfiguration.cs",
    "Assets/BIOFIT/Scripts/BiofitBLEMonitor.cs",
    "Assets/BIOFIT/Scripts/BiofitBLEMonitor.Bmd.cs",
    "Assets/BIOFIT/Scripts/BiofitBmdProtocol.cs",
    "Assets/BIOFIT/GeomeTry/BiofitSettingsButtonFeedback.cs",
    "Assets/BIOFIT/GeomeTry/BiofitUiArtwork.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitGeometryUxPreflight.cs",
    "Assets/BIOFIT/GeomeTry/BiofitGeomeTryLegacyBridge.cs",
    "Assets/BIOFIT/GeomeTry/BiofitThreeModes.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitThreeModesBuild.cs",
    "Assets/BIOFIT/GeomeTry/BiofitStereoLocalRuntime.cs",
    "Assets/BIOFIT/GeomeTry/BiofitStereoSolidContact.cs",
    "Assets/BIOFIT/GeomeTry/BiofitEditedDeathZone.cs",
    "Assets/BIOFIT/GeomeTry/BiofitV2Hud.cs",
    "Assets/BIOFIT/GeomeTry/BiofitV63Outline.cs",
    "Assets/BIOFIT/GeomeTry/BiofitV63Finish.cs",
    "Assets/BIOFIT/GeomeTry/BiofitV65EditorSession.cs",
    "Assets/BIOFIT/GeomeTry/BiofitV5Interaction.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitLevelEditor.cs",
    "Assets/BIOFIT/GeomeTry/Editor/BiofitEditorFlm.cs",
};
bool broken = false;
foreach (string path in sources)
{
    string source = File.ReadAllText(path);
    var tree = CSharpSyntaxTree.ParseText(source,
        new CSharpParseOptions(LanguageVersion.Latest).WithPreprocessorSymbols("UNITY_EDITOR"));
    var bad = tree.GetDiagnostics()
        .Where(x => x.Severity == DiagnosticSeverity.Error).ToArray();
    foreach (var error in bad)
        System.Console.Error.WriteLine(path + ": " + error);
    System.Console.WriteLine(path + ": " +
        (bad.Length == 0 ? "PASS C# syntax" : "FAIL " + bad.Length));
    if (bad.Length != 0) broken = true;
}
return broken ? 1 : 0;
