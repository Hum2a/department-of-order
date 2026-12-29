using System;
using System.Collections.Generic;
using System.Text;

namespace Veyr
{
    public enum HighlightMode { Full, Plain, Off }
    // Part of a printed line, as the reader will see it.
    public readonly struct Run
    {
        public readonly int Start,End;
        public readonly string Kind;
        public Run(int start,int end,string kind){Start=start;End=end;Kind=kind;}
    }
    // Words worth shouting. Each entry is a whole sentence or passage of the script with the places to mark in it,
    // so a word is only ever marked where somebody chose it. tools/HighlightLab/check.js --bake writes the file.
    [Serializable] public sealed class Highlights
    {
        [Serializable] public sealed class Ink { public int at,size; public string kind; }
        [Serializable] public sealed class Passage { public string text; public Ink[] ink; }
        public Passage[] passages;
        public static readonly string[] Kinds={"name","thing","rule","cost","clue"};
        static readonly Run[] None=Array.Empty<Run>();
        const int Lead=4,Kept=600;
        [NonSerialized] Dictionary<ulong,List<Passage>> index;
        [NonSerialized] Dictionary<string,Run[]> known;
        // Optional ink never prevents reading a page: a missing or damaged file means plain words.
        public static Highlights Load(string json,Func<string,Highlights> decode)
        {
            try
            {
                if(!string.IsNullOrEmpty(json)){var data=decode(json);data.Sort();return data;}
            }
            catch(Exception){}
            return new Highlights();
        }
        static ulong Key(string s,int i)=>(ulong)s[i]<<48|(ulong)s[i+1]<<32|(ulong)s[i+2]<<16|s[i+3];
        void Sort()
        {
            if(passages==null)throw new FormatException("No passages");
            var next=new Dictionary<ulong,List<Passage>>();
            foreach(var p in passages)
            {
                if(p?.text==null||p.ink==null||p.text.Length<Lead)throw new FormatException("Bad passage");
                int last=0;
                foreach(var i in p.ink)
                {
                    if(i==null||i.size<=0||i.at<last||i.at+i.size>p.text.Length||Array.IndexOf(Kinds,i.kind)<0)throw new FormatException(p.text);
                    last=i.at+i.size;
                }
                ulong key=Key(p.text,0);
                if(!next.TryGetValue(key,out var list))next.Add(key,list=new List<Passage>());
                list.Add(p);
            }
            foreach(var list in next.Values)list.Sort((a,b)=>b.text.Length-a.text.Length);
            index=next;known=new Dictionary<string,Run[]>();
        }
        static bool Joined(string s,int i)=>i>0&&i<s.Length&&char.IsLetterOrDigit(s[i-1])&&char.IsLetterOrDigit(s[i]);
        // Every marked passage inside a printed line. Gaps may have been squeezed and words added around it.
        public Run[] Find(string printed)
        {
            if(index==null||string.IsNullOrEmpty(printed))return None;
            if(known.TryGetValue(printed,out var before))return before;
            var map=new List<int>(printed.Length+1);
            var folded=new StringBuilder(printed.Length);
            for(int i=0;i<printed.Length;i++)
            {
                bool gap=char.IsWhiteSpace(printed[i]);
                if(gap&&i>0&&char.IsWhiteSpace(printed[i-1]))continue;
                map.Add(i);folded.Append(gap?' ':printed[i]);
            }
            map.Add(printed.Length);
            string flat=folded.ToString();
            List<Run> runs=null;
            for(int i=0;i+Lead<=flat.Length;i++)
            {
                if(Joined(flat,i)||!index.TryGetValue(Key(flat,i),out var list))continue;
                foreach(var p in list)
                {
                    int end=i+p.text.Length;
                    if(end>flat.Length||Joined(flat,end)||string.CompareOrdinal(flat,i,p.text,0,p.text.Length)!=0)continue;
                    runs??=new List<Run>();
                    foreach(var ink in p.ink)runs.Add(new Run(map[i+ink.at],map[i+ink.at+ink.size-1]+1,ink.kind));
                    i=end-1;break;
                }
            }
            if(known.Count>=Kept)known.Clear();
            return known[printed]=runs==null?None:runs.ToArray();
        }
        public static (int fg,int bg) Pair(string kind,int paper,bool high)
        {
            int ink=high?0:0x0d0f12,cream=high?0xffffff:0xf6ecd4;
            if(kind=="cost")return (cream,high?0x820d09:0xa31208);
            if(kind=="thing")return (ink,high?0xffeb73:0xe8ac57);
            return (paper==0xf6ecd4||paper==0xffffff?ink:cream,paper);
        }
    }
}
