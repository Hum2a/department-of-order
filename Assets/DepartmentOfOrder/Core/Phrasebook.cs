using System;
using System.Collections.Generic;
using System.Globalization;

namespace Veyr
{
    // Every line the interface prints, by a key that never changes. Numbered gaps such as {0}
    // are filled in by the game, and have to survive any rewrite or translation.
    [Serializable] public sealed class Phrase {public string id,text;}
    [Serializable] public sealed class Phrasebook
    {
        public Phrase[] phrases;
        Dictionary<string,string> index;

        public void Validate()
        {
            if(phrases==null||phrases.Length==0)throw new FormatException("No phrases");
            var found=new Dictionary<string,string>();
            foreach(var p in phrases)
            {
                if(string.IsNullOrWhiteSpace(p.id)||string.IsNullOrEmpty(p.text))throw new FormatException("Incomplete phrase "+p.id);
                if(!found.TryAdd(p.id,p.text))throw new FormatException("Duplicate phrase "+p.id);
                Gaps(p.id,p.text);
            }
            index=found;
        }
        // How many values a line expects. Gaps may repeat or change order but none may be skipped.
        public static int Gaps(string id,string text)
        {
            var used=new HashSet<int>();int most=-1;
            for(int i=0;i<text.Length;i++)
            {
                if(text[i]=='}')throw new FormatException("Stray bracket in "+id);
                if(text[i]!='{')continue;
                int end=text.IndexOf('}',i);
                if(end<0)throw new FormatException("Open bracket in "+id);
                string gap=text.Substring(i+1,end-i-1);int colon=gap.IndexOf(':');
                string number=colon<0?gap:gap.Substring(0,colon);
                if(number.Length!=1||!char.IsDigit(number[0])||colon>=0&&gap.Substring(colon+1).Trim('0').Length>0)throw new FormatException("Bad gap in "+id);
                used.Add(number[0]-'0');most=Math.Max(most,number[0]-'0');i=end;
            }
            if(used.Count!=most+1)throw new FormatException("Missing gap in "+id);
            return used.Count;
        }
        public string Get(string id)=>index.TryGetValue(id,out var text)?text:throw new KeyNotFoundException("No phrase "+id);
        public string Get(string id,params object[] values)=>string.Format(CultureInfo.CurrentCulture,Get(id),values);
    }
}
