using System;
using System.Collections.Generic;
using UnityEngine;

namespace Veyr
{
    // Whose paper this is, told by a mark in the margins. The words never move for it.
    public sealed class Letterheads
    {
        [Serializable] sealed class Deck { public Letterhead[] letterheads; }
        [Serializable] sealed class Letterhead { public string id, speaker; }
        readonly Dictionary<string, string> speakers = new Dictionary<string, string>();

        public static Letterheads Load()
        {
            var book = new Letterheads();
            var asset = Resources.Load<TextAsset>("Letterheads");
            if (asset) foreach (var one in JsonUtility.FromJson<Deck>(asset.text).letterheads) book.speakers[one.id] = one.speaker;
            return book;
        }

        // The sheet runs from 142 to 1138 and from 45 to 683. Its text keeps inside 176 to 1098.
        public void Draw(Letterpress ui, string card)
        {
            if (!speakers.TryGetValue(card, out var who)) return;
            switch (who)
            {
                case "vale":
                    ui.Box(149, 198, 5, 485, Letterpress.Red); ui.Box(159, 198, 2, 485, Letterpress.Base);
                    ui.Box(1098, 45, 40, 14, Letterpress.Base);
                    break;
                case "malk":
                    ui.Box(1138, 62, 7, 628, "b4bbb8"); ui.Box(1145, 74, 7, 624, "d9ccae"); ui.Box(156, 683, 989, 7, "b4bbb8"); ui.Box(168, 690, 984, 8, "d9ccae");
                    break;
                case "sable":
                    ui.Box(142, 45, 996, 12, Letterpress.Base); ui.Box(142, 57, 996, 4, Letterpress.Gold); ui.Box(142, 671, 996, 12, Letterpress.Base); ui.Box(142, 667, 996, 4, Letterpress.Gold);
                    break;
                case "nima":
                    Ring(ui, 1082, 621, 53, 6, "9c2216b0"); Ring(ui, 1079, 624, 44, 2.5f, "e8ac57c0");
                    break;
                case "pell":
                    ui.Box(1098, 45, 40, 62, Letterpress.Teal); Dot(ui, 1118, 66, 8, Letterpress.Cream);
                    for (int i = 0; i < 40; i++) ui.Box(150 + i * 24.6f, 671, 13, 3, Letterpress.Teal);
                    break;
                case "quen":
                    ui.Box(142, 198, 26, 485, Letterpress.Gold); ui.Box(168, 198, 3, 485, Letterpress.Base);
                    for (int i = 0; i < 4; i++) Dot(ui, 142, 260 + i * 118, 11, Letterpress.Base);
                    break;
                case "rusk":
                    ui.Poly("8fd7c4", 1068, 683, 1138, 613, 1138, 683); ui.Poly("d9ccae", 1068, 683, 1068, 613, 1138, 613);
                    ui.Box(150, 667, 300, 8, Letterpress.Base);
                    break;
                case "ilk":
                    ui.Box(142, 671, 996, 12, Letterpress.Base);
                    for (int i = 0; i < 30; i++) ui.Box(156 + i * 33, 661, 4, 10, i % 2 == 0 ? Letterpress.Red : Letterpress.Base);
                    break;
                case "taro":
                    ui.Box(142, 664, 996, 19, "24282d");
                    for (int i = 0; i < 7; i++) Dot(ui, 166 + i * 158, 673.5f, 5, Letterpress.Gold);
                    break;
            }
        }

        static readonly Vector2[] round = new Vector2[16];
        static void Dot(Letterpress ui, float x, float y, float r, string c)
        {
            for (int i = 0; i < round.Length; i++) { float a = i * Mathf.PI * 2 / round.Length; round[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; }
            ui.Shape(x - r, y - r, r * 2, r * 2, c, round);
        }
        static void Ring(Letterpress ui, float x, float y, float r, float wide, string c)
        {
            const int parts = 28;
            for (int i = 0; i < parts; i++)
            {
                float a = i * Mathf.PI * 2 / parts, b = (i + 1) * Mathf.PI * 2 / parts;
                ui.Poly(c, x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, x + Mathf.Cos(b) * r, y + Mathf.Sin(b) * r,
                    x + Mathf.Cos(b) * (r - wide), y + Mathf.Sin(b) * (r - wide), x + Mathf.Cos(a) * (r - wide), y + Mathf.Sin(a) * (r - wide));
            }
        }
    }
}
