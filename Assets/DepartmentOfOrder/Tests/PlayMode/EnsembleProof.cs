using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace Veyr.Tests
{
    // Examination uses Boot's real telephone and the authored prefabs; evidence
    // only, no scene alterations and no production scripts to manufacture pictures.
    public sealed class EnsembleProof
    {
        const string Folder="Builds/D54/Ensemble/";
        static readonly string[] GroupOne={"Sable","Voss","Avra"};
        static readonly string[] GroupTwo={"Esch","Ilk","Quen","Veil"};
        static readonly string[] Names={"Vale","Malk","Sable","Ilk","Quen","Avra","Voss","Veil","Esch"};

        static void Capture(Camera lens,RenderTexture surface,string file)
        {
            lens.Render();lens.Render();
            var prior=RenderTexture.active;
            var image=new Texture2D(surface.width,surface.height,TextureFormat.RGB24,false);
            try{
                RenderTexture.active=surface;
                image.ReadPixels(new Rect(0,0,surface.width,surface.height),0,0,false);
                image.Apply();
                Directory.CreateDirectory(Folder);
                File.WriteAllBytes(Folder+file+".png",image.EncodeToPNG());
            } finally {
                RenderTexture.active=prior;Object.Destroy(image);
            }
        }
        static int Triangles(GameObject person)
        {
            int count=0;
            foreach(var filter in person.GetComponentsInChildren<MeshFilter>(true))
            {
                Assert.IsNotNull(filter.sharedMesh,person.name+" missing "+filter.name);
                for(int i=0;i<filter.sharedMesh.subMeshCount;i++)count+=(int)filter.sharedMesh.GetIndexCount(i)/3;
            }
            return count;
        }
        static int HashFace(Mesh mesh)
        {
            unchecked{
                int h=17;
                foreach(var v in mesh.vertices)h=h*31+v.GetHashCode();
                return h;
            }
        }
        static Bounds ShapeBounds(Citizen person)
        {
            var bounds=new Bounds(person.transform.position,Vector3.zero);
            foreach(var r in person.GetComponentsInChildren<Renderer>())
                if(r.enabled)bounds.Encapsulate(r.bounds);
            return bounds;
        }

        [UnityTest] public IEnumerator SableVossAvra()=>Check(GroupOne,false);
        [UnityTest] public IEnumerator EschIlkQuenVeil()=>Check(GroupTwo,false);
        [UnityTest] public IEnumerator NineDistinctSilhouettes()=>Check(Names,true);

        static IEnumerator Check(string[] names,bool lineup)
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            for(int i=0;i<600&&!session.Ready;i++)yield return null;
            Assert.IsTrue(session.Ready);
            session.enabled=false;
            var booth=Object.FindAnyObjectByType<Booth>();
            var lens=booth.GetComponentInChildren<Camera>();
            Assert.AreEqual(240,booth.Tube.width);Assert.AreEqual(288,booth.Tube.height);
            var bodies=new HashSet<Mesh>();
            var heads=new HashSet<Mesh>();
            foreach(var name in names)
            {
                var prefab=session.cast.Single(p=>p.name==name);
                var original=prefab.GetComponent<Citizen>();
                Assert.IsTrue(bodies.Add(original.coat.GetComponent<MeshFilter>().sharedMesh),name+" shares a body");
                Assert.IsTrue(heads.Add(original.head.GetComponent<MeshFilter>().sharedMesh),name+" shares a head");
                Assert.LessOrEqual(Triangles(prefab),12000,name);
                Assert.IsTrue(booth.Connect(name),name);
                yield return null;
                var c=booth.GetComponentInChildren<Citizen>();Assert.IsNotNull(c,name);
                var pair=c.GetComponent<CounterAct>();var other=c.GetComponent<CastAct>();
                Assert.IsTrue(pair||other,name+" still uses the old mannequin");
                void Show(Expression pose,float speak=0)
                {
                    if(pair)pair.Show(c,pose,speak);else other.Show(c,pose,speak);
                }
                Mesh Face()=>pair?pair.features.sharedMesh:other.features.sharedMesh;
                c.enabled=false;
                int largest=0;
                if(!lineup)
                {
                    var signature=new HashSet<int>();
                    foreach(Expression mood in Enum.GetValues(typeof(Expression)))
                    {
                        Show(mood);
                        signature.Add(HashFace(Face()));
                        largest=Mathf.Max(largest,Triangles(c.gameObject));
                        float margin=1;
                        foreach(var filter in c.head.GetComponentsInChildren<MeshFilter>())
                            foreach(var vertex in filter.sharedMesh.vertices)
                            {
                                var q=lens.WorldToViewportPoint(filter.transform.TransformPoint(vertex));
                                Assert.Greater(q.z,0,name+" behind the telephone");
                                margin=Mathf.Min(margin,Mathf.Min(q.x,1-q.x),Mathf.Min(q.y,1-q.y));
                            }
                        Assert.Greater(margin,.005f,name+" head or hat clips in "+mood);
                        Capture(lens,booth.Tube,name+"-"+mood);
                    }
                    Assert.AreEqual(7,signature.Count,name+" repeats a facial expression");
                    Assert.LessOrEqual(largest,12000,name);
                    Show(Expression.Neutral);int closed=HashFace(Face());
                    Show(Expression.Neutral,.45f);int half=HashFace(Face());
                    Capture(lens,booth.Tube,name+"-half");
                    Show(Expression.Neutral,1);int open=HashFace(Face());
                    Capture(lens,booth.Tube,name+"-open");
                    Assert.AreNotEqual(closed,half,name);Assert.AreNotEqual(half,open,name);

                    // The two talking gestures must produce different held poses in
                    // reduced motion, even while using the same expression and voice.
                    if(other)
                    {
                        c.calm=true;c.enabled=true;c.talk=.8f;
                        other.SetMood(Expression.Neutral,"talkA");
                        for(int i=0;i<30;i++)yield return null;
                        var armA=c.armL.localRotation;var handA=c.handR.localRotation;
                        Capture(lens,booth.Tube,name+"-gesture-a");
                        other.SetMood(Expression.Neutral,"talkB");
                        for(int i=0;i<30;i++)yield return null;
                        Capture(lens,booth.Tube,name+"-gesture-b");
                        Assert.Greater(Quaternion.Angle(armA,c.armL.localRotation)+Quaternion.Angle(handA,c.handR.localRotation),3,name+" repeats a speaking pose");
                        other.SetMood(Expression.Neutral,"");
                        c.enabled=false;c.talk=0;c.calm=false;
                    }
                }
                c.onAir=false;Show(Expression.Neutral);
                var at=lens.transform.localPosition;var turn=lens.transform.localRotation;
                float fov=lens.fieldOfView,far=lens.farClipPlane,ortho=lens.orthographicSize;
                var clear=lens.backgroundColor;
                var full=new RenderTexture(lineup?100:432,lineup?68:864,24,RenderTextureFormat.ARGB32);
                Material black=null;
                var renderers=c.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
                var restore=new List<Material[]>();
                try{
                    lens.targetTexture=full;lens.farClipPlane=8;
                    foreach(Transform child in booth.transform)if(child.name=="Backing")child.gameObject.SetActive(false);
                    if(lineup)
                    {
                        int angle=name=="Malk"?65:name=="Quen"?35:name=="Avra"?25:name=="Ilk"?20:0;
                        c.transform.localRotation=Quaternion.Euler(0,angle,0);
                        var bounds=ShapeBounds(c);
                        var centre=booth.transform.InverseTransformPoint(bounds.center);
                        lens.transform.localPosition=new Vector3(centre.x,centre.y,4);
                        lens.transform.localRotation=Quaternion.Euler(0,180,0);
                        lens.orthographic=true;
                        // 60 of 68 vertical pixels plus four pixels on each edge.
                        lens.orthographicSize=bounds.size.y*68f/120f;
                        lens.backgroundColor=new Color(1,1,1,1);
                        black=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                        black.SetColor("_BaseColor",Color.black);
                        foreach(var r in renderers)
                        {
                            var materials=r.sharedMaterials;restore.Add(materials);
                            r.sharedMaterials=Enumerable.Repeat(black,materials.Length).ToArray();
                        }
                        Capture(lens,full,name+"-silhouette");
                    }
                    else{
                        lens.fieldOfView=38;
                        foreach(int angle in new[]{0,45,90,135,180,225,270,315})
                        {
                            c.transform.localRotation=Quaternion.Euler(0,angle,0);
                            var bounds=ShapeBounds(c);
                            var centre=booth.transform.InverseTransformPoint(bounds.center);
                            lens.transform.localPosition=new Vector3(centre.x,centre.y,Mathf.Max(2.6f,Mathf.Max(bounds.size.y,bounds.size.x*2)/(2*Mathf.Tan(19*Mathf.Deg2Rad))+1.12f));
                            lens.transform.localRotation=Quaternion.Euler(0,180,0);
                            Capture(lens,full,name+"-standing-"+angle);
                        }
                    }
                } finally {
                    for(int i=0;i<restore.Count;i++)renderers[i].sharedMaterials=restore[i];
                    if(black)Object.Destroy(black);
                    foreach(Transform child in booth.transform)if(child.name=="Backing")child.gameObject.SetActive(true);
                    lens.orthographic=false;lens.orthographicSize=ortho;lens.backgroundColor=clear;
                    lens.targetTexture=booth.Tube;lens.fieldOfView=fov;lens.farClipPlane=far;
                    lens.transform.SetLocalPositionAndRotation(at,turn);
                    full.Release();Object.Destroy(full);
                }
                Debug.Log($"DOO ENSEMBLE {name} prefab {Triangles(prefab)} triangles, proof max {largest}");
            }
            Assert.AreEqual(names.Length,heads.Count);
            Assert.AreEqual(names.Length,bodies.Count);
            booth.Connect(null);session.enabled=true;
        }
    }
}
