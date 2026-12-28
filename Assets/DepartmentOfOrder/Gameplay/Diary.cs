using System;
using System.Diagnostics;
using System.IO;

namespace Veyr
{
    // The optional play log. Off every time the game starts, one plain file on this PC, never sent
    // anywhere. If it cannot be written, the game carries on without it.
    public sealed partial class Session
    {
        PlayLog diary;
        StreamWriter diaryFile;
        string diaryName="";
        readonly Stopwatch diaryClock=new Stopwatch();
        long cardShown;
        string cardSeen="";  // The open case. Coming back from a pause does not restart its clock.
        string TextSize=>UnityEngine.Mathf.RoundToInt(prefs.scale*100).ToString();
        static string OnOff(bool on)=>on?"on":"off";

        void ToggleDiary()
        {
            if(diary!=null){CloseDiary("off");notice=T("flow.play-log-off");return;}
            try
            {
                diaryName="play-log-"+DateTime.Now.ToString("yyyyMMdd-HHmmss",System.Globalization.CultureInfo.InvariantCulture)+".txt";
                string folder=Path.GetDirectoryName(settings);Directory.CreateDirectory(folder);
                diaryFile=new StreamWriter(Path.Combine(folder,diaryName),false,new System.Text.UTF8Encoding(false)){AutoFlush=true,NewLine="\n"};
                diaryClock.Restart();cardShown=0;cardSeen="";
                diary=new PlayLog(diaryFile.WriteLine);
                Log("start",revision,TextSize,OnOff(prefs.contrast),OnOff(prefs.calm));
                if(diary!=null)notice=T("flow.play-log-on",diaryName);
            }
            catch(Exception e)when(!(e is ArgumentException)){DropDiary();}
        }
        void Log(string name,params object[] values)
        {
            if(diary==null)return;
            try{diary.Add(diaryClock.ElapsedMilliseconds,name,values);}
            catch(Exception e)when(!testing||!(e is ArgumentException)){DropDiary();}
        }
        void LogScreen()
        {
            if(diary==null)return;
            string card="none";
            if(mode==Mode.Title)cardSeen="";
            if(mode==Mode.Card)
            {
                card=Current.id;
                if(card!=cardSeen){cardSeen=card;cardShown=diaryClock.ElapsedMilliseconds;}
            }
            else if(mode==Mode.Stamp)card=book.cards[state.Position-1].id;
            Log("screen",mode,state.Day,card);
        }
        void LogChoice(string card,int day,int option)
        {
            Log("choice",day,card,option,diaryClock.ElapsedMilliseconds-cardShown);cardSeen="";
        }
        void DropDiary()
        {
            diary=null;notice=T("flow.play-log-failed");
            try{diaryFile?.Dispose();}catch(Exception){}
            diaryFile=null;
        }
        void CloseDiary(string reason)
        {
            if(diary==null)return;
            Log("stop",reason);diary=null;
            try{diaryFile?.Dispose();}catch(Exception){}
            diaryFile=null;
        }
    }
}
