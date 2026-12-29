// Writes Assets/DepartmentOfOrder/Content/Resources/PageLife.json: the things left lying about beside each page.
// Everything is drawn under the paper, so it may run behind it. The page is 1280 x 720, but a wide screen shows
// far more on either side: nothing may stop dead at x 0 or x 1280. Things are whole, or run to -700 and 1980.
// Kept clear for faces: call 1106-1256 x 186-364, stamp / day-report / journal 1096-1214 x 18-158,
// left margin 10-128 x 80-264 on pause, confidential, credits and air-start, right margin 1152-1270 x 60-244 on carbons.
const fs = require('fs'), path = require('path');
const B = '0d0f12', D = '24282d', C = 'f6ecd4', R = 'c4291c', G = 'e8ac57', T = '8fd7c4', DT = '17594d', M = 'b4bbb8', BR = '6e4c2e', CR = 'd9c49c', W = '8b1c27', S = '66727a';
const rect = (x, y, w, h, c, rot = 0) => ({ t: 'rect', x, y, w, h, c, rot });
const oval = (x, y, w, h, c) => ({ t: 'oval', x, y, w, h, c, rot: 0 });
const poly = (c, ...p) => ({ t: 'poly', x: 0, y: 0, w: 0, h: 0, c, rot: 0, p });
// A black edge around the whole of a thing, as if cut out with scissors.
const grow = (s, n) => {
  if (s.t === 'poly') {
    const p = s.p, m = p.length / 2; let ax = 0, ay = 0, area = 0;
    for (let i = 0; i < m; i++) { const j = (i + 1) % m; area += p[i * 2] * p[j * 2 + 1] - p[j * 2] * p[i * 2 + 1]; }
    const side = area > 0 ? 1 : -1, q = [];
    for (let i = 0; i < m; i++) {
      const a = (i + m - 1) % m, b = (i + 1) % m;
      let ux = p[i * 2] - p[a * 2], uy = p[i * 2 + 1] - p[a * 2 + 1], vx = p[b * 2] - p[i * 2], vy = p[b * 2 + 1] - p[i * 2 + 1];
      const lu = Math.hypot(ux, uy), lv = Math.hypot(vx, vy); ux /= lu; uy /= lu; vx /= lv; vy /= lv;
      let nx = (uy + vy) * side, ny = -(ux + vx) * side; const d = Math.max(.7, (nx * uy - ny * ux) * side);
      q.push(Math.round((p[i * 2] + nx / d * n) * 10) / 10, Math.round((p[i * 2 + 1] + ny / d * n) * 10) / 10);
    }
    return { ...s, c: B, p: q };
  }
  if (s.t === 'oval') return { ...s, c: B, w: s.w + n * 2, h: s.h + n * 2 };
  return { ...s, c: B, x: s.x - n, y: s.y - n, w: s.w + n * 2, h: s.h + n * 2 };
};
// edged: only these make the outline. detail: drawn on top without one.
const cut = (edged, detail = [], n = 6) => [...edged.map(s => grow(s, n)), ...edged, ...detail];
const thing = (joke, shapes, motion = 'none', px = 0, py = 0) => shapes.map(s => ({ ...s, joke, motion, px, py }));
const dome = (cx, cy, rx, ry, c) => { const p = []; for (let i = 0; i <= 12; i++) { const a = Math.PI + i / 12 * Math.PI; p.push(Math.round(cx + Math.cos(a) * rx), Math.round(cy + Math.sin(a) * ry)); } return poly(c, ...p); };
const gear = (cx, cy, r0, r1, teeth, c) => { const p = []; for (let i = 0; i < teeth * 4; i++) { const r = i % 4 === 1 || i % 4 === 2 ? r0 : r1, a = i / (teeth * 4) * Math.PI * 2; p.push(Math.round(cx + Math.cos(a) * r), Math.round(cy + Math.sin(a) * r)); } return poly(c, ...p); };
const steam = (x, y) => [thing('steam', [oval(x, y, 50, 62, C), oval(x + 34, y - 58, 40, 50, C), oval(x + 6, y - 104, 28, 34, C)], 'rise')].flat();
const mug = (x, y, c) => thing('mug', cut([oval(x - 8, y + 86, 64, 92, c), rect(x, y, 128, 170, c), oval(x + 64, y + 170, 128, 34, c)],
  [oval(x - 6, y + 86, 30, 54, D), rect(x, y, 128, 170, c), oval(x + 64, y, 140, 46, B), oval(x + 64, y, 122, 32, C), oval(x + 64, y + 3, 106, 24, BR), rect(x + 14, y + 40, 12, 104, C)]));

