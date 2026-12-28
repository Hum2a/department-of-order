using System;
using Veyr;

// Regression for the receipt on an already saturated ledger. Run before fixing the projection.
internal static class D69Checks
{
    internal static void Run(Book book)
    {
        var saturated=Office.Replay(book,391,"00000000000");
        var card=book.cards[saturated.Position];
        var next=Office.File(book,saturated,new FileDecision(card.id,0));
        if(card.id!="chair" || !next.Accepted || saturated.Loyalty!=100 || next.State.Loyalty!=100)
            throw new Exception("D69 witness changed; inspect the current authored route");
        string receipt=saturated.Preview(card,0);
        if(receipt.Contains("Loyalty +8",StringComparison.Ordinal))
            throw new Exception("D69 saturated receipt promises Loyalty +8; applied +0: "+receipt);
                // Journal history must preserve the version-six price variant. The UI
        // currently drops Earlier; this real legal tape detects that regression.
        const string legacyTape="101011112120011000100200011100100001101011110100110010000002110";
        var older=Office.Replay(book,4871,legacyTape,earlier:true);
        if(!older.Earlier || older.Day!=9)throw new Exception("D69 old-price witness changed");
        bool rejected=false;
        try{Office.Replay(book,4871,legacyTape,biscuits:true,earlier:false);}
        catch(FormatException){rejected=true;}
        if(!rejected)throw new Exception("D69 old-price witness no longer distinguishes the variants");
        Console.WriteLine("PASS D69 v6 journal tape reads only with its original Earlier flag");
        int checkedChoices=0,caps=0,rebates=0,earlierLedgers=0;
        for(int seed=0;seed<128;seed++)
        foreach(bool earlier in new[]{false,true})
        {
            var state=new Shift(seed,earlier:earlier);
            var rng=new Random(seed+721);
            if(earlier)earlierLedgers++;
            for(int day=1;day<=book.DayCount;day++)
            {
                if(state.Signed)state=Office.Advance(book,state,new StartShift(day)).State;
                while(!state.Signed)
                {
                    Card c=book.cards[state.Position];
                    var legal=new System.Collections.Generic.List<Shift>();
                    for(int i=0;i<c.options.Length;i++)
                    {
                        var result=Office.File(book,state,new FileDecision(c.id,i));
                        if(!result.Accepted)continue;
                        var a=result.State;
                        var d=state.Impact(c,i);
                        int[] actual={a.Credits-state.Credits,a.Stability-state.Stability,a.Loyalty-state.Loyalty,
                            a.Services-state.Services,a.Tension-state.Tension,a.Trust-state.Trust,
                            a.Ceremony-state.Ceremony,a.Works-state.Works,a.Ledger-state.Ledger};
                        int[] projected={d.Credits,d.Stability,d.Loyalty,d.Services,d.Tension,d.Trust,d.Ceremony,d.Works,d.Ledger};
                        if(!System.Linq.Enumerable.SequenceEqual(actual,projected))throw new Exception("D69 impact mismatch "+c.id);
                        bool offer=state.OfferAt(c)&&i==state.Bid;
                        if(d.Rebate!=offer)throw new Exception("D69 rebate mismatch "+c.id);
                        var fields=state.Preview(c,i).Split("    ",StringSplitOptions.RemoveEmptyEntries);
                        if(System.Linq.Enumerable.Contains(fields,"REBATE")!=offer)throw new Exception("D69 receipt rebate mismatch "+c.id);
                        string[] labels={"Cr","Order","Loyalty","Services","Heat","Trust","Ceremony","Works","Ledger"};
                        for(int k=0;k<6;k++)CheckField(k);
                        if(c.options[i].patron>0)CheckField(5+c.options[i].patron);
                        void CheckField(int k)
                        {
                            string name=labels[k],expected=name+" "+actual[k].ToString("+0;-0");
                            bool found=Array.Exists(fields,f=>f.StartsWith(name+" ",StringComparison.Ordinal));
                            if(actual[k]==0?found:!System.Linq.Enumerable.Contains(fields,expected))
                                throw new Exception("D69 receipt mismatch "+c.id+" "+expected);
                        }
                        if(d.Loyalty!=c.options[i].Loyalty(earlier))caps++;
                        if(offer)rebates++;
                        checkedChoices++;legal.Add(a);
                    }
                    state=legal[rng.Next(legal.Count)];
                }
            }
        }
        if(caps==0||rebates==0||earlierLedgers==0)throw new Exception("D69 coverage incomplete");
        Console.WriteLine($"PASS D69 {checkedChoices} legal choice projections, {caps} loyalty cap cases, {rebates} rebates, {earlierLedgers} earlier ledgers");
    }
}