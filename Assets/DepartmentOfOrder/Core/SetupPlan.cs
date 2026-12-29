using System;
namespace Veyr
{
    [Flags] public enum SetupPart
    {
        Signs=1, Desk=2, Visitors=4, Rank=8, City=16, Windows=32,
        Sky=64, Weather=128, People=256, Flags=512, Board=1024, All=2047
    }

    public static class SetupPlan
    {
        public const double BudgetMs=3;
        public static bool Continue(int completed,double elapsed,double budget=BudgetMs)
            => completed==0 || elapsed<budget;

        public static SetupPart Changes(Book book,Shift a,Shift b,bool oldCalm,bool calm,bool oldBare,bool bare)
        {
            if(a==null)return SetupPart.All;
            SetupPart parts=0;
            bool day=a.Day!=b.Day, signed=a.Signed!=b.Signed, rank=a.Grade!=b.Grade;
            if(day || a.Flag(book,book.At(b.Day).topic)!=b.Flag(book,book.At(b.Day).topic))
                parts|=SetupPart.Signs;
            if(day || signed || a.Minutes!=b.Minutes || a.Cases!=b.Cases || a.Credits!=b.Credits)
                parts|=SetupPart.Desk;
            if(day || signed || rank || a.Local!=b.Local || a.Tension!=b.Tension || a.Services!=b.Services)
                parts|=SetupPart.Board;
            if(day)parts|=SetupPart.Visitors;
            if(rank || a.Outcome!=b.Outcome)parts|=SetupPart.Rank;
            if(day || oldBare!=bare)parts|=SetupPart.City;
            if(a.Street!=b.Street)parts|=SetupPart.Sky|SetupPart.Windows|SetupPart.Weather;
            if(a.Outcome!=b.Outcome)parts|=SetupPart.Windows;
            if(oldCalm!=calm)parts|=SetupPart.Weather|SetupPart.Flags|SetupPart.People;
            if(signed)parts|=SetupPart.Flags;
            if(day)parts|=SetupPart.People;
            return parts;
        }
    }
}
