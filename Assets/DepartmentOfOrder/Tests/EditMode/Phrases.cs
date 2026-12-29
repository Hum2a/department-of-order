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
            // The stat wheel picks its stamped words and its remarks from two lists.
            foreach(Match m in Regex.Matches(File.ReadAllText("Assets/DepartmentOfOrder/Gameplay/Dial.cs"),"\"(wheel\\.(?:stamp|line)-[0-9-]+)\""))
            {
                string id=m.Groups[1].Value;
                Assert.IsTrue(gaps.TryGetValue(id,out int count),id+" is missing from Phrases.json");
                Assert.AreEqual(0,count,id+" cannot be filled in");used.Add(id);
            }
            // Signs, prompts, refusals and effect names are passed around by id. Shutters are numbered in a loop.
            for(int i=1;i<=6;i++)
            {
                string id="sign.shutter-"+i;
                Assert.IsTrue(gaps.TryGetValue(id,out int count),id+" is missing from Phrases.json");
                Assert.AreEqual(0,count,id+" is painted on a wall and cannot be filled in");used.Add(id);
            }
            foreach(var folder in new[]{"Core","Content","World","Editor"})
                foreach(var file in Directory.GetFiles("Assets/DepartmentOfOrder/"+folder,"*.cs"))
                    foreach(Match m in Regex.Matches(File.ReadAllText(file),"\"((?:sign|spot|board|rank|patron|effect|office|record)\\.[a-z0-9-]*[a-z0-9])\""))
                    {
                        string id=m.Groups[1].Value;
                        Assert.IsTrue(gaps.ContainsKey(id),id+" is missing from Phrases.json");
                        used.Add(id);
                        if(folder=="Editor")Assert.AreEqual(0,gaps[id],id+" is painted on a wall and cannot be filled in");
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
