using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DepartmentOfOrder.Editor
{
    // Checks Curtain.cs camera beats (start, middle, end) across 16:9, 16:10, and 21:9
    // to verify sign text bounds and subjects stay inside the slashed-bar safe area and
    // are not occluded. Never modifies scenes. Out-of-scope endings (final/carbons) are
    // reported separately for D57.
    public static class FramingCheck
    {
        public struct ShotSpec
        {
            public string id, scenePath;
            public Vector3 from, to, aim, until;
            public float lens;
            public bool outOfScopeD57;
            public string subjectName;
        }

        // Exact sloped safe-area bounds matching Curtain.DrawScene()'s red/black bars
        // (reference 1280x720: top bar y=13..113, bottom bar y=606..686).
        static bool InSafeArea(Vector2 vp, bool hasBottomSubtitle)
        {
            float topBar = Mathf.Lerp(13f / 720f, 113f / 720f, vp.x) + 0.015f;
            float botBar = Mathf.Lerp(686f / 720f, 606f / 720f, vp.x) - (hasBottomSubtitle ? 0.08f : 0.015f);
            float minY = 1f - botBar;
            float maxY = 1f - topBar;
            return vp.x >= 0.02f && vp.x <= 0.98f && vp.y >= minY && vp.y <= maxY;
        }

        public static readonly (string name, float aspect)[] Aspects = {
            ("16:9", 16f / 9f),
            ("16:10", 16f / 10f),
            ("21:9", 21f / 9f)
        };

        // Mirrors Curtain.cs beats for automated checking before and after reframing.
        public static List<ShotSpec> Shots() => new List<ShotSpec>
        {
            new ShotSpec { id="intro-1", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(-3.4f,17,-15.5f), to=new Vector3(-1.2f,8.5f,-14.5f), aim=new Vector3(0,21,12), until=new Vector3(0,12,10), lens=58 },
            new ShotSpec { id="intro-2", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(-1.25f,1.72f,-6.95f), to=new Vector3(-2.05f,1.65f,-6.05f), aim=new Vector3(-3.54f,1.56f,-4.68f), until=new Vector3(-3.54f,1.56f,-4.68f), lens=46 },
            new ShotSpec { id="intro-3", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(2.4f,1.4f,-9.4f), to=new Vector3(0.4f,2.3f,-7.2f), aim=new Vector3(0,8.2f,9), until=new Vector3(0,6.2f,8), lens=62 },
            new ShotSpec { id="intro-4", scenePath="Assets/DepartmentOfOrder/Scenes/MinistryLobby.unity",
                from=new Vector3(0,1.75f,-0.8f), to=new Vector3(0,1.72f,2.2f), aim=new Vector3(0,2.5f,8.4f), until=new Vector3(0,2.15f,8.4f), lens=56 },
            new ShotSpec { id="morning-0", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(-2.6f,1.25f,-14.8f), to=new Vector3(-0.5f,2.6f,-13.1f), aim=new Vector3(0.6f,6.4f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-1", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(2.2f,2.1f,-15.2f), to=new Vector3(0.4f,2.4f,-12.8f), aim=new Vector3(-0.5f,5.6f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-2", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(-0.8f,3.1f,-15.6f), to=new Vector3(0.3f,2,-12.5f), aim=new Vector3(0,5.2f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-decree", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(1.9f,1.52f,-12.6f), to=new Vector3(2.75f,1.48f,-11.35f), aim=new Vector3(3.35f,1.42f,-8.6f), until=new Vector3(3.35f,1.4f,-8.6f), lens=50, subjectName="PUBLIC IMPROVEMENT" },
            new ShotSpec { id="dusk-1", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(1.6f,3.6f,3.1f), to=new Vector3(0.8f,2.2f,0.6f), aim=new Vector3(0,2.8f,-12), until=new Vector3(0,2.3f,-12), lens=62 },
            new ShotSpec { id="dusk-2", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(2.15f,1.82f,3.05f), to=new Vector3(2.75f,1.62f,1.65f), aim=new Vector3(3.41f,1.46f,-1.22f), until=new Vector3(3.41f,1.46f,-1.22f), lens=54, subjectName="BULLETIN" },
            // Out of scope (restaged in D57): check and report only.
            new ShotSpec { id="final-Betrayal-2", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(0.3f,1.35f,1.8f), to=new Vector3(0,1.5f,0.5f), aim=new Vector3(0,1.7f,-3.6f), until=new Vector3(0,1.6f,-3.6f), lens=52, outOfScopeD57=true, subjectName="POSITION VACANT" },
            new ShotSpec { id="carbons-1", scenePath="Assets/DepartmentOfOrder/Scenes/ArchiveQuarter.unity",
                from=new Vector3(3.4f,1.5f,-12.6f), to=new Vector3(2.2f,1.45f,-11.4f), aim=new Vector3(-1,1.3f,-5), until=new Vector3(-0.4f,1.5f,-5), lens=50, outOfScopeD57=true }
        };

        [MenuItem("Veyr/Framing check")]
        public static void Run()
        {
            var sb = new StringBuilder();
            int fails = 0, d57 = 0;
            var prev = SceneManager.GetActiveScene().path;
            // Kept out of the scene, or opening the first one would delete it.
            var go = new GameObject("FramingCheckCam") { hideFlags = HideFlags.HideAndDontSave };
            var cam = go.AddComponent<Camera>();
            try
            {
                string loaded = "";
                foreach (var s in Shots())
                {
                    if (loaded != s.scenePath)
                    {
                        EditorSceneManager.OpenScene(s.scenePath, OpenSceneMode.Single);
                        loaded = s.scenePath;
                    }
                    var meshes = UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None);
                    foreach (var (name, aspect) in Aspects)
                    {
                        cam.aspect = aspect;
                        cam.fieldOfView = s.lens;
                        foreach (float u in new[] { 0f, 0.5f, 1f })
                        {
                            var at = Vector3.Lerp(s.from, s.to, u);
                            var target = Vector3.Lerp(s.aim, s.until, u);
                            cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(target - at));
                            foreach (var tm in meshes)
                            {
                                if (string.IsNullOrWhiteSpace(tm.text)) continue;
                                if (!string.IsNullOrEmpty(s.subjectName) && !tm.text.ToUpperInvariant().Contains(s.subjectName)) continue;
                                var r = tm.GetComponent<Renderer>();
                                if (!r || !r.enabled) continue;
                                var b = r.bounds;
                                int inside = 0;
                                for (int c = 0; c < 8; c++)
                                {
                                    var corner = new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z);
                                    var vp = cam.WorldToViewportPoint(corner);
                                    if (vp.z > 0 && InSafeArea(new Vector2(vp.x, vp.y), true)) inside++;
                                }
                                if (inside < 8 && (inside > 0 || !string.IsNullOrEmpty(s.subjectName)))
                                {
                                    string tag = s.outOfScopeD57 ? "D57-REPORT" : "FAIL";
                                    sb.AppendLine($"[{tag}] {s.id} ({name}, t={u:0.0}): '{tm.text.Replace('\n', ' ')}' partially clipped ({inside}/8 corners in safe area)");
                                    if (s.outOfScopeD57) d57++; else fails++;
                                }
                                else if (inside == 8 && Physics.Linecast(at, b.center, out var hit) && hit.transform != tm.transform && !hit.transform.IsChildOf(tm.transform))
                                {
                                    string tag = s.outOfScopeD57 ? "D57-REPORT" : "BLOCKED";
                                    sb.AppendLine($"[{tag}] {s.id} ({name}, t={u:0.0}): '{tm.text.Replace('\n', ' ')}' blocked by '{hit.transform.name}'");
                                    if (s.outOfScopeD57) d57++; else fails++;
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
                if (!string.IsNullOrEmpty(prev)) EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
            }
            Debug.Log($"DOO FRAMING CHECK: {fails} in-scope fault(s), {d57} D57 report item(s).\n{sb}");
        }
    }
}