const pages = {
  // A bulldog clip with more in it than it was built for.
  case: [
    ...thing('folder', [poly(R, 1000, -300, 2000, -300, 2000, 250, 1040, 190)]),
    ...thing('papers', cut([poly(G, 1066, -60, 1296, -60, 1284, 132, 1078, 144), poly(C, 1086, -60, 1270, -60, 1262, 122, 1092, 128)],
      [rect(1108, 16, 130, 7, M, 1), rect(1108, 36, 142, 7, M, -1), rect(1108, 56, 96, 7, M, 1), rect(1196, 52, 52, 26, R, -8)])),
    ...thing('clip', cut([poly(M, 1118, 132, 1152, 132, 1160, 186, 1130, 186), poly(M, 1194, 128, 1228, 126, 1222, 180, 1190, 184), poly(D, 1086, 96, 1266, 86, 1286, 146, 1072, 160)],
      [poly(M, 1098, 106, 1254, 97, 1258, 107, 1096, 117)]), 'sway', 1176, 90),
    ...thing('tabs', cut([rect(-14, 150, 80, 74, R, -3), rect(-22, 250, 90, 74, G, 2), rect(-10, 352, 80, 74, T, -2), rect(-24, 452, 96, 74, C, 3)])),
  ],
  call: [
    ...thing('wedge', [poly(R, -800, -300, 2100, -300, 2100, 260, -800, 20)]),
    ...thing('telephone', cut([poly(W, 1096, 78, 1262, 70, 1300, 176, 1066, 184)],
      [oval(1180, 126, 92, 84, B), oval(1180, 126, 80, 72, C), oval(1180, 102, 13, 13, B), oval(1203, 114, 13, 13, B), oval(1206, 138, 13, 13, B), oval(1154, 114, 13, 13, B), oval(1156, 138, 13, 13, B), oval(1180, 126, 26, 24, G)])),
    ...thing('handset', cut([poly(G, 1080, 26, 1284, 16, 1290, 44, 1084, 56), poly(G, 1066, 26, 1120, 22, 1118, 78, 1062, 82), poly(G, 1244, 14, 1300, 12, 1308, 66, 1252, 72)], [poly(CR, 1124, 28, 1240, 22, 1241, 30, 1125, 36)]), 'flutter', 1182, 60),
  ],
  // The ink went everywhere. This was expected.
  stamp: [
    ...thing('burst', [poly(R, 940, -300, 1090, -40, 1130, -320, 1230, -60, 1460, -320, 1360, 40, 1900, 20, 1400, 170, 1700, 420, 1290, 300, 1230, 520, 1130, 300, 960, 430, 1000, 190)]),
    ...thing('drops', [oval(1300, 480, 34, 34, R), oval(1260, 506, 16, 16, R), oval(20, 96, 40, 40, R), oval(-30, 150, 70, 70, R), oval(28, 170, 18, 18, R), oval(6, 600, 60, 60, R), oval(-50, 560, 90, 90, R)]),
  ],
  // Rings of a ledger that is never allowed to close.
  'day-report': [
    ...thing('spine', [rect(-700, -300, 760, 1400, B), rect(-700, -300, 730, 1400, W)]),
    ...thing('rings', [90, 210, 330, 450, 570].flatMap(y => [oval(28, y, 74, 34, B), oval(28, y - 3, 62, 22, G), oval(28, y + 1, 40, 9, B)])),
    ...thing('pencil', cut([poly(G, 1236, 150, 1274, 160, 1210, 560, 1172, 550), poly(CR, 1172, 550, 1210, 560, 1178, 606), poly(R, 1240, 120, 1280, 130, 1274, 160, 1236, 150)], [poly(B, 1183, 584, 1191, 587, 1178, 606), poly(M, 1236, 146, 1275, 156, 1272, 170, 1233, 160)])),
  ],
  journal: [
    ...thing('cover', [rect(1020, -300, 1000, 1400, B), rect(1034, -300, 1000, 1400, DT), rect(1300, -300, 8, 1400, G)]),
    ...thing('ribbon', cut([poly(R, 1232, -300, 1282, -300, 1282, 210, 1257, 178, 1232, 210)], [rect(1240, -300, 6, 480, W)])),
    ...thing('index', cut([rect(-20, 120, 84, 66, R), rect(-20, 200, 84, 66, G), rect(-20, 280, 84, 66, T), rect(-20, 360, 84, 66, C), rect(-20, 440, 84, 66, M)])),
  ],
  wheel: [
    ...thing('ring', [gear(80, 120, 300, 246, 12, G), oval(80, 120, 380, 380, B)]),
    ...thing('far-ring', [gear(1250, 640, 230, 186, 10, R), oval(1250, 640, 280, 280, B)]),
  ],
  settings: [
    ...thing('cog', cut([gear(1290, 210, 176, 134, 8, G)], [oval(1290, 210, 150, 150, B), oval(1290, 210, 126, 126, R)], 7), 'tick', 1290, 210),
    ...thing('small-cog', cut([gear(1270, 500, 104, 76, 8, M)], [oval(1270, 500, 70, 70, B)], 7), 'tick', 1270, 500),
    ...thing('ruler', cut([rect(-8, 60, 92, 560, CR, 2)], [90, 140, 190, 240, 290, 340, 390, 440, 490, 540].map((y, i) => rect(-4 - (y - 340) * .03, y, i % 2 ? 26 : 44, 8, B, 2)))),
  ],
  controls: [
    ...thing('cross', cut([poly(C, -60, 96, 160, 70, 176, 460, -40, 480)], [rect(38, 124, 44, 144, B), rect(-12, 174, 144, 44, B), oval(62, 352, 104, 104, B), oval(62, 348, 82, 82, R), oval(48, 332, 24, 18, C)], 9)),
    ...thing('stand', cut([poly(S, 1106, 500, 1290, 500, 1318, 590, 1080, 590)], [rect(1100, 566, 200, 10, G)], 7)),
    ...thing('stick', cut([rect(1187, 250, 24, 256, M), oval(1199, 230, 108, 108, R)], [oval(1178, 206, 30, 22, C)]), 'sway', 1199, 510),
  ],
  pause: [
    ...thing('coaster', [oval(1236, 400, 330, 120, B), oval(1236, 396, 312, 106, W)]),
    ...mug(1176, 216, T),
    ...thing('biscuits', cut([rect(1150, 440, 132, 32, G, -4), rect(1160, 478, 132, 32, CR, 3)], [oval(1190, 456, 9, 9, BR), oval(1222, 454, 9, 9, BR), oval(1250, 450, 9, 9, BR)])),
    ...steam(1222, 150),
  ],
  confirm: [
    ...thing('post', cut([rect(28, 150, 66, 330, S), rect(8, 470, 106, 30, S)])),
    ...thing('lamp', cut([dome(61, 146, 40, 48, R)], [rect(40, 116, 9, 22, C, 12)])),
    ...thing('arm', cut([poly(G, -420, 178, 200, 178, 200, 232, -420, 232)], [-380, -290, -200, -110, -20, 70, 160].map(x => poly(R, x, 178, x + 42, 178, x + 18, 232, x - 24, 232))), 'sway', 61, 205),
    ...thing('warning', cut([poly(G, 1214, 220, 1316, 404, 1112, 404)], [rect(1204, 280, 20, 66, B), oval(1214, 370, 24, 24, B)], 10)),
  ],
  confidential: [
    ...thing('bars', [poly(B, 1080, -300, 1330, -300, 1130, 1100, 880, 1100), poly(R, 1330, -300, 1440, -300, 1240, 1100, 1130, 1100)]),
    ...thing('padlock', cut([poly(M, 1160, 250, 1160, 180, 1186, 140, 1262, 140, 1288, 180, 1288, 250, 1262, 250, 1262, 190, 1248, 168, 1200, 168, 1186, 190, 1186, 250), rect(1144, 244, 160, 150, G)],
      [rect(1144, 370, 160, 24, 'b9792d'), oval(1224, 304, 40, 40, B), poly(B, 1216, 312, 1232, 312, 1238, 352, 1210, 352)], 7), 'tick', 1224, 200),
  ],
  // Three reminders, one of them to buy reminders.
  note: [
    ...thing('sticky-a', cut([poly(G, 1160, 330, 1330, 316, 1338, 470, 1300, 506, 1170, 510)], [poly('b9792d', 1338, 470, 1300, 506, 1296, 466), rect(1182, 366, 118, 8, B, -4), rect(1184, 392, 96, 8, B, -4), rect(1186, 418, 110, 8, R, -4)])),
    ...thing('pin-a', cut([oval(1244, 326, 34, 34, R)], [oval(1238, 319, 10, 9, C)])),
    ...thing('sticky-b', cut([poly(T, -40, 200, 118, 212, 110, 380, -46, 366)], [rect(-10, 250, 98, 8, B, 4), rect(-12, 276, 76, 8, B, 4), rect(-14, 302, 90, 8, B, 4)]), 'flutter', 40, 204),
    ...thing('pin-b', cut([oval(40, 210, 34, 34, R)], [oval(34, 203, 10, 9, C)])),
  ],
  // It types in triplicate whether or not anybody is sitting at it.
  carbons: [
    ...thing('carriage', [...cut([rect(8, 150, 110, 150, C), rect(-60, 282, 210, 36, M), oval(156, 300, 30, 48, G)], [rect(24, 174, 76, 6, D), rect(24, 192, 64, 6, D), rect(24, 210, 78, 6, D), rect(24, 228, 40, 6, R), rect(24, 246, 70, 6, D)])], 'carriage'),
    ...thing('typewriter', cut([poly(R, -46, 318, 134, 318, 158, 506, -70, 506)], [rect(-30, 332, 148, 20, B), rect(-24, 338, 136, 5, G),
      ...[0, 1, 2].flatMap(j => [0, 1, 2, 3, 4].map(i => oval(-22 + i * 33 + j * 5, 380 + j * 32, 23, 21, i === 3 && j === 1 ? G : C))), rect(-6, 474, 110, 14, C)])),
    ...thing('ink', cut([rect(1158, 430, 112, 130, S), rect(1186, 398, 56, 40, S), rect(1178, 376, 72, 30, R)], [rect(1168, 458, 92, 66, C), rect(1180, 474, 68, 8, B), rect(1180, 492, 50, 8, R), rect(1172, 440, 8, 14, M)])),
    ...thing('spill', [oval(1290, 566, 130, 36, B), oval(1372, 582, 40, 14, B)]),
  ],
  // Second place, in a competition of one.
  honours: [
    ...thing('sash', [poly(R, -700, -300, 200, -300, 120, 480, 64, 540, 10, 480, -120, 1000, -700, 1000), poly(T, 70, -300, 130, -300, 84, 500, 64, 524, 44, 500)]),
    ...thing('medal', cut([gear(64, 286, 78, 64, 10, G)], [oval(64, 286, 100, 100, 'b9792d'), oval(64, 286, 86, 86, G), rect(42, 264, 44, 44, R), rect(53, 275, 22, 22, G)]), 'sway', 64, 90),
    ...thing('cup', cut([oval(1156, 232, 64, 84, G), oval(1290, 232, 64, 84, G), poly(G, 1150, 180, 1214, 180, 1226, 204, 1240, 180, 1296, 180, 1282, 284, 1246, 322, 1200, 322, 1164, 284), rect(1210, 316, 26, 54, G), rect(1172, 366, 102, 26, 'b9792d')],
      [oval(1152, 232, 34, 52, D), oval(1294, 232, 34, 52, D), poly(G, 1150, 180, 1214, 180, 1226, 204, 1240, 180, 1296, 180, 1282, 284, 1246, 322, 1200, 322, 1164, 284), poly(CR, 1164, 190, 1178, 190, 1188, 280, 1178, 276), rect(1192, 246, 74, 22, C, -18), rect(1220, 246, 18, 22, CR, -18)])),
    ...thing('plinth', cut([rect(1156, 392, 134, 86, W)], [rect(1174, 412, 98, 34, G), rect(1186, 425, 74, 7, B)])),
  ],
  credits: [
    ...thing('trim', [rect(1300, -300, 800, 1400, DT), rect(1290, -300, 8, 1400, G), rect(-700, -300, 680, 1400, W), rect(-18, -300, 8, 1400, G)]),
    ...thing('pen', cut([poly(D, 1214, 60, 1268, 66, 1238, 300, 1184, 293), poly(G, 1184, 293, 1238, 300, 1234, 326, 1180, 319), poly(M, 1184, 322, 1230, 328, 1192, 416)], [poly(M, 1224, 80, 1233, 81, 1207, 284, 1198, 283), rect(1204, 344, 4, 50, B, 14)], 7), 'sway', 1192, 416),
    ...thing('wax', cut([oval(1204, 492, 114, 108, R), oval(1164, 536, 36, 32, R), oval(1250, 528, 30, 40, R)], [oval(1204, 490, 78, 74, W), rect(1186, 472, 36, 36, R), rect(1195, 481, 18, 18, W)])),
  ],
  'tube-start': [
    ...thing('pipes', [rect(40, 260, 56, 1000, B), rect(48, 260, 40, 1000, G), rect(56, 260, 8, 1000, CR), rect(1174, -300, 108, 1500, B), rect(1186, -300, 84, 1500, G), rect(1200, -300, 12, 1500, CR),
      rect(1160, 120, 136, 34, B), rect(1166, 126, 124, 22, 'b9792d'), rect(1160, 430, 136, 34, B), rect(1166, 436, 124, 22, 'b9792d')]),
    ...thing('window', [rect(1186, 170, 84, 240, B), rect(1194, 178, 68, 224, DT)]),
    ...thing('canister', cut([rect(1200, 236, 56, 104, R), rect(1194, 226, 68, 18, G), rect(1194, 332, 68, 18, G)], [rect(1208, 262, 40, 50, C), rect(1214, 274, 28, 5, B), rect(1214, 288, 20, 5, R)], 3), 'bob'),
    ...thing('gauge', cut([oval(68, 200, 150, 150, C)], [poly(R, 68, 200, 96, 134, 126, 160, 138, 196), oval(68, 200, 92, 92, C), ...[-120, -80, -40, 0, 40].map(a => rect(66 + 60 * Math.cos((a - 60) * Math.PI / 180) - 2, 198 + 60 * Math.sin((a - 60) * Math.PI / 180) - 1, 9, 5, B, a - 60))], 10)),
    ...thing('needle', [poly(B, 60, 206, 74, 208, 106, 148), oval(68, 200, 24, 24, G)], 'needle', 68, 200),
  ],
  'tube-result': [
    ...thing('heap', cut([rect(-30, 380, 170, 84, G, 4), rect(-10, 290, 140, 84, R, -7), rect(-36, 200, 150, 84, DT, 6)], [rect(0, 400, 84, 40, C, 4), rect(18, 312, 84, 40, C, -7), rect(-4, 222, 84, 40, C, 6), rect(12, 414, 50, 7, B, 4), rect(30, 326, 50, 7, R, -7), rect(8, 236, 50, 7, B, 6)])),
    ...thing('jar', cut([rect(1164, 190, 118, 230, T), rect(1152, 160, 142, 36, G), rect(1152, 410, 142, 36, G)], [rect(1196, 206, 58, 196, C, 3), rect(1206, 232, 38, 6, B, 3), rect(1206, 250, 30, 6, B, 3), rect(1206, 268, 36, 6, R, 3), rect(1206, 286, 24, 6, B, 3), rect(1174, 202, 9, 196, C)])),
  ],
  'air-start': [
    ...thing('waves', [poly(R, 1060, 230, 1700, -60, 1700, 130), poly(G, 1060, 250, 1700, 330, 1700, 520), poly(R, 1060, 240, 1700, 160, 1700, 290)]),
    ...thing('microphone', cut([rect(1206, 300, 26, 260, S), rect(1160, 540, 118, 26, S), rect(1172, 290, 94, 34, G), poly(C, 1160, 150, 1178, 116, 1260, 116, 1278, 150, 1278, 260, 1260, 294, 1178, 294, 1160, 260)],
      [rect(1172, 142, 94, 11, B), rect(1172, 166, 94, 11, B), rect(1172, 190, 94, 11, B), rect(1172, 214, 94, 11, R), rect(1172, 238, 94, 11, B), rect(1172, 262, 94, 11, B)], 7), 'tick', 1219, 560),
  ],
  'air-result': [
    ...thing('tape', cut([poly(C, 1000, 118, 1226, 84, 1234, 140, 1000, 178), poly(C, 1270, 82, 1470, 130, 1460, 186, 1262, 138)], [poly(R, 1100, 118, 1190, 105, 1192, 116, 1102, 130), poly(R, 1300, 106, 1400, 130, 1398, 141, 1298, 117)])),
    ...thing('blade-a', cut([poly(M, 1262, 60, 1290, 78, 1214, 330, 1184, 318), oval(1182, 372, 76, 96, R)], [oval(1182, 372, 42, 60, D)]), 'sway', 1222, 236),
    ...thing('blade-b', cut([poly(CR, 1184, 74, 1156, 90, 1230, 330, 1260, 318), oval(1262, 372, 76, 96, R)], [oval(1262, 372, 42, 60, D), oval(1222, 236, 26, 26, G)])),
  ],
  'window-start': [
    ...thing('bars', [1168, 1224, 1280, 1336, 1392].flatMap(x => [rect(x, -300, 24, 1400, B), rect(x + 4, -300, 16, 1400, S), rect(x + 7, -300, 4, 1400, M)]).concat([rect(1150, 214, 900, 28, B), rect(1150, 218, 900, 20, S), rect(1150, 480, 900, 28, B), rect(1150, 484, 900, 20, S)])),
    ...thing('machine', cut([rect(-14, 130, 146, 190, R), dome(59, 134, 73, 44, R)], [rect(4, 156, 110, 58, B), rect(12, 164, 94, 42, D), rect(20, 176, 22, 20, R), rect(50, 176, 22, 20, R), rect(80, 176, 16, 20, R), rect(8, 286, 102, 14, B)], 7)),
    ...thing('ticket', cut([poly(C, 18, 292, 100, 292, 104, 430, 88, 420, 72, 432, 56, 420, 40, 432, 16, 420)], [rect(34, 322, 52, 9, R), rect(34, 344, 42, 7, B), rect(34, 362, 50, 7, B)], 4), 'sway', 59, 292),
  ],
  // The spike. Nothing has ever come back off it.
  'window-result': [
    ...thing('base', cut([poly(S, 1132, 520, 1306, 520, 1322, 560, 1116, 560), rect(1215, 120, 8, 410, M)])),
    ...[[462, 5], [398, -6], [334, 4], [270, -5]].flatMap(([y, a], i) => thing('slip-' + i, cut([rect(1156, y, 126, 50, C, a)], [rect(1172, y + 14, 60, 7, B, a), rect(1172, y + 28, 44, 7, B, a), rect(1248, y + 8, 8, 34, R, a + 45), rect(1248, y + 8, 8, 34, R, a - 45)], 4))),
    ...thing('slip-top', cut([rect(1156, 206, 126, 50, C, -9)], [rect(1172, 224, 60, 7, B, -9), rect(1248, 212, 8, 34, R, 36), rect(1248, 212, 8, 34, R, -54)], 4), 'flutter', 1219, 230),
    ...thing('bell', cut([rect(54, 226, 16, 30, G), oval(62, 222, 38, 22, G), dome(62, 362, 82, 108, R), rect(-34, 362, 192, 26, G)], [poly(C, 12, 330, 20, 330, 34, 282, 28, 282)], 7), 'tick', 62, 388),
  ],
};
const deck = { pages: Object.entries(pages).map(([id, props]) => ({ id, props: props.map((s, i) => ({ id: `${id}-${i}`, minDay: 1, minHeat: 0, ...s, p: s.p || [] })) })) };
const out = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
fs.writeFileSync(out, '{"pages":[\n' + deck.pages.map(p => JSON.stringify(p)).join(',\n') + '\n]}\n');
console.log(`Wrote ${deck.pages.length} pages, ${deck.pages.reduce((n, p) => n + p.props.length, 0)} pieces.`);
