using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Debug=UnityEngine.Debug;

namespace Veyr
{
    // Sits beside the listener. Films the offscreen picture through ffmpeg and keeps the game's own sound,
    // which is then silenced so that nobody else at the computer has to hear it.
    public sealed class Film:MonoBehaviour
    {
        public const int Rate=30;
        public RenderTexture surface;
        public Camera glass;
        public string ffmpeg,folder;
        readonly List<float> heard=new List<float>();
        readonly ConcurrentBag<byte[]> spare=new ConcurrentBag<byte[]>();
        BlockingCollection<(byte[] data,int copies)> reels;
        Process press;Thread hand;
        double began;int sent,late,channels=2;bool rolling;string title;
        public float Seconds=>(float)(Time.realtimeSinceStartupAsDouble-began);

        public void Roll(string name)
        {
            title=name;heard.Capacity=Mathf.Max(heard.Capacity,48000*80);lock(heard)heard.Clear();sent=late=0;
            reels=new BlockingCollection<(byte[],int)>(12);
            press=Process.Start(new ProcessStartInfo(ffmpeg,$"-y -loglevel error -f rawvideo -pix_fmt rgba -s {surface.width}x{surface.height} -r {Rate} -i - "+
                "-vf vflip,scale=out_color_matrix=bt709:out_range=tv,format=yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 "+
                $"-c:v libx264 -preset veryfast -crf 13 \"{Path.Combine(folder,name+".mp4")}\"")
                {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
            hand=new Thread(()=>{var to=press.StandardInput.BaseStream;
                int n=0;
                foreach(var (data,copies) in reels.GetConsumingEnumerable())
                {
                    // Once a second the untouched picture is kept as well, to choose store pictures from.
                    if(n/Rate!=(n+copies)/Rate)File.WriteAllBytes(Path.Combine(folder,$"{title}-{(n+copies)/Rate:00}.rgba"),data);
                    for(int i=0;i<copies;i++)to.Write(data,0,data.Length);n+=copies;spare.Add(data);
                }
                to.Flush();to.Close();});
            hand.Start();began=Time.realtimeSinceStartupAsDouble;rolling=true;StartCoroutine(Turn());
        }
        IEnumerator Turn()
        {
            while(rolling)
            {
                yield return new WaitForEndOfFrame();
                int due=(int)((Time.realtimeSinceStartupAsDouble-began)*Rate)+1;
                if(!rolling||due<=sent)continue;
                glass.Render();
                int copies=due-sent;sent=due;late+=copies-1;
                AsyncGPUReadback.Request(surface,0,TextureFormat.RGBA32,r=>{
                    if(!spare.TryTake(out var data))data=new byte[surface.width*surface.height*4];
                    r.GetData<byte>().CopyTo(data);reels.Add((data,copies));});
            }
        }
        public void Cut()
        {
            rolling=false;AsyncGPUReadback.WaitAllRequests();reels.CompleteAdding();hand.Join();press.WaitForExit();
            float[] sound;lock(heard)sound=heard.ToArray();
            using(var w=new BinaryWriter(File.Create(Path.Combine(folder,title+".wav"))))
            {
                int rate=AudioSettings.outputSampleRate;byte[] F(string s)=>System.Text.Encoding.ASCII.GetBytes(s);
                w.Write(F("RIFF"));w.Write(36+sound.Length*2);w.Write(F("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)channels);
                w.Write(rate);w.Write(rate*channels*2);w.Write((short)(channels*2));w.Write((short)16);w.Write(F("data"));w.Write(sound.Length*2);
                foreach(float x in sound)w.Write((short)(Mathf.Clamp(x,-1,1)*32767));
            }
            float peak=0;foreach(float x in sound)peak=Mathf.Max(peak,Mathf.Abs(x));
            Debug.Log($"DOO REEL {title}: {sent} frames, {late} repeated, sound {sound.Length/(float)channels/AudioSettings.outputSampleRate:F2} s, peak {peak:F2}, ffmpeg {press.ExitCode}");
        }
        void OnAudioFilterRead(float[] data,int count)
        {
            channels=count;if(rolling)lock(heard)heard.AddRange(data);
            Array.Clear(data,0,data.Length);
        }
    }

    // Opt-in with -veyReview -veyReel <ffmpeg>. Plays real scenes for the trailer and takes the store pictures.
    // Every scene runs on the game's own rules. Only the hand on the keys is a script.
    public sealed partial class Session
    {
        Film camera35;
        IEnumerator ReelRun()
        {
            string[] args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-veyReel");
            Album("Evidence-Reel");lively=true;Application.targetFrameRate=60;AudioListener.volume=1;
            prefs.score=0;prefs.low=false;Apply();
            camera35=eye.gameObject.AddComponent<Film>();camera35.surface=proofSurface;camera35.folder=evidence;camera35.ffmpeg=args[at+1];
            // Players see the pages laid straight over the picture, untouched by the room's grading. A plain lens a
            // long way from the city does the same: the finished picture behind, the pages in front.
            var canvas=ui.GetComponent<Canvas>();
            var glass=new GameObject("Glass").AddComponent<Camera>();glass.transform.position=new Vector3(0,-4000,0);
            glass.nearClipPlane=.05f;glass.farClipPlane=2;glass.clearFlags=CameraClearFlags.SolidColor;glass.backgroundColor=Color.black;glass.enabled=false;
            glass.targetTexture=new RenderTexture(proofSurface.width,proofSurface.height,24,RenderTextureFormat.ARGB32);
            var plain=glass.GetUniversalAdditionalCameraData();plain.renderPostProcessing=false;plain.renderShadows=false;
            var back=new GameObject("Picture",typeof(Canvas)).GetComponent<Canvas>();back.renderMode=RenderMode.ScreenSpaceCamera;back.worldCamera=glass;back.planeDistance=.3f;back.sortingOrder=-100;
            var view=new GameObject("View",typeof(RectTransform)).AddComponent<UnityEngine.UI.RawImage>();view.transform.SetParent(back.transform,false);view.texture=proofSurface;
            view.rectTransform.anchorMin=Vector2.zero;view.rectTransform.anchorMax=Vector2.one;view.rectTransform.sizeDelta=Vector2.zero;
            DontDestroyOnLoad(glass.gameObject);DontDestroyOnLoad(back.gameObject);
            canvas.worldCamera=glass;camera35.glass=glass;camera35.surface=glass.targetTexture;
            string only=at+2<args.Length?args[at+2]:"";
            bool Wanted(string name)=>only==""||only[0]=='-'||Array.IndexOf(only.Split(','),name)>=0;

            // Cases, chosen and stamped at the desk.
            foreach(var (id,option) in new[]{("loaf",1),("stair",1),("glass",0),("salt",1),("course",0),("lift",0),("casting",0),("seal10",2),("press",1),("sable",0),("call.4",0),("call.9",0)})
            {
                if(!Wanted(id))continue;
                yield return SetReel(Array.FindIndex(book.cards,c=>c.id==id),4);
                mode=Mode.Walk;Draw();for(int i=0;i<30;i++)yield return null;
                camera35.Roll("case-"+id);Show(Mode.Card);
                yield return Until35(option==0?2.2f:1.5f);
                for(int i=0;i<option;i++){Select(focus+1);yield return Until35(2.1f+i*.45f);}
                yield return Until35(3.2f);Choose();yield return Until35(7.6f);camera35.Cut();
            }
            // The three wards on their last visit, with all that has been done to them.
            foreach(var (place,day) in new[]{(5,7),(6,8),(1,9),(5,4)})
            {
                string name="walk-"+place+"-"+day;if(!Wanted(name))continue;
                yield return SetReel(Array.FindIndex(book.cards,c=>c.day==day),place);
                Show(Mode.Walk);Position(new Vector3(0,.07f,-13),0,-4);for(int i=0;i<40;i++)yield return null;
                camera35.Roll(name);
                while(camera35.Seconds<10&&walker.transform.position.z<4.4f)
                {
                    float t=camera35.Seconds;yaw=11*Mathf.Sin(t*.62f);pitch=-3+1.5f*Mathf.Sin(t*.5f);
                    Walk(new Vector2(0,.8f),Vector2.zero,false);yield return null;
                }
                camera35.Cut();
            }
            // The wheel on the first morning after a promotion, then opened up.
            if(Wanted("wheel"))
            {
                int day=2;Shift was=null;
                for(;day<=10;day++)
                {
                    was=Office.Replay(book,391,week.Substring(0,Array.FindIndex(book.cards,c=>c.day==day)));
                    if(was.Signed&&Office.Advance(book,was,new StartShift(day)).State.Grade>was.Grade)break;
                }
                Require(day<=10,"No promotion to film");
                yield return SetReel(Array.FindIndex(book.cards,c=>c.day==Mathf.Min(day,10)),1);
                weighed=null;Show(Mode.Walk);for(int i=0;i<40;i++)yield return null;
                camera35.Roll("wheel");Weigh(was,WheelReason.Promotion,.5f);Draw();
                yield return Until35(4.2f);OpenDial();yield return Until35(8);camera35.Cut();
                Back();weighed=null;SettleDial();
            }
            // Honours this run has really earned, announced and then hanging in their case.
            if(Wanted("honours"))
            {
                yield return SetReel(week.Length-3,4);merits=new AchievementRecord();
                Show(Mode.Walk);for(int i=0;i<40;i++)yield return null;
                camera35.Roll("honours");Merit(null);
                yield return Until35(5);OpenHonours();
                for(int i=0;i<6;i++){yield return Until35(6.2f+i*.45f);Select(focus+1);}
                yield return Until35(10);camera35.Cut();Show(Mode.Walk);
            }
            foreach(string job in new[]{"tube","air","window"})
            {
                if(!Wanted(job))continue;
                int last=-1;
                for(int n=week.Length-1;n>0&&last<0;n--)
                {
                    state=Office.Replay(book,391,week.Substring(0,n));
                    if(!state.Signed&&RushDue&&state.Day<10&&(state.AtWindow?"window":state.OnAir?"air":"tube")==job)last=n;
                }
                Require(last>0,"No "+job+" to film");if(last<0)continue;
                yield return SetReel(last,4);NextFile();for(int i=0;i<60;i++)yield return null;
                if(wire!=null)while(!takes.IsCompleted)yield return null;
                focus=0;camera35.Roll("job-"+job);yield return Until35(1);ChooseRush();
                float wait=0;int turns=0;
                while(camera35.Seconds<27&&rushPhase==1)
                {
                    float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);wait+=dt;RushFrame(dt);if(rushPhase!=1)break;
                    if(rush!=null&&wire==null&&grille==null&&wait>.78f&&rush.Queue.Count>0)
                    {wait=0;int tray=rush.Tray(rush.Queue[0]);RushSort(++turns==9?(tray+1)%3:tray);}
                    if(wire!=null){var w=wire.Current;if(w!=null&&w.Banned&&!w.Cut&&wire.Elapsed>w.At+.12f)AirCut();}
                    if(grille!=null)
                    {
                        if(!grille.Ready)wait=0;
                        else if(wait>.55f){wait=0;for(int lane=0;lane<Grievance.Lanes;lane++)if(grille.Refusal(lane)==Excuse()){GrilleStamp(lane);break;}}
                    }
                    yield return null;
                }
                camera35.Cut();Hush();rush=null;wire=null;grille=null;rushPhase=0;mode=Mode.Walk;
            }
            // The opening, one morning and the title page, exactly as the game stages them.
            film=true;
            if(Wanted("intro")){yield return SetReel(0,1);busy=true;camera35.Roll("intro");yield return Play("intro");camera35.Cut();busy=false;}
            foreach(int day in new[]{4,8})
                if(Wanted("morning-"+day)){yield return SetReel(Array.FindIndex(book.cards,c=>c.day==day),book.At(day).area);busy=true;camera35.Roll("morning-"+day);yield return Play("morning");camera35.Cut();busy=false;}
            if(Wanted("title"))
            {
                state=new Shift(391);focus=0;yield return Travel(1,false,true);yield return Until35(0);for(int i=0;i<40;i++)yield return null;
                camera35.Roll("title");Show(Mode.Title);yield return Until35(9);camera35.Cut();
            }
            film=false;
            // Pressed against each indoor way out, to see that nobody looks through it. Only when asked for.
            if(only=="noses")foreach(int place in new[]{1,2,3,4,5,6})foreach(int way in new[]{0,180})
            {
                yield return SetReel(week.Length-1,place);yaw=way;pitch=0;Look();
                for(int i=0;i<240;i++){Walk(Vector2.up,Vector2.zero,true);yield return null;}
                yield return Shot($"nose-{place}-{way}");
            }
            Debug.Log("DOO FINISH");Application.Quit(failed?9:0);
        }
        string Excuse()=>Array.Find(complaints.For(state.Day).slips,s=>s.complaint==grille.Complaint).refusal;
        IEnumerator Until35(float seconds){while(camera35.Seconds<seconds)yield return null;}
        // The same ten days every time, stopped where the scene wants them.
        IEnumerator SetReel(int position,int place)
        {
            speech.Skip();rush=null;wire=null;grille=null;rushPhase=0;notice="";queued=null;
            state=Office.Replay(book,391,week.Substring(0,position));
            if(state.Signed)state=Office.Advance(book,state,new StartShift(state.Day+1)).State;
            bool was=film;film=false;yield return Travel(place);film=was;
            mode=Mode.Walk;Draw();
        }
    }
}
