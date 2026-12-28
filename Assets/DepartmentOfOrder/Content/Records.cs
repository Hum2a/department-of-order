using System;
using System.IO;
using UnityEngine;

namespace Veyr
{
    public static class Records
    {
        // A missing or empty file is named, not left to fail somewhere else.
        static T Sheet<T>(string name) where T:class
        {
            var file=Resources.Load<TextAsset>(name);
            return (file?JsonUtility.FromJson<T>(file.text):null)??throw new FormatException(name+".json is missing or empty");
        }

        public static Book Open()
        {
            var book = Sheet<Book>("Docket");
            book.Validate();
            return book;
        }

        public static Phrasebook OpenPhrases()
        {
            var words=Sheet<Phrasebook>("Phrases");
            words.Validate();
            return words;
        }

        public static TubeBook OpenTubes(Book book)
        {
            var tubes=Sheet<TubeBook>("Tubes");
            tubes.Validate(book.DayCount);
            return tubes;
        }

        public static AirBook OpenSpeeches(Book book)
        {
            var air=Sheet<AirBook>("Speeches");
            air.Validate(book.DayCount);
            return air;
        }

        public static GrievanceBook OpenGrievances(Book book)
        {
            var window=Sheet<GrievanceBook>("Grievances");
            window.Validate(book.DayCount);
            return window;
        }

        public static CarbonBook OpenCarbons(Book book)
        {
            var carbons=Sheet<CarbonBook>("Carbons");
            carbons.Validate(book);
            return carbons;
        }

        public static AftermathBook OpenAftermath(Book book)
        {
            var city=Sheet<AftermathBook>("Aftermath");
            city.Validate(book);
            return city;
        }

        public static OverheardBook OpenOverheard(Book book, AftermathBook city)
        {
            var heard=Sheet<OverheardBook>("Overheard");
            heard.Validate(book,city);
            return heard;
        }

        public static CreditForm OpenCredits()
        {
            var form=Sheet<CreditForm>("Credits");
            form.Validate();
            return form;
        }

        [Serializable] sealed class Record
        {
            public int version, seed, day, found;
            public string tape, rank, last, commend;
        }

        public static void Write(string path, string text, bool retainBackup=false)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            // A first save that was interrupted leaves its only copy in .tmp. Never write over that one.
            string rescued = path + ".tmp", tmp = File.Exists(rescued) ? path + ".new" : rescued;
            File.WriteAllText(tmp, text);
            if (File.Exists(path)) File.Replace(tmp,path,retainBackup?null:path+".bak");
            else File.Move(tmp,path);
            if (tmp == rescued) return;
            if (File.Exists(path+".bak")) File.Delete(rescued);
            else File.Move(rescued,path+".bak");
        }

        public static void Save(string path, Shift s, string id, bool retainBackup=false)
        {
            Write(path,Text(s,id),retainBackup);
        }
        // The words alone. Writing them can then be left to another thread.
        public static string Text(Shift s, string id)
        {
            return JsonUtility.ToJson(new Record
                {version=s.Legacy?2:s.Biscuits?s.Earlier?6:s.Balanced?8:7:s.Found!=0?5:s.Commend.Length>0?4:3,found=s.Found,commend=s.Commend,seed=s.Seed,tape=s.Tape,day=s.Day,rank=s.Rank,last=id});
        }

        static Shift Read(Book b,string path)
        {
            var r = JsonUtility.FromJson<Record>(File.ReadAllText(path));
            if (r == null || (r.version<1 || r.version>8) || (r.version==1 && r.day!=1) || r.day<1 || r.day>b.DayCount)
                throw new FormatException("Unsupported save");
            // Version 8 is the final balance terms (64 Loyalty, 52 Trust). Older ledgers keep 62 and 48.
            var s = Office.Replay(b,r.seed,r.tape,r.version<3&&r.day>1,r.version>3?r.commend:"",r.version>=6,r.version==6,r.version>=8);
            if(r.day==s.Day+1 && s.Signed)s=Office.Advance(b,s,new StartShift(r.day)).State;
            if(r.found!=0)s=Office.Restore(s,r.found);
            int i=s.Position-1;
            string expected=i<0?"start":s.Local==0?$"{s.Day}/opening":$"{s.Day}/{b.cards[i].id}/{r.tape[i]}";
            if(s.Day!=r.day || s.Rank!=r.rank || r.last!=expected)throw new FormatException("Incomplete record");
            return s;
        }

        // The notice is a phrase id.
        public static Shift Load(Book b,string path,out string notice)
        {
            notice = "";
            if (!File.Exists(path) && !File.Exists(path+".bak") && !File.Exists(path+".tmp")) return null;
            try { return Read(b,path); }
            catch (Exception)
            {
                try
                {
                    var s = Read(b,path+".bak");
                    notice = "record.recovered";
                    return s;
                }
                catch (Exception)
                {
                    try
                    {
                        var pending=Read(b,path+".tmp");
                        notice="record.interrupted";
                        return pending;
                    }
                    catch(Exception)
                    {
                        notice="record.unreadable";
                        return null;
                    }
                }
            }
        }
    }
}
