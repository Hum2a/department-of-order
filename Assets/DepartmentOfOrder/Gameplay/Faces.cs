using System.Collections.Generic;
using UnityEngine;
using static Veyr.Letterpress;

namespace Veyr
{
    // Photographs of the people involved, and the clutter round the page. Each has a layer of its own, so a blink
    // or a wisp of steam never means printing the page again.
    public sealed partial class Session
    {
        Portraits portraits;
        PageDress clutter;
        struct Face
        {
            public string id,name,mood,then;
            public float x,y,w,h,tilt;
            public bool chip,plate;
            public Likeness shown;
        }
        readonly List<Face> faces=new List<Face>();
        readonly Dictionary<string,PortraitMotion> acting=new Dictionary<string,PortraitMotion>();
        int faceRegion=-1,dressRegion=-1;
        (Mode,int,int,int) sitting;
        float satAt=-9,faceNext,faceLast,dressNext;
        string dressed;

        void SetUpFaces(){portraits=Portraits.Load();clutter=PageDress.Load();ui.Dress=Dress;}
        string FaceOf(string speaker)
        {
            if(string.IsNullOrEmpty(speaker))return null;
            int slash=speaker.IndexOf('/');
            return portraits.IdForSpeaker((slash<0?speaker:speaker.Substring(0,slash)).Trim());
        }
        string OwnFace=>state.Grade==2?"player-director":state.Grade==1?"player-commissioner":"player-clerk";
        // Then is how they look once the news has sunk in.
        void Sit(string id,float x,float y,float w,string mood="Neutral",string then=null,float tilt=3,bool plate=false,bool chip=false)
        {
            if(bare||portraits.Find(id) is not {} who)return;
            faces.Add(new Face{id=who.id,name=who.name,mood=mood,then=then,x=x,y=y,w=w,h=chip?w:w*1.1875f,tilt=tilt,plate=plate,chip=chip});
        }
        static readonly string[] wronged={"porter-longcoat","reader-elder","conductor-bob","reader-bun","conductor-wrap","porter-scarf","reader-braid","conductor-retiree"};
        // Who belongs beside this page.
        void SeatFaces()
        {
            switch(mode)
            {
                case Mode.Card:
                    // While they are on the line, the telephone shows them. Nobody needs two of anybody.
                    if(speech.Caption!=null&&FaceOf(speech.Caption.speaker)==FaceOf(Current.speaker))break;
                    if(!Current.IsCase||state.OfferAt(Current)&&!pictures.TryGet(Current.id,out _))Sit(FaceOf(Current.speaker),1104,184,152);
                    break;
                case Mode.Stamp:
                    var filed=book.cards[state.Position-1];
                    var before=Before(state.Position-1);
                    int liked=before.Impact(filed,state.Tape[state.Position-1]-'0').Loyalty;
                    var caller=FaceOf(filed.speaker);
                    if(caller!=null)Sit(caller,1096,18,118,"Neutral",liked>0?"Smug":liked<0?"Sulking":"Suspicious");
                    // Somebody this was done to. They had only come in to ask the time.
                    else{var who=wronged[state.Position%wronged.Length];Sit(who,1096,18,118,"Neutral",Upset(who));}
                    break;
                case Mode.Review:if(!FinaleReview)Sit("vale",1096,18,118,Alarm?"Suspicious":"Smug");break;
                case Mode.Journal:Sit(FaceOf(book.At(page==state.Position?state.Day:book.cards[page].Day).visitor),1096,18,118);break;
                case Mode.Pause:Sit(OwnFace,10,78,118,tilt:-3,plate:true);break;
                case Mode.Dossier:Sit("vale",10,78,118,"Smug",tilt:-3,plate:true);break;
                case Mode.Carbon:Sit("venn",1152,58,118,plate:true);break;
                case Mode.Credits:Sit(OwnFace,10,78,118,"Delighted",tilt:-3,plate:true);break;
                case Mode.Form:Sit(sheet==0?OwnFace:staff[(sheet-1)%staff.Length],10,78,118,tilt:-3,plate:true);break;
                case Mode.Note:
                    // Whoever wrote it has clipped their photograph to the corner.
                    float wide=body.Length<=160?760:body.Length<=320?880:996,high=194+(body.Length<=160?118:body.Length<=320?186:265)+78;
                    Sit(FaceOf(title),(1280+wide)/2-58,(720-high)/2-74,118,tilt:5);break;
                case Mode.Rush:
                    if(wire!=null&&rushPhase==0)Sit("radio",10,78,118,"Smug",tilt:-3,plate:true);
                    if(grille!=null&&rushPhase==1)
                    {
                        var result=grille.Result;bool open=result==StampResult.Waiting,sent=result==StampResult.Refused;
                        var here=portraits.PublicFor(state.Day,grille.Index);
                        // Turned away correctly, they go. Turned away wrongly, they go back to the end of the queue.
                        float slide=!open&&!sent&&!prefs.calm?Mathf.Clamp01(settledFor/.4f)*110:0;
                        Sit(here,944-slide,118,116,open?"Neutral":Upset(here),tilt:0);
                        for(int q=0;q<3&&grille.Index+q+1<Grievance.Count;q++)Sit(portraits.PublicFor(state.Day,grille.Index+q+1),946+q*40,262,34,tilt:0,chip:true);
                    }
                    break;
            }
        }
        static readonly string[] staff={"vale","malk","ilk","esch","voss","quen","avra","veil","sable"};
        string Upset(string id)
        {
            foreach(var m in new[]{"Alarmed","Exhausted","Sulking","Suspicious"})if(portraits.MoodFor(id,m)==m)return m;
            return "Neutral";
        }
        void DrawFaces()
        {
            faceRegion=-1;if(faces.Count==0)return;
            var now=(mode,mode==Mode.Walk?0:state.Position,mode==Mode.Rush?grille?.Index??-1:page,sheet);
            if(!now.Equals(sitting)){sitting=now;satAt=Lettering.Now;}
            faceRegion=ui.Live(PaintFaces);
        }
        bool Sunk=>ui.still||Lettering.Now-satAt>.95f;
        // A person who is speaking looks the way the line is meant.
        string LooksLike(Face f)
        {
            var line=speech.Finished?null:speech.Caption;
            if(line!=null&&line.speaker==f.name)
            {
                var how=Performance(line).expression.ToString();
                if(how!="Neutral")return how;
            }
            return f.then!=null&&Sunk?f.then:f.mood;
        }
        void PaintFaces(Letterpress l)
        {
            for(int i=0;i<faces.Count;i++)
            {
                var f=faces[i];string mood=portraits.MoodFor(f.id,LooksLike(f));
                if(!f.chip)
                {
                    l.spin=f.tilt;
                    l.Box(f.x-5+6,f.y-5+8,f.w+10,f.h+10,Base);l.Box(f.x-5,f.y-5,f.w+10,f.h+10,Cream);
                }
                else l.Box(f.x-2,f.y-2,f.w+4,f.h+4,Base);
                f.shown=portraits.Draw(l,f.id,mood,f.x,f.y,f.w,f.h,f.chip);l.spin=0;
                if(f.plate)
                {
                    l.Slab(f.x-6,f.y+f.h+2,f.w+12,44,Base,4,1);
                    l.Type(portraits.Label(f.id),f.x-2,f.y+f.h+3,f.w+4,42,ScaleCaption,Cream,true,true);
                }
                if(!acting.TryGetValue(f.id,out var act))acting[f.id]=act=new PortraitMotion(f.id,portraits.Find(f.id).habit,"");
                act.ReducedMotion=l.still;act.SetMood(mood);
                f.shown.Pose(l.still?PortraitPose.Rest:act.Pose);
                faces[i]=f;
            }
        }
        void FaceClock()
        {
            float now=Lettering.Now;
            if(ui.still||testing&&!lively)return;
            if(dressRegion>=0&&now>=dressNext&&!ui.Moving&&clutter.Moves(dressed))
            {
                using var cost=Frames.Mark("clutter");dressNext=now+1/12f;ui.UpdateLive(dressRegion,PaintDress);
            }
            if(faceRegion<0||now<faceNext)return;
            var line=speech.Finished?null:speech.Caption;bool talking=false,changed=false;
            foreach(var f in faces)
            {
                talking|=line!=null&&line.speaker==f.name;
                changed|=acting.TryGetValue(f.id,out var act)&&act.Mood!=portraits.MoodFor(f.id,LooksLike(f));
            }
            using var spent=Frames.Mark("faces");
            if(changed)ui.UpdateLive(faceRegion,PaintFaces);
            float dt=Mathf.Clamp(now-faceLast,0,.15f);faceLast=now;bool hopping=false;
            foreach(var f in faces)
            {
                var act=acting[f.id];
                f.shown.Pose(act.Tick(dt,line!=null&&line.speaker==f.name?speech.Mouth:0));
                hopping|=act.JumpLeft>0||act.BlinkLeft>0;
            }
            faceNext=now+(talking||hopping?1/30f:1/12f);
        }

