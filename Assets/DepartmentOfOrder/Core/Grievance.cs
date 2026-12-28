using System;
using System.Linq;

namespace Veyr
{
    [Serializable] public sealed class GrievanceSlip
    {
        public string topic, complaint, refusal;
    }

    [Serializable] public sealed class GrievanceDay
    {
        public int day;
        public string title;
        public GrievanceSlip[] slips;

        internal void Validate()
        {
            if (day < 1 || string.IsNullOrWhiteSpace(title) || slips == null || slips.Length != Grievance.Count)
                throw new FormatException("Incomplete complaints window on day " + day);
            foreach (var s in slips)
            {
                if (s == null || string.IsNullOrWhiteSpace(s.topic) || !s.topic.All(char.IsLetter) ||
                    string.IsNullOrWhiteSpace(s.complaint) || s.complaint.Length > 90 ||
                    string.IsNullOrWhiteSpace(s.refusal) || s.refusal.Length > 64)
                    throw new FormatException("Bad complaint or refusal on day " + day);
            }
            // Every possible trio must offer exactly one whole-word match, in either case.
            for (int i = 0; i < slips.Length; i++)
            for (int j = 0; j < slips.Length; j++)
            {
                string topic = slips[j].topic;
                if (Mentions(slips[i].complaint, topic) != (i == j) ||
                    Mentions(slips[i].refusal, topic) != (i == j))
                    throw new FormatException("Ambiguous or missing " + topic + " on day " + day);
            }
        }

        static bool Mentions(string text, string topic)
        {
            for (int start = text.IndexOf(topic, StringComparison.OrdinalIgnoreCase);
                 start >= 0; start = text.IndexOf(topic, start + 1, StringComparison.OrdinalIgnoreCase))
            {
                int end = start + topic.Length;
                if ((start == 0 || !char.IsLetterOrDigit(text[start - 1])) &&
                    (end == text.Length || !char.IsLetterOrDigit(text[end])))
                    return true;
            }
            return false;
        }
    }

    [Serializable] public sealed class GrievanceBook
    {
        public GrievanceDay[] days;
        public GrievanceDay For(int day) => Array.Find(days, d => d.day == day);

        public void Validate(int count)
        {
            if (days == null || days.Length != count)
                throw new FormatException("One complaints window per shift");
            for (int i = 0; i < count; i++)
            {
                if (days[i] == null || days[i].day != i + 1)
                    throw new FormatException("Missing complaints window on day " + (i + 1));
                days[i].Validate();
            }
        }
    }

    public enum StampResult { Waiting, Refused, Mismatch, TooSoon, Smudged, Missed }

    // Six fixed turns. A second impression spoils this form only. No reward for speed.
    public sealed class Grievance
    {
        public const int Count = 6, Lanes = 3;
        readonly GrievanceSlip[] pile;
        readonly string[,] choices = new string[Count, Lanes];
        readonly int[] answers = new int[Count];
        readonly StampResult[] stamps = new StampResult[Count];
        double clock;
        public string Title { get; }
        public float Length { get; }
        public float TurnLength => Length / Count;
        public float ReadTime { get; }
        public float Elapsed => (float)clock;
        public float Left => Math.Max(0, Length - Elapsed);
        public bool Over => Index == Count;
        public int Index { get; private set; }
        public float Age => Over ? 0 : (float)Math.Max(0, clock - Index * (double)Length / Count);
        public float TurnLeft => Over ? 0 : Math.Max(0, TurnLength - Age);
        public bool Ready => !Over && Age >= ReadTime && Result == StampResult.Waiting;
        public string Complaint => Over ? "" : pile[Index].complaint;
        public string Refusal(int lane) => Over || lane < 0 || lane >= Lanes ? "" : choices[Index, lane];
        public StampResult Result => stamps[Math.Min(Index, Count - 1)];
        public StampResult ResultAt(int turn) => stamps[turn];
        public int Selected { get; private set; } = -1;
        public int Reveal => Result == StampResult.Waiting ? -1 : answers[Math.Min(Index, Count - 1)];
        public int Right { get; private set; }
        public int Grade
        {
            get
            {
                if (!Over || Right < 4) return 0;
                int lanes = 0;
                for (int i = 0; i < Count; i++)
                    if (stamps[i] == StampResult.Refused) lanes |= 1 << answers[i];
                if (lanes != 7) return 0;
                return Right >= 5 ? 2 : 1;
            }
        }

        public Grievance(GrievanceDay day, int seed, bool relaxed = false)
        {
            if (day == null) throw new ArgumentNullException(nameof(day));
            day.Validate();
            Title = day.title;
            // Time to read the complaint and all three excuses. A stamped form moves along early,
            // so only an unread one ever uses it all.
            Length = relaxed ? 132 : 72;
            ReadTime = relaxed ? 1.5f : 1;
            var rng = new Random(unchecked(seed * 31 + day.day));
            pile = (GrievanceSlip[])day.slips.Clone();
            for (int i = Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (pile[i], pile[j]) = (pile[j], pile[i]);
            }
            // Opposite turns get different answers. Each key wins twice, and repeating
            // any three-key rhythm can win at most one turn in each pair.
            int[] missing = { 0, 1, 2 };
            for (int i = 0; i < Lanes; i++)
            {
                int j = rng.Next(i, Lanes);
                (missing[i], missing[j]) = (missing[j], missing[i]);
                int first = rng.Next(2) + 1;
                answers[i] = (missing[i] + first) % Lanes;
                answers[i + Lanes] = (missing[i] + 3 - first) % Lanes;
            }
            for (int i = 0; i < Count; i++)
            {
                int a = rng.Next(1, Count), b = rng.Next(1, Count - 1);
                if (b >= a) b++;
                int lane = answers[i];
                choices[i, lane] = pile[i].refusal;
                choices[i, (lane + 1) % Lanes] = pile[(i + a) % Count].refusal;
                choices[i, (lane + 2) % Lanes] = pile[(i + b) % Count].refusal;
            }
        }

        // True when at least one slip leaves the window, including the last.
        public bool Tick(float dt)
        {
            if (Over || !(dt > 0) || float.IsInfinity(dt)) return false;
            int before = Index;
            clock = Math.Min(Length, clock + dt);
            // Allow for accumulated float rounding, e.g. 2000 ticks of .02f.
            while (!Over && clock + .00001 >= (Index + 1) * (double)Length / Count)
            {
                if (Result == StampResult.Waiting) stamps[Index] = StampResult.Missed;
                Index++;
                if (!Over) Selected = -1;
                else clock = Length;
            }
            return Index != before;
        }

        // Call once per press, never once per held frame. Invalid lanes are inert.
        public StampResult Stamp(int lane)
        {
            if (Over || lane < 0 || lane >= Lanes) return Result;
            if (Result != StampResult.Waiting)
            {
                if (Result == StampResult.Refused) Right--;
                return stamps[Index] = StampResult.Smudged;
            }
            Selected = lane;
            if (!Ready) return stamps[Index] = StampResult.TooSoon;
            if (lane != answers[Index]) return stamps[Index] = StampResult.Mismatch;
            Right++;
            return stamps[Index] = StampResult.Refused;
        }
    }
}
