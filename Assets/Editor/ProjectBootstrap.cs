#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FeedPandu.EditorTools
{
    /// <summary>
    /// Editor helpers so the project needs no manual setup:
    ///   Feed Pandu > 1. Create Main Scene
    ///   Feed Pandu > 2. Apply WebGL Settings
    ///   Feed Pandu > 3. Build WebGL to docs/
    /// The scene only needs to exist: App.cs builds the whole game at runtime.
    /// </summary>
    public static class ProjectBootstrap
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("Feed Pandu/1. Create Main Scene", false, 1)]
        public static void CreateMainScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraGo = new GameObject("Main Camera");
            Camera camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(255, 246, 226, 255);
            camera.orthographic = true;
            cameraGo.tag = "MainCamera";

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("Feed Pandu: created " + ScenePath + " and added it to Build Settings. Press Play.");
        }

        [MenuItem("Feed Pandu/2. Apply WebGL Settings", false, 2)]
        public static void ApplyWebGLSettings()
        {
            PlayerSettings.companyName = "Harshit Khandelwal";
            PlayerSettings.productName = "Feed Pandu";
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            PlayerSettings.runInBackground = true;

            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.dataCaching = true;
            try
            {
                PlayerSettings.WebGL.template = "APPLICATION:Default";
            }
            catch (System.Exception)
            {
                Debug.LogWarning("Feed Pandu: could not set the WebGL template, keeping the current one.");
            }

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.WebGL, Il2CppCompilerConfiguration.Master);
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL, ManagedStrippingLevel.High);

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            }
            Debug.Log("Feed Pandu: WebGL settings applied (Gzip + decompression fallback, IL2CPP, High stripping).");
        }

        [MenuItem("Feed Pandu/3. Build WebGL to docs", false, 3)]
        public static void BuildWebGLMenu()
        {
            BuildWebGL();
        }

        /// <summary>Same entry point the command line uses.</summary>
        public static void BuildWebGL()
        {
            if (!File.Exists(ScenePath)) CreateMainScene();
            ApplyWebGLSettings();

            Directory.CreateDirectory("docs");
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "docs",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Feed Pandu: build finished, " + (report.summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB in docs/. Push it and turn on GitHub Pages.");
            }
            else
            {
                Debug.LogError("Feed Pandu: build failed: " + report.summary.result);
            }
        }
    }
}
#endif
