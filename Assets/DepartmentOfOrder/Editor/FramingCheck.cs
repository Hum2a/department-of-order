using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Veyr;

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

        // The slashed bars from Curtain.DrawScene, on the 1280 x 720 page the interface keeps centred.
        static bool Clear(Vector3 seen,float aspect)
        {
            float wide=Mathf.Max(1280,720*aspect),tall=wide/aspect;
            float x=(seen.x-.5f)*wide+640,y=(.5f-seen.y)*tall+360,along=(x+1200)/3680;
            // The subtitle takes the 58 units above the lower bar.
            return seen.z>0&&seen.x>.02f&&seen.x<.98f&&y>13+100*along+8&&y<686-80*along-58;
        }

        public static readonly (string name, float aspect)[] Aspects = {
            ("16:9", 16f / 9f),
            ("16:10", 16f / 10f),
            ("21:9", 21f / 9f)
        };

        // Mirrors Curtain.cs beats for automated checking before and after reframing.
        public static List<ShotSpec> Shots() => new List<ShotSpec>
        {
            new ShotSpec { id="intro-1", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(-3.4f,17,-15.5f), to=new Vector3(-1.2f,8.5f,-14.5f), aim=new Vector3(0,21,12), until=new Vector3(0,12,10), lens=58 },
            new ShotSpec { id="intro-2", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(-1.25f,1.72f,-6.95f), to=new Vector3(-2.05f,1.65f,-6.05f), aim=new Vector3(-3.54f,1.56f,-4.68f), until=new Vector3(-3.54f,1.56f,-4.68f), lens=46 },
            new ShotSpec { id="intro-3", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(2.4f,1.4f,-9.4f), to=new Vector3(0.4f,2.3f,-7.2f), aim=new Vector3(0,8.2f,9), until=new Vector3(0,6.2f,8), lens=62 },
            new ShotSpec { id="intro-4", scenePath="Assets/DepartmentOfOrder/Generated/Ministry_Lobby.unity",
                from=new Vector3(0,1.75f,-0.8f), to=new Vector3(0,1.72f,2.2f), aim=new Vector3(0,2.5f,8.4f), until=new Vector3(0,2.15f,8.4f), lens=56 },
            new ShotSpec { id="morning-0", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(-2.6f,1.25f,-14.8f), to=new Vector3(-0.5f,2.6f,-13.1f), aim=new Vector3(0.6f,6.4f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-1", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(2.2f,2.1f,-15.2f), to=new Vector3(0.4f,2.4f,-12.8f), aim=new Vector3(-0.5f,5.6f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-2", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(-0.8f,3.1f,-15.6f), to=new Vector3(0.3f,2,-12.5f), aim=new Vector3(0,5.2f,9), until=new Vector3(0,4.6f,9), lens=62 },
            new ShotSpec { id="morning-decree", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(1.9f,1.52f,-12.6f), to=new Vector3(2.75f,1.48f,-11.35f), aim=new Vector3(3.35f,1.42f,-8.6f), until=new Vector3(3.35f,1.4f,-8.6f), lens=50, subjectName="PUBLIC IMPROVEMENT" },
            new ShotSpec { id="dusk-1", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(1.6f,3.6f,3.1f), to=new Vector3(0.8f,2.2f,0.6f), aim=new Vector3(0,2.8f,-12), until=new Vector3(0,2.3f,-12), lens=62 },
            new ShotSpec { id="dusk-2", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(2.15f,1.82f,3.05f), to=new Vector3(2.75f,1.62f,1.65f), aim=new Vector3(3.41f,1.46f,-1.22f), until=new Vector3(3.41f,1.46f,-1.22f), lens=54, subjectName="BULLETIN" },
            // Out of scope (restaged in D57): check and report only.
            new ShotSpec { id="final-Betrayal-2", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(0.3f,1.35f,1.8f), to=new Vector3(0,1.5f,0.5f), aim=new Vector3(0,1.7f,-3.6f), until=new Vector3(0,1.6f,-3.6f), lens=52, outOfScopeD57=true, subjectName="POSITION VACANT" },
            new ShotSpec { id="carbons-1", scenePath="Assets/DepartmentOfOrder/Generated/District_Archive.unity",
                from=new Vector3(3.4f,1.5f,-12.6f), to=new Vector3(2.2f,1.45f,-11.4f), aim=new Vector3(-1,1.3f,-5), until=new Vector3(-0.4f,1.5f,-5), lens=50, outOfScopeD57=true }
        };

        // A named subject has to be whole and in plain view. Other readable signs may drift past the edge, so they are only noted.
        [MenuItem("Veyr/Framing check")]
        public static void Run()
        {
            var report=new StringBuilder();
            int faults=0,passing=0,later=0,measured=0;
            string before=SceneManager.GetActiveScene().path,loaded="";
            // Kept out of the scene, or opening the first one would delete it.
            var cam=new GameObject("Framing check"){hideFlags=HideFlags.HideAndDontSave}.AddComponent<Camera>();
            var words=Records.OpenPhrases();
            try
            {
                Placard[] signs=null;
                foreach(var s in Shots())
                {
                    if(loaded!=s.scenePath)
                    {
                        EditorSceneManager.OpenScene(s.scenePath,OpenSceneMode.Single);loaded=s.scenePath;
                        signs=UnityEngine.Object.FindObjectsByType<Placard>();
                        Physics.SyncTransforms();
                        if(signs.Length==0)throw new Exception("No signs in "+s.scenePath);
                    }
                    bool found=false;
                    foreach(var (name,aspect) in Aspects)
                        foreach(float u in new[]{0f,.5f,1f})
                        {
                            cam.aspect=aspect;cam.fieldOfView=s.lens;
                            var at=Vector3.Lerp(s.from,s.to,u);
                            cam.transform.SetPositionAndRotation(at,Quaternion.LookRotation(Vector3.Lerp(s.aim,s.until,u)-at));
                            foreach(var sign in signs)
                            {
                                string text=words.Get(sign.id).Replace('\n',' ');
                                bool subject=!string.IsNullOrEmpty(s.subjectName)&&Placard.Close(text).ToUpperInvariant().Contains(s.subjectName);
                                var type=sign.GetComponent<Text>();var box=type.rectTransform;
                                var centre=box.TransformPoint(box.rect.center);
                                if(Vector3.Dot(box.forward,centre-at)<=0)continue;
                                var corners=new Vector3[4];
                                var half=new Vector2(Mathf.Min(box.rect.width,type.preferredWidth),Mathf.Min(box.rect.height,type.preferredHeight))/2;
                                float low=9,high=-9;int clear=0;
                                for(int c=0;c<4;c++)
                                {
                                    corners[c]=cam.WorldToViewportPoint(box.TransformPoint((Vector3)box.rect.center+new Vector3(c%2==0?-half.x:half.x,c<2?-half.y:half.y)));
                                    low=Mathf.Min(low,corners[c].y);high=Mathf.Max(high,corners[c].y);
                                    if(Clear(corners[c],aspect))clear++;
                                }
                                var middle=cam.WorldToViewportPoint(centre);
                                bool seen=middle.z>0&&middle.x>0&&middle.x<1&&middle.y>0&&middle.y<1;
                                if(!subject&&(!seen||high-low<.05f))continue;
                                found|=subject;measured++;
                                string fault=clear<4?"cut off, "+clear+" of 4 corners clear":"";
                                if(fault==""&&subject&&Physics.Linecast(at,Vector3.MoveTowards(centre,at,.12f),out var hit))fault="hidden behind "+hit.transform.name;
                                if(fault=="")continue;
                                report.AppendLine($"[{(s.outOfScopeD57?"D57-REPORT":subject?"FAIL":"NOTE")}] {s.id} ({name}, t={u:0.0}): '{text}' {(subject?"SUBJECT ":"")}{fault}");
                                if(s.outOfScopeD57)later++;else if(subject)faults++;else passing++;
                            }
                        }
                    if(!string.IsNullOrEmpty(s.subjectName)&&!found){report.AppendLine($"[FAIL] {s.id}: no sign says {s.subjectName}");faults++;}
                }
                // D57 Ascension: every shot, face, sign and remembered object at all three aspects.
                var stageTimes=new Dictionary<int,float[]>{
                    {1,new[]{1f,4f,7.5f}},{2,new[]{8.5f,12f,15.5f}},{3,new[]{16.5f,20.5f,24.5f}},
                    {4,new[]{25.5f,29.5f,33.5f}},{5,new[]{34.5f,38.5f,41.5f}},{6,new[]{42.5f,47.5f,51.5f}},
                    {7,new[]{54f,56f,61f}}
                };
                foreach(var (name,aspect) in Aspects)
                    foreach(var pair in stageTimes)
                        foreach(float when in pair.Value)
                        {
                            Veyr.Stage.CameraWorld(pair.Key,when,out var pos,out var aim,out float fov);
                            cam.aspect=aspect;cam.fieldOfView=fov;
                            cam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(aim-pos,pair.Key==3?Vector3.forward:Vector3.up));
                            foreach(var target in Veyr.Stage.FrameSubjects(pair.Key,when))
                            {
                                var right=cam.transform.right*target.radius;
                                var up=cam.transform.up*target.radius;
                                bool clear=true;
                                foreach(var offset in new[]{Vector3.zero,right,-right,up,-up,(right+up).normalized*target.radius,(right-up).normalized*target.radius,(-right+up).normalized*target.radius,(-right-up).normalized*target.radius})
                                {
                                    var v=cam.WorldToViewportPoint(target.position+offset);
                                    if(!Clear(v,aspect)){clear=false;break;}
                                }
                                measured++;
                                if(clear)continue;
                                report.AppendLine($"[FAIL] ascension-{pair.Key} t={when:0.0} ({name}): {target.name} touches the bars or leaves frame");
                                faults++;
                            }
                        }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cam.gameObject);
                if(!string.IsNullOrEmpty(before))EditorSceneManager.OpenScene(before,OpenSceneMode.Single);
            }
            if(measured==0)throw new Exception("The framing check measured nothing");
            Debug.Log($"DOO FRAMING {measured} sign views, {faults} faults, {passing} passing signs noted, {later} for the endings\n{report}");
        }
    }
}
