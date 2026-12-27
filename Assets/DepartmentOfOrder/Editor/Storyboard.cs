using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    // Photographs the planned endings without a build: STORY_ONLY=Betrayal STORY_TIMES=1,8.4,52
    public static class Storyboard
    {
        static string Argument(string name)
        {
            return Environment.GetEnvironmentVariable(name) ?? "";
        }
        static void Print(ShotStage stage, Material paper)
        {
            foreach (var word in stage.GetComponentsInChildren<Lettering>(true))
            {
                if (word.GetComponentInChildren<MeshRenderer>(true)) continue;
                var mesh = word.canvasRenderer.GetMesh();
                if (!mesh || mesh.vertexCount == 0) continue;
                var copy = new GameObject("Printed letters", typeof(MeshFilter), typeof(MeshRenderer));
                copy.transform.SetParent(word.transform, false);
                copy.GetComponent<MeshFilter>().sharedMesh = UnityEngine.Object.Instantiate(mesh);
                copy.GetComponent<MeshRenderer>().sharedMaterial = paper;
            }
        }
        public static void Run()
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds/Storyboard");
            Directory.CreateDirectory(folder);
            EditorSceneManager.OpenScene("Assets/DepartmentOfOrder/Generated/District_Lantern.unity", OpenSceneMode.Single);
            var quarter = UnityEngine.Object.FindAnyObjectByType<Quarter>();
            var cast = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/DepartmentOfOrder/Generated" })
                .Select(g => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(g))).Where(g => g.GetComponent<Citizen>()).ToArray();
            var eye = new GameObject("Storyboard lens").AddComponent<Camera>();
            eye.clearFlags = CameraClearFlags.SolidColor; eye.farClipPlane = 140; eye.allowHDR = true;
            UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(eye).renderPostProcessing = true;
            var target = new RenderTexture(960, 540, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
            var page = new Texture2D(960, 540, TextureFormat.RGB24, false);
            var plans = Shots.Load(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/DepartmentOfOrder/Content/Resources/Shots.json").text);
            var copy = JsonUtility.FromJson<FinalesBook>(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/DepartmentOfOrder/Content/Resources/Finales.json").text);
            string only = Argument("STORY_ONLY"), times = Argument("STORY_TIMES");
            int pick = int.TryParse(Argument("STORY_PICK"), out int n) ? n : 0;
            foreach (var old in Directory.GetFiles(folder, "*.png")) File.Delete(old);
            // The editor does not send canvases to a camera rendered by hand, so their letters are drawn as plain shapes.
            var paper = new Material(Shader.Find("UI/Default")); paper.SetFloat("unity_GUIZTestMode", (float)CompareFunction.LessEqual);
            foreach (var plan in plans.endings)
            {
                if (only != "" && only != plan.id) continue;
                var places = copy.stages.Where(s => s.ending == plan.id).Select(s =>
                {
                    var thing = s.things != null && pick < s.things.Length ? s.things[pick] : null;
                    return new FinaleScenePlace { ending = plan.id, place = s.place, shot = s.shot, where = s.where, remembered = thing != null, card = thing?.card ?? "", option = thing?.option ?? -1 };
                }).ToArray();
                var stage = new GameObject("Shot stage").AddComponent<ShotStage>();
                stage.Build(quarter, cast, plan, places, eye, false);
                var when = times != "" ? times.Split(',').Select(t => float.Parse(t, inv)).ToArray() : Enumerable.Range(0, (int)(plan.duration / 2)).Select(i => 1f + i * 2).ToArray();
                foreach (float t in when)
                {
                    stage.Pose(t);
                    Canvas.ForceUpdateCanvases();
                    Print(stage, paper);
                    eye.targetTexture = target; eye.Render();
                    RenderTexture.active = target; page.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); page.Apply(); RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(folder, $"{plan.id}-{t.ToString("00.0", inv)}.png"), page.EncodeToPNG());
                }
                stage.Dispose();
                Debug.Log($"DOO STORYBOARD {plan.id} {when.Length} pictures");
            }
        }
    }
}
