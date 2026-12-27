using System;

namespace Veyr
{
    // The third copy of every order, left about the city by the clerk who had the chair first.
    [Serializable] public sealed class Sheet
    {
        public int day,area;
        public float x,y,z,tilt,turn;
        public string hint,text;
    }
    [Serializable] public sealed class CarbonBook
    {
        public Sheet[] sheets;
        static bool Finite(float v)=>!float.IsNaN(v)&&!float.IsInfinity(v);
        public void Validate(Book book)
        {
            if(sheets==null||sheets.Length!=book.DayCount)throw new FormatException("One carbon sheet per shift");
            for(int i=0;i<sheets.Length;i++)
            {
                var s=sheets[i];
                if(s==null)throw new FormatException("Unreadable carbon sheet "+(i+1));
                // The lobby, lift and Records are open on every shift. A street only on its own day.
                bool open=s.area>=2&&s.area<=4&&(s.area!=3||s.day==1)||s.area==book.At(i+1).area;
                bool pose=Finite(s.x)&&Finite(s.y)&&Finite(s.z)&&Finite(s.tilt)&&Finite(s.turn)&&
                    Math.Abs(s.x)<=25&&Math.Abs(s.y)<=25&&Math.Abs(s.z)<=25;
                if(s.day!=i+1||!open||!pose||string.IsNullOrWhiteSpace(s.hint)||s.hint.Length>90||string.IsNullOrWhiteSpace(s.text)||s.text.Length>330)
                    throw new FormatException("Unreadable carbon sheet "+(i+1));
            }
        }
    }
}
