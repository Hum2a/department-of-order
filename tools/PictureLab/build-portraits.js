// Builds Assets/DepartmentOfOrder/Content/Resources/Portraits.json and the local preview page.
// Portraits are authored as flat cut-paper DrawOps on a 160 x 190 grid, in the same shape
// vocabulary as Pictures.json, with named parts for motion and the check script.
const fs = require('fs');
const path = require('path');

const W = 160, H = 190, MAX = 45;
const MOODS = ['Neutral', 'Smug', 'Delighted', 'Alarmed', 'Sulking', 'Suspicious', 'Exhausted'];
const PARTS = ['back', 'body', 'head', 'eyes', 'brows', 'mouth', 'prop'];

// ---- Shape helpers (same DrawOp fields as UI/Pictures.cs, plus the part name) ----
const p = (part, c, ...pts) => ({ part, t: 'poly', c, p: pts });
const o = (part, c, x, y, rx, ry) => ({ part, t: 'oval', c, x, y, rx, ry });
const r = (part, c, x, y, w, h) => ({ part, t: 'rect', c, x, y, w, h });
const s = (part, c, x, y, w, h, lean = 0) => ({ part, t: 'slab', c, x, y, w, h, lean });
const tx = (part, c, text, x, y, w, h, px, center = true) => ({ part, t: 'text', c, s: text, x, y, w, h, px, center });

// Rotate the points of a poly or the two radii of an oval group by hand where needed.
function rotPts(pts, cx, cy, deg) {
  const a = deg * Math.PI / 180, cs = Math.cos(a), sn = Math.sin(a), out = [];
  for (let i = 0; i < pts.length; i += 2) {
    const dx = pts[i] - cx, dy = pts[i + 1] - cy;
    out.push(cx + dx * cs - dy * sn, cy + dx * sn + dy * cs);
  }
  return out;
}
const moveOps = (ops, dx, dy) => ops.map(op => {
  if (op.t === 'poly') return { ...op, p: op.p.map((v, i) => v + (i % 2 === 0 ? dx : dy)) };
  return { ...op, x: op.x + dx, y: op.y + dy };
});

// Palette shared across the whole sheet: paper, ink, stamp red, ochre and the cast's own cloth.
const C = {
  ink: '0d0f12', dim: '24282d', line: '4a5055', cream: 'f6ecd4', paper: 'f2e3bc', pale: 'e7ddc4',
  gold: 'e8ac57', goldD: 'b9792d', red: 'c4291c', redD: '7d1a15', teal: '8fd7c4', tealD: '17594d',
  slate: '3a4b58', blue: '2e5675', blueD: '1c3b52', blueL: '4d7893', rose: 'd98c7a',
  brown: '6b4522', brownD: '3e2920', wood: '8a5034', woodD: '5d3425', sand: 'd9b884',
  green: '2c6a6e', greenD: '1c4b50', orange: 'b36722', orangeD: '864a15', apron: '4a2d22',
  white: 'f3efe2', grey: 'b8bdb8', greyD: '70777a', skin: 'efb79a', skinD: 'd99475', blush: 'de8e7d',
  lip: '8e2f35', steel: '9aa3a6', sepia: '7a6a55', ochre: 'c48a3e', ochreD: '99622c'
};

// ---------- Frames: one style per office, with a little joke each ----------
const frames = [
  {
    id: 'counter', bg: C.cream,
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 7, W, 7), r('frame', C.red, 0, 0, 7, H),
      r('frame', C.red, W - 7, 0, 7, H), p('frame', 'd7c6a4', 7, 7, W - 7, 7, W - 7, 18),
      p('frame', 'd7c6a4', 7, H - 18, W - 7, H - 18, W - 7, H - 7, 7, H - 7)
    ],
    over: [p('frame', C.ink, 118, 0, 144, 0, 160, 18, 160, 0)]
  },
  {
    id: 'archive', bg: 'cfd8d4',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.tealD, 0, 0, 6, H),
      p('frame', C.pale, 10, 0, 82, 0, 76, 13, 10, 13), o('frame', C.ink, 138, 14, 4, 4),
      r('frame', 'b0bcb6', 14, 176, W - 28, 2)
    ],
    over: [r('frame', C.ink, W - 8, 0, 8, H)]
  },
  {
    id: 'lantern', bg: 'f2d9a8',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 6, W, 6),
      p('frame', C.red, 0, 12, 20, 12, 40, 25, 60, 12, 80, 25, 100, 12, 120, 25, 140, 12, 160, 25, 160, 0, 0, 0),
      r('frame', C.cream, 0, 25, W, 4), r('frame', C.ochre, 8, H - 18, W - 16, 4)
    ],
    over: []
  },
  {
    id: 'iron', bg: 'd6c7ad',
    back: [
      r('frame', C.dim, 0, 0, W, 12), r('frame', C.dim, 0, H - 10, W, 10),
      o('frame', C.ink, 10, 6, 2.4, 2.4), o('frame', C.ink, 36, 6, 2.4, 2.4), o('frame', C.ink, 124, 6, 2.4, 2.4), o('frame', C.ink, 150, 6, 2.4, 2.4),
      o('frame', C.ink, 10, 185, 2.4, 2.4), o('frame', C.ink, 150, 185, 2.4, 2.4),
      p('frame', C.red, 0, 146, 10, 160, 0, 174)
    ],
    over: [r('frame', C.dim, 0, 0, 5, H), r('frame', C.dim, W - 5, 0, 5, H)]
  },
  {
    id: 'director', bg: C.cream,
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.gold, 0, 0, 5, H), r('frame', C.gold, W - 5, 0, 5, H),
      o('frame', C.gold, 14, 16, 12, 12), o('frame', C.red, 14, 16, 4, 4), o('frame', C.gold, W - 14, 16, 12, 12), o('frame', C.red, W - 14, 16, 4, 4),
      p('frame', C.red, 0, 168, W, 152, W, 170, 0, 186)
    ],
    over: [p('frame', C.gold, 0, 0, 26, 0, 0, 26), p('frame', C.gold, W, 0, W - 26, 0, W, 26)]
  },
  {
    id: 'tram', bg: 'c9d8dd',
    back: [
      r('frame', C.blueD, 0, 0, W, 4), r('frame', C.blueD, 0, H - 6, W, 6), r('frame', C.gold, 0, 14, W, 2),
      o('frame', C.cream, 6, 34, 2, 2), o('frame', C.cream, 6, 90, 2, 2), o('frame', C.cream, 6, 146, 2, 2),
      o('frame', C.cream, W - 6, 34, 2, 2), o('frame', C.cream, W - 6, 90, 2, 2), o('frame', C.cream, W - 6, 146, 2, 2)
    ],
    over: [r('frame', C.blueD, 0, 10, 5, H - 10), r('frame', C.blueD, W - 5, 10, 5, H - 10)]
  },
  {
    id: 'broadcast', bg: 'd8b784',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 6, W, 6), r('frame', C.woodD, 0, 0, 6, H), r('frame', C.woodD, W - 6, 0, 6, H),
      p('frame', C.woodD, 14, 14, 26, 14, 22, 20, 12, 20), p('frame', C.woodD, W - 14, 14, W - 26, 14, W - 22, 20, W - 12, 20),
      o('frame', C.ink, 22, H - 18, 3, 3), o('frame', C.ink, W - 22, H - 18, 3, 3)
    ],
    over: []
  },
  {
    id: 'badge-clerk', bg: 'dce3e4',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.blue, 0, 0, W, 22),
      o('frame', C.cream, 22, 11, 3, 3), r('frame', C.ink, 0, 22, W, 2), r('frame', C.blue, 0, 170, W, 12)
    ],
    over: []
  },
  {
    id: 'badge-commissioner', bg: 'd7e0d9',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.greenD, 0, 0, W, 22),
      o('frame', C.cream, 22, 11, 3, 3), r('frame', C.gold, 0, 22, W, 3), r('frame', C.greenD, 0, 170, W, 12), r('frame', C.gold, 0, 170, W, 2)
    ],
    over: []
  },
  {
    id: 'badge-director', bg: 'efe4c9',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.redD, 0, 0, W, 22),
      o('frame', C.gold, 22, 11, 3, 3), r('frame', C.gold, 0, 22, W, 4), r('frame', C.redD, 0, 168, W, 14), r('frame', C.gold, 0, 168, W, 2)
    ],
    over: [p('frame', C.gold, 0, 0, 22, 0, 0, 22), p('frame', C.gold, W, 0, W - 22, 0, W, 22)]
  },
  {
    id: 'complaint-porter', bg: 'd4ddd8',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.tealD, 0, 0, 5, H),
      o('frame', C.cream, 7, 26, 2, 2), o('frame', C.cream, 7, 78, 2, 2), o('frame', C.cream, 7, 130, 2, 2), o('frame', C.cream, 7, 176, 2, 2)
    ],
    over: [r('frame', C.ink, W - 4, 0, 4, H)]
  },
  {
    id: 'complaint-conductor', bg: 'efe0c4',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.ochre, 0, 0, 5, H),
      o('frame', C.cream, 7, 26, 2, 2), o('frame', C.cream, 7, 78, 2, 2), o('frame', C.cream, 7, 130, 2, 2), o('frame', C.cream, 7, 176, 2, 2)
    ],
    over: [r('frame', C.ink, W - 4, 0, 4, H)]
  },
  {
    id: 'complaint-reader', bg: 'e2e8d4',
    back: [
      r('frame', C.ink, 0, 0, W, 4), r('frame', C.ink, 0, H - 5, W, 5), r('frame', C.greenD, 0, 0, 5, H),
      o('frame', C.cream, 7, 26, 2, 2), o('frame', C.cream, 7, 78, 2, 2), o('frame', C.cream, 7, 130, 2, 2), o('frame', C.cream, 7, 176, 2, 2)
    ],
    over: [r('frame', C.ink, W - 4, 0, 4, H)]
  }
];

// D108 round two: skin/hair/cloth reference colours sampled from the approved D54 phone close-ups
// (docs/media/d54-<name>-mood.png, bottom-left 240x288 render). See docs/reviews/D108-PORTRAITS.md.
const REF = {
  malk:  { skinBase: 'ffb575', skinShade: 'c9875e', hairBase: 'd5d5c5', hairShade: '99b3ac', coatBase: '305c6f', coatShade: '163248' },
  vale:  { skinBase: 'd06e45', skinShade: 'b45b39', hairBase: '211f2f', hairShade: '1c1c2d', coatBase: 'e22d34', coatShade: '8b1c27' },
  sable: { skinBase: 'ffc489', skinShade: 'cd9b70', hairBase: 'cad0c9', hairShade: 'b4ccc6', coatBase: '953645', coatShade: '7d3344' },
  ilk:   { skinBase: 'ffe29d', skinShade: 'daa876', hairBase: '221c2b', hairShade: '211b2a', coatBase: '318685', coatShade: '30637c' },
  voss:  { skinBase: 'd0744d', skinShade: 'c1734d', hairBase: 'b15f2a', hairShade: '995c2d', coatBase: 'a82637', coatShade: '862331' },
  quen:  { skinBase: 'ffd497', skinShade: 'dca87a', hairBase: '241f2e', hairShade: '231e2d', coatBase: '34718d', coatShade: '2b4761' },
  avra:  { skinBase: 'ffe29c', skinShade: 'd4a072', hairBase: '604a4c', hairShade: '494249', coatBase: '986d32', coatShade: '8d632d' },
  veil:  { skinBase: 'ffd392', skinShade: 'e59f6f', hairBase: '221d2c', hairShade: '26243a', coatBase: 'efebd9', coatShade: 'bcaa95' },
  esch:  { skinBase: 'e68053', skinShade: 'a4704f', hairBase: '664949', hairShade: '5c4749', coatBase: 'c26121', coatShade: 'aa551c' }
};

// Neck trapezoid: starts up inside the head, ends down inside the collar. Drawn before the collar
// and before the head so the chin covers the top and the collar covers the bottom (no floating oval).
const neckPoly = (shade, top, bottom, wTop = 22, wBot = 32) =>
  p('body', shade, 80 - wTop / 2, top, 80 + wTop / 2, top, 80 + wBot / 2, bottom, 80 - wBot / 2, bottom);

// ---------- Face parts shared by many people (returned already tagged with part) ----------
function eyeOpen(cx, cy, rx, ry, white, iris, lookX = 0, lookY = 0, pr = 3.2) {
  return [
    o('eyes', white, cx, cy, rx, ry),
    o('eyes', iris, cx + lookX, cy + lookY, pr, pr),
    o('eyes', C.ink, cx + lookX, cy + lookY, pr * .45, pr * .45)
  ];
}
function eyeShut(cx, cy, w, color = C.ink) {
  return [p('eyes', color, cx - w, cy, cx - w * .4, cy + 2.2, cx + w * .4, cy + 2.2, cx + w, cy, cx + w * .4, cy - 1.2, cx - w * .4, cy - 1.2)];
}
function eyeArcUp(cx, cy, w, color = C.ink) {
  return [p('eyes', color, cx - w, cy + 2, cx - w * .45, cy - 2.4, cx, cy - 3.4, cx + w * .45, cy - 2.4, cx + w, cy + 2, cx + w * .4, cy - .6, cx, cy - 1.5, cx - w * .4, cy - .6)];
}
function browBar(part, cx, cy, w, t, tilt, color) {
  // A thick crooked eyebrow bar centred at cx,cy; tilt positive raises the right end.
  const hw = w / 2, th = t / 2, lift = Math.tan(tilt * Math.PI / 180) * hw;
  return p(part, color, cx - hw, cy - th + lift, cx + hw, cy - th - lift, cx + hw + 1, cy + th - lift, cx - hw - 1, cy + th + lift);
}
function mouthLine(cx, cy, w, t, curve, color) {
  // A crooked cut line: curve positive lifts the corners, negative drops them.
  const hw = w / 2;
  return p('mouth', color, cx - hw, cy - curve, cx, cy - t - curve * .2, cx + hw, cy - curve, cx + hw - .8, cy + t - curve, cx, cy + t - curve * .2, cx - hw + .8, cy + t - curve);
}
function mouthSmile(cx, cy, w, h, lip, inside, teeth) {
  const hw = w / 2;
  return [
    p('mouth', lip, cx - hw, cy - h * .25, cx - hw * .55, cy - h * .05, cx, cy + h * .18, cx + hw * .55, cy - h * .05, cx + hw, cy - h * .25, cx + hw * .72, cy + h * .78, cx, cy + h, cx - hw * .72, cy + h * .78),
    p('mouth', inside, cx - hw * .72, cy + h * .06, cx, cy + h * .22, cx + hw * .72, cy + h * .06, cx + hw * .56, cy + h * .66, cx, cy + h * .8, cx - hw * .56, cy + h * .66),
    p('mouth', teeth, cx - hw * .6, cy + h * .05, cx, cy + h * .19, cx + hw * .6, cy + h * .05, cx + hw * .48, cy + h * .33, cx, cy + h * .4, cx - hw * .48, cy + h * .33)
  ];
}
function mouthO(cx, cy, rx, ry, lip, inside) {
  return [o('mouth', lip, cx, cy, rx, ry), o('mouth', inside, cx, cy + ry * .16, rx * .64, ry * .62)];
}
function mouthFrown(cx, cy, w, t, lip) {
  const hw = w / 2;
  return [p('mouth', lip, cx - hw, cy + 4, cx - hw * .5, cy + 1.4, cx, cy, cx + hw * .5, cy + 1.4, cx + hw, cy + 4, cx + hw * .5, cy + 3.2, cx, cy + 2.2, cx - hw * .5, cy + 3.2)];
}
function blob(part, c, cx, cy, rx, ry, n = 9, wob = .08, phase = 0) {
  const pts = [];
  for (let i = 0; i < n; i++) {
    const a = phase + i / n * Math.PI * 2, m = 1 + Math.sin(i * 2.3 + phase * 3) * wob;
    pts.push(cx + Math.cos(a) * rx * m, cy + Math.sin(a) * ry * m);
  }
  return p(part, c, ...pts);
}
const flat = (...lists) => [].concat(...lists);
const finishMood = ops => ops.filter(Boolean);
const moodMapFull = () => MOODS.map(m => ({ from: m, to: m }));
const allMoods = build => MOODS.map(m => ({ mood: m, shapes: finishMood(build(m)) }));

const portraits = [];

