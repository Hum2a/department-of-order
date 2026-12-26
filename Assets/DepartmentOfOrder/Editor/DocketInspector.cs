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
            Directory.CreateDirectory("Logs");
            File.WriteAllLines("Logs/en.tsv",strings.Select(p=>p.Key+"\t"+p.Value));
            Debug.Log("DOO English keys "+strings.Count);
        }
    }
}
