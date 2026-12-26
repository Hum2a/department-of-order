using System;
using System.IO;
using UnityEngine;

namespace Veyr
{
    public static class Records
    {
        public static Book Open()
        {
            var book = JsonUtility.FromJson<Book>(Resources.Load<TextAsset>("Docket").text);
            book.Validate();
            return book;
        }

        [Serializable] sealed class Record
        {
            public int version, seed, day;
            public string tape, rank, last;
        }

        public static void Write(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text);
            if (File.Exists(path)) File.Replace(tmp,path,path+".bak");
            else File.Move(tmp,path);
        }

        public static void Save(string path, Shift s, string id)
        {
            Write(path,JsonUtility.ToJson(new Record
                {version=1,seed=s.Seed,tape=s.Tape,day=s.Day,rank=s.Rank,last=id}));
        }

        static Shift Read(Book b,string path)
        {
            var r = JsonUtility.FromJson<Record>(File.ReadAllText(path));
            if (r == null || r.version != 1 || r.day != 1 || r.rank != "Clerk")
                throw new FormatException("Unsupported save");
            var s = Office.Replay(b,r.seed,r.tape);
            int i=s.Position-1;
            if (i >= 0 && r.last != $"1/{b.cards[i].id}/{r.tape[i]}") throw new FormatException("Incomplete record");
            return s;
        }

        public static Shift Load(Book b,string path,out string notice)
        {
            notice = "";
            if (!File.Exists(path) && !File.Exists(path+".bak")) return null;
            try { return Read(b,path); }
            catch (Exception)
            {
                try
                {
                    var s = Read(b,path+".bak");
                    notice = "Ledger damaged. Previous checkpoint recovered.";
                    return s;
                }
                catch (Exception)
                {
                    notice = "Unreadable ledger and backup. Start a new shift to replace.";
                    return null;
                }
            }
        }
    }
}
