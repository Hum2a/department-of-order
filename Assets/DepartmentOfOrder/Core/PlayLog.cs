using System;
using System.Collections.Generic;

namespace Veyr
{
    // What the game did and when, for whoever is running a playtest. It has no place for a name,
    // an answer or a sentence: only the events and fields below, and only short plain values.
    public sealed class PlayLog
    {
        public const string Heading="DEPARTMENT OF ORDER PLAY LOG 1";
        static readonly Dictionary<string,string[]> events=new Dictionary<string,string[]>
        {
            {"start",new[]{"revision","text","contrast","motion"}},
            {"place",new[]{"area"}},
            {"screen",new[]{"name","day","card"}},
            {"choice",new[]{"day","card","option","ms"}},
            {"game",new[]{"day","kind","result"}},
            {"scene",new[]{"name","day","ms","skipped"}},
            {"voice-skipped",new[]{"day"}},
            {"comfort",new[]{"text","contrast","motion"}},
            {"ending",new[]{"name"}},
            {"stop",new[]{"reason"}},
        };
        readonly Action<string> write;
        long last;
        public PlayLog(Action<string> write){this.write=write;write(Heading);}
        public void Add(long ms,string name,params object[] values)
        {
            if(!events.TryGetValue(name,out var fields)||fields.Length!=values.Length)throw new ArgumentException("No such entry: "+name);
            last=Math.Max(last,ms);
            string line=last+"\t"+name;
            for(int i=0;i<fields.Length;i++)
            {
                string value=FormattableString.Invariant($"{values[i]}");
                if(!Plain(value))throw new ArgumentException("Not a plain value for "+name+" "+fields[i]);
                line+="\t"+fields[i]+"="+value;
            }
            write(line);
        }
        static bool Plain(string value)
        {
            if(value.Length==0||value.Length>24)return false;
            foreach(char c in value)if(!(c>='a'&&c<='z')&&!(c>='A'&&c<='Z')&&!(c>='0'&&c<='9')&&c!='-'&&c!='.')return false;
            return true;
        }
        // Reads a log back and refuses anything this class would not have written.
        public static int Check(string text)
        {
            var lines=text.Replace("\r","").TrimEnd('\n').Split('\n');
            if(lines[0]!=Heading)throw new FormatException("Not a play log");
            long before=0;
            for(int n=1;n<lines.Length;n++)
            {
                var parts=lines[n].Split('\t');
                if(parts.Length<2||!long.TryParse(parts[0],out long ms)||ms<before||!events.TryGetValue(parts[1],out var fields)||parts.Length!=fields.Length+2)
                    throw new FormatException("Bad line "+n);
                before=ms;
                for(int i=0;i<fields.Length;i++)
                    if(!parts[i+2].StartsWith(fields[i]+"=",StringComparison.Ordinal)||!Plain(parts[i+2].Substring(fields[i].Length+1)))throw new FormatException("Bad field on line "+n);
            }
            return lines.Length-1;
        }
    }
}
