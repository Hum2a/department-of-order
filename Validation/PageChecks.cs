using Veyr;
static class PageChecks
{
    public static void Run()
    {
        var ledger=new PageLedger();
        var prior=new List<(string,bool,float)>();
        void Replay(string[] calls,int changed,int fits,float size=1,bool contrast=false)
        {
            ledger.Begin(size);
            for(int i=0;i<calls.Length;i++)
            {
                var line=calls[i];
                var value=(line,contrast,size);
                bool fresh=i>=prior.Count;
                ledger.Piece(fresh,!fresh&&prior[i]!=value);
                if(fresh)prior.Add(value);else prior[i]=value;
                if(line!="box"&&!ledger.Known(line,120,44,18,false,1,out _))
                    ledger.Remember(line,120,44,18,false,1,17);
            }
            if(ledger.Changed+ledger.Created!=changed||ledger.Refitted!=fits)
                throw new Exception("D100 page diff");
        }
        var page=new[]{"box","Credits","12","Sign"};
        Replay(page,4,3);Replay(page,0,0);
        page[2]="13";Replay(page,1,1);
        var insert=new[]{"box","Credits","box","13","Sign"};
        Replay(insert,3,0);Replay(insert,0,0);
        var next=new[]{"box","Filed"};
        Replay(next,1,1);Replay(next,2,1,1.22f);Replay(next,2,0,1.22f,true);
        Replay(next,0,0,1.22f,true);
        if(ledger.Known("Filed",120,44,18,true,1,out _)||ledger.Known("Filed",120,44,18,false,2,out _))
            throw new Exception("D100 fit collision");
        Console.WriteLine("D100 replay: identical 0 changed/0 refits, number 1/1, insertion, turn, scale and contrast passed");
    }
}
