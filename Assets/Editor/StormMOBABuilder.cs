#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class StormMOBABuilder
{
    const string ScenePath = "Assets/Scenes/StormMOBA.unity";

    [MenuItem("Storm MOBA/1. 创建演示场景")]
    public static void CreateDemoScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var entry = new GameObject("GameEntry");
        entry.AddComponent<GameEntry>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ConfigurePlayer();
        AssetDatabase.SaveAssets();
        Debug.Log("Storm MOBA 场景已创建。点击 Play 即可运行。");
    }

    static void ConfigurePlayer()
    {
        PlayerSettings.productName = "Storm MOBA - 风暴峡谷";
        PlayerSettings.companyName = "Indie Studio";
        PlayerSettings.applicationIdentifier = "com.indie.stormmoba";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
    }

    [MenuItem("Storm MOBA/2. 构建 Android APK")]
    public static void BuildAndroid()
    {
        CreateSceneIfMissing();
        ConfigurePlayer();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        string output = EditorUtility.SaveFilePanel("导出 APK", "", "StormMOBA.apk", "apk");
        if (string.IsNullOrEmpty(output)) return;
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { ScenePath }, locationPathName = output,
            target = BuildTarget.Android, options = BuildOptions.None
        });
        Debug.Log("APK 构建结果：" + report.summary.result + "；路径：" + output);
    }

    // Headless entry point used by GitHub Actions / Unity batchmode.
    public static void BuildAndroidBatch()
    {
        CreateSceneIfMissing();
        ConfigurePlayer();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        Directory.CreateDirectory("Build");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { ScenePath },
            locationPathName = "Build/StormMOBA.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Android APK build failed: " + report.summary.result);
        Debug.Log("APK generated: Build/StormMOBA.apk");
    }

    static void CreateSceneIfMissing()
    {
        if (File.Exists(ScenePath)) return;
        CreateDemoScene();
    }
}
#endif
