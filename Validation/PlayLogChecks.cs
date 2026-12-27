using Veyr;

// The play log may only hold events, times and short plain values.
static class PlayLogChecks
{
    public static void Run(Book book)
    {
        var lines = new List<string>();
        var log = new PlayLog(lines.Add);
        log.Add(0, "start", "LOCAL", "100", "off", "on");
        foreach (var card in book.cards) log.Add(5, "choice", 10, card.id, 2, 123456L);
        foreach (string scene in new[] { "intro", "morning", "dusk", "final", "carbons", "recap" }) log.Add(9, "scene", scene, 1, 2500, "off");
        log.Add(3, "place", 7); // A clock that slips never runs the log backwards.
        log.Add(20, "stop", "quit");
        string text = string.Join("\n", lines) + "\n";
        int entries = PlayLog.Check(text), refused = 0;
        if (entries != lines.Count - 1) throw new Exception("Play log lost a line");
        void Refuse(Action wrong)
        {
            try { wrong(); } catch (Exception e) when (e is ArgumentException or FormatException) { refused++; return; }
            throw new Exception("Play log accepted something it should not");
        }
        Refuse(() => log.Add(30, "answer", "yes"));
        Refuse(() => log.Add(30, "place"));
        Refuse(() => log.Add(30, "scene", "I did not like it", 1, 2, "off"));
        Refuse(() => log.Add(30, "stop", "someone@example.com"));
        Refuse(() => log.Add(30, "stop", "C:/Users"));
        Refuse(() => log.Add(30, "stop", "x\ty"));
        Refuse(() => log.Add(30, "stop", new string('a', 25)));
        Refuse(() => PlayLog.Check("Something else"));
        Refuse(() => PlayLog.Check(text + "19\tplace\tarea=1\n"));
        Refuse(() => PlayLog.Check(text + "21\tplace\tarea=1\tname=Sam\n"));
        Refuse(() => PlayLog.Check(text + "21\tname\tis=Sam\n"));
        Console.WriteLine($"PASS play log: {entries} entries read back, {refused} unsuitable entries refused");
    }
}
