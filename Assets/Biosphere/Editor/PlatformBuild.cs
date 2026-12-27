using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PlatformBuild
{
    public static void Web()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.initialMemorySize = 128;
        Build(BuildTarget.WebGL, "Builds/Web");
    }

    public static void Mac()
    {
        PlayerSettings.bundleVersion = "1.4.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.learnerliuym.stillsea");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        EditorUserBuildSettings.SetPlatformSettings(
            BuildPipeline.GetBuildTargetName(BuildTarget.StandaloneOSX), "Architecture", "x64ARM64");
        Build(BuildTarget.StandaloneOSX, "Builds/Mac/StillSea.app");
    }

    static void Build(BuildTarget target, string path)
    {
        if (EditorUserBuildSettings.activeBuildTarget != target)
            throw new System.InvalidOperationException("Pass the matching -buildTarget to Unity.");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { "Assets/Biosphere/Biosphere.unity" },
            locationPathName = path, target = target, options = BuildOptions.None
        }).summary;
        Debug.Log($"StillSea {target} {report.result} {report.totalSize} bytes, {report.totalErrors} errors");
        if (report.result != BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}
