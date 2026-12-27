using System.Text.Json;
using Veyr;

static class MoodChecks
{
    static void MustFail(Action run)
    {
        try { run(); }
        catch(FormatException) { return; }
        throw new Exception("Invalid acting book passed");
    }

    public static void Run()
    {
        const string dir="Assets/DepartmentOfOrder/Content/Resources/";
        var options=new JsonSerializerOptions{IncludeFields=true};
        using var dialogue=JsonDocument.Parse(File.ReadAllText(dir+"Lines.json"));
        var lines=dialogue.RootElement.GetProperty("lines").EnumerateArray()
            .Select(l=>(id:l.GetProperty("id").GetString()!,speaker:l.GetProperty("speaker").GetString()!)).ToArray();
        var book=JsonSerializer.Deserialize<MoodBook>(File.ReadAllText(dir+"Moods.json"),options)!;
        book.Validate(lines);
        var faces=lines.Where(l=>MoodBook.HasFace(l.speaker)).ToArray();
        if(book.cues.Length!=faces.Length||faces.Select(l=>l.speaker).Distinct().Count()!=9)
            throw new Exception("Expected all nine speaking roles");
        foreach(var line in lines)
            if((book.Find(line.id)!=null)!=MoodBook.HasFace(line.speaker))
                throw new Exception("Wrong coverage "+line.id);
        if(book.Find("live")!=null||book.Find(null)!=null)throw new Exception("No authored live mood expected");
        var cues=book.cues;
        MustFail(()=>new MoodBook{cues=cues.Skip(1).ToArray()}.Validate(lines));
        MustFail(()=>new MoodBook{cues=cues.Append(cues[0]).ToArray()}.Validate(lines));
        var wrong=new MoodCue{id=cues[0].id,speaker="Veyr Radio",expression="Neutral",gesture="talkA"};
        MustFail(()=>new MoodBook{cues=cues.Skip(1).Prepend(wrong).ToArray()}.Validate(lines));
        wrong.speaker=cues[0].speaker;
        wrong.expression="InvisiblyFurious";
        MustFail(()=>new MoodBook{cues=cues.Skip(1).Prepend(wrong).ToArray()}.Validate(lines));
        wrong.expression="Neutral";wrong.gesture="unknown";
        MustFail(()=>new MoodBook{cues=cues.Skip(1).Prepend(wrong).ToArray()}.Validate(lines));
        wrong.gesture=cues.First(c=>c.speaker!=wrong.speaker).gesture;
        MustFail(()=>new MoodBook{cues=cues.Skip(1).Prepend(wrong).ToArray()}.Validate(lines));
        wrong.gesture=cues[0].gesture;wrong.id="live";
        MustFail(()=>new MoodBook{cues=cues.Append(wrong).ToArray()}.Validate(lines));
        Console.WriteLine($"PASS {faces.Length} authored acting cues across nine faces, {lines.Length-faces.Length} radio cues excluded; missing, duplicate, wrong speaker, unknown expression, foreign gesture and surplus rejected");
    }
}