        string Clutter()
        {
            switch(mode)
            {
                case Mode.Card:return Current.IsCase?"case":"call";
                case Mode.Stamp:return "stamp";
                case Mode.Review:return FinaleReview?null:"day-report";
                case Mode.Journal:return "journal";
                case Mode.Wheel:return "wheel";
                case Mode.Options:case Mode.Screen:return "settings";
                case Mode.Bindings:return "controls";
                case Mode.Pause:return "pause";
                case Mode.Confirm:return "confirm";
                case Mode.Dossier:return "confidential";
                case Mode.Note:return "note";
                case Mode.Carbon:return "carbons";
                case Mode.Honours:return "honours";
                case Mode.Credits:case Mode.Form:return "credits";
                case Mode.Rush:
                    if(rushPhase==1)return null;
                    if(wire!=null)return rushPhase==0?"air-start":"air-result";
                    if(grille!=null)return rushPhase==0?"window-start":"window-result";
                    return rushPhase==0?"tube-start":"tube-result";
                default:return null;
            }
        }
        // Called by the page as soon as its backdrop is down, so all of this lies underneath the paper.
        void Dress()
        {
            dressRegion=-1;dressed=Clutter();
            if(bare||ui.contrast||!clutter.Has(dressed))return;
            dressRegion=ui.Live(PaintDress);
            ui.Slide(dressRegion,0,-240,ui.Began+.06f,.24f);
        }
        void PaintDress(Letterpress l)=>clutter.Draw(l,dressed,state.Day,state.Tension,Lettering.Now);
    }
}
