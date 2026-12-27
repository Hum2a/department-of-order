using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Veyr;

// D61: no echo may match another echo, and no echo may repeat a sentence from a reply.
static class EchoChecks
{
    static readonly Regex Boundary = new(@"(?<=[.!?])(?=\s)|(?<=[.!?][""'\u2019\u201D])(?=\s)", RegexOptions.Compiled);

    static string Norm(string s) => Regex.Replace(s.Trim(), @"\s+", " ");

    static string[] Sentences(string text) => Boundary.Split(text.Trim())
        .Select(Norm).Where(s => s.Length > 0).ToArray();

    public static void Check(Book book)
    {
        var fullEchoes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var echoSentences = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var replySentences = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in book.cards)
            for (int i = 0; i < c.options.Length; i++)
            {
                var o = c.options[i];
                var key = c.id + "." + i;
                if (string.IsNullOrWhiteSpace(o.reply) || string.IsNullOrWhiteSpace(o.echo))
                    throw new FormatException("Blank reply or echo on " + key);
                if (!fullEchoes.TryAdd(Norm(o.echo), key))
                    throw new FormatException($"Two echoes match: {fullEchoes[Norm(o.echo)]} and {key}: {o.echo}");
                var ownReply = new HashSet<string>(Sentences(o.reply), StringComparer.OrdinalIgnoreCase);
                var ownEcho = Sentences(o.echo);
                foreach (var s in ownEcho)
                    if (ownReply.Contains(s))
                        throw new FormatException($"Echo repeats its reply on {key}: {s}");
                foreach (var s in Sentences(o.reply))
                    replySentences.TryAdd(s, key);
                foreach (var s in ownEcho)
                {
                    if (echoSentences.TryGetValue(s, out var other))
                        throw new FormatException($"Two echoes share a sentence: {other} and {key}: {s}");
                    echoSentences.Add(s, key);
                }
            }
        foreach (var pair in echoSentences)
            if (replySentences.TryGetValue(pair.Key, out var replyKey))
                throw new FormatException($"Echo repeats a reply: {pair.Value} repeats {replyKey}: {pair.Key}");
    }

    public static void Run(Book book)
    {
        Check(book);
        int echoes = book.cards.Sum(c => c.options.Length);
        int sentences = book.cards.Sum(c => c.options.Sum(o => Sentences(o.echo).Length));
        var a = book.cards[0].options[0];
        var b = book.cards[0].options[1];
        string oldB = b.echo, oldA = a.echo;
        try
        {
            b.echo = a.echo;
            MustFail(book, "matching echoes");
            b.echo = oldB;
            a.echo = Sentences(a.reply)[0];
            MustFail(book, "echo repeating its reply");
            a.echo = oldA;
        }
        finally { a.echo = oldA; b.echo = oldB; }
        Check(book);
        Console.WriteLine($"PASS echo uniqueness: {echoes} echoes, {sentences} echo sentences, no echo repeats another echo or any reply (2 tamper checks)");
    }

    static void MustFail(Book book, string what)
    {
        try { Check(book); }
        catch (FormatException) { return; }
        throw new Exception("Echo check accepted " + what);
    }
}
