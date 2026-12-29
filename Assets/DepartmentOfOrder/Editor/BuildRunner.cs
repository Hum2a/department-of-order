using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DepartmentOfOrder.Editor
{
    public static class BuildRunner
    {
        public static void Blank()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Preflight", typeof(Camera), typeof(Preflight));
            const string path = "Assets/DepartmentOfOrder/Generated/Preflight.unity";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new Exception("Cannot save preflight");
            Export(new[] {path}, "Preflight");
        }

        [MenuItem("Veyr/Build Windows")]
        public static void BuildWindows()
        {
            DocketInspector.Check();
            var paths=System.Array.ConvertAll(EditorBuildSettings.scenes,s=>s.path);
            if(paths.Length!=7) throw new Exception("Generate the districts first");
            Export(paths,"CarbonCopy");
        }

        static void Export(string[] paths, string folder)
        {
            if (!GraphicsSettings.currentRenderPipeline) throw new Exception("Missing URP");
            Debug.Log("DOO pipeline " + GraphicsSettings.currentRenderPipeline.name);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.bundleVersion = "0.8.2";
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = paths, target = BuildTarget.StandaloneWindows64,
                locationPathName = "Builds/" + folder + "/DepartmentOfOrder.exe",
                options = BuildOptions.StrictMode
            });
            Debug.Log($"DOO {result.summary.result}, {result.summary.totalErrors} errors, {result.summary.totalSize} bytes");
            if (result.summary.result != BuildResult.Succeeded) throw new Exception("Build failed");
        }
    }
}
