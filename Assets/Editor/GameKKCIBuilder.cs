using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Editor-only CI builder for Windows Standalone 64-bit IL2CPP (never included in player builds).
/// </summary>
public static class GameKKCIBuilder
{
    public static void BuildWindowsPC()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.Standalone, Il2CppCompilerConfiguration.Release);
        PlayerSettings.stripEngineCode = true;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s != null && s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            scenes = new[] { "Assets/Scenes/Main.unity" };
        }

        string outDir = Path.Combine("build", "StandaloneWindows64");
        Directory.CreateDirectory(outDir);
        string outExe = Path.Combine(outDir, "GameKK.exe");

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outExe,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };

        Debug.Log("[GameKKCIBuilder] Starting StandaloneWindows64 IL2CPP Release build -> " + outExe);
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        BuildSummary summary = report.summary;

        Debug.Log($"[GameKKCIBuilder] Result={summary.result}, Errors={summary.totalErrors}, Warnings={summary.totalWarnings}, Size={summary.totalSize} bytes, Time={summary.totalTime}");

        if (summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
            return;
        }
        EditorApplication.Exit(0);
    }

    public static void BuildiOS()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.gamekk.nso");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetArchitecture(BuildTargetGroup.iOS, 1); // ARM64
        PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.iOS, Il2CppCompilerConfiguration.Release);
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.targetOSVersionString = "13.0";
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.iOS.locationUsageDescription = "GameKK su dung thong tin thiet bi co ban khi choi game.";
        PlayerSettings.iOS.microphoneUsageDescription = "GameKK su dung micro cho tinh nang chat giong noi trong game.";
        PlayerSettings.iOS.cameraUsageDescription = "GameKK khong su dung camera trong gameplay.";
        PlayerSettings.stripEngineCode = true;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s != null && s.enabled && !string.IsNullOrEmpty(s.path))
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            scenes = new[] { "Assets/Scenes/Main.unity" };
        }

        string outDir = Path.Combine("build", "iOS");
        Directory.CreateDirectory(outDir);

        BuildPlayerOptions opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outDir,
            target = BuildTarget.iOS,
            targetGroup = BuildTargetGroup.iOS,
            options = BuildOptions.None
        };

        Debug.Log("[GameKKCIBuilder] Starting iOS ARM64 IL2CPP Release Xcode export -> " + outDir);
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        BuildSummary summary = report.summary;

        Debug.Log($"[GameKKCIBuilder] iOS Result={summary.result}, Errors={summary.totalErrors}, Warnings={summary.totalWarnings}, Size={summary.totalSize} bytes, Time={summary.totalTime}");

        if (summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
            return;
        }
        EditorApplication.Exit(0);
    }
}
