using System;
using System.Collections.Generic;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class OverheardTurn
    {
        public string speaker, voice, text;
    }

    [Serializable] public sealed class OverheardRemark
    {
        public string id, phase, ward, rank, card, aftermath;
        public int fromDay = 1, toDay = 10;
        public int option = -1, variant = -1, minStage = 0;
        public OverheardTurn[] lines;
    }

    // D78. Short public remarks heard while walking in a ward. Each remark fits a saved
    // choice, one of the city changes, the day, the ward or the player's rank. Pure data
    // plus pure rules: no Unity types and no storage.
    [Serializable] public sealed class OverheardBook
    {
        public int limit = 70;
        public OverheardRemark[] remarks;

        public static readonly string[] Voices =
        {
            "Oren Malk", "Irena Vale", "Director Sable", "Sera Ilk", "Nima Voss",
            "Lio Quen", "Pell Avra", "Rusk Veil", "Taro Esch"
        };
        static readonly string[] WardNames = { "Archive", "Lantern", "Iron Ring" };
        static readonly string[] Ranks = { "Clerk", "Commissioner", "Director" };
        static readonly string[] PhaseNames = { "grumble", "adapt", "habit" };

        public static string WardName(int area) => area == 1 ? "Archive" : area == 5 ? "Lantern" : area == 6 ? "Iron Ring" : "";

        static int PhaseFrom(string phase) => phase == "grumble" ? 1 : phase == "adapt" ? 4 : phase == "habit" ? 7 : 0;
        static int PhaseTo(string phase) => phase == "grumble" ? 3 : phase == "adapt" ? 6 : phase == "habit" ? 10 : 0;

        static int FirstDay(Book book, Card card)
        {
            int day = card.Day;
            return day == book.DayCount ? day : day + 1;
        }

        static int StageCount(AftermathRule rule, int daysShowing)
        {
            if (rule.variants != null && rule.variants.Length > 0) return 1;
            int n = 0;
            for (int i = 0; i < rule.stages.Length; i++)
                if (daysShowing >= rule.stages[i].after) n = i + 1;
            return n;
        }

        // Whether a remark may be spoken in this saved state, on this day and in this ward.
        // It never looks at an unvisited card or a city change that cannot be seen yet.
        public static bool Fits(Book book, AftermathBook city, Shift state, int area, OverheardRemark remark)
        {
            if (book == null || city == null || state == null || remark == null) return false;
            string ward = WardName(area);
            if (ward == "") return false;
            int day = state.Day;
            if (day < remark.fromDay || day > remark.toDay) return false;
            if (!string.IsNullOrEmpty(remark.ward) && remark.ward != ward) return false;
            if (!string.IsNullOrEmpty(remark.rank) && remark.rank != state.Rank) return false;
            if (!string.IsNullOrEmpty(remark.card))
            {
                if (remark.option < 0 || state.Flag(book, remark.card) != remark.option) return false;
            }
            if (!string.IsNullOrEmpty(remark.aftermath))
            {
                AftermathPlace found = null;
                foreach (var place in Aftermath.InWard(book, state, city, day, area))
                    if (place.id == remark.aftermath) { found = place; break; }
                if (found == null) return false;
                if (remark.variant >= 0 && found.option != remark.variant) return false;
                if (remark.minStage > 0 && found.stage < remark.minStage) return false;
            }
            return true;
        }

        public void Validate(Book book, AftermathBook city)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (city == null) throw new ArgumentNullException(nameof(city));
            if (limit <= 0 || limit > 70) throw new FormatException("Overheard limit must be 1..70");
            if (remarks == null || remarks.Length < 120)
                throw new FormatException("Overheard needs at least 120 remarks");

            var cards = new Dictionary<string, Card>(StringComparer.Ordinal);
            foreach (var c in book.cards) if (c != null && !string.IsNullOrEmpty(c.id)) cards[c.id] = c;
            var rules = new Dictionary<string, AftermathRule>(StringComparer.Ordinal);
            foreach (var r in city.consequences)
            {
                if (r == null || string.IsNullOrEmpty(r.id)) continue;
                if (!rules.ContainsKey(r.id)) rules[r.id] = r;
            }

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var lines = new HashSet<string>(StringComparer.Ordinal);
            var voiceUse = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var v in Voices) voiceUse[v] = 0;
            var aftermathUse = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var r in city.consequences) if (r != null && !string.IsNullOrEmpty(r.id)) aftermathUse[r.id] = 0;
            int exchanges = 0, specific = 0;
            var cardsUsed = new HashSet<string>(StringComparer.Ordinal);
            var phaseSeen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var r in remarks)
            {
                if (r == null || string.IsNullOrWhiteSpace(r.id)) throw new FormatException("Unreadable overheard remark");
                if (!ids.Add(r.id)) throw new FormatException("Duplicate overheard remark id " + r.id);
                if (r.id.Length > 40 || r.id.Any(ch => !(char.IsLetterOrDigit(ch) || ch == '.' || ch == '-' || ch == '_')))
                    throw new FormatException("Bad overheard remark id " + r.id);
                bool hasPhase = !string.IsNullOrEmpty(r.phase);
                if (hasPhase)
                {
                    int from = PhaseFrom(r.phase), to = PhaseTo(r.phase);
                    if (from == 0) throw new FormatException("Unknown overheard phase on " + r.id);
                    if (r.fromDay < from || r.toDay > to || r.fromDay > r.toDay)
                        throw new FormatException("Days outside phase on " + r.id);
                    phaseSeen.Add(r.phase);
                }
                else if (r.fromDay != 1 || r.toDay != book.DayCount || r.fromDay > r.toDay)
                    throw new FormatException("A phase-less remark must cover the campaign on " + r.id);
                if (r.fromDay < 1 || r.toDay > book.DayCount) throw new FormatException("Bad day range on " + r.id);
                if (!string.IsNullOrEmpty(r.rank) && Array.IndexOf(Ranks, r.rank) < 0)
                    throw new FormatException("Unknown rank on " + r.id);
                if (!string.IsNullOrEmpty(r.ward) && Array.IndexOf(WardNames, r.ward) < 0)
                    throw new FormatException("Unknown ward on " + r.id);

                Card chosen = null;
                if (!string.IsNullOrEmpty(r.card))
                {
                    if (!cards.TryGetValue(r.card, out chosen))
                        throw new FormatException("Unknown card on " + r.id + ": " + r.card);
                    if (r.option < 0 || r.option >= chosen.options.Length)
                        throw new FormatException("Bad card option on " + r.id);
                    if (r.toDay < chosen.Day) throw new FormatException("Card happens after the remark's last day on " + r.id);
                    cardsUsed.Add(r.card);
                }
                else if (r.option != -1) throw new FormatException("Option without a card on " + r.id);

                if (!string.IsNullOrEmpty(r.aftermath))
                {
                    if (!rules.TryGetValue(r.aftermath, out var rule))
                        throw new FormatException("Unknown aftermath on " + r.id + ": " + r.aftermath);
                    bool anyVariant = rule.variants != null && rule.variants.Length > 0;
                    if (anyVariant)
                    {
                        if (r.variant != -1 && !rule.variants.Any(v => v.option == r.variant))
                            throw new FormatException("Bad aftermath variant on " + r.id);
                        if (r.minStage < 0 || r.minStage > 1) throw new FormatException("Bad aftermath stage on " + r.id);
                    }
                    else
                    {
                        if (r.variant != -1) throw new FormatException("Variant on a single-option aftermath in " + r.id);
                        if (r.minStage < 0 || r.minStage > rule.stages.Length) throw new FormatException("Bad aftermath stage on " + r.id);
                    }
                    string ruleWard = Aftermath.WardName(rule.ward);
                    if (!string.IsNullOrEmpty(r.ward) && r.ward != ruleWard)
                        throw new FormatException("Aftermath ward mismatch on " + r.id);
                    var cardOfRule = cards[rule.card];
                    int firstDay = FirstDay(book, cardOfRule);
                    int from = Math.Max(r.fromDay, firstDay);
                    bool reachable = false;
                    for (int day = from; day <= r.toDay && !reachable; day++)
                    {
                        if (book.At(day).area != rule.ward) continue;
                        int stage = StageCount(rule, day - firstDay + 1);
                        if (stage >= Math.Max(1, r.minStage)) reachable = true;
                    }
                    if (!reachable) throw new FormatException("Aftermath remark is never visible during its days: " + r.id);
                    aftermathUse[r.aftermath]++;
                }
                else if (r.variant != -1 || r.minStage != 0)
                    throw new FormatException("Aftermath condition without an aftermath on " + r.id);

                if (!string.IsNullOrEmpty(r.card) || !string.IsNullOrEmpty(r.aftermath) || !string.IsNullOrEmpty(r.rank))
                    specific++;

                if (r.lines == null || r.lines.Length < 1 || r.lines.Length > 2)
                    throw new FormatException("Overheard remark needs one or two lines: " + r.id);
                if (r.lines.Length == 2)
                {
                    exchanges++;
                    if (r.lines[0].speaker == r.lines[1].speaker) throw new FormatException("Exchange repeats a speaker on " + r.id);
                    if (r.lines[0].voice == r.lines[1].voice) throw new FormatException("Exchange repeats a voice on " + r.id);
                }
                foreach (var line in r.lines)
                {
                    if (line == null || string.IsNullOrWhiteSpace(line.speaker) || line.speaker.Length > 16)
                        throw new FormatException("Bad speaker on " + r.id);
                    if (line.speaker != line.speaker.Trim()) throw new FormatException("Speaker has outer spaces on " + r.id);
                    if (Array.IndexOf(Voices, line.voice) < 0) throw new FormatException("Unknown voice on " + r.id + ": " + line.voice);
                    if (string.IsNullOrWhiteSpace(line.text) || line.text.Length > limit)
                        throw new FormatException("Overheard line exceeds " + limit + " characters on " + r.id);
                    if (line.text != line.text.Trim() || line.text.IndexOfAny(new[] { '\r', '\n', '\t' }) >= 0)
                        throw new FormatException("Bad whitespace in overheard line on " + r.id);
                    if (!line.text.Any(char.IsLetterOrDigit)) throw new FormatException("Empty overheard line on " + r.id);
                    string key = line.text.ToLowerInvariant();
                    if (!lines.Add(key)) throw new FormatException("Duplicate overheard line on " + r.id + ": " + line.text);
                    voiceUse[line.voice]++;
                }
            }

            if (phaseSeen.Count != 3) throw new FormatException("Overheard must cover grumble, adapt and habit phases");
            if (exchanges < 10) throw new FormatException("Overheard needs at least ten two-person exchanges");
            if (specific * 5 < remarks.Length * 3)
                throw new FormatException("Most overheard remarks must answer a saved choice, city change or rank");
            foreach (var pair in voiceUse)
                if (pair.Value < 4) throw new FormatException("Voice used too little in Overheard: " + pair.Key);
            foreach (var pair in aftermathUse)
                if (pair.Value == 0) throw new FormatException("No overheard remark answers city change " + pair.Key);
            if (cardsUsed.Count < 10) throw new FormatException("Overheard answers too few saved cards: " + cardsUsed.Count);

            // Every day, ward and rank has a reasonable pool even before choices and aftermaths.
            foreach (int day in new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 })
            {
                int area = book.At(day).area;
                foreach (string rank in Ranks)
                {
                    int pool = 0;
                    foreach (var r in remarks)
                    {
                        if (day < r.fromDay || day > r.toDay) continue;
                        if (!string.IsNullOrEmpty(r.ward) && r.ward != WardName(area)) continue;
                        if (!string.IsNullOrEmpty(r.rank) && r.rank != rank) continue;
                        pool++;
                    }
                    if (pool < 10) throw new FormatException($"Overheard pool too small on day {day} in ward {WardName(area)} for {rank}: {pool}");
                }
            }
        }
    }

    // D78 picker. Driven by walking time only. It picks a fitting unused remark, waits
    // through a long quiet gap before the next, handles one- or two-line exchanges, and
    // clears the active line whenever the caller says walking is not allowed.
    public sealed class Overheard
    {
        public const float FirstMin = 6f, FirstMax = 12f;
        public const float GapMin = 20f, GapMax = 36f;
        public const float ExchangeGap = 0.8f;

        readonly Book book;
        readonly AftermathBook city;
        readonly OverheardBook remarks;
        readonly HashSet<string> used = new HashSet<string>(StringComparer.Ordinal);
        int seed, draws, sequence, spoken, lastDay = -1, lastArea;
        float quiet, nextAt, secondLeft;
        bool waitingSecond;
        OverheardRemark active;
        int turn;
        string lastSpeaker = "";

        public OverheardTurn Current { get; private set; }
        public bool Captions { get; set; }
        public string Caption => Captions && Current != null ? Current.text : "";
        public string RemarkId => active != null ? active.id : "";
        public int TurnIndex => turn;
        public int Spoken => spoken;
        public int Used => used.Count;
        public bool Active => Current != null;

        public Overheard(Book book, AftermathBook city, OverheardBook remarks, int campaignSeed)
        {
            this.book = book ?? throw new ArgumentNullException(nameof(book));
            this.city = city ?? throw new ArgumentNullException(nameof(city));
            this.remarks = remarks ?? throw new ArgumentNullException(nameof(remarks));
            Captions = true;
            Begin(campaignSeed);
        }

        // Start or restart a campaign. Used remarks and the quiet clock begin empty.
        public void Begin(int campaignSeed)
        {
            seed = campaignSeed;
            draws = 0;
            sequence = 0;
            spoken = 0;
            lastDay = -1;
            lastArea = 0;
            used.Clear();
            ClearActive();
            lastSpeaker = "";
            quiet = 0;
            nextAt = FirstDelay();
        }

        static uint Mix(uint x)
        {
            unchecked
            {
                x ^= x >> 16; x *= 0x7FEB352DU; x ^= x >> 15; x *= 0x846CA68BU; x ^= x >> 16;
                return x;
            }
        }

        static uint HashText(string text)
        {
            unchecked
            {
                uint h = 2166136261U;
                foreach (char c in text) { h ^= c; h *= 16777619U; }
                return h;
            }
        }

        float Draw()
        {
            unchecked
            {
                draws++;
                uint x = (uint)seed * 2654435761U + (uint)draws * 2246822519U;
                return (Mix(x) & 0xFFFFFFU) / 16777216f;
            }
        }

        float FirstDelay() => FirstMin + (FirstMax - FirstMin) * Draw();
        float NextGap() => GapMin + (GapMax - GapMin) * Draw();

        void ClearActive()
        {
            active = null;
            Current = null;
            waitingSecond = false;
            secondLeft = 0;
            turn = 0;
        }

        // Interrupt immediately: silence the active line, keep its id used, and require a
        // fresh long quiet gap before another remark.
        public void Interrupt()
        {
            bool had = active != null || waitingSecond || Current != null;
            ClearActive();
            quiet = 0;
            if (had) nextAt = NextGap();
        }

        // Call every frame while the player is free to listen. allowed=false covers scenes,
        // calls, cards, notices and prompts: nothing is returned and an active line clears.
        // Returns true when Current becomes a new line to speak and caption.
        public bool Tick(Shift state, float dt, bool allowed, int area)
        {
            if (state == null || float.IsNaN(dt) || float.IsInfinity(dt) || dt <= 0) return false;
            bool wardArea = OverheardBook.WardName(area) != "";
            if (state.Day != lastDay || area != lastArea)
            {
                if (active != null || waitingSecond || Current != null) ClearActive();
                lastDay = state.Day;
                lastArea = area;
                quiet = 0;
                nextAt = FirstDelay();
            }
            if (!allowed || !wardArea)
            {
                if (active != null || waitingSecond || Current != null)
                {
                    ClearActive();
                    quiet = 0;
                    nextAt = NextGap();
                }
                return false;
            }
            if (Current != null) return false;
            if (waitingSecond)
            {
                secondLeft -= dt;
                if (secondLeft > 0.0001f) return false;
                waitingSecond = false;
                Current = active.lines[turn];
                return true;
            }
            quiet += dt;
            if (quiet + 0.00001f < nextAt) return false;
            var pick = Choose(state, area);
            if (pick == null)
            {
                quiet = 0;
                nextAt = 2f;
                return false;
            }
            active = pick;
            turn = 0;
            Current = pick.lines[0];
            used.Add(pick.id);
            lastSpeaker = pick.lines[0].speaker;
            sequence++;
            spoken++;
            quiet = 0;
            return true;
        }

        // Call when the caller has finished showing/speaking Current. Returns true when a
        // two-person exchange has a second line waiting through the short turn gap.
        public bool LineFinished()
        {
            if (Current == null || active == null) return false;
            if (active.lines.Length == 2 && turn == 0)
            {
                turn = 1;
                Current = null;
                waitingSecond = true;
                secondLeft = ExchangeGap;
                return true;
            }
            active = null;
            Current = null;
            waitingSecond = false;
            quiet = 0;
            nextAt = NextGap();
            return false;
        }

        OverheardRemark Choose(Shift state, int area)
        {
            var fits = new List<OverheardRemark>();
            foreach (var r in remarks.remarks)
                if (OverheardBook.Fits(book, city, state, area, r)) fits.Add(r);
            if (fits.Count == 0) return null;
            // A remark that fits here never repeats while another remark that also fits
            // here has not yet been heard in this campaign.
            var unused = fits.Where(r => !used.Contains(r.id)).ToList();
            var candidates = unused.Count > 0 ? unused : fits;
            var pool = candidates.Where(r => r.lines[0].speaker != lastSpeaker).ToList();
            if (pool.Count == 0) pool = candidates;
            OverheardRemark best = null;
            uint bestScore = 0;
            foreach (var r in pool)
            {
                uint x = unchecked((uint)seed * 2654435761U + (uint)sequence * 2246822519U +
                    (uint)(state.Day * 97 + area * 31) ^ HashText(r.id));
                uint score = Mix(x);
                if (best == null || score < bestScore || (score == bestScore && string.CompareOrdinal(r.id, best.id) < 0))
                {
                    best = r; bestScore = score;
                }
            }
            return best;
        }
    }
}
