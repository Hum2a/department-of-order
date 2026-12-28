using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Veyr.Tests
{
    public sealed class Letters
    {
        [Test] public void EveryPieceOfEveryLetterIsConvexAndInsideItsGrid()
        {
            Assert.GreaterOrEqual(Lettering.Faces.Count,49);
            foreach(char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")Assert.IsTrue(Lettering.Faces.ContainsKey(c),"No letter "+c);
            foreach(var face in Lettering.Faces)
                foreach(var p in face.Value)
                {
                    Assert.GreaterOrEqual(p.Length,3);
                    int left=0,right=0;
                    for(int i=0;i<p.Length;i++)
                    {
                        Assert.That(p[i].x,Is.InRange(0,14),face.Key.ToString());Assert.That(p[i].y,Is.InRange(0,17),face.Key.ToString());
                        Vector2 a=p[(i+1)%p.Length]-p[i],b=p[(i+2)%p.Length]-p[(i+1)%p.Length];
                        float turn=a.x*b.y-a.y*b.x;
                        if(turn>0)left++;else if(turn<0)right++;
                    }
                    Assert.IsTrue(left==0||right==0,face.Key+" has a piece that folds in on itself");
                }
        }
        [Test] public void EveryTitleCanBeSetInTheMinistrysOwnLetters()
        {
            var book=Records.Open();
            foreach(var card in book.cards)Assert.IsTrue(Lettering.Can(card.title),card.title);
            for(int d=1;d<=book.DayCount;d++)Assert.IsTrue(Lettering.Can(book.At(d).title),book.At(d).title);
            foreach(var tube in Records.OpenTubes(book).days)Assert.IsTrue(Lettering.Can(tube.title),tube.title);
            foreach(var p in Records.OpenPhrases().phrases.Where(p=>p.id.StartsWith("flow.shout-")))Assert.IsTrue(Lettering.Can(p.text),p.text);
        }
        [TestCase("V E Y R","VEYR")]
        [TestCase("M I N I S T R Y    O F    C I V I C","MINISTRY OF CIVIC")]
        [TestCase("I.  VALE      /      SUPERVISOR","I. VALE / SUPERVISOR")]
        [TestCase("F O U N D E R ' S     J U B I L E E","FOUNDER'S JUBILEE")]
        [TestCase("PACE A SECOND\nDO NOT PASS","PACE A SECOND\nDO NOT PASS")]
        [TestCase("0\n4","0\n4")]
        public void HandSpacedSignsCloseUpIntoWords(string painted,string read)=>Assert.AreEqual(read,Placard.Close(painted));
        [TestCase("Cr   12       Order   56","Cr 12   Order 56")]
        [TestCase("ARCHIVE     /     v1","ARCHIVE  /  v1")]
        [TestCase("One.  Two. Three.","One.  Two. Three.")]
        [TestCase("a    b\nc          d","a  b\nc   d")]
        public void WideGapsCloseUpInTypewriterLetters(string set,string printed)=>Assert.AreEqual(printed,Letterpress.Closed(set));
        [Test] public void WordsShrinkUntilTheyFitAndKeepEveryLetter()
        {
            var go=new GameObject("Letters",typeof(RectTransform));
            try
            {
                var set=go.AddComponent<Lettering>();
                foreach(var line in new[]{"No refunds","The wrong side of the glass","Department\nof Order","A very long title about the correct length of titles"})
                {
                    set.rectTransform.sizeDelta=new Vector2(300,60);
                    set.Set(line,60,true,1,default,default);
                    Assert.That(set.Cap,Is.InRange(8,60),line);
                    Assert.AreEqual(line.ToUpperInvariant(),set.Words);
                    Assert.LessOrEqual(set.Widest,300.01f,line);
                    Assert.AreEqual(line.Count(char.IsLetter),set.Placed,line);
                }
            }
            finally{Object.DestroyImmediate(go);}
        }
    }
}