// =====================================================================
// 1. OREN MALK — the nervous records clerk. Giant spectacles, white tufts, blue coat, cup.
// =====================================================================
portraits.push({
  id: 'malk', name: 'Oren Malk', kind: 'cast', office: 'Records counter', frame: 'counter', habit: 'cup',
  joke: [r('joke', C.ink, 48, 176, 64, 11), tx('joke', C.cream, 'O. MALK', 50, 177, 60, 9, 8, true)],
  moods: allMoods(m => {
    const cupDy = { Neutral: 0, Smug: -1, Delighted: -3, Alarmed: 3, Sulking: 2, Suspicious: -1, Exhausted: 4 }[m];
    const look = { Neutral: [0, 0], Smug: [2, -1], Delighted: [0, -1], Alarmed: [-2, 0], Sulking: [-2, 2], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
    const browLift = { Neutral: 0, Smug: -2, Delighted: -3, Alarmed: -4, Sulking: 1, Suspicious: 1, Exhausted: 2 }[m];
    const brows = [
      browBar('brows', 60, 57 + browLift, 20, 5, m === 'Suspicious' ? -14 : m === 'Alarmed' ? 10 : -5, '4a3830'),
      browBar('brows', 100, 57 + browLift - (m === 'Suspicious' ? 3 : 0), 20, 5, m === 'Suspicious' ? 12 : m === 'Alarmed' ? -10 : 5, '4a3830')
    ];
    let eyes;
    if (m === 'Delighted') eyes = [
      o('eyes', C.ink, 61, 77, 16, 17), o('eyes', C.cream, 61, 79, 12.5, 12),
      o('eyes', C.ink, 99, 77, 16, 17), o('eyes', C.cream, 99, 79, 12.5, 12),
      p('eyes', C.ink, 52, 79, 61, 73, 70, 79, 61, 82), p('eyes', C.ink, 90, 79, 99, 73, 108, 79, 99, 82),
      p('eyes', C.ink, 76, 74, 84, 74, 84, 77, 76, 77)
    ]; else eyes = [
      o('eyes', C.ink, 61, 78, 16.5, 17.5), o('eyes', C.cream, 61, 78, 13, 14),
      o('eyes', C.ink, 99, 78, 16.5, 17.5), o('eyes', C.cream, 99, 78, 13, 14),
      o('eyes', C.ink, 61 + look[0], 78 + look[1], 3.6, 3.8), o('eyes', C.ink, 99 + look[0], 78 + look[1], 3.6, 3.8),
      p('eyes', C.ink, 76, 75, 84, 75, 84, 78, 76, 78)
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 104, 16, 8, '7a3e3c', '3a1d1c', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 105, 5.5, 6, '7a3e3c', '2d1514');
    else if (m === 'Sulking') mouth = mouthFrown(80, 104, 14, 3, '6d3634');
    else if (m === 'Smug') mouth = [p('mouth', '7a3e3c', 72, 103, 82, 105, 90, 102, 88, 106, 80, 108, 71, 105)];
    else if (m === 'Exhausted') mouth = [p('mouth', '6d3634', 72, 105, 79, 104, 88, 105, 88, 108, 79, 107, 72, 108), o('mouth', '3a1d1c', 80, 107, 3.5, 2)];
    else mouth = [mouthLine(80, 104, 14, 2.2, m === 'Suspicious' ? -3 : 0, '6d3634')];
    const prop = moveOps([
      o('prop', 'd7cdb5', 130, 166, 13, 3.4),
      p('prop', C.cream, 118, 139, 141, 139, 137, 156, 122, 156),
      o('prop', '5d3522', 129.5, 140, 10, 2.6),
      p('prop', C.cream, 140, 145, 148, 143, 149, 149, 141, 153),
      p('prop', 'e7a985', 111, 151, 121, 154, 118, 165, 108, 163),
      p('prop', C.cream, 104, 154, 114, 150, 121, 163, 108, 169)
    ], 0, cupDy);
    if (m === 'Delighted' || m === 'Neutral') prop.push(p('prop', 'cfc7b4', 129, 129, 132, 133, 126, 134));
    return [
      p('back', C.ink, 22, 190, 20, 153, 34, 131, 52, 122, 80, 135, 107, 122, 125, 131, 140, 152, 143, 190),
      p('body', REF.malk.coatBase, 18, 190, 18, 154, 30, 132, 48, 121, 70, 132, 85, 138, 100, 132, 116, 121, 130, 132, 141, 153, 142, 190),
      p('body', REF.malk.coatShade, 18, 190, 18, 154, 30, 132, 45, 137, 40, 161, 37, 190),
      p('body', REF.malk.coatShade, 142, 190, 141, 153, 130, 132, 115, 137, 121, 160, 124, 190),
      neckPoly(REF.malk.skinShade, 94, 142, 20, 32),
      p('body', C.cream, 64, 132, 94, 132, 90, 176, 74, 176),
      p('body', '3c6072', 58, 125, 70, 133, 71, 156, 60, 143),
      p('body', '3c6072', 106, 125, 94, 133, 93, 156, 104, 143),
      p('body', C.red, 63, 134, 74, 139, 62, 147), p('body', C.red, 96, 134, 86, 139, 98, 147), o('body', '8f1d17', 80, 140, 4, 4),
      o('body', C.gold, 88, 163, 2.4, 2.4),
      o('head', REF.malk.skinBase, 80, 76, 28, 31), o('head', REF.malk.skinBase, 51, 81, 6, 9), o('head', REF.malk.skinBase, 109, 81, 6, 9),
      o('head', REF.malk.hairBase, 80, 46, 31, 18), o('head', REF.malk.hairShade, 51, 62, 9, 14), o('head', REF.malk.hairShade, 109, 62, 9, 14),
      p('head', 'e2e4de', 58, 37, 67, 17, 74, 38), p('head', 'e2e4de', 84, 35, 94, 15, 98, 40), p('head', 'e2e4de', 69, 34, 80, 24, 87, 40),
      p('head', '4a3830', 66, 48, 77, 43, 83, 47, 72, 52), p('head', '4a3830', 88, 47, 96, 44, 103, 50, 94, 51),
      o('head', 'd97a6c', 80, 88, 7, 6), o('head', 'f3c4b3', 78, 86, 2.5, 2),
      ...eyes, ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 2. IRENA VALE — sharp shoulder fins, black bun, winged eyes, gold, pen.
// =====================================================================
function valeEyes(m) {
  const look = { Neutral: [1, 0], Smug: [3, -1], Delighted: [0, 0], Alarmed: [-2, 0], Sulking: [-3, 1], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  const wing = [
    p('eyes', C.ink, 44, 73, 59, 72, 66, 79, 54, 80),
    p('eyes', C.ink, 116, 73, 101, 72, 94, 79, 106, 80)
  ];
  if (m === 'Delighted') return [
    ...wing,
    p('eyes', C.ink, 53, 80, 60, 76, 68, 80, 60, 82),
    p('eyes', C.ink, 92, 80, 100, 76, 107, 80, 100, 82)
  ];
  if (m === 'Smug' || m === 'Suspicious' || m === 'Exhausted') {
    const h = m === 'Exhausted' ? 2.3 : 2.9;
    return [
      ...wing,
      p('eyes', C.cream, 52, 78, 58, 74, 68, 78, 67, 78 + h, 55, 78 + h),
      p('eyes', C.cream, 92, 78, 102, 74, 108, 78, 105, 78 + h, 93, 78 + h),
      o('eyes', '2b1c16', 60 + look[0], 76.5 + look[1], 2.8, 2.4), o('eyes', '2b1c16', 100 + look[0], 76.5 + look[1], 2.8, 2.4)
    ];
  }
  const ry = m === 'Alarmed' ? 7.4 : 6.2;
  return [
    ...wing,
    o('eyes', C.cream, 60, 79, 9, ry), o('eyes', C.cream, 100, 79, 9, ry),
    o('eyes', '2b1c16', 60 + look[0], 79 + look[1], m === 'Alarmed' ? 2.8 : 3.2, m === 'Alarmed' ? 2.8 : 3.4),
    o('eyes', '2b1c16', 100 + look[0], 79 + look[1], m === 'Alarmed' ? 2.8 : 3.2, m === 'Alarmed' ? 2.8 : 3.4)
  ];
}
portraits.push({
  id: 'vale', name: 'Irena Vale', kind: 'cast', office: 'Records counter', frame: 'counter', habit: 'pen',
  joke: [r('joke', C.ink, 46, 176, 68, 11), tx('joke', C.gold, 'I. VALE', 48, 177, 64, 9, 8, true)],
  moods: allMoods(m => {
    const penRot = { Neutral: 0, Smug: 4, Delighted: -4, Alarmed: 5, Sulking: -6, Suspicious: 5, Exhausted: 6 }[m];
    const brows = [
      browBar('brows', 61, 68 - (m === 'Alarmed' ? 3 : m === 'Exhausted' ? 2 : 0), 21, 4.8, m === 'Suspicious' ? -20 : m === 'Sulking' ? 6 : -12, '18161d'),
      browBar('brows', 99, 68 - (m === 'Smug' ? 4 : m === 'Alarmed' ? 3 : m === 'Exhausted' ? 2 : 0), 21, 4.8, m === 'Suspicious' ? 20 : m === 'Sulking' ? -6 : 12, '18161d')
    ];
    let mouth;
    const lip = C.lip, dark = '57171d';
    if (m === 'Delighted') mouth = mouthSmile(80, 102, 17, 7.5, lip, dark, C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 104, 5, 6, lip, dark);
    else if (m === 'Sulking') mouth = mouthFrown(80, 103, 14, 3.5, lip);
    else if (m === 'Smug') mouth = [p('mouth', lip, 71, 102, 81, 104, 90, 99, 89, 104, 81, 107, 72, 105)];
    else if (m === 'Suspicious') mouth = [p('mouth', lip, 72, 103, 80, 102, 88, 105, 87, 108, 79, 105, 73, 106)];
    else if (m === 'Exhausted') mouth = [p('mouth', lip, 73, 105, 80, 104, 87, 105, 87, 108, 80, 107, 73, 108)];
    else mouth = [p('mouth', lip, 72, 103, 80, 102, 88, 103, 88, 106, 80, 105, 72, 106)];
    const pen = rotPts([124, 149, 154, 108, 158, 111, 128, 153], 141, 129, penRot);
    const nib = rotPts([122, 151, 128, 151, 119, 163], 141, 129, penRot);
    const prop = [
      p('prop', '18161d', ...pen),
      p('prop', C.gold, ...nib),
      p('prop', C.gold, ...rotPts([136, 132, 143, 136, 140, 140, 133, 137], 141, 129, penRot)),
      o('prop', '1e1b22', 119, 157, 8, 7),
      p('prop', C.gold, 112, 157, 126, 159, 124, 164, 113, 162)
    ];
    return [
      p('back', C.ink, 9, 129, 46, 116, 80, 130, 114, 115, 152, 127, 136, 154, 134, 190, 26, 190, 24, 151),
      p('body', REF.vale.coatBase, 11, 127, 44, 111, 80, 126, 116, 111, 149, 127, 134, 152, 128, 190, 32, 190, 26, 152),
      p('body', 'ec425b', 8, 127, 42, 108, 52, 127, 29, 143),
      p('body', 'ec425b', 152, 127, 118, 108, 108, 127, 131, 143),
      p('body', REF.vale.coatShade, 26, 152, 43, 136, 50, 190, 32, 190),
      p('body', REF.vale.coatShade, 134, 152, 117, 136, 110, 190, 128, 190),
      neckPoly(REF.vale.skinShade, 98, 136, 16, 24),
      p('body', 'ffe7bb', 62, 110, 98, 110, 102, 128, 58, 128),
      p('body', '363a54', 62, 111, 72, 127, 80, 143, 61, 135),
      p('body', '363a54', 98, 111, 88, 127, 80, 143, 99, 135),
      p('body', C.cream, 72, 126, 88, 126, 85, 147, 80, 154, 75, 147),
      p('body', '211f2f', 76, 122, 84, 122, 83, 147, 80, 153, 77, 147),
      p('body', C.gold, 61, 118, 78, 143, 82, 147, 74, 147, 60, 132, 58, 120),
      p('body', C.gold, 99, 118, 82, 143, 78, 147, 86, 147, 100, 132, 102, 120),
      p('body', C.gold, 44, 130, 44, 139, 48, 139, 48, 132, 50, 132, 50, 139, 54, 139, 54, 132, 56, 132, 56, 139, 60, 139, 60, 130),
      p('body', '27232e', 28, 163, 132, 163, 126, 190, 34, 190),
      p('body', C.ink, 34, 165, 126, 165, 126, 172, 34, 172),
      o('body', C.gold, 80, 168.5, 4.8, 4.8),
      o('head', REF.vale.skinBase, 80, 79, 22, 32), o('head', REF.vale.skinBase, 57, 86, 4.5, 7), o('head', REF.vale.skinBase, 103, 86, 4.5, 7),
      p('head', REF.vale.hairShade, 52, 58, 62, 55, 61, 84, 53, 80), p('head', REF.vale.hairShade, 98, 56, 108, 58, 109, 80, 101, 84),
      p('head', REF.vale.hairBase, 42, 56, 48, 44, 62, 35, 82, 31, 103, 33, 118, 41, 124, 52, 120, 62, 106, 58, 84, 55, 62, 58, 48, 62),
      p('head', '3e3a50', 56, 46, 72, 36, 94, 34, 112, 40, 110, 45, 94, 39, 74, 41, 58, 50),
      p('head', C.gold, 104, 32, 107, 35, 123, 19, 120, 17), p('head', C.gold, 117, 14, 127, 16, 123, 25),
      p('head', C.gold, 54, 92, 60, 99, 54, 108, 48, 99), p('head', C.gold, 106, 92, 112, 99, 106, 108, 100, 99),
      o('head', REF.vale.skinShade, 80, 91, 2.4, 5),
      ...valeEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 3. DIRECTOR SABLE — a tiny head in a mountain of coat, medals, sash, biscuit.
// =====================================================================
portraits.push({
  id: 'sable', name: 'Director Sable', kind: 'cast', office: "Director's office", frame: 'director', habit: 'biscuit',
  joke: [r('joke', C.red, 38, 176, 84, 12), tx('joke', C.cream, 'THE CHAIR', 40, 178, 80, 9, 8, true)],
  moods: allMoods(m => {
    const lift = { Neutral: 0, Smug: -4, Delighted: -8, Alarmed: 3, Sulking: 4, Suspicious: -2, Exhausted: 5 }[m];
    const eyes = m === 'Delighted' ? [
      p('eyes', C.ink, 64, 66, 69, 61, 75, 67, 69, 68), p('eyes', C.ink, 85, 67, 91, 61, 96, 66, 91, 68)
    ] : m === 'Alarmed' ? [
      o('eyes', C.cream, 70, 64, 5.5, 6.5), o('eyes', C.cream, 90, 64, 5.5, 6.5), o('eyes', C.ink, 70, 65, 2, 2.4), o('eyes', C.ink, 90, 65, 2, 2.4),
      p('eyes', C.ink, 58, 59, 67, 56, 67, 59, 59, 62), p('eyes', C.ink, 102, 59, 93, 56, 93, 59, 101, 62)
    ] : (m === 'Sulking' || m === 'Exhausted') ? [
      p('eyes', C.ink, 63, 64, 68, 67, 76, 66, 69, 62), p('eyes', C.ink, 84, 66, 92, 67, 97, 64, 91, 62),
      o('eyes', C.ink, 70, 67, 1.6, 1.4), o('eyes', C.ink, 90, 67, 1.6, 1.4)
    ] : [
      o('eyes', C.cream, 70, 64, 5.5, 4.6), o('eyes', C.cream, 90, 64, 5.5, 4.6),
      o('eyes', '3c5564', 70 + (m === 'Smug' ? 2 : m === 'Suspicious' ? -2 : 0), 65 - (m === 'Smug' ? 1 : 0), 2.4, 2.6),
      o('eyes', '3c5564', 90 + (m === 'Smug' ? 2 : m === 'Suspicious' ? -2 : 0), 65 - (m === 'Smug' ? 1 : 0), 2.4, 2.6),
      p('eyes', C.ink, 62, 59, 77, 56, 77, 58, 63, 61), p('eyes', C.ink, 98, 59, 83, 56, 83, 58, 97, 61)
    ];
    const brows = [
      browBar('brows', 70, 54, 18, 4.5, m === 'Suspicious' ? 14 : m === 'Sulking' ? -17 : 3, 'b9bcb6'),
      browBar('brows', 90, 54, 18, 4.5, m === 'Suspicious' ? -16 : m === 'Sulking' ? 17 : -3, 'b9bcb6')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 86, 17, 8, '8b3f43', '4a2024', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 88, 4.5, 5.5, '8b3f43', '4a2024');
    else if (m === 'Sulking') mouth = mouthFrown(80, 86, 16, 3.5, '8b3f43');
    else if (m === 'Smug') mouth = [p('mouth', '8b3f43', 72, 85, 81, 87, 90, 82, 89, 86, 81, 90, 72, 88)];
    else if (m === 'Suspicious') mouth = [p('mouth', '8b3f43', 72, 86, 80, 85, 88, 88, 87, 91, 79, 88, 73, 89)];
    else if (m === 'Exhausted') mouth = [o('mouth', '8b3f43', 80, 88, 6, 3.5), o('mouth', '4a2024', 80, 88.5, 3.5, 1.8)];
    else mouth = [p('mouth', '8b3f43', 73, 86, 80, 85, 87, 86, 87, 89, 80, 88, 73, 89)];
    const biscuit = [
      o('prop', C.goldD, 128, 149 + lift, 13, 12), o('prop', C.gold, 128, 148 + lift, 10.5, 9.5),
      o('prop', '8a5525', 123, 147 + lift, 1.8, 1.8),
      p('prop', C.cream, 111, 153 + lift, 121, 148 + lift, 131, 153 + lift, 122, 160 + lift)
    ];
    if (m === 'Smug' || m === 'Delighted') biscuit.push(p('prop', C.cream, 137, 141 + lift, 143, 146 + lift, 136, 148 + lift));
    return [
      p('back', C.ink, 12, 190, 14, 150, 26, 118, 42, 106, 80, 116, 118, 106, 134, 118, 146, 150, 148, 190),
      p('body', REF.sable.coatBase, 14, 190, 14, 150, 26, 118, 42, 105, 80, 114, 118, 105, 134, 118, 146, 150, 146, 190),
      p('body', REF.sable.coatShade, 14, 190, 14, 150, 26, 118, 42, 105, 51, 121, 36, 160, 34, 190),
      p('body', REF.sable.coatShade, 146, 190, 146, 150, 134, 118, 118, 105, 109, 121, 124, 160, 126, 190),
      o('body', 'a84050', 32, 119, 23, 17), o('body', 'a84050', 128, 119, 23, 17),
      p('body', C.gold, 19, 121, 49, 111, 53, 120, 25, 132), p('body', C.gold, 141, 121, 111, 111, 107, 120, 135, 132),
      p('body', C.gold, 23, 132, 41, 132, 36, 141, 33, 136, 30, 142, 27, 136),
      p('body', C.gold, 137, 132, 119, 132, 124, 141, 127, 136, 130, 142, 133, 136),
      p('body', 'c4291c', 38, 112, 58, 120, 124, 184, 105, 190, 36, 124),
      p('body', C.gold, 103, 172, 122, 180, 120, 188, 101, 180), p('body', C.cream, 109, 178, 116, 181, 114, 186, 107, 183),
      r('body', C.ink, 18, 186, 124, 4),
      neckPoly(REF.sable.skinShade, 84, 121, 20, 30),
      p('body', C.cream, 62, 101, 80, 111, 98, 101, 96, 114, 80, 122, 64, 114),
      p('body', C.red, 70, 112, 80, 118, 90, 112, 80, 107),
      r('body', C.gold, 52, 127, 20, 11),
      p('body', C.cream, 53, 136, 69, 136, 71, 143, 68, 146, 64, 142, 61, 146, 57, 142, 54, 146, 51, 143),
      o('head', REF.sable.skinBase, 80, 70, 21, 23), o('head', REF.sable.skinBase, 59, 74, 4, 6), o('head', REF.sable.skinBase, 101, 74, 4, 6),
      blob('head', REF.sable.hairBase, 80, 49, 29, 16, 9, .09), o('head', 'e8e8d8', 75, 41, 13, 9), o('head', 'e8e8d8', 91, 43, 12, 8),
      o('head', REF.sable.hairShade, 56, 61, 8, 12), o('head', REF.sable.hairShade, 104, 60, 8, 12),
      o('head', C.blush, 66, 78, 5, 4), o('head', C.blush, 94, 78, 5, 4),
      o('head', REF.sable.skinShade, 80, 77, 3.5, 4),
      p('mouth', REF.sable.hairBase, 67, 84, 74, 79.5, 80, 81.5, 86, 79.5, 93, 84, 89.5, 86.5, 82, 83.5, 80, 85, 78, 83.5, 70.5, 86.5), ...eyes, ...brows, ...mouth, ...biscuit
    ];
  })
});

// =====================================================================
// 4. SERA ILK — sideways visor, sharp measuring eyes, long gold rule.
// =====================================================================
function ilkEyes(m) {
  const look = { Neutral: [-2, 0], Smug: [-3, -1], Delighted: [0, 0], Alarmed: [-3, 0], Sulking: [-1, 2], Suspicious: [-3, 0], Exhausted: [0, 2] }[m];
  if (m === 'Delighted') return [p('eyes', C.ink, 58, 76, 65, 72, 75, 77, 65, 79), p('eyes', C.ink, 87, 77, 97, 72, 103, 76, 97, 79)];
  if (m === 'Alarmed') return [
    o('eyes', C.cream, 68, 76, 8, 8.5), o('eyes', C.cream, 94, 76, 8, 8.5),
    o('eyes', '232d2a', 65, 77, 2.6, 2.8), o('eyes', '232d2a', 91, 77, 2.6, 2.8),
    p('eyes', C.ink, 57, 68, 76, 66, 76, 68, 58, 70), p('eyes', C.ink, 105, 68, 86, 66, 86, 68, 104, 70)
  ];
  const h = (m === 'Smug' || m === 'Suspicious' || m === 'Exhausted') ? 3.7 : 5.2;
  return [
    p('eyes', C.cream, 58, 76, 65, 71.5, 76, 76, 75, 76 + h, 61, 76 + h),
    p('eyes', C.cream, 86, 76, 97, 71.5, 103, 76, 100, 76 + h, 87, 76 + h),
    o('eyes', '232d2a', 68 + look[0], 75 + h * .42 + look[1], 3.1, 3),
    o('eyes', '232d2a', 94 + look[0], 75 + h * .42 + look[1], 3.1, 3),
    p('eyes', C.ink, 56, 73, 64, 70, 77, 75, 62, 76), p('eyes', C.ink, 106, 73, 98, 70, 85, 75, 100, 76)
  ];
}
portraits.push({
  id: 'ilk', name: 'Sera Ilk', kind: 'cast', office: 'Archive press', frame: 'archive', habit: 'rule',
  joke: [r('joke', C.red, 22, 176, 74, 12), tx('joke', C.cream, 'S. ILK / PROOF', 24, 178, 70, 9, 7, true), o('joke', C.gold, 123, 181, 5, 5)],
  moods: allMoods(m => {
    const ruleRot = { Neutral: -5, Smug: -8, Delighted: 0, Alarmed: -10, Sulking: 4, Suspicious: -9, Exhausted: 7 }[m];
    const ruleDy = { Neutral: 0, Smug: -2, Delighted: -4, Alarmed: 2, Sulking: 4, Suspicious: -2, Exhausted: 5 }[m];
    const brows = [
      browBar('brows', 68, 65 - (m === 'Alarmed' ? 3 : 0), 20, 3.6, m === 'Suspicious' ? 18 : m === 'Sulking' ? -18 : 8, '1b1b24'),
      browBar('brows', 94, 64 - (m === 'Smug' ? 4 : m === 'Alarmed' ? 3 : 0), 19, 3.6, m === 'Suspicious' ? -14 : m === 'Sulking' ? 17 : -7, '1b1b24')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 100, 16, 7, '8d3d3d', '431c1d', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 101, 4.5, 5.5, '8d3d3d', '431c1d');
    else if (m === 'Sulking') mouth = mouthFrown(80, 100, 13, 3, '7e3536');
    else if (m === 'Smug') mouth = [p('mouth', '7e3536', 72, 100, 82, 101, 89, 97, 88, 101, 81, 104, 72, 103)];
    else if (m === 'Suspicious') mouth = [p('mouth', '7e3536', 72, 100, 80, 99, 87, 102, 86, 105, 79, 102, 73, 103)];
    else if (m === 'Exhausted') mouth = [p('mouth', '7e3536', 73, 102, 80, 101, 87, 102, 87, 105, 80, 104, 73, 105)];
    else mouth = [mouthLine(80, 101, 13, 2, 0, '7e3536')];
    const baseRule = [
      p('prop', 'c88d3e', 111, 38, 120, 38, 134, 156, 124, 158),
      p('prop', 'f2c37a', 111, 38, 115, 38, 128, 156, 124, 158),
      p('prop', C.ink, 115, 60, 122, 60, 123, 64, 116, 64),
      p('prop', C.ink, 118, 92, 125, 92, 126, 96, 119, 96),
      p('prop', C.ink, 120, 124, 127, 124, 128, 128, 121, 128),
      p('prop', 'e7b18c', 120, 148, 133, 148, 136, 164, 122, 162),
      p('prop', C.cream, 124, 160, 136, 158, 137, 169, 125, 171)
    ];
    const prop = baseRule.map(op => {
      if (op.t === 'poly') return { ...op, p: rotPts(op.p.map((v, i) => v + (i % 2 === 1 ? ruleDy : 0)), 123, 150, ruleRot) };
      return op;
    });
    return [
      p('back', C.ink, 40, 190, 44, 147, 57, 126, 82, 132, 103, 124, 117, 139, 120, 166, 114, 190),
      p('back', C.ink, 58, 35, 80, 27, 106, 35, 108, 57, 58, 56),
      p('body', REF.ilk.coatBase, 42, 190, 46, 147, 58, 125, 82, 132, 103, 123, 116, 139, 118, 166, 112, 190),
      p('body', REF.ilk.coatShade, 42, 190, 46, 147, 58, 125, 68, 139, 60, 168, 56, 190),
      p('body', REF.ilk.coatShade, 112, 190, 118, 166, 116, 139, 103, 123, 94, 140, 102, 166, 104, 190),
      neckPoly(REF.ilk.skinShade, 98, 125, 18, 24),
      p('body', C.cream, 67, 111, 93, 111, 86, 142, 80, 153, 74, 142),
      p('body', REF.ilk.coatShade, 73, 126, 80, 138, 87, 125, 86, 146, 80, 158, 74, 146),
      o('body', C.gold, 91, 152, 1.8, 1.8), o('body', C.gold, 92, 160, 1.8, 1.8), o('body', C.gold, 92, 168, 1.8, 1.8),
      p('head', REF.ilk.skinBase, 80, 72, 102, 62, 101, 86, 88, 103, 80, 108, 71, 103, 60, 86, 58, 62),
      p('head', REF.ilk.skinShade, 56, 80, 62, 78, 62, 88, 57, 89), p('head', REF.ilk.skinShade, 98, 78, 104, 80, 103, 89, 98, 88),
      p('head', REF.ilk.hairBase, 57, 58, 66, 52, 61, 80, 55, 72), p('head', REF.ilk.hairShade, 103, 56, 96, 52, 101, 78, 106, 70),
      p('head', '449588', 56, 54, 61, 34, 82, 27, 103, 34, 106, 53),
      p('head', '1b4f4d', 56, 50, 106, 48, 108, 57, 55, 58),
      p('head', '6d9a97', 86, 54, 132, 57, 138, 64, 94, 65, 60, 58),
      p('head', '5fb4aa', 66, 38, 80, 31, 96, 36, 94, 42, 76, 37, 66, 45),
      o('head', C.gold, 82, 44, 3, 3),
      ...ilkEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 5. NIMA VOSS — the broad kitchen, cream apron, orange bun, raised ladle.
// =====================================================================
function vossEyes(m) {
  if (m === 'Delighted') return [p('eyes', C.ink, 57, 74, 66, 68, 76, 74, 65, 77), p('eyes', C.ink, 84, 74, 94, 68, 103, 74, 94, 77)];
  if (m === 'Alarmed') return [
    o('eyes', C.cream, 67, 74, 8.6, 8.4), o('eyes', C.cream, 93, 74, 8.6, 8.4),
    o('eyes', '3a2418', 67, 75, 2.8, 2.8), o('eyes', '3a2418', 93, 75, 2.8, 2.8),
    p('eyes', C.ink, 55, 64, 77, 62, 77, 64, 56, 66), p('eyes', C.ink, 105, 64, 83, 62, 83, 64, 104, 66)
  ];
  const narrow = m === 'Suspicious' || m === 'Smug' || m === 'Exhausted' || m === 'Sulking';
  const h = m === 'Exhausted' ? 4.2 : narrow ? 5 : 6.4;
  const look = { Neutral: [0, 0], Smug: [3, -1], Delighted: [0, 0], Alarmed: [-2, 0], Sulking: [-2, 2], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  return [
    p('eyes', C.cream, 57, 75, 65, 70, 76, 75, 74, 75 + h, 59, 75 + h),
    p('eyes', C.cream, 84, 75, 95, 70, 103, 75, 101, 75 + h, 86, 75 + h),
    o('eyes', '3a2418', 67 + look[0], 74 + h * .4 + look[1], 3.4, 3.3), o('eyes', '3a2418', 93 + look[0], 74 + h * .4 + look[1], 3.4, 3.3),
    p('eyes', C.ink, 55, 72, 66, 69, 77, 74, 57, 75), p('eyes', C.ink, 105, 72, 94, 69, 83, 74, 103, 75)
  ];
}
portraits.push({
  id: 'voss', name: 'Nima Voss', kind: 'cast', office: 'Lantern Ward kitchen', frame: 'lantern', habit: 'ladle',
  joke: [r('joke', C.ink, 43, 176, 74, 12), tx('joke', C.cream, 'N. VOSS / SOUP', 45, 178, 70, 9, 7, true)],
  moods: allMoods(m => {
    const ladleRot = { Neutral: 0, Smug: -3, Delighted: -5, Alarmed: 4, Sulking: 5, Suspicious: -2, Exhausted: 6 }[m];
    const ladleDy = { Neutral: 0, Smug: -2, Delighted: -5, Alarmed: 2, Sulking: 5, Suspicious: 0, Exhausted: 6 }[m];
    const brows = [
      browBar('brows', 67, 61 + (m === 'Exhausted' ? 2 : 0), 22, 4.5, m === 'Suspicious' ? 15 : m === 'Sulking' ? -16 : m === 'Alarmed' ? -10 : 5, '5a2a10'),
      browBar('brows', 93, 61 + (m === 'Exhausted' ? 2 : 0), 22, 4.5, m === 'Suspicious' ? -14 : m === 'Sulking' ? 16 : m === 'Alarmed' ? 10 : -5, '5a2a10')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 93, 25, 11, '7d342c', '341514', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 95, 6, 6.5, '7d342c', '341514');
    else if (m === 'Sulking') mouth = mouthFrown(80, 94, 21, 4, '7d342c');
    else if (m === 'Smug') mouth = [p('mouth', '7d342c', 67, 93, 80, 95, 95, 89, 94, 96, 80, 100, 68, 97)];
    else if (m === 'Suspicious') mouth = [p('mouth', '7d342c', 68, 93, 80, 92, 93, 96, 91, 100, 80, 96, 69, 98)];
    else if (m === 'Exhausted') mouth = [o('mouth', '7d342c', 80, 96, 8, 4), o('mouth', '341514', 80, 96.5, 4.8, 2.2)];
    else mouth = [p('mouth', '7d342c', 66, 93, 80, 96, 94, 93, 94, 98, 80, 101, 66, 98)];
    const forkParts = [
      p('prop', '925a2f', 122, 177, 131, 177, 139, 70, 131, 68),
      p('prop', 'b07a45', 122, 177, 125, 177, 135, 69, 131, 68),
      o('prop', C.steel, 134, 58, 12, 14), o('prop', 'e4e8e3', 131, 53, 4.5, 6), o('prop', '6f7778', 136, 65, 5, 4)
    ];
    const prop = forkParts.map(op => {
      if (op.t === 'poly') return { ...op, p: rotPts(op.p.map((v, i) => v + (i % 2 === 1 ? ladleDy : 0)), 124, 178, ladleRot) };
      if (op.t === 'oval') return { ...op, x: op.x + Math.sin(ladleRot * Math.PI / 180) * (176 - (op.y + ladleDy)) * -.55, y: op.y + ladleDy };
      return op;
    });
    return [
      p('back', C.ink, 15, 190, 17, 154, 29, 130, 52, 117, 80, 123, 108, 117, 131, 130, 143, 154, 145, 190),
      o('back', C.ink, 80, 34, 18, 13), o('back', C.ink, 80, 66, 32, 32),
      p('body', REF.voss.coatBase, 16, 190, 18, 154, 30, 130, 52, 117, 80, 122, 108, 117, 130, 130, 142, 154, 144, 190),
      p('body', REF.voss.coatShade, 16, 190, 18, 154, 30, 130, 48, 126, 42, 158, 40, 190),
      p('body', REF.voss.coatShade, 144, 190, 142, 154, 130, 130, 112, 126, 118, 158, 120, 190),
      neckPoly(REF.voss.skinShade, 94, 134, 22, 30),
      p('body', 'fcfee1', 48, 120, 112, 120, 118, 190, 42, 190),
      p('body', 'd8ccb0', 52, 122, 58, 132, 54, 190, 42, 190),
      p('body', 'e2d6bc', 56, 122, 52, 138, 48, 122), p('body', 'e2d6bc', 104, 122, 108, 138, 112, 122),
      p('body', 'c9b892', 62, 157, 98, 157, 98, 162, 62, 162), p('body', 'c9b892', 79, 159, 83, 159, 83, 176, 79, 176),
      o('head', REF.voss.skinBase, 80, 76, 29, 29), o('head', REF.voss.skinShade, 52, 79, 5, 7), o('head', REF.voss.skinShade, 108, 79, 5, 7),
      blob('head', REF.voss.hairBase, 80, 49, 29, 14, 9, .08), o('head', REF.voss.hairBase, 80, 32, 15, 11),
      p('head', 'dd823b', 53, 52, 38, 45, 57, 58), p('head', 'dd823b', 107, 52, 122, 45, 103, 58),
      p('head', REF.voss.hairShade, 55, 53, 80, 47, 80, 50, 58, 58), p('head', REF.voss.hairShade, 105, 53, 80, 47, 80, 50, 102, 58),
      p('head', C.cream, 64, 45, 67, 42, 67, 45), p('head', C.cream, 95, 42, 99, 45, 95, 45),
      o('head', 'd48764', 62, 88, 7, 4.5), o('head', 'd48764', 98, 88, 7, 4.5),
      o('head', '8d4a32', 80, 84, 4.5, 4),
      ...vossEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 6. LIO QUEN — narrow split tail, tilted cap, forward eyes, pocket watch.
// =====================================================================
function quenEyes(m) {
  const look = { Neutral: [2, 0], Smug: [3, -1], Delighted: [0, 0], Alarmed: [2, 0], Sulking: [-2, 1], Suspicious: [3, 0], Exhausted: [1, 2] }[m];
  if (m === 'Delighted') return [p('eyes', C.ink, 58, 76, 65, 72, 75, 77, 65, 79), p('eyes', C.ink, 86, 77, 96, 72, 102, 76, 96, 79)];
  if (m === 'Alarmed') return [
    o('eyes', C.cream, 68, 76, 7.6, 8.4), o('eyes', C.cream, 94, 76, 7.6, 8.4),
    o('eyes', '30261e', 70, 78, 2.5, 2.7), o('eyes', '30261e', 96, 78, 2.5, 2.7),
    p('eyes', C.ink, 57, 67, 76, 65, 76, 67, 58, 69), p('eyes', C.ink, 105, 67, 86, 65, 86, 67, 104, 69)
  ];
  const h = (m === 'Smug' || m === 'Suspicious' || m === 'Exhausted' || m === 'Sulking') ? 3.4 : 4.8;
  return [
    p('eyes', C.cream, 59, 76, 66, 71.5, 77, 76, 75, 76 + h, 62, 76 + h),
    p('eyes', C.cream, 87, 76, 97, 71.5, 103, 76, 100, 76 + h, 88, 76 + h),
    o('eyes', '30261e', 68 + look[0], 75 + h * .42 + look[1], 2.9, 2.9), o('eyes', '30261e', 94 + look[0], 75 + h * .42 + look[1], 2.9, 2.9),
    p('eyes', C.ink, 57, 73, 65, 70, 78, 75, 63, 76), p('eyes', C.ink, 105, 73, 97, 70, 84, 75, 99, 76)
  ];
}
portraits.push({
  id: 'quen', name: 'Lio Quen', kind: 'cast', office: 'Night-line tram', frame: 'tram', habit: 'watch',
  joke: [r('joke', C.blueD, 46, 176, 70, 12), tx('joke', C.cream, 'L. QUEN / LAST TRAM', 48, 178, 66, 9, 6, true), p('joke', C.cream, 120, 175, 136, 180, 132, 186, 118, 183)],
  moods: allMoods(m => {
    const watchRot = { Neutral: 0, Smug: 5, Delighted: -6, Alarmed: 9, Sulking: -7, Suspicious: 4, Exhausted: 11 }[m];
    const watchDy = { Neutral: 0, Smug: -1, Delighted: -3, Alarmed: 2, Sulking: 3, Suspicious: 0, Exhausted: 4 }[m];
    const brows = [
      browBar('brows', 68, 64 - (m === 'Alarmed' || m === 'Delighted' ? 3 : 0), 18, 3, m === 'Suspicious' ? 17 : m === 'Sulking' ? -17 : 7, '2a201d'),
      browBar('brows', 94, 64 - (m === 'Smug' ? 4 : m === 'Alarmed' || m === 'Delighted' ? 3 : 0), 18, 3, m === 'Suspicious' ? -12 : m === 'Sulking' ? 16 : -7, '2a201d')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 99, 15, 7, '7b3a32', '351717', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 100, 4.5, 5.5, '7b3a32', '351717');
    else if (m === 'Sulking') mouth = mouthFrown(80, 99, 13, 3, '733532');
    else if (m === 'Smug') mouth = [p('mouth', '733532', 72, 99, 82, 100, 89, 96, 88, 100, 81, 103, 72, 102)];
    else if (m === 'Suspicious') mouth = [p('mouth', '733532', 72, 99, 80, 98, 88, 101, 87, 104, 79, 101, 73, 102)];
    else if (m === 'Exhausted') mouth = [p('mouth', '733532', 73, 101, 80, 100, 87, 101, 87, 104, 80, 103, 73, 104)];
    else mouth = [mouthLine(80, 100, 13, 2, 0, '733532')];
    const watchBase = [
      p('prop', C.gold, 111, 141, 113, 141, 131, 153, 129, 155),
      blob('prop', C.gold, 132, 163, 11.5, 11.5, 12, 0), blob('prop', C.goldD, 132, 164, 8, 8, 12, 0),
      blob('prop', C.cream, 132, 163, 7.5, 7.5, 12, 0),
      p('prop', C.ink, 132, 163, 134, 158, 136, 160, 133, 164),
      p('prop', C.red, 132, 163, 139, 166, 139, 168, 132, 165),
      p('prop', C.gold, 130, 149, 134, 149, 134, 152, 130, 152)
    ];
    const prop = watchBase.map(op => {
      if (op.t === 'poly') return { ...op, p: rotPts(op.p.map((v, i) => v + (i % 2 === 1 ? watchDy : 0)), 112, 142, watchRot) };
      if (op.t === 'oval') return { ...op, y: op.y + watchDy + 1 };
      if (op.t === 'oval') return { ...op, x: op.x + Math.sin(watchRot * Math.PI / 180) * (163 - (op.y + watchDy)) * -.6, y: op.y + watchDy };
      return op;
    });
    return [
      p('back', C.ink, 52, 122, 62, 112, 80, 120, 98, 112, 108, 122, 106, 148, 158, 190, 98, 190, 80, 154, 62, 190, 2, 190, 54, 148),
      p('back', C.ink, 52, 38, 80, 28, 108, 38, 108, 56, 52, 55),
      p('body', REF.quen.coatBase, 56, 122, 64, 115, 80, 123, 96, 115, 104, 122, 102, 146, 148, 190, 100, 190, 80, 158, 60, 190, 12, 190, 58, 146),
      p('body', '3d7d99', 64, 150, 80, 158, 60, 190, 24, 190),
      p('body', '3d7d99', 96, 150, 102, 146, 137, 190, 100, 190, 80, 158),
      p('body', REF.quen.coatShade, 56, 124, 64, 130, 62, 145, 56, 148, 48, 150, 52, 134),
      p('body', REF.quen.coatShade, 104, 124, 96, 130, 98, 145, 104, 148, 112, 150, 108, 134),
      neckPoly(REF.quen.skinShade, 99, 123, 18, 24),
      p('body', C.cream, 68, 110, 92, 110, 86, 143, 80, 151, 75, 143),
      p('body', '211f2f', 77, 124, 83, 124, 82, 151, 80, 158, 78, 151),
      p('body', C.gold, 86, 133, 96, 145, 92, 148, 84, 136),
      p('body', C.gold, 90, 154, 95, 157, 92, 160, 87, 157), p('body', C.gold, 90, 164, 95, 167, 92, 170, 87, 167),
      p('body', REF.quen.coatBase, 100, 124, 110, 126, 123, 138, 118, 149, 103, 141),
      o('body', REF.quen.skinBase, 111, 140, 6, 6.5),
      o('head', REF.quen.skinBase, 80, 75, 21, 27), o('head', REF.quen.skinBase, 58, 80, 4, 6), o('head', REF.quen.skinBase, 102, 80, 4, 6),
      p('head', REF.quen.hairBase, 57, 54, 64, 52, 62, 74, 56, 68), p('head', REF.quen.hairShade, 103, 54, 96, 52, 98, 74, 104, 68),
      p('head', '3f6b7f', 50, 45, 54, 28, 80, 22, 106, 28, 110, 45),
      p('head', '243f52', 48, 43, 112, 43, 113, 51, 47, 51),
      p('head', '2b4b60', 34, 50, 80, 44, 126, 50, 124, 57, 80, 53, 36, 57),
      p('head', C.gold, 52, 40, 108, 40, 108, 44, 52, 44),
      o('head', C.gold, 80, 36, 6, 4), o('head', '7d5a22', 80, 36, 2.5, 1.5),
      ...quenEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 7. PELL AVRA — floppy hat, drooping long coat, huge ring of keys.
// =====================================================================
function avraEyes(m) {
  if (m === 'Delighted') return [p('eyes', C.ink, 58, 78, 65, 74, 75, 79, 65, 81), p('eyes', C.ink, 86, 79, 96, 74, 103, 78, 96, 81)];
  if (m === 'Alarmed') return [
    o('eyes', C.cream, 68, 77, 7.6, 8.8), o('eyes', C.cream, 93, 77, 7.6, 8.8),
    o('eyes', '3d5259', 69, 78, 2.6, 2.9), o('eyes', '3d5259', 94, 78, 2.6, 2.9),
    p('eyes', C.ink, 57, 66, 76, 65, 76, 67, 58, 68), p('eyes', C.ink, 104, 66, 85, 65, 85, 67, 103, 68)
  ];
  if (m === 'Exhausted') return [
    p('eyes', C.ink, 59, 78, 65, 80, 76, 78, 67, 76, 62, 76), p('eyes', C.ink, 85, 78, 96, 80, 102, 78, 99, 76, 88, 76),
    p('eyes', C.cream, 63, 79, 72, 80, 72, 82, 63, 81), p('eyes', C.cream, 89, 80, 98, 79, 98, 81, 89, 82)
  ];
  const droop = m === 'Sulking' ? 2 : 0;
  const look = { Neutral: [0, 1], Smug: [2, -1], Delighted: [0, 0], Alarmed: [0, 0], Sulking: [-1, 2], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  return [
    o('eyes', C.cream, 68, 79, 7.6, 6.8), o('eyes', C.cream, 93, 79, 7.6, 6.8),
    o('eyes', '3d5259', 68 + look[0], 79 + look[1], 2.8, 3), o('eyes', '3d5259', 93 + look[0], 79 + look[1], 2.8, 3),
    p('eyes', 'c79580', 59, 75, 76, 74, 77, 78, 60, 79 + droop),
    p('eyes', 'c79580', 85, 78, 101, 74, 102, 75, 86, 79 + droop),
    p('eyes', '9a6958', 62, 85, 73, 86, 73, 87, 62, 86), p('eyes', '9a6958', 88, 86, 99, 85, 99, 86, 88, 87)
  ];
}
function keyShape(cx, cy, rot, color) {
  // One old key: bow, shaft and bit, rotated about its bow.
  const pts = [cx - 4, cy - 5, cx + 4, cy - 5, cx + 4, cy + 1, cx + 2, cy + 3, cx + 2, cy + 19, cx + 7, cy + 19, cx + 7, cy + 23, cx - 1, cy + 23, cx - 1, cy + 17, cx - 3, cy + 3, cx - 4, cy + 1];
  return p('prop', color, ...rotPts(pts, cx, cy, rot));
}
function avraProp(m) {
  const swing = { Neutral: 0, Smug: -4, Delighted: 4, Alarmed: 7, Sulking: -6, Suspicious: 5, Exhausted: 2 }[m];
  const dy = { Neutral: 0, Smug: -2, Delighted: -4, Alarmed: 2, Sulking: 4, Suspicious: -1, Exhausted: 4 }[m];
  const cx = 122, cy = 126 + dy;
  const k1x = cx - 13 + swing, k2x = cx + swing * .4, k3x = cx + 13 + swing;
  return [
    o('prop', C.goldD, cx, cy, 19, 19), o('prop', C.gold, cx, cy, 16, 16), o('prop', 'cfd8d4', cx, cy, 9.5, 9.5),
    p('prop', C.gold, cx - 4, cy - 23, cx + 4, cy - 23, cx + 3, cy - 16, cx - 3, cy - 16),
    keyShape(k1x + 1.5, cy + 16.5, -18 + swing * 1.2, C.ink),
    keyShape(k2x + 1.5, cy + 18.5, swing * .6, C.ink),
    keyShape(k3x + 1.5, cy + 15.5, 17 + swing * 1.1, C.ink),
    keyShape(k1x, cy + 15, -18 + swing * 1.2, C.gold),
    keyShape(k2x, cy + 17, swing * .6, 'f0c36d'),
    keyShape(k3x, cy + 14, 17 + swing * 1.1, C.gold)
  ];
}
portraits.push({
  id: 'avra', name: 'Pell Avra', kind: 'cast', office: 'Archive keys', frame: 'archive', habit: 'keys',
  joke: [r('joke', C.ink, 20, 176, 64, 12), tx('joke', C.cream, 'P. AVRA / 13 DOORS', 22, 178, 60, 9, 6, true)],
  moods: allMoods(m => {
    const brows = [
      browBar('brows', 68, 64 + (m === 'Sulking' || m === 'Exhausted' ? 3 : 0), 19, 3.6, m === 'Sulking' ? -20 : m === 'Suspicious' ? 15 : -12, '4a3630'),
      browBar('brows', 93, 64 + (m === 'Sulking' || m === 'Exhausted' ? 3 : 0), 19, 3.6, m === 'Sulking' ? 20 : m === 'Suspicious' ? -16 : 12, '4a3630')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 98, 15, 7, '7a3d3a', '351717', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 99, 4.5, 5.5, '7a3d3a', '351717');
    else if (m === 'Sulking') mouth = mouthFrown(80, 98, 15, 3.5, '6e3533');
    else if (m === 'Smug') mouth = [p('mouth', '6e3533', 72, 97, 81, 99, 88, 95, 87, 99, 81, 102, 72, 100)];
    else if (m === 'Suspicious') mouth = [p('mouth', '6e3533', 72, 98, 80, 97, 88, 100, 87, 103, 79, 100, 73, 101)];
    else if (m === 'Exhausted') mouth = [p('mouth', '6e3533', 72, 100, 80, 98, 88, 100, 88, 103, 80, 101, 72, 103)];
    else mouth = [p('mouth', '6e3533', 73, 99, 80, 97, 87, 99, 86, 102, 80, 101, 73, 102)];
    return [
      p('back', C.ink, 29, 190, 35, 153, 47, 135, 66, 123, 80, 133, 96, 123, 113, 135, 121, 155, 123, 190),
      p('back', C.ink, 79, 64, 58, 52, 80, 55, 102, 51, 123, 62, 106, 69, 80, 66, 56, 70),
      p('body', REF.avra.coatBase, 28, 190, 34, 153, 47, 135, 66, 122, 80, 132, 96, 122, 113, 135, 121, 155, 123, 190),
      p('body', REF.avra.coatShade, 28, 190, 34, 153, 47, 135, 62, 139, 52, 166, 50, 190),
      p('body', REF.avra.coatShade, 123, 190, 121, 155, 113, 135, 98, 139, 108, 166, 110, 190),
      neckPoly(REF.avra.skinShade, 98, 124, 20, 26),
      p('body', '4a2628', 60, 111, 80, 128, 100, 111, 94, 148, 80, 158, 66, 148),
      p('body', C.cream, 72, 121, 89, 121, 85, 140, 80, 148, 75, 140),
      p('body', C.gold, 92, 148, 97, 153, 95, 159, 91, 154),
      o('head', REF.avra.skinBase, 80, 74, 23, 27), o('head', REF.avra.skinShade, 56, 81, 4.5, 7), o('head', REF.avra.skinShade, 104, 81, 4.5, 7),
      p('head', REF.avra.hairShade, 58, 56, 64, 52, 62, 78, 56, 68), p('head', REF.avra.hairShade, 102, 56, 96, 52, 98, 77, 104, 68),
      o('head', REF.avra.hairBase, 80, 39, 22, 13),
      p('head', REF.avra.hairBase, 37, 61, 57, 49, 80, 53, 102, 48, 123, 60, 107, 68, 80, 64, 54, 69),
      p('head', REF.avra.hairShade, 46, 58, 80, 52, 114, 57, 114, 61, 80, 57, 46, 62),
      o('head', REF.avra.skinShade, 80, 86, 4.5, 6), o('head', '8d5948', 80, 93, 3, 2),
      ...avraEyes(m), ...brows, ...mouth, ...avraProp(m)
    ];
  })
});

// =====================================================================
// 8. RUSK VEIL — paper cap, envelope coat, polite tiny smile, folded paper.
// =====================================================================
function veilEyes(m) {
  const look = { Neutral: [0, 0], Smug: [2, -1], Delighted: [0, 0], Alarmed: [-1, 0], Sulking: [-1, 1], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  if (m === 'Delighted') return [p('eyes', C.ink, 59, 77, 66, 73, 76, 78, 66, 80), p('eyes', C.ink, 86, 78, 96, 73, 102, 77, 96, 80)];
  const h = m === 'Alarmed' ? 7.6 : m === 'Exhausted' ? 3.8 : 5.4;
  return [
    o('eyes', C.cream, 68, 78, 7, h), o('eyes', C.cream, 94, 78, 7, h),
    o('eyes', '3e5057', 68 + look[0], 78 + look[1], 2.6, 2.8), o('eyes', '3e5057', 94 + look[0], 78 + look[1], 2.6, 2.8),
    p('eyes', 'c8a38d', 60, 74, 76, 72, 76, 75, 61, 77), p('eyes', 'c8a38d', 85, 75, 102, 74, 102, 75, 86, 78)
  ];
}
portraits.push({
  id: 'veil', name: 'Rusk Veil', kind: 'cast', office: 'Archive envelope office', frame: 'archive', habit: 'paper',
  joke: [r('joke', C.ink, 39, 176, 70, 12), tx('joke', C.cream, 'R. VEIL / BLANK', 41, 178, 66, 9, 7, true), p('joke', C.gold, 27, 36, 31, 27, 36, 30, 32, 39)],
  moods: allMoods(m => {
    const propDy = { Neutral: 0, Smug: -2, Delighted: -4, Alarmed: 3, Sulking: 3, Suspicious: -1, Exhausted: 4 }[m];
    const propRot = { Neutral: 0, Smug: -3, Delighted: -6, Alarmed: 4, Sulking: -5, Suspicious: 2, Exhausted: 5 }[m];
    const brows = [
      browBar('brows', 69, 66 - (m === 'Alarmed' ? 3 : 0), 17, 3, m === 'Suspicious' ? 15 : m === 'Sulking' ? -18 : 5, '4a3a2f'),
      browBar('brows', 92, 66 - (m === 'Alarmed' ? 3 : 0), 17, 3, m === 'Suspicious' ? -13 : m === 'Sulking' ? 17 : -5, '4a3a2f')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 98, 16, 7.5, '8c4e42', '452321', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 99, 4.2, 5.2, '8c4e42', '452321');
    else if (m === 'Sulking') mouth = mouthFrown(80, 98, 13, 3, '7d433d');
    else if (m === 'Smug') mouth = [p('mouth', '7d433d', 72, 98, 81, 100, 88, 96, 87, 100, 81, 102, 72, 101)];
    else if (m === 'Suspicious') mouth = [p('mouth', '7d433d', 73, 98, 80, 97, 87, 100, 86, 103, 79, 99, 73, 101)];
    else if (m === 'Exhausted') mouth = [p('mouth', '7d433d', 73, 100, 80, 98, 87, 100, 87, 103, 80, 101, 73, 103)];
    else mouth = [p('mouth', '7d433d', 72, 97, 80, 100, 88, 97, 86, 101, 80, 103, 74, 101)];
    const env = [
      p('prop', C.cream, 84, 143, 120, 139, 124, 163, 88, 168),
      p('prop', 'd8cfb6', 84, 143, 102, 153, 120, 139, 121, 144, 102, 158, 84, 148),
      p('prop', 'bdb59d', 88, 167, 124, 162, 124, 166, 88, 171),
      o('prop', C.red, 103, 156, 4.5, 4.5),
      p('prop', 'e7b18c', 82, 156, 89, 153, 93, 163, 85, 168),
      p('prop', C.cream, 76, 160, 84, 156, 87, 167, 78, 171)
    ];
    const prop = env.map(op => op.t === 'poly' ? { ...op, p: rotPts(op.p.map((v, i) => v + (i % 2 === 1 ? propDy : 0)), 104, 160, propRot) } : { ...op, y: op.y + propDy });
    return [
      p('back', C.ink, 28, 190, 20, 150, 32, 124, 58, 110, 80, 119, 98, 108, 148, 99, 130, 130, 136, 152, 138, 190),
      p('body', REF.veil.coatBase, 34, 190, 26, 150, 38, 126, 60, 114, 80, 122, 98, 110, 140, 102, 124, 131, 130, 152, 132, 190),
      p('body', REF.veil.coatShade, 34, 190, 26, 150, 38, 126, 55, 130, 48, 160, 46, 190),
      p('body', REF.veil.coatShade, 132, 190, 130, 152, 122, 133, 108, 140, 118, 164, 118, 190),
      p('body', 'f7f3e4', 100, 112, 140, 102, 126, 131, 108, 124),
      p('body', 'd9d1bb', 60, 114, 80, 132, 68, 147, 53, 131),
      p('body', 'd9d1bb', 98, 112, 80, 132, 92, 147, 108, 128),
      neckPoly(REF.veil.skinShade, 94, 134, 18, 26),
      p('body', 'f8f3e2', 68, 120, 92, 120, 86, 146, 80, 152, 74, 146),
      o('body', C.red, 71, 149, 3.5, 3.5),
      p('body', 'b9b09b', 106, 148, 55, 178, 56, 181, 108, 151),
      o('head', REF.veil.skinBase, 80, 73, 22, 26), o('head', REF.veil.skinBase, 57, 79, 4, 6), o('head', REF.veil.skinBase, 103, 79, 4, 6),
      p('head', REF.veil.hairBase, 58, 56, 65, 51, 63, 78, 55, 69), p('head', REF.veil.hairShade, 102, 56, 95, 51, 97, 78, 106, 69),
      p('head', 'f7f0dc', 50, 48, 54, 33, 82, 30, 108, 34, 112, 49, 104, 57, 58, 57),
      p('head', 'd9d0b8', 54, 46, 82, 42, 108, 46, 102, 53, 82, 48, 58, 52),
      o('head', REF.veil.skinShade, 80, 85, 3.6, 5),
      ...veilEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 9. TARO ESCH — huge foundry shoulders, goggles, warm face, tuning fork.
// =====================================================================
function eschEyes(m) {
  if (m === 'Delighted') return [p('eyes', C.ink, 59, 80, 66, 76, 75, 81, 66, 83), p('eyes', C.ink, 85, 81, 94, 76, 102, 80, 95, 83)];
  if (m === 'Alarmed') return [
    o('eyes', C.cream, 68, 79, 7, 7.6), o('eyes', C.cream, 93, 79, 7, 7.6),
    o('eyes', '34241a', 68, 80, 2.5, 2.7), o('eyes', '34241a', 93, 80, 2.5, 2.7),
    p('eyes', C.ink, 58, 70, 75, 69, 75, 71, 59, 72), p('eyes', C.ink, 103, 70, 86, 69, 86, 71, 102, 72)
  ];
  const look = { Neutral: [0, 0], Smug: [2, -1], Delighted: [0, 0], Alarmed: [0, 0], Sulking: [-1, 2], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  const h = m === 'Exhausted' ? 3.6 : m === 'Smug' || m === 'Suspicious' ? 4.2 : 5.4;
  return [
    p('eyes', C.cream, 59, 80, 66, 75.5, 76, 80, 74, 80 + h, 61, 80 + h),
    p('eyes', C.cream, 85, 80, 95, 75.5, 102, 80, 100, 80 + h, 87, 80 + h),
    o('eyes', '34241a', 68 + look[0], 79 + h * .4 + look[1], 3, 3), o('eyes', '34241a', 93 + look[0], 79 + h * .4 + look[1], 3, 3),
    p('eyes', '7c4630', 58, 77, 68, 74.5, 77, 79, 60, 80), p('eyes', '7c4630', 103, 77, 93, 74.5, 84, 79, 101, 80)
  ];
}
portraits.push({
  id: 'esch', name: 'Taro Esch', kind: 'cast', office: 'Iron Ring foundry', frame: 'iron', habit: 'fork',
  joke: [r('joke', C.dim, 44, 176, 72, 12), tx('joke', C.cream, 'T. ESCH / 4 TONNES', 46, 178, 68, 9, 6, true), o('joke', C.gold, 131, 181, 4, 4)],
  moods: allMoods(m => {
    const forkRot = { Neutral: 0, Smug: -3, Delighted: -5, Alarmed: 0, Sulking: -1, Suspicious: -2, Exhausted: -1 }[m];
    const forkDy = { Neutral: 0, Smug: -2, Delighted: -4, Alarmed: 1, Sulking: 5, Suspicious: 0, Exhausted: 5 }[m];
    const brows = [
      browBar('brows', 68, 67 + (m === 'Exhausted' ? 2 : 0), 19, 4.2, m === 'Suspicious' ? 16 : m === 'Sulking' ? -17 : m === 'Alarmed' ? -10 : 5, '2e2220'),
      browBar('brows', 93, 67 + (m === 'Exhausted' ? 2 : 0), 19, 4.2, m === 'Suspicious' ? -15 : m === 'Sulking' ? 17 : m === 'Alarmed' ? 10 : -5, '2e2220')
    ];
    let mouth;
    if (m === 'Delighted') mouth = mouthSmile(80, 99, 24, 11, '723a2f', '311512', C.cream);
    else if (m === 'Alarmed') mouth = mouthO(80, 100, 5.5, 6, '723a2f', '311512');
    else if (m === 'Sulking') mouth = mouthFrown(80, 99, 19, 3.5, '723a2f');
    else if (m === 'Smug') mouth = [p('mouth', '723a2f', 67, 98, 80, 100, 95, 95, 94, 101, 80, 104, 68, 102)];
    else if (m === 'Suspicious') mouth = [p('mouth', '723a2f', 68, 98, 80, 97, 93, 101, 91, 105, 80, 101, 69, 103)];
    else if (m === 'Exhausted') mouth = [p('mouth', '723a2f', 67, 101, 80, 99, 93, 101, 92, 104, 80, 102, 68, 104)];
    else mouth = [p('mouth', '723a2f', 66, 98, 80, 101, 94, 98, 93, 103, 80, 106, 67, 103)];
    const fork = [
      p('prop', '596466', 130, 173, 137, 173, 138, 104, 130, 104),
      p('prop', '3f4a4d', 122, 104, 146, 104, 146, 97, 122, 97),
      p('prop', '6f7b7c', 122, 101, 130, 101, 126, 26, 118, 28),
      p('prop', '7f8b8c', 138, 101, 146, 101, 151, 27, 142, 25),
      p('prop', 'dfe3de', 132, 169, 135, 169, 136, 108, 133, 108)
    ].map(op => ({ ...op, p: rotPts(op.p.map((v, i) => v + (i % 2 === 1 ? forkDy : 0)), 133, 172, forkRot) }));
    return [
      p('back', C.ink, 5, 190, 7, 152, 19, 126, 45, 112, 80, 120, 115, 112, 141, 126, 153, 152, 155, 190),
      p('body', REF.esch.coatBase, 6, 190, 8, 152, 20, 126, 46, 111, 80, 119, 114, 111, 140, 126, 152, 152, 154, 190),
      p('body', REF.esch.coatShade, 6, 190, 8, 152, 20, 126, 44, 126, 34, 162, 32, 190),
      p('body', REF.esch.coatShade, 154, 190, 152, 152, 140, 126, 116, 126, 126, 162, 128, 190),
      neckPoly(REF.esch.skinBase, 96, 140, 26, 36),
      p('body', C.apron, 48, 134, 112, 134, 118, 190, 42, 190),
      p('body', '3a221a', 54, 136, 61, 113, 69, 115, 64, 140),
      p('body', '3a221a', 110, 136, 103, 113, 95, 115, 100, 140),
      p('body', '2f1c16', 62, 164, 98, 164, 98, 168, 62, 168),
      o('body', C.gold, 54, 146, 2, 2), o('body', C.gold, 106, 146, 2, 2), o('body', C.gold, 80, 135, 2.2, 2.2),
      o('body', REF.esch.skinBase, 126, 172, 9, 10),
      p('head', REF.esch.skinBase, 80, 82, 104, 75, 104, 91, 92, 105, 80, 109, 68, 105, 56, 91, 56, 75),
      o('head', REF.esch.skinBase, 53, 86, 7, 9), o('head', REF.esch.skinBase, 107, 86, 7, 9),
      p('head', REF.esch.hairBase, 56, 72, 60, 57, 80, 55, 100, 57, 104, 72, 96, 70, 80, 67, 64, 70),
      p('head', REF.esch.hairShade, 52, 57, 108, 57, 106, 63, 54, 63),
      o('head', C.goldD, 66, 59, 11, 11), o('head', C.gold, 66, 59, 8.4, 8.4), o('head', '8fd7c4', 66, 59, 6.2, 6.2), o('head', 'd7f5eb', 63.5, 56.5, 1.8, 1.8),
      o('head', C.goldD, 94, 59, 11, 11), o('head', C.gold, 94, 59, 8.4, 8.4), o('head', '8fd7c4', 94, 59, 6.2, 6.2), o('head', 'd7f5eb', 91.5, 56.5, 1.8, 1.8),
      r('head', 'b9643f', 76, 58, 8, 3),
      o('head', REF.esch.skinShade, 80, 89, 5.5, 4.2), o('head', '6e3e2e', 99, 91, 6, 2.6),
      ...eschEyes(m), ...brows, ...mouth, ...fork
    ];
  })
});

// =====================================================================
// 10. VEYR RADIO — a wooden radio cabinet with dial eyes and a speaker grille mouth.
// =====================================================================
function radioEyes(m) {
  const look = { Neutral: [0, 0], Smug: [3, -2], Delighted: [0, 0], Alarmed: [0, 0], Sulking: [-2, 2], Suspicious: [4, -1], Exhausted: [0, 3] }[m];
  const out = [];
  if (m === 'Delighted') {
    for (const cx of [58, 102]) {
      out.push(o('eyes', C.goldD, cx, 86, 12, 12), o('eyes', 'bdf0e6', cx, 86, 8.6, 8.6));
      out.push(p('eyes', '1d6a60', cx - 6, 87, cx, 81, cx + 6, 87, cx + 3, 88, cx, 85, cx - 3, 88));
    }
    return out;
  }
  for (const cx of [58, 102]) {
    out.push(o('eyes', C.goldD, cx, 86, 12, 12), o('eyes', C.cream, cx, 86, 9, 9));
    const lid = m === 'Alarmed' ? 3.3 : m === 'Exhausted' ? 1.4 : 2.6;
    out.push(o('eyes', m === 'Alarmed' ? '0d0f12' : '3c5564', cx + look[0], 86 + look[1], lid, lid));
    out.push(p('eyes', C.red, cx, 86, cx + 1.2, 86, cx + (m === 'Suspicious' ? 7 : -5), 86 - (m === 'Alarmed' ? 6 : 3), cx - 1, 87));
    if (m === 'Smug' || m === 'Suspicious' || m === 'Exhausted') out.push(p('eyes', C.goldD, cx - 9, 80, cx + 9, 80 + (m === 'Suspicious' ? 2 : 0), cx + 9, 84, cx - 9, 84));
  }
  return out;
}
portraits.push({
  id: 'radio', name: 'Veyr Radio', kind: 'radio', office: 'Broadcast booth', frame: 'broadcast', habit: 'antenna',
  joke: [r('joke', C.ink, 41, 178, 78, 10), tx('joke', C.cream, 'VEYR RADIO / 7.98', 43, 179, 74, 8, 6, true)],
  moods: allMoods(m => {
    const tilt = { Neutral: 0, Smug: -3, Delighted: 4, Alarmed: 8, Sulking: -7, Suspicious: 3, Exhausted: 10 }[m];
    const brows = [
      browBar('brows', 58, 66 - (m === 'Alarmed' ? 2 : 0), 20, 3.4, m === 'Suspicious' ? 17 : m === 'Sulking' ? -15 : 5, '5d3425'),
      browBar('brows', 102, 66 - (m === 'Smug' ? 3 : 0), 20, 3.4, m === 'Suspicious' ? -13 : m === 'Sulking' ? 15 : -5, '5d3425')
    ];
    let mouth;
    const dark = '1f1b1a', slat = C.gold;
    if (m === 'Delighted') mouth = [
      p('mouth', C.goldD, 55, 111, 80, 115, 105, 111, 109, 119, 99, 137, 80, 143, 61, 137, 51, 119),
      p('mouth', dark, 58, 116, 80, 120, 102, 116, 98, 132, 80, 137, 62, 132),
      p('mouth', slat, 60, 120, 100, 120, 99, 124, 61, 124), p('mouth', slat, 64, 126, 96, 126, 94, 130, 66, 130), p('mouth', slat, 70, 132, 90, 132, 88, 135, 72, 135)
    ];
    else if (m === 'Alarmed') mouth = [
      o('mouth', C.goldD, 80, 122, 19, 22), o('mouth', dark, 80, 122, 15, 18),
      r('mouth', slat, 67, 110, 26, 3), r('mouth', slat, 66, 118, 28, 3), r('mouth', slat, 66, 126, 28, 3), r('mouth', slat, 67, 134, 26, 3)
    ];
    else if (m === 'Suspicious' || m === 'Exhausted') {
      const y = m === 'Suspicious' ? 119 : 125;
      mouth = [p('mouth', C.goldD, 61, y, 99, y, 103, y + 9, 57, y + 15), p('mouth', dark, 64, y + 3, 96, y + 3, 98, y + 7, 62, y + 11), r('mouth', slat, 66, y + 5, 28, 2.4), r('mouth', slat, 67, y + 9, 26, 2.4)];
    } else if (m === 'Sulking') mouth = [
      p('mouth', C.goldD, 55, 130, 64, 122, 80, 124, 96, 122, 105, 130, 98, 138, 80, 134, 62, 138),
      p('mouth', dark, 60, 130, 67, 126, 80, 128, 93, 126, 100, 130, 94, 133, 80, 130, 66, 133),
      r('mouth', slat, 63, 128, 34, 2.4), r('mouth', slat, 66, 132, 28, 2.4)
    ]; else if (m === 'Smug') mouth = [
      p('mouth', C.goldD, 56, 114, 104, 114, 106, 120, 94, 133, 80, 136, 66, 133, 54, 120),
      p('mouth', dark, 60, 117, 100, 117, 101, 120, 92, 129, 80, 132, 68, 129, 59, 120),
      r('mouth', slat, 62, 119, 36, 2.4), r('mouth', slat, 66, 124, 28, 2.4), r('mouth', slat, 72, 129, 16, 2.2)
    ]; else mouth = [
      p('mouth', C.goldD, 56, 112, 104, 112, 106, 120, 102, 134, 58, 134, 54, 120),
      p('mouth', dark, 60, 115, 100, 115, 101, 120, 98, 130, 62, 130, 59, 120),
      r('mouth', slat, 61, 116, 38, 2.6), r('mouth', slat, 62, 122, 36, 2.6), r('mouth', slat, 62, 127, 36, 2.6)
    ];
    const antBase = [[109, 43, 115, 43, 135, 19, 130, 16], [123, 28, 128, 24, 135, 35, 130, 38], [130, 36, 136, 32, 142, 42, 136, 46]];
    const prop = [
      ...antBase.map((pts, i) => p('prop', i === 0 ? '5d3425' : C.gold, ...rotPts(pts, 112, 43, tilt))),
      o('prop', C.red, 112 + 21 * Math.cos(tilt * Math.PI / 180) + 26 * Math.sin(tilt * Math.PI / 180), 43 + 21 * Math.sin(tilt * Math.PI / 180) - 26 * Math.cos(tilt * Math.PI / 180), 3.4, 3.4),
      p('prop', 'd7a66a', 27, 96, 18, 88, 24, 91, 25, 100), p('prop', 'd7a66a', 29, 104, 20, 98, 26, 96, 25, 106),
      p('prop', 'd7a66a', 133, 96, 142, 88, 136, 91, 135, 100), p('prop', 'd7a66a', 131, 104, 140, 98, 134, 96, 135, 106)
    ];
    return [
      p('back', C.ink, 35, 51, 131, 51, 139, 156, 131, 185, 39, 185, 31, 156),
      r('back', C.ink, 46, 174, 18, 12), r('back', C.ink, 96, 174, 18, 12),
      p('body', '5d3425', 42, 156, 118, 156, 120, 180, 40, 180),
      p('body', '6f422d', 38, 152, 122, 152, 122, 160, 38, 160),
      p('body', C.goldD, 46, 160, 114, 160, 114, 164, 46, 164),
      o('body', C.gold, 54, 170, 4.2, 4.2), o('body', C.gold, 106, 170, 4.2, 4.2),
      p('head', '8a5034', 34, 54, 42, 42, 118, 42, 126, 54, 130, 148, 122, 156, 38, 156, 30, 148),
      p('head', '5d3425', 34, 54, 42, 42, 48, 43, 42, 154, 38, 156, 30, 148),
      p('head', 'f2e3bc', 42, 56, 118, 56, 122, 144, 38, 144),
      p('head', C.goldD, 42, 56, 118, 56, 118, 61, 42, 61),
      p('head', C.goldD, 40, 140, 120, 140, 120, 145, 40, 145),
      ...radioEyes(m), ...brows, ...mouth, ...prop
    ];
  })
});

// =====================================================================
// 11. VENN — a cut-out photo with the face missing; damp coat, return ticket, paper clip.
// =====================================================================
function vennBody(m) {
  const shift = m === 'Suspicious' ? 2 : 0;
  return [
    p('back', C.ink, 38, 190, 40, 148, 50, 128, 72, 122, 88, 122, 110, 128, 122, 148, 124, 190),
    p('back', '8a7a62', 40, 50, 62, 40, 80, 43, 98, 40, 117, 52, 120, 76, 113, 95, 100, 104, 82, 108, 64, 103, 51, 92, 43, 72),
    p('body', '4d6370', 38, 190, 40, 148, 50, 128, 72, 122, 88, 122, 110, 128, 122, 148, 124, 190),
    p('body', '364850', 38, 190, 40, 148, 50, 128, 68, 130, 62, 158, 60, 190),
    p('body', '364850', 124, 190, 122, 148, 110, 128, 92, 130, 98, 158, 100, 190),
    p('body', 'd7ddd8', 68, 123, 92, 123, 88, 140, 80, 147, 72, 140),
    p('body', '2b3a42', 68, 125, 80, 140, 92, 125, 90, 150, 80, 158, 70, 150),
    o('body', 'a7b2ae', 86, 166, 2, 2), o('body', 'a7b2ae', 86, 174, 2, 2),
    p('body', '7f98a2', 46, 160, 50, 160, 48, 176, 44, 172),
    p('body', '7f98a2', 62, 154, 65, 154, 64, 164, 61, 162),
    o('body', C.skinD, 80, 114, 8, 10),
    p('head', '8a7a62', 55 + shift, 52, 68, 42, 80, 45, 94, 42, 105, 54, 103, 76, 95, 94, 80, 101, 65, 94, 57, 78),
    p('head', C.cream, 58 + shift, 55, 68, 48, 80, 50, 92, 47, 100, 56, 98, 75, 91, 90, 80, 96, 68, 91, 61, 75),
    p('head', '8a7a62', 91 + shift, 58, 101, 58, 94, 68, 88, 62),
    p('head', '35302c', 51, 68, 57, 48, 72, 39, 92, 38, 105, 48, 109, 68, 103, 58, 95, 46, 78, 44, 64, 51, 59, 67),
    p('head', '35302c', 48, 66, 55, 64, 57, 86, 51, 82), p('head', '35302c', 105, 64, 112, 68, 108, 84, 103, 86),
    p('prop', C.cream, 101, 147 + shift, 135, 143 + shift, 137, 160 + shift, 104, 164 + shift),
    p('prop', 'd8cfb6', 101, 147 + shift, 120, 152 + shift, 135, 143 + shift, 135, 148 + shift, 120, 158 + shift, 102, 152 + shift),
    p('prop', C.red, 122, 154 + shift, 129, 154 + shift, 128, 160 + shift, 121, 160 + shift),
    p('prop', 'c1b79d', 104, 159 + shift, 134, 155 + shift, 134, 157 + shift, 104, 161 + shift)
  ];
}
portraits.push({
  id: 'venn', name: 'Venn', kind: 'missing', office: 'Records (desk vacant)', frame: 'archive', habit: 'paper', faceless: true,
  map: { Neutral: 'Neutral', Smug: 'Suspicious', Delighted: 'Neutral', Alarmed: 'Suspicious', Sulking: 'Suspicious', Suspicious: 'Suspicious', Exhausted: 'Suspicious' },
  // A large brass paper clip lies over the missing face; the label is no help either.
  joke: [
    r('joke', C.ink, 35, 176, 88, 11), tx('joke', C.cream, 'VENN — FACE NOT FILED', 37, 177, 84, 9, 6, true),
    p('joke', '4f5a5c', ...rotPts([53, 32, 59, 32, 68, 94, 62, 95], 66, 65, 11)),
    p('joke', '4f5a5c', ...rotPts([67, 34, 73, 35, 79, 91, 73, 92], 66, 65, 11)),
    p('joke', '4f5a5c', ...rotPts([53, 32, 73, 35, 72, 42, 52, 39], 66, 65, 11)),
    p('joke', '4f5a5c', ...rotPts([61, 90, 79, 88, 80, 96, 63, 98], 66, 65, 11)),
    p('joke', 'dfe3de', ...rotPts([62, 43, 67, 44, 72, 82, 68, 84], 66, 65, 11)),
    p('joke', 'dfe3de', ...rotPts([56, 34, 60, 34, 65, 60, 62, 61], 66, 65, 11))
  ],
  moods: [
    { mood: 'Neutral', shapes: finishMood(vennBody('Neutral')) },
    { mood: 'Suspicious', shapes: finishMood(vennBody('Suspicious')) }
  ]
});

// =====================================================================
// 12–14. THE PLAYER — Clerk, Commissioner, Director. Backs and badges, never a face.
// =====================================================================
const playerMap = { Neutral: 'Neutral', Smug: 'Delighted', Delighted: 'Delighted', Alarmed: 'Neutral', Sulking: 'Neutral', Suspicious: 'Neutral', Exhausted: 'Neutral' };

function clerkShapes(m) {
  const dy = m === 'Delighted' ? -2 : 0;
  return [
    p('back', C.ink, 39, 190, 36, 148, 44, 121, 62, 110, 80, 116, 98, 110, 116, 121, 124, 148, 121, 190),
    o('back', C.ink, 80, 68, 27, 29),
    p('body', '2e5675', 40, 190, 37, 148, 45, 121, 63, 110, 80, 116, 97, 110, 115, 121, 123, 148, 120, 190),
    p('body', '1e3b50', 40, 190, 37, 148, 45, 121, 60, 116, 56, 152, 55, 190),
    p('body', '1e3b50', 120, 190, 123, 148, 115, 121, 100, 116, 104, 152, 105, 190),
    p('body', C.cream, 66, 111, 94, 111, 90, 121, 80, 126, 70, 121),
    p('body', '1e3b50', 80, 128, 81.5, 128, 82.5, 186, 79, 186),
    p('body', '3a6888', 60, 128, 74, 138, 70, 152, 57, 144), p('body', '3a6888', 100, 128, 86, 138, 90, 152, 103, 144),
    o('body', C.skinD, 80, 108, 12, 9),
    o('head', C.skin, 80, 68, 24, 27), o('head', C.skinD, 54, 72, 4.5, 7), o('head', C.skinD, 106, 72, 4.5, 7),
    p('head', '1d2630', 55, 58, 62, 42, 80, 38, 94, 42, 105, 56, 104, 78, 94, 91, 80, 94, 66, 91, 56, 78),
    p('head', '2d3946', 68, 42, 84, 31, 102, 47, 92, 52, 72, 50), p('head', '3a4653', 83, 45, 97, 38, 104, 56, 96, 62, 86, 52),
    p('prop', C.red, 60, 111, 66, 111, 88, 153, 82, 155), p('prop', C.red, 100, 111, 94, 111, 72, 153, 78, 155),
    r('prop', C.goldD, 86, 146 + dy, 30, 28), r('prop', C.cream, 89, 149 + dy, 24, 22),
    p('prop', '2e5675', 94, 156 + dy, 103, 152 + dy, 113, 163 + dy, 105, 168 + dy, 94, 166 + dy), o('prop', '2e5675', 101, 174 + dy, 7, 4),
    o('prop', C.gold, 109, 151 + dy, 2.5, 2.5),
    ...(m === 'Delighted' ? [p('prop', C.gold, 118, 148, 125, 144, 123, 151), p('prop', C.gold, 120, 162, 128, 162, 127, 168)] : [])
  ];
}
portraits.push({
  id: 'player-clerk', name: 'The Clerk (you)', kind: 'player', office: 'The player', frame: 'badge-clerk', habit: 'paper', faceless: true, map: playerMap,
  joke: [r('joke', C.ink, 42, 176, 76, 11), tx('joke', C.cream, 'YOU — CLERK (UNPAID)', 44, 177, 72, 9, 6, true)],
  moods: [{ mood: 'Neutral', shapes: finishMood(clerkShapes('Neutral')) }, { mood: 'Delighted', shapes: finishMood(clerkShapes('Delighted')) }]
});

function commissionerShapes(m) {
  const dy = m === 'Delighted' ? -2 : 0;
  return [
    p('back', C.ink, 27, 190, 26, 150, 36, 122, 56, 110, 80, 117, 104, 110, 124, 122, 134, 150, 133, 190),
    o('back', C.ink, 80, 66, 27, 29),
    p('body', '1f4654', 28, 190, 27, 150, 37, 122, 56, 110, 80, 117, 104, 110, 123, 122, 133, 150, 132, 190),
    p('body', '153540', 28, 190, 27, 150, 37, 122, 55, 118, 48, 154, 47, 190),
    p('body', '153540', 132, 190, 133, 150, 123, 122, 105, 118, 112, 154, 113, 190),
    p('body', 'e8ac57', 35, 118, 63, 109, 67, 118, 40, 129), p('body', 'e8ac57', 125, 118, 97, 109, 93, 118, 120, 129),
    p('body', C.cream, 65, 110, 95, 110, 90, 121, 80, 126, 70, 121),
    p('body', '2b5868', 59, 131, 72, 142, 68, 158, 56, 148), p('body', '2b5868', 101, 131, 88, 142, 92, 158, 104, 148),
    p('body', 'c4291c', 62, 179, 98, 179, 98, 183, 62, 183),
    o('body', C.skinD, 80, 106, 12, 9),
    o('head', C.skin, 80, 66, 24, 27), o('head', C.skinD, 54, 70, 4.5, 7), o('head', C.skinD, 106, 70, 4.5, 7),
    p('head', '27282e', 55, 56, 62, 41, 80, 38, 97, 42, 105, 57, 104, 77, 93, 90, 80, 93, 67, 90, 56, 77),
    p('head', '6e7175', 55, 56, 61, 52, 63, 78, 57, 75), p('head', '6e7175', 105, 56, 99, 52, 97, 78, 103, 75),
    p('prop', C.gold, 42, 132, 59, 142, 80, 158, 101, 142, 118, 132, 118, 137, 101, 147, 80, 166, 59, 147, 42, 137),
    blob('prop', C.goldD, 80, 168 + dy, 13, 13, 10, 0), blob('prop', C.gold, 80, 167 + dy, 9.5, 9.5, 10, 0),
    p('prop', C.red, 80, 159 + dy, 86, 164 + dy, 83, 172 + dy, 77, 174 + dy, 73, 168 + dy, 75, 162 + dy),
    ...(m === 'Delighted' ? [p('prop', C.cream, 72, 158 + dy, 88, 158 + dy, 88, 161 + dy, 72, 161 + dy), p('prop', C.gold, 93, 150 + dy, 99, 145 + dy, 98, 153 + dy)] : [])
  ];
}
portraits.push({
  id: 'player-commissioner', name: 'The Commissioner (you)', kind: 'player', office: 'The player', frame: 'badge-commissioner', habit: 'ticket', faceless: true, map: playerMap,
  joke: [r('joke', C.ink, 37, 176, 86, 11), tx('joke', C.cream, 'YOU — COMMISSIONER (?)', 39, 177, 82, 9, 6, true)],
  moods: [{ mood: 'Neutral', shapes: finishMood(commissionerShapes('Neutral')) }, { mood: 'Delighted', shapes: finishMood(commissionerShapes('Delighted')) }]
});

function directorShapes(m) {
  const dy = m === 'Delighted' ? -2 : 0;
  return [
    p('back', C.ink, 20, 190, 16, 150, 28, 119, 52, 108, 80, 116, 108, 108, 132, 119, 144, 150, 140, 190),
    o('back', C.ink, 80, 66, 26, 29),
    p('body', '7a1b2a', 22, 190, 18, 150, 29, 119, 52, 108, 80, 116, 108, 108, 131, 119, 142, 150, 138, 190),
    p('body', '58121e', 22, 190, 18, 150, 29, 119, 50, 114, 44, 156, 43, 190),
    p('body', '58121e', 138, 190, 142, 150, 131, 119, 110, 114, 116, 156, 117, 190),
    p('body', C.gold, 26, 122, 50, 105, 57, 118, 34, 134), p('body', C.gold, 134, 122, 110, 105, 103, 118, 126, 134),
    p('body', C.red, 36, 124, 54, 112, 124, 186, 106, 190, 34, 136),
    p('body', C.gold, 46, 116, 114, 116, 112, 125, 48, 125),
    p('body', C.cream, 68, 109, 92, 109, 88, 121, 80, 128, 72, 121),
    p('body', '8f2233', 60, 130, 72, 142, 68, 164, 56, 150), p('body', '8f2233', 100, 130, 88, 142, 92, 164, 104, 150),
    r('body', C.gold, 20, 183, 120, 4),
    o('body', C.skinD, 80, 106, 12, 9),
    o('head', C.skin, 80, 66, 24, 27), o('head', C.skinD, 54, 70, 4.5, 7), o('head', C.skinD, 106, 70, 4.5, 7),
    p('head', '343038', 55, 57, 62, 42, 80, 38, 97, 42, 105, 57, 104, 78, 93, 91, 80, 94, 67, 91, 56, 78),
    p('head', '8a888c', 55, 58, 64, 47, 64, 72, 57, 68), p('head', '8a888c', 105, 58, 96, 47, 96, 72, 103, 68),
    p('prop', C.gold, 44, 134, 62, 146, 80, 158, 98, 146, 116, 134, 116, 139, 98, 151, 80, 164, 62, 151, 44, 139),
    blob('prop', C.goldD, 80, 171 + dy, 14.5, 14.5, 10, 0), blob('prop', C.gold, 80, 170 + dy, 10.5, 10.5, 10, 0),
    o('prop', C.redD, 80, 170 + dy, 4.5, 4.5), p('prop', C.gold, 80, 161 + dy, 88, 169 + dy, 80, 179 + dy, 72, 169 + dy),
    ...(m === 'Delighted' ? [p('prop', C.gold, 60, 148 + dy, 68, 143 + dy, 66, 152 + dy), p('prop', C.gold, 94, 143 + dy, 101, 148 + dy, 96, 152 + dy)] : [])
  ];
}
portraits.push({
  id: 'player-director', name: 'The Director (you)', kind: 'player', office: 'The player', frame: 'badge-director', habit: 'watch', faceless: true, map: playerMap,
  joke: [r('joke', C.red, 40, 176, 80, 11), tx('joke', C.cream, 'YOU — DIRECTOR (ACTING)', 42, 177, 76, 9, 6, true)],
  moods: [{ mood: 'Neutral', shapes: finishMood(directorShapes('Neutral')) }, { mood: 'Delighted', shapes: finishMood(directorShapes('Delighted')) }]
});

// =====================================================================
// 15–26. TWELVE PEOPLE AT THE WINDOW — the D64 street families, two moods each.
// =====================================================================
function pubFeatures(cfg, m) {
  const ex1 = cfg.ex1 ?? 68, ex2 = cfg.ex2 ?? 93, ey = cfg.eyeY ?? 77, my = cfg.my ?? 96;
  const white = C.cream, irisC = cfg.irisC || '352720', browC = cfg.browC || '3a2a24', lipC = cfg.lipC || '7d403b';
  const look = { Neutral: [0, 0], Smug: [2, -1], Delighted: [0, 0], Alarmed: [0, 0], Sulking: [-1, 2], Suspicious: [3, 0], Exhausted: [0, 2] }[m];
  let eyes;
  if (m === 'Delighted') eyes = [
    p('eyes', C.ink, ex1 - 8, ey, ex1 - 1, ey - 4, ex1 + 7, ey, ex1 - 1, ey + 2),
    p('eyes', C.ink, ex2 - 7, ey, ex2, ey - 4, ex2 + 8, ey, ex2, ey + 2)
  ]; else if (m === 'Alarmed') eyes = [
    o('eyes', white, ex1, ey, 7.4, 8), o('eyes', white, ex2, ey, 7.4, 8),
    o('eyes', irisC, ex1, ey + 1, 2.5, 2.7), o('eyes', irisC, ex2, ey + 1, 2.5, 2.7)
  ]; else if (m === 'Smug' || m === 'Suspicious') eyes = [
    p('eyes', white, ex1 - 8, ey - 1, ex1 - 1, ey - 4, ex1 + 8, ey - 1, ex1 + 6, ey + 3, ex1 - 5, ey + 3),
    p('eyes', white, ex2 - 8, ey - 1, ex2, ey - 4, ex2 + 8, ey - 1, ex2 + 6, ey + 3, ex2 - 5, ey + 3),
    o('eyes', irisC, ex1 + look[0], ey + look[1], 2.7, 2.5), o('eyes', irisC, ex2 + look[0], ey + look[1], 2.7, 2.5)
  ]; else if (m === 'Exhausted' || m === 'Sulking') eyes = [
    o('eyes', white, ex1, ey, 6.6, 5.4), o('eyes', white, ex2, ey, 6.6, 5.4),
    o('eyes', irisC, ex1 + look[0], ey + 1 + look[1], 2.5, 2.5), o('eyes', irisC, ex2 + look[0], ey + 1 + look[1], 2.5, 2.5),
    p('eyes', cfg.skinD, ex1 - 7, ey - 5, ex1 + 7, ey - 4, ex1 + 6, ey - 2, ex1 - 6, ey - 2),
    p('eyes', cfg.skinD, ex2 - 7, ey - 4, ex2 + 7, ey - 5, ex2 + 6, ey - 2, ex2 - 6, ey - 2)
  ]; else eyes = [
    o('eyes', white, ex1, ey, 6.8, 6.2), o('eyes', white, ex2, ey, 6.8, 6.2),
    o('eyes', irisC, ex1 + look[0], ey + look[1], 2.8, 2.8), o('eyes', irisC, ex2 + look[0], ey + look[1], 2.8, 2.8),
    p('eyes', cfg.skinD, ex1 - 7, ey - 5.5, ex1 + 7, ey - 5, ex1 + 6, ey - 3.5, ex1 - 6, ey - 3.5),
    p('eyes', cfg.skinD, ex2 - 7, ey - 5, ex2 + 7, ey - 5.5, ex2 + 6, ey - 3.5, ex2 - 6, ey - 3.5)
  ];
  const lift = m === 'Alarmed' ? -3 : m === 'Delighted' ? -2 : m === 'Exhausted' ? 2 : 0;
  const bw = cfg.browW ?? 17;
  const brows = [
    browBar('brows', ex1, ey - 11 + lift, bw, 3.3, m === 'Suspicious' ? 15 : m === 'Sulking' ? -15 : (cfg.browTilt || 4), browC),
    browBar('brows', ex2, ey - 11 + lift - (m === 'Suspicious' ? 3 : 0), bw, 3.3, m === 'Suspicious' ? -12 : m === 'Sulking' ? 14 : -(cfg.browTilt || 4), browC)
  ];
  let mouth;
  if (m === 'Delighted') mouth = mouthSmile(80, my, 18, 8, lipC, '371717', C.cream);
  else if (m === 'Alarmed') mouth = mouthO(80, my + 1, 4.6, 5.4, lipC, '371717');
  else if (m === 'Sulking') mouth = mouthFrown(80, my, 15, 3.2, lipC);
  else if (m === 'Smug') mouth = [p('mouth', lipC, 72, my - 1, 81, my + 1, 89, my - 3, 88, my + 2, 81, my + 4, 72, my + 2)];
  else if (m === 'Suspicious') mouth = [p('mouth', lipC, 73, my, 80, my - 1, 87, my + 2, 86, my + 4, 79, my + 2, 73, my + 3)];
  else if (m === 'Exhausted') mouth = [p('mouth', lipC, 73, my + 1, 80, my - 1, 88, my + 1, 87, my + 4, 80, my + 3, 73, my + 4)];
  else mouth = [p('mouth', lipC, 73, my, 80, my - 2, 87, my, 86, my + 3, 80, my + 2, 73, my + 3)];
  return [...eyes, ...brows, ...mouth];
}
function paperProp(cx, cy, rot, accent = C.red, extra = false) {
  const pts = [cx - 13, cy - 16, cx + 11, cy - 18, cx + 15, cy + 13, cx - 9, cy + 16];
  const line1 = [cx - 6, cy - 6, cx + 7, cy - 7, cx + 7, cy - 4, cx - 6, cy - 3];
  const line2 = [cx - 5, cy + 1, cx + 4, cy, cx + 4, cy + 3, cx - 5, cy + 4];
  const seal = [cx + 2, cy + 5, cx + 10, cy + 4, cx + 11, cy + 11, cx + 3, cy + 12];
  const hand = [cx - 16, cy + 8, cx - 6, cy + 5, cx - 2, cy + 14, cx - 13, cy + 18];
  const cuff = [cx - 22, cy + 8, cx - 15, cy + 6, cx - 11, cy + 15, cx - 18, cy + 19];
  const out = [
    p('prop', C.cream, ...rotPts(pts, cx, cy, rot)),
    p('prop', 'd8cfb6', ...rotPts(line1, cx, cy, rot)),
    p('prop', 'b9b09a', ...rotPts(line2, cx, cy, rot)),
    p('prop', accent, ...rotPts(seal, cx, cy, rot)),
    p('prop', C.skin, ...rotPts(hand, cx, cy, rot)),
    p('prop', C.cream, ...rotPts(cuff, cx, cy, rot))
  ];
  if (extra) out.push(p('prop', accent, ...rotPts([cx - 8, cy - 11, cx + 6, cy - 13, cx + 6, cy - 10, cx - 8, cy - 8], cx, cy, rot)));
  return out;
}
function bagProp(cfg, x, y, color, dark, tag = false) {
  return [
    p('prop', dark, x - 15, y - 12, x + 13, y - 15, x + 16, y + 16, x - 12, y + 18),
    p('prop', color, x - 13, y - 10, x + 11, y - 13, x + 13, y + 13, x - 10, y + 15),
    p('prop', 'c9b892', x - 12, y - 5, x + 12, y - 8, x + 12, y - 4, x - 12, y - 1),
    ...(tag ? [p('prop', C.cream, x - 5, y + 1, x + 4, y, x + 4, y + 8, x - 5, y + 9), o('prop', C.red, x, y + 5, 1.8, 1.8)] : [])
  ];
}
function umbrellaHat(color, dark, y, half = 50, style = 'flat') {
  if (style === 'dome') return [
    p('head', dark, 80 - half, y + 2, 80 - half * .78, y - 9, 80 - half * .32, y - 16, 80, y - 19, 80 + half * .32, y - 16, 80 + half * .78, y - 9, 80 + half, y + 2, 80, y + 5),
    p('head', color, 80 - half + 4, y + 1, 80 - half * .7, y - 7, 80 - half * .28, y - 13, 80, y - 15.5, 80 + half * .28, y - 13, 80 + half * .7, y - 7, 80 + half - 4, y + 1, 80, y + 1.5),
    p('head', color, 77, y - 19, 83, y - 19, 82, y - 25, 78, y - 25),
    p('head', dark, 79, y + 1, 82, y + 1, 82, y + 10, 79, y + 10)
  ];
  if (style === 'tilt') return [
    p('head', dark, 80 - half, y - 4, 80 - half * .2, y - 15, 80 + half, y - 1, 80 + half - 2, y + 5, 80 + half * .1, y + 2, 80 - half, y + 4),
    p('head', color, 80 - half + 5, y - 3, 80 - half * .15, y - 12, 80 + half - 5, y - 1, 80 + half * .1, y - 2, 80 - half + 5, y + 1),
    p('head', dark, 84, y - 12, 88, y - 11, 81, y + 10, 78, y + 8)
  ];
  if (style === 'ruffle') return [
    p('head', dark, 80 - half, y, 80 - half * .9, y - 5, 80 - half * .55, y - 4, 80 - half * .4, y - 12, 80, y - 10, 80 + half * .4, y - 12, 80 + half * .55, y - 4, 80 + half * .9, y - 5, 80 + half, y, 80 + half * .55, y + 6, 80 + half * .28, y + 3, 80, y + 9, 80 - half * .28, y + 3, 80 - half * .55, y + 6),
    p('head', color, 80 - half + 5, y - 1, 80 - half * .52, y - 3, 80 - half * .38, y - 8, 80, y - 7, 80 + half * .38, y - 8, 80 + half * .52, y - 3, 80 + half - 5, y - 1, 80, y + 3),
    p('head', dark, 78, y - 14, 82, y - 14, 83, y - 9, 79, y - 9),
    p('head', color, 80 - half * .56, y + 5, 80 - half * .48, y + 5, 80 - half * .5, y + 14, 80 - half * .6, y + 14),
    p('head', dark, 80 + half * .48, y + 5, 80 + half * .56, y + 5, 80 + half * .6, y + 13, 80 + half * .5, y + 13)
  ];
  return [
    p('head', dark, 80 - half, y, 80 - half * .55, y - 7, 80, y - 10, 80 + half * .55, y - 7, 80 + half, y, 80 + half * .5, y + 3, 80, y + 1, 80 - half * .5, y + 3),
    p('head', color, 80 - half + 4, y - 1, 80 - half * .5, y - 7, 80, y - 9, 80 + half * .5, y - 6, 80 + half - 4, y - 1, 80, y - 2),
    p('head', dark, 79, y - 12, 82, y - 12, 82, y + 1, 79, y + 1)
  ];
}

// Held rain umbrella: canopy above the left shoulder, visible shaft, hand wrapped around it and a small hooked grip.
// Drawn only as prop shapes so every umbrella has a handle and a hand (no floating canopy over a head).
function umbrellaProp(color, dark, skin, cuff, cx, y, half, style, gripY) {
  const can = [];
  if (style === 'dome') {
    can.push(
      p('prop', dark, cx - half, y + 2, cx - half * .78, y - 9, cx - half * .32, y - 16, cx, y - 19, cx + half * .32, y - 16, cx + half * .78, y - 9, cx + half, y + 2, cx, y + 5),
      p('prop', color, cx - half + 4, y + 1, cx - half * .7, y - 7, cx - half * .28, y - 13, cx, y - 15.5, cx + half * .28, y - 13, cx + half * .7, y - 7, cx + half - 4, y - 1, cx, y + 1.5),
      p('prop', dark, cx - 1.5, y - 19, cx + 1.5, y - 19, cx + 1, y - 25, cx - 1, y - 25)
    );
  } else if (style === 'tilt') {
    can.push(
      p('prop', dark, cx - half, y - 4, cx - half * .2, y - 15, cx + half, y - 1, cx + half - 2, y + 5, cx + half * .1, y + 2, cx - half, y + 4),
      p('prop', color, cx - half + 5, y - 3, cx - half * .15, y - 12, cx + half - 5, y - 1, cx + half * .1, y - 2, cx - half + 5, y + 1)
    );
  } else if (style === 'ruffle') {
    can.push(
      p('prop', dark, cx - half, y, cx - half * .9, y - 5, cx - half * .55, y - 4, cx - half * .4, y - 12, cx, y - 10, cx + half * .4, y - 12, cx + half * .55, y - 4, cx + half * .9, y - 5, cx + half, y, cx + half * .55, y + 6, cx + half * .28, y + 3, cx, y + 9, cx - half * .28, y + 3, cx - half * .55, y + 6),
      p('prop', color, cx - half + 5, y - 1, cx - half * .52, y - 3, cx - half * .38, y - 8, cx, y - 7, cx + half * .38, y - 8, cx + half * .52, y - 3, cx + half - 5, y - 1, cx, y + 3)
    );
  } else {
    can.push(
      p('prop', dark, cx - half, y, cx - half * .55, y - 7, cx, y - 10, cx + half * .55, y - 7, cx + half, y, cx + half * .5, y + 3, cx, y + 1, cx - half * .5, y + 3),
      p('prop', color, cx - half + 4, y - 1, cx - half * .5, y - 7, cx, y - 9, cx + half * .5, y - 6, cx + half - 4, y - 1, cx, y - 2)
    );
  }
  const top = y + 2, bottom = gripY + 24;
  return [
    ...can,
    p('prop', '4a3a30', cx - 1.6, top, cx + 1.6, top, cx + 2.2, bottom, cx - 2.2, bottom),
    o('prop', skin, cx, gripY, 7.5, 8.5),
    p('prop', cuff, cx - 9, gripY + 6, cx + 8, gripY + 6, cx + 10, gripY + 15, cx - 9, gripY + 15),
    p('prop', dark, cx - 2.2, bottom - 2, cx + 2.2, bottom - 2, cx + 5, bottom + 3, cx + 5, bottom + 8, cx + 1, bottom + 8, cx + 1, bottom + 4, cx - 2.5, bottom + 2)
  ];
}

function addPublic(cfg) {
  const second = cfg.second;
  const built = {};
  for (const m of ['Neutral', second]) {
    const ops = [
      // cut-paper shadow behind the coat only; no dark oval behind the head (it read as a beard)
      p('back', C.ink, 32, 190, 33, 151, 43, 129, 63, 119, 80, 125, 99, 119, 118, 129, 128, 151, 130, 190),
      ...cfg.body(m),
      ...cfg.head(m),
      ...pubFeatures(cfg, m),
      ...cfg.prop(m)
    ];
    built[m] = finishMood(ops);
  }
  const map = { Neutral: 'Neutral', Smug: second === 'Smug' ? 'Smug' : 'Neutral', Delighted: second === 'Delighted' ? 'Delighted' : 'Neutral', Alarmed: second === 'Alarmed' ? 'Alarmed' : 'Neutral', Sulking: second === 'Sulking' ? 'Sulking' : 'Neutral', Suspicious: second === 'Suspicious' ? 'Suspicious' : 'Neutral', Exhausted: second === 'Exhausted' ? 'Exhausted' : 'Neutral' };
  portraits.push({
    id: cfg.id, name: cfg.name, kind: 'public', office: cfg.office, frame: cfg.frame, habit: cfg.habit, map,
    joke: cfg.joke,
    moods: [{ mood: 'Neutral', shapes: built.Neutral }, { mood: second, shapes: built[second] }]
  });
}

// Porter 1 / Rain scarf — flat rain canopy, white scarf, ochre coat, tagged satchel.
addPublic({
  id: 'porter-scarf', name: 'Porter 1 / Rain scarf', office: 'Archive pavement', frame: 'complaint-porter', habit: 'bag', second: 'Suspicious',
  skin: 'c58a64', skinD: 'a26a4b', irisC: '2d221c', browC: '6d5a4e', lipC: '7c423b', browTilt: -3,
  joke: [r('joke', C.ink, 34, 176, 80, 11), tx('joke', C.cream, 'COMPLAINT 01 · UMBRELLA', 36, 177, 76, 9, 5, true)],
  body: m => [
    p('body', 'b9762c', 30, 190, 32, 150, 42, 128, 62, 118, 80, 124, 98, 118, 118, 128, 128, 150, 130, 190),
    p('body', '8f5a1e', 30, 190, 32, 150, 42, 128, 58, 122, 52, 160, 50, 190),
    p('body', '8f5a1e', 130, 190, 128, 150, 118, 128, 102, 122, 108, 160, 110, 190),
    neckPoly('a26a4b', 90, 132, 18, 26),
    p('body', C.cream, 64, 121, 96, 121, 88, 142, 80, 150, 72, 142),
    p('body', C.cream, 70, 126, 76, 144, 80, 152, 84, 144, 90, 126, 86, 162, 80, 170, 74, 162),
    p('body', '6a4421', 94, 124, 99, 128, 80, 168, 76, 166)
  ],
  head: m => [
    o('head', 'c58a64', 80, 73, 23, 25), o('head', 'a26a4b', 56, 78, 4, 6), o('head', 'a26a4b', 104, 78, 4, 6),
    blob('head', 'e9e4d8', 80, 51, 27, 15, 9, .08), o('head', 'f3efe2', 58, 66, 7, 13), o('head', 'f3efe2', 102, 66, 7, 13),
    o('head', 'f0ece0', 80, 89, 15, 7), p('head', 'd9d3c5', 67, 104, 73, 112, 80, 118, 87, 112, 93, 104, 86, 110, 80, 112, 74, 110),
    o('head', 'a26a4b', 80, 83, 3.5, 4)
  ],
  prop: m => [
    ...bagProp({}, 122, 151 + (m === 'Suspicious' ? 2 : 0), 'b78d55', '6a4b2b', true),
    ...umbrellaProp('dfbd85', '8f693e', 'c58a64', 'b9762c', 34, 26, 30, 'flat', 146)
  ]
});

// Porter 2 / Rain long coat — tall, long dark hair, teal canopy, slate coat, teal satchel.
addPublic({
  id: 'porter-longcoat', name: 'Porter 2 / Rain long coat', office: 'Archive pavement', frame: 'complaint-porter', habit: 'bag', second: 'Exhausted',
  skin: 'e5c1a7', skinD: 'c39a80', irisC: '3a2a20', browC: '3a2c26', lipC: '8f4a45', browTilt: -2,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 02 · SHELTER', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '5c7480', 40, 190, 38, 148, 46, 126, 64, 117, 96, 117, 114, 126, 122, 148, 120, 190),
    p('body', '3e5560', 40, 190, 38, 148, 46, 126, 62, 121, 58, 158, 56, 190),
    p('body', '3e5560', 120, 190, 122, 148, 114, 126, 98, 121, 102, 158, 104, 190),
    neckPoly('c39a80', 90, 132, 18, 26),
    p('body', C.cream, 66, 120, 94, 120, 88, 140, 80, 148, 72, 140),
    p('body', '327f82', 74, 148, 86, 148, 85, 190, 75, 190),
    p('body', '21575a', 56, 128, 61, 131, 112, 176, 108, 180),
    o('body', C.cream, 79, 139, 2, 2), o('body', C.cream, 81, 151, 2, 2), o('body', C.cream, 82, 163, 2, 2)
  ],
  head: m => [
    o('head', 'e5c1a7', 80, 73, 21, 26), o('head', 'c39a80', 58, 78, 4, 6), o('head', 'c39a80', 102, 78, 4, 6),
    p('head', '3a2c26', 55, 60, 64, 44, 80, 40, 97, 45, 105, 60, 107, 96, 96, 114, 91, 90, 93, 58, 80, 52, 67, 58, 69, 90, 64, 114, 53, 96),
    p('head', '524039', 60, 51, 80, 44, 100, 51, 96, 59, 80, 54, 64, 59),
    o('head', 'c39a80', 80, 84, 3.2, 4.5)
  ],
  prop: m => [
    ...bagProp({}, 124, 148 + (m === 'Exhausted' ? 3 : 0), '3c8e91', '21575a', false),
    ...umbrellaProp('3c8e91', '21575a', 'e5c1a7', '5c7480', 36, 34, 28, 'dome', 148)
  ]
});

// Porter 3 / Rain rolled sleeves — stocky crop, warm canopy, burnt orange coat, satchel.
addPublic({
  id: 'porter-crops', name: 'Porter 3 / Rain rolled sleeves', office: 'Iron Ring pavement', frame: 'complaint-porter', habit: 'bag', second: 'Smug',
  skin: 'd39a76', skinD: 'b17a5b', irisC: '2b211b', browC: '2b2420', lipC: '7d403b', browTilt: 5,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 03 · SHELTER', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', 'b55e22', 24, 190, 24, 146, 36, 123, 58, 113, 102, 113, 124, 123, 136, 146, 136, 190),
    p('body', '8a4314', 24, 190, 24, 146, 36, 123, 54, 118, 48, 156, 46, 190),
    p('body', '8a4314', 136, 190, 136, 146, 124, 123, 106, 118, 112, 156, 114, 190),
    neckPoly('b17a5b', 90, 132, 18, 26),
    p('body', C.cream, 62, 117, 98, 117, 90, 138, 80, 148, 70, 138),
    p('body', 'd39a76', 28, 158, 48, 150, 58, 174, 38, 180),
    p('body', 'd39a76', 132, 158, 112, 150, 102, 174, 122, 180),
    p('body', C.cream, 27, 168, 47, 160, 53, 178, 39, 184),
    p('body', C.cream, 133, 168, 113, 160, 107, 178, 121, 184),
    p('body', '6a4421', 54, 126, 59, 129, 116, 170, 112, 174)
  ],
  head: m => [
    o('head', 'd39a76', 80, 73, 24, 25), o('head', 'b17a5b', 55, 78, 4.5, 6.5), o('head', 'b17a5b', 105, 78, 4.5, 6.5),
    p('head', '2b2420', 56, 60, 62, 46, 80, 42, 98, 46, 104, 61, 101, 72, 94, 59, 80, 55, 66, 59, 59, 72),
    o('head', 'b17a5b', 80, 83, 4.2, 4.8)
  ],
  prop: m => [
    ...bagProp({}, 122, 152 + (m === 'Smug' ? -2 : 0), 'b58b52', '654726', false),
    ...umbrellaProp('e0c08a', '7b5a34', 'd39a76', 'd39a76', 34, 30, 30, 'tilt', 146)
  ]
});

// Porter 4 / Rain bun — Black woman, high bun, red coat, cream canopy, tan tote.
addPublic({
  id: 'porter-bun', name: 'Porter 4 / Rain bun', office: 'Lantern pavement', frame: 'complaint-porter', habit: 'bag', second: 'Delighted',
  skin: '7f4c36', skinD: '613828', irisC: '201614', browC: '1c1a1c', lipC: '8d342d', browTilt: 2,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 04 · SHELTER', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', 'a3242c', 33, 190, 35, 146, 45, 125, 63, 117, 97, 117, 115, 125, 125, 146, 127, 190),
    p('body', '781a20', 33, 190, 35, 146, 45, 125, 61, 120, 55, 158, 53, 190),
    p('body', '781a20', 127, 190, 125, 146, 115, 125, 99, 120, 105, 158, 107, 190),
    neckPoly('613828', 90, 132, 18, 26),
    p('body', C.cream, 65, 120, 95, 120, 88, 142, 80, 151, 72, 142),
    p('body', C.gold, 73, 146, 87, 146, 87, 150, 73, 150),
    p('body', '4f3b25', 96, 128, 101, 132, 80, 170, 76, 168)
  ],
  head: m => [
    o('head', '7f4c36', 80, 73, 22, 25), o('head', '613828', 57, 78, 4, 6), o('head', '613828', 103, 78, 4, 6),
    p('head', '1c1a1c', 56, 61, 64, 44, 80, 40, 97, 45, 104, 62, 102, 76, 95, 61, 80, 56, 65, 61, 58, 76),
    o('head', '1c1a1c', 82, 34, 14, 12), o('head', '2e2a2e', 78, 31, 8, 5),
    o('head', C.gold, 59, 79, 2.2, 3), o('head', C.gold, 101, 79, 2.2, 3),
    o('head', '613828', 80, 84, 4, 4.8), p('head', 'b95c50', 76, 91, 80, 92.5, 84, 91, 80, 95)
  ],
  prop: m => [
    ...bagProp({}, 123, 150 + (m === 'Delighted' ? -3 : 0), 'd3ae73', '7a5b33', true),
    ...umbrellaProp('e6d8b5', '8f805f', '7f4c36', 'a3242c', 36, 32, 29, 'ruffle', 148)
  ]
});

// Conductor 1 / Permit retiree — bald crown, white sides, long navy coat, permit paper.
addPublic({
  id: 'conductor-retiree', name: 'Conductor 1 / Permit retiree', office: 'Night-line platform', frame: 'complaint-conductor', habit: 'form', second: 'Sulking',
  skin: 'e3b89a', skinD: 'bf9477', irisC: '36414a', browC: 'b4b1a8', lipC: '7f4640', browTilt: -3, ex1: 69, ex2: 92, eyeY: 71, my: 90,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 05 · PERMIT', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '2e4658', 33, 190, 34, 148, 43, 124, 60, 114, 80, 122, 100, 114, 117, 124, 126, 148, 127, 190),
    p('body', '1e3140', 33, 190, 34, 148, 43, 124, 58, 120, 52, 156, 50, 190),
    p('body', '1e3140', 127, 190, 126, 148, 117, 124, 102, 120, 108, 156, 110, 190),
    p('body', '2e4658', 44, 134, 32, 100, 58, 116, 60, 128), p('body', '2e4658', 116, 134, 128, 100, 102, 116, 100, 128),
    neckPoly('bf9477', 90, 132, 18, 26),
    p('body', C.cream, 64, 118, 96, 118, 88, 138, 80, 147, 72, 138),
    p('body', '4a6170', 72, 148, 88, 148, 86, 190, 74, 190),
    o('body', C.gold, 88, 158, 1.8, 1.8), o('body', C.gold, 88, 168, 1.8, 1.8), o('body', C.gold, 88, 178, 1.8, 1.8),
    p('body', 'b78d55', 118, 151, 132, 149, 134, 172, 120, 174)
  ],
  head: m => [
    o('head', 'e3b89a', 80, 70, 20, 26), o('head', 'bf9477', 57, 75, 4.5, 6.5), o('head', 'bf9477', 103, 75, 4.5, 6.5),
    o('head', 'd9dbd5', 52, 68, 9, 13), o('head', 'd9dbd5', 108, 68, 9, 13),
    p('head', 'd9dbd5', 55, 68, 58, 46, 66, 43, 72, 58, 63, 78), p('head', 'd9dbd5', 105, 68, 102, 46, 94, 43, 88, 58, 97, 78),
    o('head', 'bf9477', 80, 79, 3.8, 4.6),
    p('head', 'd9dbd5', 78, 82, 68, 82, 62, 88, 72, 90, 78, 86),
    p('head', 'd9dbd5', 82, 82, 92, 82, 98, 88, 88, 90, 82, 86)
  ],
  prop: m => paperProp(124, 151 + (m === 'Sulking' ? 3 : 0), 7, C.red, m === 'Sulking')
});

// Conductor 2 / Permit bob — Black woman, bob, teal short coat, satchel with permit.
addPublic({
  id: 'conductor-bob', name: 'Conductor 2 / Permit bob', office: 'Lantern platform', frame: 'complaint-conductor', habit: 'form', second: 'Alarmed',
  skin: '81503a', skinD: '623a2a', irisC: '221715', browC: '211d1e', lipC: '853c34', browTilt: 3,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 06 · TWO PERMITS', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '2b7d72', 30, 190, 22, 150, 42, 120, 62, 112, 80, 121, 98, 112, 118, 120, 138, 150, 130, 190),
    p('body', '1f5c55', 30, 190, 22, 150, 42, 120, 58, 118, 52, 156, 48, 190),
    p('body', '1f5c55', 130, 190, 138, 150, 118, 120, 102, 118, 108, 156, 112, 190),
    p('body', '2b7d72', 20, 190, 28, 153, 132, 153, 140, 190),
    neckPoly('623a2a', 90, 132, 18, 26),
    p('body', C.cream, 64, 118, 96, 118, 88, 138, 80, 147, 72, 138),
    p('body', 'd0a660', 58, 126, 62, 130, 112, 170, 108, 174),
    p('body', 'c4291c', 78, 150, 86, 150, 86, 174, 78, 174),
    o('body', C.gold, 82, 160, 1.8, 1.8), o('body', C.gold, 82, 168, 1.8, 1.8)
  ],
  head: m => [
    o('head', '81503a', 80, 73, 20, 24),
    blob('head', '25202a', 80, 54, 34, 21, 10, .05),
    p('head', '25202a', 42, 60, 62, 50, 66, 80, 48, 96, 34, 86),
    p('head', '25202a', 118, 60, 98, 50, 94, 80, 112, 96, 126, 86),
    p('head', '2d2732', 60, 48, 80, 40, 100, 48, 98, 66, 80, 60, 62, 66),
    o('head', '623a2a', 80, 82, 4, 4.8)
  ],
  prop: m => [
    ...paperProp(120, 145 + (m === 'Alarmed' ? 2 : 0), -4, C.red, m === 'Alarmed'),
    ...bagProp({}, 124, 166, '2b7d72', '1a4842', false)
  ]
});

// Conductor 3 / Permit short coat — pale, cream cap, blue flared coat, permit paper.
addPublic({
  id: 'conductor-cap', name: 'Conductor 3 / Permit short coat', office: 'Iron Ring platform', frame: 'complaint-conductor', habit: 'form', second: 'Delighted',
  skin: 'f0c9ad', skinD: 'cfa486', irisC: '3a4650', browC: '8a744e', lipC: '8e4b46', browTilt: -1,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 07 · SHORT COAT', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '2b5f7c', 38, 190, 34, 148, 46, 124, 64, 116, 96, 116, 114, 124, 126, 148, 122, 190),
    p('body', '1d435c', 38, 190, 34, 148, 46, 124, 62, 119, 52, 158, 46, 190),
    p('body', '1d435c', 122, 190, 126, 148, 114, 124, 98, 119, 108, 158, 114, 190),
    p('body', '3c7b96', 40, 148, 120, 148, 134, 184, 26, 184),
    neckPoly('cfa486', 90, 132, 18, 26),
    p('body', C.cream, 64, 118, 96, 118, 88, 138, 80, 147, 72, 138),
    p('body', C.gold, 67, 138, 80, 148, 93, 138, 93, 143, 80, 153, 67, 143),
    p('body', C.gold, 72, 154, 88, 154, 88, 158, 72, 158)
  ],
  head: m => [
    o('head', 'f0c9ad', 80, 73, 22, 25), o('head', 'cfa486', 57, 78, 4, 6), o('head', 'cfa486', 103, 78, 4, 6),
    p('head', 'd9c08a', 56, 62, 60, 51, 80, 46, 100, 51, 104, 62, 101, 72, 94, 60, 80, 57, 66, 60, 59, 72),
    p('head', 'f0dcb0', 46, 48, 54, 33, 80, 29, 106, 33, 114, 48, 80, 44),
    p('head', '8a744e', 38, 47, 118, 45, 121, 52, 40, 55),
    p('head', 'f0dcb0', 72, 41, 80, 34, 88, 41, 80, 45),
    o('head', 'cfa486', 80, 82, 3.6, 4.6)
  ],
  prop: m => paperProp(124, 151 + (m === 'Delighted' ? -4 : 0), m === 'Delighted' ? 11 : 6, C.red, m === 'Delighted')
});

// Conductor 4 / Permit wrap — grey hair, pale blue wrap, ochre long coat, satchel.
addPublic({
  id: 'conductor-wrap', name: 'Conductor 4 / Permit wrap', office: 'Archive platform', frame: 'complaint-conductor', habit: 'form', second: 'Exhausted',
  skin: 'd9a98b', skinD: 'b9896b', irisC: '39434a', browC: '8c8783', lipC: '84463f', browTilt: -2,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'COMPLAINT 08 · TWO PERMITS', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', 'b06e2a', 28, 190, 24, 158, 20, 138, 44, 120, 62, 114, 80, 121, 98, 114, 116, 124, 124, 150, 126, 190),
    p('body', '84511b', 28, 190, 24, 158, 20, 138, 44, 120, 56, 126, 46, 156, 46, 190),
    p('body', '84511b', 126, 190, 124, 150, 116, 124, 102, 124, 108, 156, 110, 190),
    neckPoly('b9896b', 90, 132, 18, 26),
    p('body', C.cream, 64, 118, 96, 118, 88, 139, 80, 148, 72, 139),
    p('body', '9fc1c5', 60, 116, 100, 116, 104, 137, 86, 146, 80, 132, 74, 146, 56, 137),
    p('body', '9fc1c5', 34, 134, 58, 118, 80, 132, 66, 150),
    p('body', '7fa6aa', 44, 130, 54, 130, 42, 174, 30, 164),
    p('body', '6a4421', 96, 128, 101, 132, 118, 170, 114, 174)
  ],
  head: m => [
    o('head', 'd9a98b', 80, 74, 21, 24), o('head', 'b9896b', 57, 79, 4, 6), o('head', 'b9896b', 103, 79, 4, 6),
    o('head', 'c3c5c0', 56, 70, 6, 10), o('head', 'c3c5c0', 104, 70, 6, 10),
    p('head', '9fc1c5', 54, 56, 58, 30, 80, 24, 102, 30, 108, 56, 104, 64, 58, 64),
    p('head', '7fa6aa', 52, 57, 108, 55, 110, 65, 52, 67),
    p('head', 'b7d3d6', 96, 40, 112, 34, 118, 48, 104, 54),
    p('head', '7fa6aa', 104, 56, 116, 52, 128, 88, 126, 118, 114, 122, 112, 90),
    o('head', 'b9896b', 80, 82, 3.8, 4.8)
  ],
  prop: m => [
    ...bagProp({}, 124, 155 + (m === 'Exhausted' ? 3 : 0), 'b06e2a', '6f4315', false),
    ...paperProp(116, 144 + (m === 'Exhausted' ? 3 : 0), -6, C.red, false).slice(0, 4)
  ]
});

// Reader 1 / Form bun — dark bun, teal long dress, dark shoulder bag, form in hand.
addPublic({
  id: 'reader-bun', name: 'Reader 1 / Form bun', office: 'Records queue', frame: 'complaint-reader', habit: 'form', second: 'Suspicious',
  skin: 'c99572', skinD: 'a77658', irisC: '2f211b', browC: '221d20', lipC: '87413c', browTilt: 2,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'FORM 12 · READ AT A STOP', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '2f6b6b', 36, 190, 36, 150, 46, 125, 64, 116, 96, 116, 114, 125, 124, 150, 124, 190),
    p('body', '1e4c4e', 36, 190, 36, 150, 46, 125, 62, 120, 56, 158, 54, 190),
    p('body', '1e4c4e', 124, 190, 124, 150, 114, 125, 98, 120, 104, 158, 106, 190),
    neckPoly('a77658', 90, 132, 18, 26),
    p('body', C.cream, 64, 119, 96, 119, 88, 140, 80, 149, 72, 140),
    p('body', '1c3f42', 74, 148, 86, 148, 86, 190, 74, 190),
    p('body', '4f3b2b', 56, 132, 61, 135, 114, 172, 110, 176)
  ],
  head: m => [
    o('head', 'c99572', 80, 72, 21, 25), o('head', 'a77658', 58, 78, 4, 6), o('head', 'a77658', 102, 78, 4, 6),
    p('head', '221d20', 57, 59, 65, 44, 80, 39, 96, 44, 104, 59, 102, 76, 93, 60, 80, 55, 67, 60, 58, 76),
    o('head', '221d20', 80, 32, 16, 14), o('head', '3a3037', 77, 27, 9, 6),
    p('head', C.gold, 64, 22, 98, 36, 96, 39, 62, 26), p('head', C.gold, 66, 42, 98, 22, 99, 26, 68, 45),
    o('head', 'a77658', 80, 81, 3.6, 4.4)
  ],
  prop: m => paperProp(124, 150 + (m === 'Suspicious' ? 2 : 0), 5, C.red, m === 'Suspicious')
});

// Reader 2 / Form vest — older man, balding brown sides, ochre vest, shirt sleeves, satchel and form.
addPublic({
  id: 'reader-vest', name: 'Reader 2 / Form vest', office: 'Ministry lobby', frame: 'complaint-reader', habit: 'form', second: 'Smug',
  skin: 'e2b08e', skinD: 'bf8e6d', irisC: '35271f', browC: '5f4634', lipC: '7e433c', browTilt: 3,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'FORM 12 · TWO STRIPES', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', 'e8e0cc', 32, 190, 33, 148, 42, 126, 61, 116, 80, 123, 99, 116, 118, 126, 128, 148, 128, 190),
    p('body', 'c9bfa7', 32, 190, 33, 148, 42, 126, 58, 122, 52, 158, 50, 190),
    p('body', 'c9bfa7', 128, 190, 128, 148, 118, 126, 102, 122, 108, 158, 110, 190),
    neckPoly('bf8e6d', 90, 132, 18, 26),
    p('body', 'b07a2e', 52, 190, 52, 126, 68, 114, 92, 114, 108, 126, 108, 190),
    p('body', '84581d', 52, 190, 52, 126, 68, 114, 72, 128, 66, 160, 64, 190),
    p('body', 'e8e0cc', 68, 117, 80, 142, 92, 117, 88, 154, 80, 160, 72, 154),
    o('body', C.gold, 87, 144, 1.8, 1.8), o('body', C.gold, 87, 154, 1.8, 1.8), o('body', C.gold, 87, 164, 1.8, 1.8),
    p('body', '2f4c66', 66, 176, 94, 176, 96, 190, 64, 190),
    p('body', '6a4b2b', 58, 132, 63, 135, 80, 165, 76, 169)
  ],
  head: m => [
    o('head', 'e2b08e', 80, 72, 24, 23),
    o('head', '5f4634', 53, 62, 8, 11), o('head', '5f4634', 107, 62, 8, 11),
    p('head', '5f4634', 55, 65, 61, 48, 68, 47, 65, 75, 58, 80), p('head', '5f4634', 105, 65, 99, 48, 92, 47, 95, 75, 102, 80),
    o('head', C.goldD, 67, 77, 12, 11), o('head', C.cream, 67, 77, 9, 8), o('head', C.goldD, 93, 77, 12, 11), o('head', C.cream, 93, 77, 9, 8),
    p('head', C.goldD, 78, 75, 82, 75, 82, 78, 78, 78),
    o('head', 'bf8e6d', 80, 83, 4.4, 5),
    p('head', '5f4634', 70, 98, 90, 98, 87, 104, 80, 109, 73, 104)
  ],
  prop: m => [
    p('prop', 'b58b52', 28, 158, 48, 146, 64, 162, 60, 180, 30, 182),
    ...bagProp({}, 56, 160, 'b58b52', '654726', false),
    ...paperProp(118, 147 + (m === 'Smug' ? -2 : 0), -5, C.red, m === 'Smug')
  ]
});

// Reader 3 / Form elder — long white hair, red long dress, cream shawl, form.
addPublic({
  id: 'reader-elder', name: 'Reader 3 / Form elder', office: 'Archive steps', frame: 'complaint-reader', habit: 'form', second: 'Sulking',
  skin: 'e6bca4', skinD: 'c39a82', irisC: '3c4a50', browC: 'c7c5be', lipC: '84443f', browTilt: -3,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'FORM 12 · READ THE NEWS', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', 'a6202a', 32, 190, 34, 148, 44, 125, 62, 117, 98, 117, 116, 125, 126, 148, 128, 190),
    p('body', '79161e', 32, 190, 34, 148, 44, 125, 60, 120, 54, 158, 52, 190),
    p('body', '79161e', 128, 190, 126, 148, 116, 125, 100, 120, 106, 158, 108, 190),
    neckPoly('c39a82', 90, 132, 18, 26),
    p('body', 'e9e1cf', 50, 124, 66, 113, 80, 124, 94, 113, 110, 124, 112, 147, 96, 155, 80, 138, 64, 155, 48, 147),
    p('body', 'e9e1cf', 24, 128, 50, 122, 64, 150, 30, 154), p('body', 'e9e1cf', 136, 128, 110, 122, 96, 150, 130, 154),
    p('body', 'cfc6b2', 62, 130, 68, 142, 73, 152, 76, 136)
  ],
  head: m => [
    o('head', 'e6bca4', 80, 73, 22, 25), o('head', 'c39a82', 57, 78, 4, 6), o('head', 'c39a82', 103, 78, 4, 6),
    p('head', 'dedfd8', 55, 64, 61, 43, 80, 37, 99, 43, 105, 64, 109, 109, 96, 117, 94, 78, 80, 55, 66, 78, 64, 117, 51, 109),
    p('head', 'f0f1eb', 65, 46, 80, 38, 95, 46, 91, 54, 80, 49, 69, 54),
    o('head', 'c39a82', 80, 82, 3.6, 4.6)
  ],
  prop: m => paperProp(124, 152 + (m === 'Sulking' ? 3 : 0), 6, C.red, m === 'Sulking')
});

// Reader 4 / Form braid — long brown braid, teal short coat, pale bag, form.
addPublic({
  id: 'reader-braid', name: 'Reader 4 / Form braid', office: 'Lantern counter', frame: 'complaint-reader', habit: 'form', second: 'Alarmed',
  skin: 'c98f6d', skinD: 'a87053', irisC: '2e221b', browC: '4a3224', lipC: '85413c', browTilt: 2,
  joke: [r('joke', C.ink, 35, 176, 78, 11), tx('joke', C.cream, 'FORM 12 · UNREAD FORMS', 37, 177, 74, 9, 5, true)],
  body: m => [
    p('body', '2f6f68', 34, 190, 36, 148, 46, 125, 63, 117, 97, 117, 114, 125, 124, 148, 126, 190),
    p('body', '1f504b', 34, 190, 36, 148, 46, 125, 62, 120, 56, 158, 54, 190),
    p('body', '1f504b', 126, 190, 124, 148, 114, 125, 98, 120, 104, 158, 106, 190),
    neckPoly('a87053', 90, 132, 18, 26),
    p('body', C.cream, 64, 118, 96, 118, 88, 139, 80, 148, 72, 139),
    p('body', '4f3b2b', 95, 124, 100, 128, 78, 170, 74, 168),
    p('body', '9fc1c5', 62, 155, 80, 152, 82, 176, 64, 179)
  ],
  head: m => [
    o('head', 'c98f6d', 80, 72, 22, 25), o('head', 'a87053', 57, 78, 4, 6), o('head', 'a87053', 103, 78, 4, 6),
    p('head', '4a3224', 56, 60, 64, 43, 80, 39, 97, 44, 104, 60, 104, 80, 96, 72, 93, 58, 80, 54, 67, 58, 64, 72, 56, 80),
    p('head', '6b4529', 101, 46, 116, 54, 124, 90, 138, 128, 130, 136, 112, 94, 98, 62),
    p('head', '4a3224', 120, 80, 130, 84, 128, 96, 117, 92), p('head', '6b4529', 126, 118, 135, 120, 132, 134, 122, 130),
    p('head', 'd7a84e', 121, 132, 135, 128, 134, 135, 121, 139),
    o('head', 'a87053', 80, 82, 3.8, 4.6)
  ],
  prop: m => paperProp(124, 151 + (m === 'Alarmed' ? 2 : 0), 6, C.red, m === 'Alarmed')
});

// ---------- Public speaker names from Overheard.json mapped to the twelve faces ----------
globalThis.PUBLIC_MAP = [
  ['Clerk', 'conductor-retiree'], ['Old clerk', 'conductor-retiree'], ['Porter', 'porter-scarf'], ['Night porter', 'porter-scarf'],
  ['Caretaker', 'porter-scarf'], ['Ward cleaner', 'porter-scarf'], ['Nurse', 'porter-longcoat'], ['Mother', 'porter-bun'],
  ['Ticket girl', 'porter-crops'], ['Signwriter', 'reader-braid'], ['Bookbinder', 'reader-bun'], ['Archivist', 'reader-vest'],
  ['Commissioner', 'conductor-bob'], ['Usher', 'conductor-cap'], ['Foundry hand', 'conductor-bob'], ['Cook', 'porter-bun'],
  ['Diner', 'reader-elder'], ['Baker', 'porter-scarf'], ['Tea seller', 'reader-bun'], ['Bottle girl', 'porter-crops'],
  ['Lamplighter', 'reader-vest']
];

// MORE_PORTRAITS

// ---------- Build JSON and preview ----------

// Resolve a portrait's mood map: every MoodBook expression must land on a drawn mood.
function resolveMap(def, drawn) {
  const map = {};
  for (const m of MOODS) {
    const to = def.map && def.map[m] ? def.map[m] : m;
    map[m] = drawn.includes(to) ? to : drawn[0];
  }
  return map;
}
function buildDeck() {
  const deck = { width: W, height: H, maxShapes: MAX, moods: MOODS, parts: PARTS, frames, portraits: [] };
  for (const def of portraits) {
    const drawn = def.moods.map(x => x.mood);
    deck.portraits.push({
      id: def.id, name: def.name, kind: def.kind, office: def.office, frame: def.frame,
      habit: def.habit, faceless: !!def.faceless, joke: def.joke || [],
      moods: def.moods,
      moodMap: MOODS.map(m => ({ from: m, to: resolveMap(def, drawn)[m] }))
    });
  }
  deck.publicMap = (globalThis.PUBLIC_MAP || []).map(([speaker, portrait]) => ({ speaker, portrait }));
  return deck;
}

function esc(s) { return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;'); }

function previewHtml(deck) {
  const data = JSON.stringify(deck).replace(/</g, '\\u003c');
  return `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Department of Order — Portraits (D108) preview</title>
<style>
  :root { --ink:#0d0f12; --paper:#f6ecd4; --red:#c4291c; --gold:#e8ac57; --muted:#b4bbb8; }
  * { box-sizing: border-box; }
  body { margin:0; background:#161b1f; color:#f6ecd4; font-family:system-ui, "Segoe UI", sans-serif; }
  header { padding:18px 22px 12px; border-bottom:5px solid var(--red); background:#0d0f12; position:sticky; top:0; z-index:20; }
  header h1 { margin:0; font-size:22px; letter-spacing:.05em; text-transform:uppercase; }
  header p { margin:5px 0 10px; color:#b4bbb8; font-size:13px; }
  .controls { display:flex; flex-wrap:wrap; gap:8px 18px; align-items:center; font-size:13px; }
  .controls label { display:flex; gap:6px; align-items:center; cursor:pointer; }
  .controls select, .controls button { font:inherit; background:#24282d; color:#f6ecd4; border:1px solid #4a5055; padding:3px 7px; border-radius:3px; }
  main { padding:16px 22px 60px; }
  section { margin:0 0 30px; }
  h2 { font-size:17px; letter-spacing:.04em; text-transform:uppercase; margin:0 0 4px; color:#fff; border-bottom:2px solid #4a5055; padding-bottom:6px; }
  .sub { color:#b4bbb8; font-size:13px; margin:6px 0 12px; }
  .grid { display:flex; flex-wrap:wrap; gap:10px; align-items:flex-start; }
  .card { background:#24282d; border:1px solid #3a3f43; padding:7px; border-radius:3px; }
  .card .pic { line-height:0; }
  .card figcaption { font-size:11px; margin-top:6px; color:#f6ecd4; max-width:150px; }
  .card small { display:block; color:#9aa3a6; font-size:10px; margin-top:1px; }
  .row { display:flex; flex-wrap:wrap; gap:16px; align-items:flex-end; }
  .sizeTag { font-size:10px; text-align:center; color:#b4bbb8; margin-top:3px; letter-spacing:.05em; text-transform:uppercase; }
  .liveWrap { display:flex; flex-wrap:wrap; gap:12px; }
  .liveBox { background:#24282d; border:1px solid #3a3f43; padding:6px; border-radius:3px; text-align:center; }
  .liveBox .lbl { font-size:10px; color:#b4bbb8; margin-top:4px; }
  .silhouette .art * { fill:#0d0f12 !important; }
  .silhouette .frameLayer, .silhouette .jokeLayer { display:none; }
  .silhouette .bg { fill:#e7ddc4 !important; }
  .stage { background:#0d0f12; border:3px solid #c4291c; display:inline-block; padding:4px; }
  .stage svg { display:block; }
  .note { color:#b4bbb8; font-size:12px; margin-top:6px; }
  .tag { display:inline-block; padding:1px 6px; border:1px solid #4a5055; border-radius:9px; font-size:10px; color:#b4bbb8; margin-left:4px; }
  .sheetLine { display:flex; flex-wrap:wrap; gap:8px; align-items:center; }
  .sheetItem { text-align:center; font-size:11px; }
  .sheetItem svg { display:block; margin:0 auto 3px; }
  .frameSample { background:#24282d; padding:6px; border:1px solid #3a3f43; }
  .frameSample svg { display:block; }
  .missing { color:#ff9f84; }
</style>
</head>
<body>
<header>
  <h1>Department of Order — Portraits</h1>
  <p>D108 · 160×190 cut-paper busts · every drawing uses at most 45 shapes and the seven named parts.</p>
  <div class="controls">
    <label><input id="contrast" type="checkbox"> High contrast</label>
    <label><input id="reduced" type="checkbox"> Reduced motion (still, mood still changes)</label>
    <label><input id="silhouette" type="checkbox"> Silhouette only</label>
    <label><input id="talk" type="checkbox" checked> Talking mouths</label>
    <label>Live mood <select id="moodSel"></select></label>
    <button id="jumpBtn" type="button">Change mood / jump</button>
    <span id="status" class="note"></span>
  </div>
</header>
<main>
  <section id="sec-live">
    <h2>1 · Living row — moving, talking, blinking, habits</h2>
    <p class="sub">Bust (150×180), Card (64×76) and Chip (34×34, head only). The mouth follows a synthetic speech level, eyes blink, heads breathe, each person's own habit moves their prop and a mood change makes them jump. Switch Reduced motion above: everything becomes still, but a mood change still redraws the new expression.</p>
    <div id="liveRow" class="liveWrap"></div>
    <div class="note" id="liveNote"></div>
  </section>
  <section id="sec-sheet">
    <h2>2 · Every portrait, every drawn mood</h2>
    <p class="sub">Full sheet in the order of the cast, the radio, the missing clerk, the player and the twelve people at the window. Each caption names the portrait and its drawn mood.</p>
    <div id="fullSheet" class="grid"></div>
  </section>
  <section id="sec-silhouettes">
    <h2>3 · Silhouettes</h2>
    <p class="sub">Every portrait as black cut paper on a pale wall, tested so any six people can be told apart.</p>
    <div id="silhouettes" class="grid"></div>
  </section>
  <section id="sec-sizes">
    <h2>4 · All three sizes and high contrast</h2>
    <p class="sub">Chips are head only and remain legible at 34 px. High contrast follows Letterpress's palette swap.</p>
    <div id="sizes" class="row"></div>
  </section>
  <section id="sec-frames">
    <h2>5 · Frame styles</h2>
    <p class="sub">Every office has its own frame; small jokes such as each person's own name plate, Sable's plate saying THE CHAIR, and a paper clip over a face are drawn over the portrait.</p>
    <div id="frames" class="row"></div>
  </section>
</main>
<script>
const DECK = ${data};
const W = DECK.width, H = DECK.height;
const PARTS = DECK.parts, MOODS = DECK.moods;
const state = { contrast:false, reduced:false, silhouette:false, talk:true, mood:'Neutral' };
const frameById = Object.fromEntries(DECK.frames.map(f => [f.id, f]));
const portraitById = Object.fromEntries(DECK.portraits.map(p => [p.id, p]));
function esc(s) { return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;'); }

function tint(hex) {
  let h = String(hex || '0d0f12').toLowerCase();
  if (!state.contrast) return '#' + h;
  if (h === '0d0f12' || h === '24282d') return '#000000';
  if (h === 'b4bbb8' || h === 'f6ecd4') return '#ffffff';
  if (h === 'c4291c') return '#a31208';
  return '#' + h;
}
function opSvg(op, cls = '') {
  if (!op || !op.c) return '';
  const f = tint(op.c);
  const attrs = ' class="' + cls + '" data-c="' + op.c + '" fill="' + f + '"';
  if (op.t === 'rect') return '<rect' + attrs + ' x="' + op.x + '" y="' + op.y + '" width="' + op.w + '" height="' + op.h + '"/>';
  if (op.t === 'slab') {
    const l = op.lean || 0, x = op.x, y = op.y, w = op.w, h = op.h;
    return '<polygon' + attrs + ' points="' + (x + l) + ',' + y + ' ' + (x + w + l) + ',' + y + ' ' + (x + w - l) + ',' + (y + h) + ' ' + (x - l) + ',' + (y + h) + '"/>';
  }
  if (op.t === 'poly') {
    const pts = []; for (let i = 0; i < op.p.length; i += 2) pts.push(op.p[i] + ',' + op.p[i + 1]);
    return '<polygon' + attrs + ' points="' + pts.join(' ') + '"/>';
  }
  if (op.t === 'oval') return '<ellipse' + attrs + ' cx="' + op.x + '" cy="' + op.y + '" rx="' + op.rx + '" ry="' + op.ry + '"/>';
  if (op.t === 'text') {
    const tx = op.center ? op.x + op.w / 2 : op.x;
    const ty = op.y + op.h / 2 + (op.px || 10) * 0.34;
    return '<text' + attrs + ' x="' + tx + '" y="' + ty + '" font-family="IBM Plex Mono, ui-monospace, monospace" font-size="' + (op.px || 10) + '" font-weight="700" text-anchor="' + (op.center ? 'middle' : 'start') + '">' + esc(op.s) + '</text>';
  }
  return '';
}
function bboxOf(ops) {
  let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
  const add = (x, y) => { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; };
  for (const op of ops) {
    if (op.t === 'oval') { add(op.x - op.rx, op.y - op.ry); add(op.x + op.rx, op.y + op.ry); }
    else if (op.t === 'poly') for (let i = 0; i < op.p.length; i += 2) add(op.p[i], op.p[i + 1]);
    else if (op.t === 'text') { add(op.x, op.y); add(op.x + op.w, op.y + op.h); }
    else if (op.w > 0 && op.h > 0) { const l = op.lean || 0; add(op.x - Math.abs(l), op.y); add(op.x + op.w + Math.abs(l), op.y + op.h); }
  }
  return { x0, y0, x1, y1 };
}
function chipBox(shapes) {
  const head = shapes.filter(o => ['head', 'eyes', 'brows', 'mouth'].includes(o.part));
  const b = bboxOf(head.length ? head : shapes);
  const side = Math.max(b.x1 - b.x0, b.y1 - b.y0) + 4;
  const cx = (b.x0 + b.x1) / 2, cy = (b.y0 + b.y1) / 2;
  return { x: cx - side / 2, y: cy - side / 2, side };
}
function moodOf(p, m) {
  const mm = (p.moodMap || []).find(x => x.from === m);
  const want = mm ? mm.to : m;
  const drawn = p.moods.find(x => x.mood === want) || p.moods.find(x => x.mood === m) || p.moods[0];
  return drawn;
}
function shapesOf(p, mood) { return moodOf(p, mood).shapes; }

function svgPortrait(id, mood, opts = {}) {
  const p = portraitById[id]; if (!p) return '';
  const frame = frameById[p.frame] || DECK.frames[0];
  const all = shapesOf(p, mood);
  const fast = [];
  const parts = {};
  for (const part of PARTS) parts[part] = all.filter(o => o.part === part);
  if (opts.chip) {
    const b = chipBox(all);
    const out = [];
    out.push('<rect class="bg" x="0" y="0" width="' + W + '" height="' + H + '" fill="' + tint(frame.bg) + '"/>');
    for (const part of ['head','eyes','brows','mouth']) if (parts[part].length) out.push('<g class="art part" data-part="' + part + '" data-bmid="0">' + parts[part].map(o => opSvg(o, 'shape')).join('') + '</g>');
    return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="' + b.x + ' ' + b.y + ' ' + b.side + ' ' + b.side + '" width="' + opts.w + '" height="' + opts.h + '">' + out.join('') + '</svg>';
  }
  const out = [];
  out.push('<rect class="bg" x="0" y="0" width="' + W + '" height="' + H + '" fill="' + tint(frame.bg) + '"/>');
  out.push('<g class="frameLayer">' + frame.back.map(o => opSvg(o, 'frameShape')).join('') + '</g>');
  out.push('<g class="art" data-bmid="' + (opts.live ? '1' : '0') + '">');
  for (const part of PARTS) {
    if (!parts[part].length) continue;
    out.push('<g class="part" data-part="' + part + '">' + parts[part].map(o => opSvg(o, 'shape')).join('') + '</g>');
  }
  out.push('</g>');
  out.push('<g class="frameLayer over">' + frame.over.map(o => opSvg(o, 'frameShape')).join('') + '</g>');
  if (p.joke && p.joke.length) out.push('<g class="jokeLayer">' + p.joke.map(o => opSvg(o, 'jokeShape')).join('') + '</g>');
  const w = opts.w || 150, h = opts.h || 180;
  return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ' + W + ' ' + H + '" width="' + w + '" height="' + h + '">' + out.join('') + '</svg>';
}

function renderAll() {
  document.body.classList.toggle('silhouette', state.silhouette);
  // mood select
  const sel = document.getElementById('moodSel');
  if (!sel.options.length) for (const m of MOODS) { const o = document.createElement('option'); o.value = m; o.textContent = m; sel.appendChild(o); }
  sel.value = state.mood;
  // Live row
  const liveIds = DECK.portraits.filter(p => p.kind === 'cast' || p.kind === 'radio' || p.kind === 'missing' || p.kind === 'player').map(p => p.id);
  let lh = '';
  for (const id of liveIds) {
    const p = portraitById[id];
    lh += '<div class="liveBox"><div class="stage" data-live="' + id + '" data-size="bust">' + svgPortrait(id, state.mood, { w: 150, h: 180, live: true }) + '</div><div class="lbl">' + esc(p.name) + ' · ' + state.mood + '</div></div>';
  }
  document.getElementById('liveRow').innerHTML = lh;
  document.getElementById('liveNote').textContent = state.reduced ? 'Reduced motion is ON: all living rows hold still; pressing Change mood still swaps to ' + state.mood + '.' : 'Reduced motion is OFF: mouths follow the talk level, eyes blink, bodies breathe, habits move props.';
  // Full sheet
  let fh = '';
  for (const p of DECK.portraits) {
    for (const md of p.moods) {
      fh += '<figure class="card" style="margin:0"><div class="pic">' + svgPortrait(p.id, md.mood, { w: 140, h: 166 }) + '</div><figcaption>' + esc(p.name) + ' <small>' + esc(md.mood) + (p.kind === 'public' ? ' · public' : p.kind === 'player' ? ' · player' : p.kind === 'missing' ? ' · missing' : p.kind === 'radio' ? ' · radio' : '') + '</small></figcaption></figure>';
    }
  }
  document.getElementById('fullSheet').innerHTML = fh;
  // silhouettes
  let sh = '';
  for (const p of DECK.portraits) {
    const md = p.moods[0];
    sh += '<figure class="card silhouetteCard" style="margin:0;background:#e7ddc4"><div class="pic">' + svgPortrait(p.id, md.mood, { w: 86, h: 102 }) + '</div><figcaption style="color:#0d0f12;text-align:center">' + esc(p.name) + '</figcaption></figure>';
  }
  document.getElementById('silhouettes').innerHTML = sh;
  // sizes
  let zh = '';
  for (const id of ['malk','vale','sable','ilk','voss','quen','avra','veil','esch','radio']) {
    const p = portraitById[id];
    zh += '<div class="card"><div style="display:flex;gap:8px;align-items:flex-end">' +
      '<div><div class="pic">' + svgPortrait(id, 'Neutral', { w: 150, h: 180 }) + '</div><div class="sizeTag">Bust 150×180</div></div>' +
      '<div><div class="pic">' + svgPortrait(id, 'Neutral', { w: 64, h: 76 }) + '</div><div class="sizeTag">Card 64×76</div></div>' +
      '<div><div class="pic">' + svgPortrait(id, 'Neutral', { w: 34, h: 34, chip: true }) + '</div><div class="sizeTag">Chip 34×34</div></div>' +
      '</div><figcaption>' + esc(p.name) + '</figcaption></div>';
  }
  document.getElementById('sizes').innerHTML = zh;
  // frames
  let fr = '';
  for (const f of DECK.frames) {
    const sample = DECK.portraits.find(p => p.frame === f.id);
    fr += '<div class="frameSample">' + (sample ? svgPortrait(sample.id, sample.moods[0].mood, { w: 112, h: 133 }) : '<svg viewBox="0 0 160 190" width="112" height="133"><rect width="160" height="190" fill="#' + f.bg + '"/>' + f.back.map(o => opSvg(o, 'frameShape')).join('') + '</svg>') + '<div class="sizeTag">' + esc(f.id) + '</div></div>';
  }
  document.getElementById('frames').innerHTML = fr;
  setupMotion();
}

// ---- Live motion: mirrors Core/PortraitMotion.cs closely enough to judge the feel ----
let lastT = 0, motionStart = 0, moodJumpAt = -99;
const HABITS = {
  cup: t => ({ dx: 1.2 * Math.sin(t * 1.7), dy: -3.5 * (.5 + .5 * Math.sin(t * 1.7)), rot: 4 * Math.sin(t * 1.7 + .3) }),
  pen: t => ({ dx: 1.8 * Math.sin(t * 4.2), dy: 0, rot: 8 * Math.sin(t * 4.2) }),
  biscuit: t => ({ dx: 0, dy: -4 * (.5 + .5 * Math.sin(t * 1.5)), rot: 5 * Math.sin(t * 1.5) }),
  rule: t => ({ dx: 1.5 * Math.sin(t * 1.8), dy: 0, rot: 4 * Math.sin(t * 1.8) }),
  ladle: t => ({ dx: 3 * Math.sin(t * 1.4), dy: 2 * Math.cos(t * 1.4), rot: 7 * Math.sin(t * 1.4 + .5) }),
  watch: t => ({ dx: 4 * Math.sin(t * 2.2), dy: 1.2 * Math.cos(t * 2.2), rot: 12 * Math.sin(t * 2.2) }),
  keys: t => ({ dx: 2.5 * Math.sin(t * 3.2), dy: 1.5 * Math.cos(t * 4.1), rot: 5 * Math.sin(t * 3.2) }),
  paper: t => ({ dx: 1.5 * Math.sin(t * 1.4), dy: -.8 * (.5 + .5 * Math.sin(t * 1.4)), rot: 4 * Math.sin(t * 1.4) }),
  fork: t => ({ dx: 0, dy: -2 * (.5 + .5 * Math.sin(t * 1.3)), rot: 2.5 * Math.sin(t * 9) }),
  antenna: t => ({ dx: 0, dy: 0, rot: 5 * Math.sin(t * 2.1) }),
  ticket: t => ({ dx: 2 * Math.sin(t * 1.7), dy: 1 * Math.cos(t * 2.2), rot: 5 * Math.sin(t * 1.7) }),
  umbrella: t => ({ dx: 1.2 * Math.sin(t * 1.2), dy: 0, rot: 3 * Math.sin(t * 1.2) }),
  bag: t => ({ dx: 0, dy: 1.2 * Math.sin(t * 2.0), rot: 3 * Math.sin(t * 2.0) }),
  form: t => ({ dx: 1 * Math.sin(t * 1.6), dy: -1.2 * (.5 + .5 * Math.sin(t * 1.6)), rot: 3 * Math.sin(t * 1.6) }),
  nod: t => ({ dx: 0, dy: -1.5 * (.5 + .5 * Math.sin(t * 1.1)), rot: 1.5 * Math.sin(t * 1.1) })
};
function pivotOf(els) {
  let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
  for (const el of els) {
    const b = el.getBBox ? el.getBBox() : { x: 0, y: 0, width: 1, height: 1 };
    x0 = Math.min(x0, b.x); y0 = Math.min(y0, b.y); x1 = Math.max(x1, b.x + b.width); y1 = Math.max(y1, b.y + b.height);
  }
  return { x: (x0 + x1) / 2, y: (y0 + y1) / 2 };
}
function setupMotion() {
  const nodes = [];
  document.querySelectorAll('[data-live]').forEach((stage) => {
    const id = stage.getAttribute('data-live'), p = portraitById[id];
    const svg = stage.querySelector('svg');
    if (!svg) return;
    const groups = {};
    svg.querySelectorAll('g.part').forEach(g => { if (!groups[g.dataset.part]) groups[g.dataset.part] = []; groups[g.dataset.part].push(g); });
    const node = { id, p, svg, groups, art: svg.querySelector('g.art'), pivots: {} };
    for (const part of ['eyes','mouth','prop','head']) if (groups[part]) node.pivots[part] = pivotOf(groups[part]);
    node.seed = (id.split('').reduce((a,c) => a + c.charCodeAt(0), 0) % 197) / 31;
    node.nextBlink = node.seed + 1.4;
    node.blink = 0;
    node.talk = 0;
    nodes.push(node);
  });
  liveNodes = nodes;
}
let liveNodes = [];
function animateFrame(ms) {
  if (!lastT) lastT = ms;
  const dt = Math.min(.05, (ms - lastT) / 1000); lastT = ms;
  const t = (ms - motionStart) / 1000;
  if (state.reduced) { requestAnimationFrame(animateFrame); return; }
  for (const n of liveNodes) {
    if (!n.art || !n.art.isConnected) continue;
    const pst = HABITS[n.p.habit] || HABITS.bag;
    const h = pst(t + n.seed);
    // breathe
    const breathe = -1.4 * (.5 + .5 * Math.sin(t * (Math.PI * 2 / 4.2) + n.seed));
    // blink
    n.nextBlink -= dt;
    if (n.nextBlink <= 0) { n.blink = .14; n.nextBlink = 2.6 + ((n.seed * 7.3) % 2.4); }
    let eyeY = 1;
    if (n.blink > 0) { n.blink -= dt; const u = 1 - Math.max(0, n.blink) / .14; eyeY = 1 - .92 * Math.sin(Math.PI * Math.max(0, Math.min(1, u))); }
    // talk
    const want = state.talk ? (.5 + .5 * Math.sin(t * 2.4 + n.seed * 1.7)) : 0;
    n.talk += Math.max(-dt * 8, Math.min(dt * 10, want - n.talk));
    const mouthY = 1 + .85 * Math.max(0, n.talk), mouthX = 1 + .08 * Math.max(0, n.talk);
    // mood jump
    let jump = 0;
    const jt = (t - moodJumpAt);
    if (jt >= 0 && jt < .28) jump = -6 * Math.sin(Math.PI * jt / .28);
    if (n.art) n.art.setAttribute('transform', 'translate(0 ' + jump.toFixed(2) + ')');
    const moveHead = (part) => {
      if (!n.groups[part]) return;
      const g = n.groups[part][0];
      g.setAttribute('transform', 'translate(0 ' + (breathe).toFixed(2) + ')');
    };
    ['head','eyes','brows','mouth'].forEach(part => {
      if (!n.groups[part]) return;
      const g = n.groups[part][0];
      let tr = 'translate(0 ' + breathe.toFixed(2) + ')';
      if (part === 'eyes') { const pv = n.pivots.eyes; tr = 'translate(0 ' + breathe.toFixed(2) + ') translate(' + pv.x + ' ' + pv.y + ') scale(1 ' + eyeY.toFixed(3) + ') translate(' + (-pv.x) + ' ' + (-pv.y) + ')'; }
      if (part === 'mouth') { const pv = n.pivots.mouth; tr = 'translate(0 ' + (breathe + .5 * Math.max(0, n.talk)).toFixed(2) + ') translate(' + pv.x + ' ' + pv.y + ') scale(' + mouthX.toFixed(3) + ' ' + mouthY.toFixed(3) + ') translate(' + (-pv.x) + ' ' + (-pv.y) + ')'; }
      g.setAttribute('transform', tr);
    });
    if (n.groups.prop) {
      const g = n.groups.prop[0], pv = n.pivots.prop;
      g.setAttribute('transform', 'translate(' + h.dx.toFixed(2) + ' ' + h.dy.toFixed(2) + ') translate(' + pv.x + ' ' + pv.y + ') rotate(' + h.rot.toFixed(2) + ') translate(' + (-pv.x) + ' ' + (-pv.y) + ')');
    }
  }
  requestAnimationFrame(animateFrame);
}
document.getElementById('contrast').addEventListener('change', e => { state.contrast = e.target.checked; renderAll(); });
document.getElementById('silhouette').addEventListener('change', e => { state.silhouette = e.target.checked; renderAll(); });
document.getElementById('talk').addEventListener('change', e => { state.talk = e.target.checked; });
document.getElementById('reduced').addEventListener('change', e => {
  state.reduced = e.target.checked;
  if (state.reduced) liveNodes.forEach(n => {
    if (n.art) n.art.removeAttribute('transform');
    if (n.groups.head) n.groups.head[0].removeAttribute('transform');
    if (n.groups.eyes) n.groups.eyes[0].removeAttribute('transform');
    if (n.groups.brows) n.groups.brows[0].removeAttribute('transform');
    if (n.groups.mouth) n.groups.mouth[0].removeAttribute('transform');
    if (n.groups.prop) n.groups.prop[0].removeAttribute('transform');
  });
  renderAll();
});
document.getElementById('moodSel').addEventListener('change', e => { state.mood = e.target.value; renderAll(); });
document.getElementById('jumpBtn').addEventListener('click', () => {
  const i = MOODS.indexOf(state.mood); state.mood = MOODS[(i + 1) % MOODS.length];
  moodJumpAt = ((performance.now() - motionStart) / 1000);
  renderAll();
});
// Optional URL flags make local evidence screenshots repeatable:
// ?contrast=1&silhouette=1&reduced=1&talk=0&mood=Smug&focus=sheet|silhouettes|sizes|frames|live&bare=1
const query = new URLSearchParams(location.search);
if (query.get('contrast') === '1') { state.contrast = true; document.getElementById('contrast').checked = true; }
if (query.get('silhouette') === '1') { state.silhouette = true; document.getElementById('silhouette').checked = true; }
if (query.get('reduced') === '1') { state.reduced = true; document.getElementById('reduced').checked = true; }
if (query.get('talk') === '0') { state.talk = false; document.getElementById('talk').checked = false; }
if (query.get('mood')) state.mood = query.get('mood');
const focus = query.get('focus');
if (focus) {
  const map = { live: 'sec-live', sheet: 'sec-sheet', silhouettes: 'sec-silhouettes', sizes: 'sec-sizes', frames: 'sec-frames' };
  for (const id of Object.values(map)) { const el = document.getElementById(id); if (el) el.style.display = (id === map[focus]) ? '' : 'none'; }
  if (query.get('bare') === '1') document.querySelector('header').style.display = 'none';
}
if (query.get('bare') === '1' && !focus) document.querySelector('header').style.display = 'none';
renderAll();
requestAnimationFrame(animateFrame);
</script>
</body>
</html>
`;
}

if (require.main === module) {
  const deck = buildDeck();
  const repo = path.resolve(__dirname, '..', '..');
  const out = path.join(repo, 'Assets', 'DepartmentOfOrder', 'Content', 'Resources', 'Portraits.json');
  fs.writeFileSync(out, JSON.stringify(deck, null, 1) + '\n', 'utf8');
  const htmlPath = path.join(__dirname, 'preview-portraits.html');
  fs.writeFileSync(htmlPath, previewHtml(deck), 'utf8');
  console.log(`Wrote ${deck.portraits.length} portraits, ${deck.frames.length} frames -> ${path.relative(repo, out)}`);
  console.log(`Preview -> ${path.relative(repo, htmlPath)}`);
}



