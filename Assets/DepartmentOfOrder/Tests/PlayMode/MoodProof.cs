using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace Veyr.Tests
{
    // Live caption lifecycle in the authored contact location and actual picture telephone.
    // Test-only camera sampling and visitor activation; no save edits, no new scene or actor.
    public sealed class MoodProof
    {
        const string Folder="Builds/D54/Moods/";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;

        static T Field<T>(object target,string name)=>
            (T)target.GetType().GetField(name,Private).GetValue(target);
        static object Call(Session target,string name,params object[] args)=>
            typeof(Session).GetMethod(name,Private).Invoke(target,args);
        static Expression Face(Citizen c)=>
            c.GetComponent<CounterAct>() is CounterAct pair?pair.expression:c.GetComponent<CastAct>().expression;
        static int Gesture(Citizen c)
        {
            var pair=c.GetComponent<CounterAct>();
            return pair?Field<int>(pair,"authoredGesture"):Field<int>(c.GetComponent<CastAct>(),"gesture");
        }
        static int Channel(string slot)=>slot switch
        {
            "idle"=>1,"greet"=>2,"talkA"=>3,"talkB"=>4,"react"=>5,_=>0
        };
        static Citizen ActiveSitter(Booth booth)=>booth.GetComponentsInChildren<Citizen>(true)
            .Single(c=>c.gameObject.activeInHierarchy);

        static void Save(RenderTexture source,string file)
        {
            var prior=RenderTexture.active;
            var image=new Texture2D(source.width,source.height,TextureFormat.RGB24,false);
            try{
                RenderTexture.active=source;
                image.ReadPixels(new Rect(0,0,source.width,source.height),0,0,false);
                image.Apply();
                Directory.CreateDirectory(Folder);
                File.WriteAllBytes(Folder+file+".png",image.EncodeToPNG());
            } finally {RenderTexture.active=prior;Object.Destroy(image);}
        }
        static void Film(Camera eye,Booth booth,string name,RenderTexture frame)
        {
            var previous=eye.targetTexture;
            try{eye.targetTexture=frame;eye.Render();Save(frame,name+"-street");}
            finally{eye.targetTexture=previous;}
            booth.GetComponentInChildren<Camera>().Render();
            Save(booth.Tube,name+"-phone");
        }
        static void Acting(Citizen actor,Expression expression,int gesture,string label)
        {
            Assert.AreEqual(expression,Face(actor),label+" face");
            Assert.AreEqual(gesture,Gesture(actor),label+" gesture");
        }

        [UnityTest, Timeout(240000)]
        public IEnumerator AllNineBeginAndSettle()
        {
            yield return SceneManager.LoadSceneAsync("Boot",LoadSceneMode.Single);
            var session=Object.FindAnyObjectByType<Session>();
            for(int i=0;i<600&&!session.Ready;i++)yield return null;
            Assert.IsTrue(session.Ready);
            var speech=Field<Switchboard>(session,"speech");
            var booth=Field<Booth>(session,"booth");
            var eye=Field<Camera>(session,"eye");
            var book=Field<Book>(session,"book");
            var moods=JsonUtility.FromJson<MoodBook>(Resources.Load<TextAsset>("Moods").text);
            var lines=Switchboard.Load().lines;
            moods.Validate(lines.Select(l=>(l.id,l.speaker)));
            var cues=new[]{
                ("arrival",-1),("brief",-2),("loaf.0",1),("salt.0",2),
                ("open.3",3),("open.2",4),("bell.0",6),("call.3",7),("sable",10)
            };
            var frame=new RenderTexture(960,540,24,RenderTextureFormat.ARGB32);
            float volume=AudioListener.volume,oldVoice=speech.GetComponent<AudioSource>().volume;
            // Generate the real local voiced cue; silence only this test's listener, not system audio.
            AudioListener.volume=0;speech.Volume=.7f;
            Application.runInBackground=true;
            try{
                foreach(var sample in cues){
                    var authored=moods.Find(sample.Item1);
                    Assert.IsNotNull(authored,sample.Item1);
                    string speaker=authored.speaker,family=speaker.Substring(speaker.LastIndexOf(' ')+1);
                    Citizen actor;
                    if(sample.Item2<0){
                        // The approved pair have their actual authored counter locations.
                        yield return session.VisitCounterForProof(sample.Item2==-2);
                        var quarter=Field<Quarter>(session,"quarter");
                        actor=quarter.GetComponentsInChildren<Citizen>(true)
                            .First(c=>c.gameObject.activeInHierarchy&&Booth.Same(c.name,speaker));
                    }else{
                        // Load the real district for the speaker's documented visit; show its
                        // original scene instance without advancing/saving the player's campaign.
                        int day=sample.Item2;
                        yield return (IEnumerator)Call(session,"Travel",book.At(day).area,false,false);
                        var quarter=Field<Quarter>(session,"quarter");
                        Assert.IsNotNull(quarter.visitors[day-1],speaker);
                        for(int j=0;j<quarter.visitors.Length;j++)
                            if(quarter.visitors[j])quarter.visitors[j].SetActive(j==day-1);
                        actor=quarter.visitors[day-1].GetComponent<Citizen>();
                        Assert.IsTrue(Booth.Same(actor.name,speaker),speaker);
                        Call(session,"Position",new Vector3(-1.07f,.07f,-5.96f),-60f,0f);
                        eye.fieldOfView=45; // evidence lens, real contact position/lighting
                    }
                    Assert.IsNotNull(actor,speaker);
                    speech.Skip();Call(session,"Draw");yield return null;yield return null;
                    Assert.IsTrue(booth.Connect(speaker),speaker);
                    yield return null;yield return null;
                    var sitter=ActiveSitter(booth);
                    Acting(actor,Expression.Neutral,0,speaker+" street before");
                    Acting(sitter,Expression.Neutral,0,speaker+" telephone before");
                    Film(eye,booth,family+"-00-neutral",frame);
                    speech.Cue(sample.Item1);Call(session,"Draw");
                    yield return null;yield return null;
                    sitter=ActiveSitter(booth);
                    var expression=Enum.Parse<Expression>(authored.expression);
                    int channel=Channel(MoodBook.Channel(speaker,authored.gesture));
                    Assert.Greater(channel,0,speaker);
                    Acting(actor,expression,channel,speaker+" street starts");
                    Acting(sitter,expression,channel,speaker+" telephone starts");
                    Film(eye,booth,family+"-01-start",frame);
                    float since=Time.realtimeSinceStartup;
                    while(!speech.Finished&&speech.Mouth<.25f&&Time.realtimeSinceStartup-since<2.5f)yield return null;
                    Assert.IsFalse(speech.Finished,speaker+" finished before the speaking sample");
                    Assert.Greater(speech.Mouth,.02f,speaker+" no speaking mouth");
                    Acting(actor,expression,channel,speaker+" street speaking");
                    Acting(sitter,expression,channel,speaker+" telephone speaking");
                    Film(eye,booth,family+"-02-speaking",frame);
                    since=Time.realtimeSinceStartup;
                    while(!speech.Finished&&Time.realtimeSinceStartup-since<25)yield return null;
                    Assert.IsTrue(speech.Finished,speaker+" cue did not finish");
                    yield return null;yield return null;
                    Acting(actor,Expression.Neutral,0,speaker+" street settled");
                    Acting(sitter,Expression.Neutral,0,speaker+" telephone settled");
                    Film(eye,booth,family+"-03-settled",frame);
                    // A skip is also a transition, not permission to keep an old expression.
                    speech.Cue(sample.Item1);Call(session,"Draw");
                    yield return null;yield return null;
                    Acting(actor,expression,channel,speaker+" street replay");
                    speech.Skip();Call(session,"Draw");yield return null;yield return null;
                    Acting(actor,Expression.Neutral,0,speaker+" street skip");
                    Assert.IsNull(speech.Caption,speaker+" caption skip");
                    Debug.Log($"DOO MOOD {speaker} {sample.Item1} {authored.expression} {authored.gesture}: start, speaking, finish, replay, skip");
                }
            } finally {
                speech.Skip();booth.Connect(null);AudioListener.volume=volume;speech.Volume=oldVoice;
                frame.Release();Object.Destroy(frame);
            }
        }
    }
}