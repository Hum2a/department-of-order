using System;
using System.Collections.Generic;
using System.Text;

namespace Veyr
{
    public enum HighlightMode { Full, Plain, Off }
    [Serializable] public sealed class Mark
    {
        public string text,kind;
        public int nth=1;
        [NonSerialized] internal string source;
    }
    [Serializable] public sealed class HighlightRow { public string at; public Mark[] words; }
    [Serializable] public sealed class Highlights
    {
        public HighlightRow[] marks;
        [NonSerialized] Dictionary<string,Mark[]> index;
        public static Highlights Load(string json,Func<string,Highlights> decode,Func<string,string> resolve)
        {
            try
            {
                if(!string.IsNullOrEmpty(json))
                {
                    var data=decode(json);
                    data.Validate(resolve);
                    return data;
                }
            }
            catch(Exception){ /* Optional ink never prevents reading a page. */ }
            return new Highlights();
        }
        public IReadOnlyList<Mark> For(string at)
            =>index!=null && at!=null && index.TryGetValue(at,out var words)?words:Array.Empty<Mark>();

        static int Locate(string line,string phrase,int nth)
        {
            if(nth<=0 || string.IsNullOrWhiteSpace(phrase))return -1;
            int start=-phrase.Length;
            while(nth-->0)
            {
                start=line.IndexOf(phrase,start+phrase.Length,StringComparison.Ordinal);
                if(start<0)return -1;
            }
            return start;
        }
        public void Validate(Func<string,string> resolve)
        {
            index=null;
            var next=new Dictionary<string,Mark[]>();
            if(marks==null)throw new FormatException("Missing marks");
            foreach(var row in marks)
            {
                if(row==null||row.at==null||row.words==null||next.ContainsKey(row.at))throw new FormatException("Bad address");
                string[] addr=row.at.Split('/');
                if(addr.Length!=3 || Array.IndexOf(new[]{"docket","lines","speeches","aftermath","carbons","grievances","finales","overheard","phrases"},addr[0])<0)
                    throw new FormatException(row.at);
                string src=resolve(row.at)??throw new FormatException(row.at);
                var taken=new bool[src.Length];
                foreach(var m in row.words)
                {
                    if(m==null||Array.IndexOf(new[]{"name","thing","rule","cost","clue"},m.kind)<0)
                        throw new FormatException(row.at);
                    int i=Locate(src,m.text,m.nth);
                    if(i<0)throw new FormatException(row.at);
                    for(int j=i;j<i+m.text.Length;j++)
                    {
                        if(taken[j])throw new FormatException("Overlap "+row.at);
                        taken[j]=true;
                    }
                    m.source=src;
                }
                next.Add(row.at,row.words);
            }
            index=next;
        }
        public readonly struct Run
        {
            public readonly int Start,End;
            public readonly string Kind;
            public Run(int start,int end,string kind){Start=start;End=end;Kind=kind;}
        }
        static string Fold(string line,List<int> offsets=null)
        {
            var result=new StringBuilder();
            for(int i=0;i<line.Length;i++)
            {
                if(char.IsWhiteSpace(line[i])&&i>0&&char.IsWhiteSpace(line[i-1]))continue;
                offsets?.Add(i);
                result.Append(char.IsWhiteSpace(line[i])?' ':line[i]);
            }
            offsets?.Add(line.Length);
            return result.ToString();
        }
        public static Run[] Find(string printed,IReadOnlyList<Mark> words)
        {
            if(string.IsNullOrEmpty(printed)||words==null||words.Count==0)return Array.Empty<Run>();
            var map=new List<int>();
            var flat=Fold(printed,map);
            var runs=new List<Run>();
            foreach(var m in words)
            {
                if(m==null||string.IsNullOrEmpty(m.text))continue;
                string needle=Fold(m.text);
                int at=-1;
                if(m.source!=null)
                {
                    int prefix=flat.LastIndexOf(Fold(m.source),StringComparison.Ordinal);
                    int raw=Locate(m.source,m.text,m.nth);
                    if(prefix>=0 && raw>=0)at=prefix+Fold(m.source.Substring(0,raw)).Length;
                }
                if(at<0)at=Locate(flat,needle,m.nth);
                if(at>=0 && at+needle.Length<map.Count)runs.Add(new Run(map[at],map[at+needle.Length],m.kind));
            }
            return runs.ToArray();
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
