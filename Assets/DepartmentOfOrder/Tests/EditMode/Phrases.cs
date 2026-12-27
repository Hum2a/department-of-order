using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace Veyr.Tests
{
    public sealed class Phrases
    {
        [Test] public void EveryPhraseIsUsedAndGetsTheValuesItExpects()
        {
            var book=Records.OpenPhrases();
            var gaps=new Dictionary<string,int>();
            foreach(var p in book.phrases)gaps.Add(p.id,Phrasebook.Gaps(p.id,p.text));
            var used=new HashSet<string>();
            foreach(var file in Directory.GetFiles("Assets/DepartmentOfOrder/Gameplay","*.cs"))
            {
                string code=File.ReadAllText(file);
                foreach(Match m in Regex.Matches(code,"\\bT\\(\"([^\"]+)\""))
                {
                    string id=m.Groups[1].Value;
                    Assert.IsTrue(gaps.ContainsKey(id),id+" is missing from Phrases.json");
                    used.Add(id);
                    // Count the values passed, stepping over nested calls and quoted text.
                    int depth=1,values=0;bool quoted=false;
                    for(int i=m.Index+m.Length;depth>0;i++)
                    {
                        char c=code[i];
                        if(quoted){if(c=='\\')i++;else if(c=='"')quoted=false;continue;}
                        if(c=='"')quoted=true;
                        else if(c=='('||c=='['||c=='{')depth++;
                        else if(c==')'||c==']'||c=='}')depth--;
                        else if(c==','&&depth==1)values++;
                    }
                    Assert.AreEqual(gaps[id],values,id+" in "+Path.GetFileName(file));
                }
            }
            foreach(var id in gaps.Keys)Assert.IsTrue(used.Contains(id),id+" is never shown");
        }
        [Test] public void BrokenPhrasesAreRefused()
        {
            foreach(var text in new[]{"","Day {0","Day 0}","{1} only","{x}","{0:abc}"})
                Assert.Throws<FormatException>(()=>new Phrasebook {phrases=new[]{new Phrase {id="a",text=text}}}.Validate(),text);
            Assert.Throws<FormatException>(()=>new Phrasebook {phrases=new[]{new Phrase {id="a",text="b"},new Phrase {id="a",text="c"}}}.Validate());
        }
    }
}
