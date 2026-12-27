using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Veyr;

namespace DepartmentOfOrder.Editor
{
    // Presentation only. Docket.json stays the sole authoring source.
    public sealed class DocketInspector : EditorWindow
    {
        const string Docket="Assets/DepartmentOfOrder/Content/Resources/Docket.json";
        Book book;
        string error;
        int index;
        Vector2 scroll;

        [MenuItem("Veyr/Docket inspector")]
        public static void Open()=>GetWindow<DocketInspector>("Docket");
        void OnEnable()=>Refresh();
        void Refresh()
        {
            try
            {
                book=JsonUtility.FromJson<Book>(File.ReadAllText(Docket));
                book.Validate();
                index=Mathf.Clamp(index,0,book.cards.Length-1);
                error=null;
            }
            catch(Exception e) {error=e.Message;}
        }
        void OnGUI()
        {
            if(GUILayout.Button("Reload and validate"))Refresh();
            if(GUILayout.Button("Select JSON")) Selection.activeObject=AssetDatabase.LoadAssetAtPath<TextAsset>(Docket);
            if(error!=null){EditorGUILayout.HelpBox(error,MessageType.Error);return;}
            index=EditorGUILayout.Popup(index,book.cards.Select(c=>$"Day {c.Day:00}    {c.id}    {c.title}").ToArray());
            scroll=EditorGUILayout.BeginScrollView(scroll);
            var card=book.cards[index];
            var chapter=book.At(card.Day);
            EditorGUILayout.LabelField(chapter.title,EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(chapter.news,MessageType.Info);
            EditorGUILayout.HelpBox(chapter.visitor+"   /   "+chapter.topic+"\n"+chapter.opening+"\n"+chapter.after,MessageType.None);
            EditorGUILayout.LabelField(card.IsCase?"Desk 04":card.speaker,EditorStyles.boldLabel);
            EditorGUILayout.LabelField(card.body,EditorStyles.wordWrappedLabel);
            for(int i=0;i<card.options.Length;i++)
            {
                var o=card.options[i];
                EditorGUILayout.Space();
                EditorGUILayout.LabelField($"#{i}    {o.label}     /     grade {o.rank}",EditorStyles.boldLabel);
                EditorGUILayout.LabelField(o.Forecast(),EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField(o.reply,EditorStyles.wordWrappedLabel);
                if(chapter.topic==card.id)EditorGUILayout.HelpBox(chapter.headlines[i],MessageType.None);
                EditorGUILayout.LabelField("Echo    "+o.echo,EditorStyles.wordWrappedMiniLabel);
            }
            EditorGUILayout.Space();
            if(!string.IsNullOrEmpty(card.link) && GUILayout.Button("Follows    "+card.link))
                index=Array.FindIndex(book.cards,c=>c.id==card.link);
            foreach(var next in book.cards.Where(c=>c.link==card.id))
                if(GUILayout.Button("Followed by    "+next.id))index=Array.IndexOf(book.cards,next);
            if(GUILayout.Button("Export English keys into Logs"))Export(book);
            EditorGUILayout.EndScrollView();
        }

        public static void Check()=>Export(Records.Open());

        public static void Export(Book b)
        {
            var strings=new SortedDictionary<string,string>(StringComparer.Ordinal);
            void Add(string key,string value)=>strings.Add(key,value.Replace("\t"," ").Replace("\n","\\n"));
            for(int d=1;d<=b.DayCount;d++)
            {
                string k="day."+d+".";
                var a=b.At(d);
                Add(k+"name",a.title);Add(k+"news",a.news);Add(k+"update",a.update);
                if(d>1){Add(k+"bid.0",a.offers[0]);Add(k+"bid.1",a.offers[1]);}
                for(int i=0;i<a.headlines.Length;i++)Add(k+"headline."+i,a.headlines[i]);
                Add(k+"visitor",a.visitor);Add(k+"opening",a.opening);Add(k+"after",a.after);
                Add(k+"contact",a.source);Add(k+"aside",a.rumour);
            }
            foreach(var c in b.cards)
            {
                string k="card."+c.id+".";
                Add(k+"title",c.title);Add(k+"body",c.body);
                if(!c.IsCase)Add(k+"speaker",c.speaker);
                for(int i=0;i<c.options.Length;i++)
                {
                    string p=k+i+".";
                    var o=c.options[i];
                    Add(p+"label",o.label);Add(p+"reply",o.reply);Add(p+"echo",o.echo);
                }
            }
            var cues=new HashSet<string>();
            foreach(var card in b.cards)
            {
                cues.Add(card.id);
                for(int i=0;i<card.options.Length;i++)cues.Add(card.id+"."+i);
            }
            for(int d=1;d<=b.DayCount;d++)cues.Add("visit."+d);
            foreach(Ending ending in Enum.GetValues(typeof(Ending)))if(ending!=Ending.Pending)cues.Add("end."+ending);
            var tubes=Records.OpenTubes(b);
            for(int d=0;d<tubes.days.Length;d++)
            {
                Add($"tube.{d+1}.title",tubes.days[d].title);
                for(int i=0;i<3;i++)Add($"tube.{d+1}.order.{i+1}",tubes.days[d].orders[i].text);
            }
            foreach(var speech in Records.OpenSpeeches(b).speeches)
            {
                string k="air."+speech.day+".";
                Add(k+"title",speech.title);Add(k+"by",speech.by);
                for(int i=0;i<3;i++){Add(k+"part."+(i+1),speech.parts[i]);Add(k+"rule."+(i+1),speech.rules[i].text);}
            }
            foreach(var window in Records.OpenGrievances(b).days)
            {
                Add($"window.{window.day}.title",window.title);
                for(int i=0;i<window.slips.Length;i++){Add($"window.{window.day}.complaint.{i+1}",window.slips[i].complaint);Add($"window.{window.day}.refusal.{i+1}",window.slips[i].refusal);}
            }
            foreach(var sheet in Records.OpenCarbons(b).sheets){Add($"carbon.{sheet.day}.hint",sheet.hint);Add($"carbon.{sheet.day}.text",sheet.text);}
            var scenes=new HashSet<string>(Session.SceneCues());
            foreach(var line in Switchboard.Load().lines)scenes.Remove(line.id);
            if(scenes.Count>0)throw new FormatException("Missing scene line "+string.Join(", ",scenes));
            cues.UnionWith(Session.SceneCues());
            foreach(var line in Switchboard.Load().lines)
            {
                if(!cues.Contains(line.id))throw new FormatException("Orphan speech cue "+line.id);
                Add("line."+line.id+".speaker",line.speaker);
                Add("line."+line.id+".caption",line.text);
            }
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/en.tsv",strings.Select(p=>p.Key+"\t"+p.Value));
            Debug.Log("DOO English keys "+strings.Count);
        }
    }
}
