"""Host-only guard for the three direct BIOFIT Unity editor commands."""
from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
assets = root / "Assets" / "BIOFIT"
expected = {
    "BIOFIT/Abrir Main Menu": (100, "BiofitGeomeTryOriginalBuild.cs", "Open"),
    "BIOFIT/Level Editor": (101, "BiofitLevelEditor.cs", "Open"),
    "BIOFIT/Compilar APK": (112, "BiofitThreeModesBuild.cs", "BuildAndroid"),
}
actual = {}
for path in assets.rglob("*.cs"):
    source = path.read_text(encoding="utf-8-sig")
    for match in re.finditer(r'\[\s*(?:UnityEditor\.)?MenuItem\s*\(\s*"([^"]+)"([^)]*)\)\s*\]', source):
        name = match.group(1)
        if not name.startswith("BIOFIT/"):
            continue
        assert name not in actual, f"Duplicate menu command: {name}"
        args = re.fullmatch(r',\s*false\s*,\s*(\d+)\s*', match.group(2))
        assert args, f"Unexpected menu arguments: {name}"
        method = re.match(r'\s*(?:(?:public|private|internal)\s+)?static\s+void\s+(\w+)\s*\(', source[match.end():])
        assert method, f"No editor action for {name}"
        actual[name] = (int(args.group(1)), path.name, method.group(1))
assert actual == expected, actual

editor = assets / "GeomeTry" / "Editor"
opening = (editor / "BiofitGeomeTryOriginalBuild.cs").read_text(encoding="utf-8-sig")
opening = opening[opening.index("public static void Open()"):opening.index("public static void EnableOriginalPreview()")]
assert "Verify();" in opening
assert "SaveCurrentModifiedScenesIfUserWantsTo()" in opening
assert 'EditorSceneManager.OpenScene(Scene("Main Menu"))' in opening
level = (editor / "BiofitLevelEditor.cs").read_text(encoding="utf-8-sig")
assert 'GetWindow<BiofitLevelEditor>("BIOFIT Level Editor")' in level
build = (editor / "BiofitThreeModesBuild.cs").read_text(encoding="utf-8-sig")
build = build[build.index("public static void BuildAndroid()"):]
for token in ("BiofitGeomeTryOriginalBuild.Verify();", "VerifyMaps();",
              "SaveCurrentModifiedScenesIfUserWantsTo()", "BuildPipeline.BuildPlayer",
              "BuildTarget.Android", "BuildResult.Succeeded",
              "com.biofitgame.threemodeslab", "BIOFIT_TRES_MODOS_BILATERAL_", "finally"):
    assert token in build, token
print("PASS V6.7.1: exactly three BIOFIT menu commands, existing scene/editor/build actions preserved")
