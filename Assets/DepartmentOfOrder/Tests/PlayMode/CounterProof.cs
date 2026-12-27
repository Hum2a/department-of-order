using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Veyr.Tests
{
    public sealed class CounterProof
    {
        const string Folder="Builds/D54/";
        static void Save(RenderTexture source,string file)
        {
            var previous=RenderTexture.active;
            var image=new Texture2D(source.width,source.height,TextureFormat.RGB24,false);
            try{
                RenderTexture.active=source;
                image.ReadPixels(new Rect(0,0,source.width,source.height),0,0,false);
                image.Apply();
                Directory.CreateDirectory(Folder);
                File.WriteAllBytes(Folder+file+".png",image.EncodeToPNG());
            } finally {RenderTexture.active=previous;Object.Destroy(image);}
        }

        static int Triangles(Citizen person)=>person.GetComponentsInChildren<MeshFilter>()
            .Sum(p=>(int)p.sharedMesh.GetIndexCount(0)/3);

        [UnityTest] public IEnumerator SevenFacesAtWireSize()
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            for(int j=0;j<600&&!session.Ready;j++)yield return null;
            Assert.IsTrue(session.Ready);
            session.enabled=false; // keep input and the speech manager off the examination call
            var booth=Object.FindAnyObjectByType<Booth>();
            var lens=booth.GetComponentInChildren<Camera>();
            Assert.AreEqual(240,booth.Tube.width);Assert.AreEqual(288,booth.Tube.height);
            foreach(var name in new[]{"Vale","Malk"}){
                Assert.IsTrue(booth.Connect(name));
                yield return null;
                var actor=booth.GetComponentInChildren<CounterAct>();
                Assert.IsNotNull(actor,name);
                var c=actor.GetComponent<Citizen>();
                var neutral=c.head.localRotation;
                c.calm=false;
                c.talk=1;
                for(int j=0;j<8;j++){c.talk=1;yield return null;}
                Assert.AreNotEqual(neutral,c.head.localRotation);
                c.enabled=false;
                int most=0;
                var states=new HashSet<Vector3>();
                foreach(Expression mood in System.Enum.GetValues(typeof(Expression))){
                    actor.Show(c,mood);
                    states.Add(actor.features.sharedMesh.vertices.Last());
                    int count=Triangles(c);
                    Assert.LessOrEqual(count,12000);
                    most=Mathf.Max(most,count);
                    lens.Render();lens.Render();
                    Save(booth.Tube,name+"-"+mood);
                    if(actor.supervisor){
                        float edge=1;
                        foreach(var vertex in c.head.GetComponent<MeshFilter>().sharedMesh.vertices){
                            var p=lens.WorldToViewportPoint(c.head.TransformPoint(vertex));
                            edge=Mathf.Min(edge,Mathf.Min(p.x,1-p.x),Mathf.Min(p.y,1-p.y));
                        }
                        Debug.Log($"DOO PEN {mood} nearest head edge {edge:P1}");
                        Assert.Greater(edge,.015f,"Hair or pen clipped in "+mood);
                    }
                }
                Assert.GreaterOrEqual(states.Count,6,"Mouth corners must travel.");
                Debug.Log($"DOO CAST {name} {most} max triangles, seven expressions at {booth.Tube.width} x {booth.Tube.height}");

                c.onAir=false; // show the standing silhouette, away from the counter
                actor.Show(c,Expression.Neutral);
                var at=lens.transform.localPosition;
                var turn=lens.transform.localRotation;
                float fov=lens.fieldOfView;
                var full=new RenderTexture(432,864,24,RenderTextureFormat.ARGB32);
                try{
                    lens.targetTexture=full;
                    lens.transform.localPosition=new Vector3(0,actor.supervisor?1:.88f,actor.supervisor?3.25f:3f);
                    lens.farClipPlane=6;
                    lens.transform.localRotation=Quaternion.Euler(0,180,0);
                    lens.fieldOfView=38;
                    foreach(Transform child in booth.transform)if(child.name=="Backing")child.gameObject.SetActive(false);
                    foreach(int angle in new[]{0,45,90,135,180,225,270,315}){
                        c.transform.localRotation=Quaternion.Euler(0,angle,0);
                        lens.Render();lens.Render();Save(full,name+"-"+angle);
                    }
                } finally {
                    foreach(Transform child in booth.transform)if(child.name=="Backing")child.gameObject.SetActive(true);
                    lens.targetTexture=booth.Tube;lens.fieldOfView=fov;lens.farClipPlane=4;
                    lens.transform.SetLocalPositionAndRotation(at,turn);
                    full.Release();Object.Destroy(full);
                }
            }
            booth.Connect(null);
            session.enabled=true;
        }

        #if UNITY_EDITOR
        // In the authored scenes, with the actual counter light, perspective, walking
        // camera height and distance to the grille. Also sample the real movement driver.
        [UnityTest] public IEnumerator AShiftAtBothCounters()
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            for(int j=0;j<600&&!session.Ready;j++)yield return null;
            Assert.IsTrue(session.Ready);
            session.enabled=false;
            var camera=Camera.main;
            camera.enabled=false;
            foreach(bool supervisor in new[]{false,true}){
                string name=supervisor?"Vale":"Malk";
                yield return session.VisitCounterForProof(supervisor);
                Assert.AreEqual(supervisor?4:2,session.Location);
                var q=Object.FindAnyObjectByType<Quarter>();
                var c=q.GetComponentsInChildren<Citizen>().Single(p=>p.name==name);
                Assert.IsNotNull(c.GetComponent<CounterAct>());
                Assert.AreEqual(supervisor?2.1f:9.9f,c.phase,.001f);
                Assert.AreEqual(0,c.distance);
                Assert.Less(Vector3.Distance(new Vector3(-2.63f,0,.93f),c.transform.localPosition),.001f);
                c.Watch(camera.transform);
                float old=Time.captureDeltaTime;
                Time.captureDeltaTime=1f/60;
                try{
                    for(int j=0;j<65;j++)yield return null;
                    foreach(int h in new[]{1080,720}){
                        var screen=new RenderTexture(h*16/9,h,24,RenderTextureFormat.ARGB32);
                        camera.targetTexture=screen;
                        try{
                            camera.Render();camera.Render();Save(screen,name+"-desk-"+h);
                            if(h!=1080)continue;
                            var heads=new HashSet<Quaternion>();
                            var arms=new HashSet<(Quaternion,Quaternion)>();
                            for(int frame=0;frame<130;frame++){
                                c.talk=.5f+.45f*Mathf.Sin(frame*.36f);
                                yield return null;
                                if(frame!=13&&frame!=55&&frame!=120)continue;
                                heads.Add(c.head.localRotation);
                                arms.Add((c.handL.localRotation,c.handR.localRotation));
                                camera.Render();Save(screen,name+"-speaking-"+frame);
                            }
                            Assert.AreEqual(3,heads.Count);Assert.AreEqual(3,arms.Count);
                            c.talk=0;
                            // Quiet mode should settle without an idle pulse.
                            c.calm=true;
                            for(int j=0;j<110;j++)yield return null;
                            var coat=c.coat.localRotation;
                            var head=c.head.localRotation;
                            for(int j=0;j<50;j++)yield return null;
                            Assert.Less(Quaternion.Angle(coat,c.coat.localRotation),.1f);
                            Assert.Less(Quaternion.Angle(head,c.head.localRotation),.1f);
                        } finally {camera.targetTexture=null;screen.Release();Object.Destroy(screen);}
                    }
                } finally {Time.captureDeltaTime=old;}
            }
            camera.enabled=true;
            yield return SceneManager.LoadSceneAsync("District_Archive",LoadSceneMode.Single);
        }
        #endif
    }
}
