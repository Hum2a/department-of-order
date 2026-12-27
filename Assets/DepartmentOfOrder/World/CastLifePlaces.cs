using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    // The one authored placement table for D65. Source-only: Claude binds these
    // anchors after the real Quarter layout and active visitor have been applied.
    public static class CastLifePlaces
    {
        public enum Anchor { LobbyCounter, RecordsCounter, DailyVisitor, ExtraStreet }
        public readonly struct Place
        {
            public readonly string Person, Moment, Story, Reveals;
            public readonly int Day, Area;
            public readonly float X,Z,Yaw,Radius;
            public readonly Anchor Kind;
            public Place(string person,string moment,int day,int area,float x,float z,float yaw,float radius,Anchor kind,string story,string reveals)
            {Person=person;Moment=moment;Day=day;Area=area;X=x;Z=z;Yaw=yaw;Radius=radius;Kind=kind;Story=story;Reveals=reveals;}
        }
        // Story is a same-day topic, not an outcome condition: these vignettes can
        // start on arrival and never assert a choice the player has not yet made.
        static readonly Place[] all={
            new("Oren Malk","Malk.countSlip",1,2,-2.63f,.93f,180,.48f,Anchor.LobbyCounter,"loaf","Counts the same slips twice; afraid of a missing signature."),
            new("Irena Vale","Vale.alignPen",1,4,-2.63f,.93f,180,.52f,Anchor.RecordsCounter,"loaf","Squares the pen with the seal; even a millimetre feels like power."),
            new("Sera Ilk","Ilk.measureHeadline",1,1,-3.54f,-4.68f,130,.65f,Anchor.DailyVisitor,"loaf","Sizes the headline before anyone knows the news."),
            new("Nima Voss","Voss.waitAnthem",2,5,-3.54f,-4.68f,130,.83f,Anchor.DailyVisitor,"rent","Waits through the imagined anthem, ladle ready, unpaid work piling up."),
            new("Lio Quen","Quen.slowWatch",3,6,-3.54f,-4.68f,130,.65f,Anchor.DailyVisitor,"dial","Checks his watch then visibly restrains the hurry."),
            new("Pell Avra","Avra.countKeys",4,5,-3.54f,-4.68f,130,.77f,Anchor.DailyVisitor,"salt","Lifts the ring, counts, and gives up on the last key."),
            new("Nima Voss","Voss.coolCup",4,5,6.55f,-3.2f,-90,.83f,Anchor.ExtraStreet,"salt","Tests the cup and waits for the heat to disappear."),
            new("Oren Malk","Malk.squareReceipt",5,2,-2.63f,.93f,180,.48f,Anchor.LobbyCounter,"plate","Straightens a tiny crooked receipt instead of admitting the queue is endless."),
            new("Irena Vale","Vale.measureQueue",5,4,-2.63f,.93f,180,.52f,Anchor.RecordsCounter,"plate","Measures the invisible line with her pen; perfection instead of service."),
            new("Sera Ilk","Ilk.foldSecondQueue",5,1,-3.54f,-4.68f,130,.65f,Anchor.DailyVisitor,"plate","Folds a form into two equal queues and studies which is longer."),
            new("Taro Esch","Esch.listenFork",6,6,-3.54f,-4.68f,130,.94f,Anchor.DailyVisitor,"bell","Listens with a fork, patient enough to hear the city fail."),
            new("Director Sable","Sable.rehearseApplause",6,6,4.8f,-13.3f,-65,1.03f,Anchor.ExtraStreet,"bell","Raises one hand for imaginary applause; the other barely acknowledges a citizen."),
            new("Rusk Veil","Veil.foldPermit",7,5,-3.54f,-4.68f,130,.68f,Anchor.DailyVisitor,"lease","Seals a permit with no sign of whether it helped."),
            new("Pell Avra","Avra.testBrickedDoor",7,5,6.55f,-3.2f,-90,.77f,Anchor.ExtraStreet,"lease","Looks up at the blocked view, tries one key anyway."),
            new("Lio Quen","Quen.missedStop",8,6,-3.54f,-4.68f,130,.65f,Anchor.DailyVisitor,"route","Points where a stop ought to be, then turns away."),
            new("Taro Esch","Esch.stifleLaugh",8,6,-3.3f,-13.8f,35,.94f,Anchor.ExtraStreet,"route","Smothers a laugh at the absent stop because the permit is still needed."),
            new("Rusk Veil","Veil.foldSunday",9,1,-3.54f,-4.68f,130,.68f,Anchor.DailyVisitor,"folio","Folds away the missing afternoon without changing his smile."),
            new("Director Sable","Sable.birthdayInspect",10,1,-3.44f,-4.68f,130,1.03f,Anchor.DailyVisitor,"name10","Checks the birthday display as though all other birthdays were mistakes.")
        };
        public static IReadOnlyList<Place> All=>Array.AsReadOnly(all);
        public static IEnumerable<Place> For(int day,int area,bool signedFinale=false)=>
            signedFinale?Enumerable.Empty<Place>():all.Where(p=>p.Day==day&&p.Area==area);
        public static bool IsStreet(int area)=>area==1||area==5||area==6;
        // The program may spawn extras only; an existing counter/visitor is bound
        // rather than spawned again. If a site cannot clear the actual scene, omit
        // the nonessential extra for that visit, never move the main character.
        public static bool NeedsSpawn(Place p)=>p.Kind==Anchor.ExtraStreet;
    }
}