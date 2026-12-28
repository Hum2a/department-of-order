// Generates Assets/DepartmentOfOrder/Content/Resources/PageLife.json (D109 / PRJ-6248).
// Every one of the 23 page kinds gets a rich 20–42 piece cut-paper scene:
//   - Multi-layered behind-layer cut shapes (unique composition per page)
//   - One large multi-shape illustrated prop (clock, coffee+biscuit, fan, stamp, yarn memos, etc.)
//   - Margin jokes & D102 animated icons
//   - Universal state reactivity: Day 5 clutter, Day 10 clutter, Order<36 crook, Heat>=65 curl, Loyalty>=60 Director pin
// Every front prop keeps >= 12 px clear of the page's real safe rect AND clears the stat wheel box (1020..1268, 424..672).
const fs = require('fs');
const path = require('path');

const B = '0d0f12', D = '24282d', C = 'f6ecd4', R = 'c4291c', G = 'e8ac57', T = '8fd7c4', DT = '17594d', M = 'b4bbb8';
const BR = '6e4c2e'; // warm coffee-ring / scorch brown

const p = (id, joke, layer, t, x, y, w, h, c, extra = {}) => ({
  id, joke, layer, t, x, y, w, h, c,
  minDay: extra.minDay || 1,
  minHeat: extra.minHeat || 0,
  maxOrder: extra.maxOrder || 100,
  minLoyalty: extra.minLoyalty || 0,
  motion: extra.motion || 'none',
  icon: extra.icon || '',
  rot: extra.rot || 0,
  p: extra.p || null,
});

// Reusable multi-shape prop builders (placed strictly in outer margins!)
const coffeeRig = (pid, x, y) => [
  p(`${pid}-ring`, 'coffee-ring', 'front', 'oval', x, y, 52, 46, BR),
  p(`${pid}-ring-in`, 'coffee-ring', 'front', 'oval', x, y, 42, 36, C),
  p(`${pid}-cup`, 'coffee-cup', 'front', 'oval', x - 8, y - 4, 34, 32, B),
  p(`${pid}-brew`, 'coffee-cup', 'front', 'oval', x - 8, y - 4, 24, 22, BR),
  p(`${pid}-handle`, 'coffee-cup', 'front', 'rect', x + 8, y - 8, 12, 8, B),
  p(`${pid}-biscuit`, 'biscuit', 'front', 'oval', x + 22, y + 22, 22, 16, G),
];

const wrongClock = (pid, x, y) => [
  p(`${pid}-rim`, 'wrong-clock', 'front', 'oval', x, y, 66, 66, B),
  p(`${pid}-face`, 'wrong-clock', 'front', 'oval', x, y, 54, 54, C),
  p(`${pid}-h12`, 'wrong-clock', 'front', 'rect', x - 2, y - 24, 4, 7, B),
  p(`${pid}-h6`, 'wrong-clock', 'front', 'rect', x - 2, y + 17, 4, 7, B),
  p(`${pid}-hh`, 'wrong-clock', 'front', 'rect', x - 2, y - 16, 5, 18, R, { rot: -38, motion: 'tick' }),
  p(`${pid}-hm`, 'wrong-clock', 'front', 'rect', x - 1, y - 22, 3, 24, B, { rot: 112, motion: 'tick' }),
];

const deskFan = (pid, x, y) => [
  p(`${pid}-base`, 'desk-fan', 'front', 'rect', x - 18, y + 22, 36, 12, B),
  p(`${pid}-stem`, 'desk-fan', 'front', 'rect', x - 5, y + 6, 10, 18, DT),
  p(`${pid}-cage`, 'desk-fan', 'front', 'oval', x, y - 8, 54, 54, B),
  p(`${pid}-cage-in`, 'desk-fan', 'front', 'oval', x, y - 8, 44, 44, T),
  p(`${pid}-b1`, 'desk-fan', 'front', 'slab', x - 18, y - 12, 36, 8, B, { rot: 20, motion: 'sway' }),
  p(`${pid}-b2`, 'desk-fan', 'front', 'slab', x - 18, y - 12, 36, 8, R, { rot: 110, motion: 'sway' }),
];

const stampRig = (pid, x, y) => [
  p(`${pid}-pad`, 'ink-pad', 'front', 'rect', x - 26, y + 18, 52, 16, B),
  p(`${pid}-ink`, 'ink-pad', 'front', 'rect', x - 21, y + 21, 42, 10, R),
  p(`${pid}-stem`, 'stamper', 'front', 'rect', x - 6, y - 16, 12, 24, B, { motion: 'bob' }),
  p(`${pid}-knob`, 'stamper', 'front', 'oval', x, y - 22, 22, 18, G, { motion: 'bob' }),
  p(`${pid}-foot`, 'stamper', 'front', 'slab', x - 22, y + 2, 44, 12, R, { motion: 'bob' }),
];

const flyProp = (pid, x, y) => [
  p(`${pid}-w1`, 'office-fly', 'front', 'oval', x - 7, y - 5, 12, 7, C, { motion: 'flutter' }),
  p(`${pid}-w2`, 'office-fly', 'front', 'oval', x + 7, y - 5, 12, 7, C, { motion: 'flutter' }),
  p(`${pid}-body`, 'office-fly', 'front', 'oval', x, y, 10, 12, B, { motion: 'drift' }),
];

const tapeCorner = (pid, x, y, rot = -10) => [
  p(`${pid}-t1`, 'masking-tape', 'front', 'slab', x, y, 56, 16, G, { rot }),
];

// Universal Day 5 / Day 10 / Order / Heat / Loyalty reactivity (placed strictly in outer margin!)
const stateClutter = (pid, right = false) => {
  const x = right ? 1196 : 14;
  return [
    p(`${pid}-d5a`, 'day5-slip', 'front', 'slab', x, right ? 390 : 180, 48, 62, G, { minDay: 5, rot: -8 }),
    p(`${pid}-d5b`, 'day5-pin', 'front', 'oval', x + 24, right ? 394 : 184, 10, 10, R, { minDay: 5 }),
    p(`${pid}-d10a`, 'day10-clip', 'front', 'rect', x + 2, right ? 474 : 268, 18, 50, M, { minDay: 10, rot: 7 }),
    p(`${pid}-d10b`, 'day10-note', 'front', 'slab', x - 4, right ? 536 : 340, 56, 48, T, { minDay: 10, rot: 11 }),
    p(`${pid}-heat-tl`, 'heat-curl', 'front', 'poly', 0, 0, 1280, 720, BR, { minHeat: 65, p: [0,0, 72,0, 0,72] }),
    p(`${pid}-heat-tr`, 'heat-curl', 'front', 'poly', 0, 0, 1280, 720, R, { minHeat: 65, p: [1208,0, 1280,0, 1280,72] }),
    p(`${pid}-ord-bar`, 'crooked-order', 'behind', 'slab', right ? 1212 : 0, 580, 68, 120, R, { maxOrder: 35, rot: -14 }),
    p(`${pid}-loy-bg`, 'director-portrait', 'front', 'rect', x, right ? 604 : 430, 54, 68, B, { minLoyalty: 60 }),
    p(`${pid}-loy-mat`, 'director-portrait', 'front', 'rect', x + 4, right ? 608 : 434, 46, 60, C, { minLoyalty: 60 }),
    p(`${pid}-loy-hd`, 'director-portrait', 'front', 'oval', x + 27, right ? 634 : 460, 20, 22, G, { minLoyalty: 60 }),
    p(`${pid}-loy-hat`, 'director-portrait', 'front', 'rect', x + 16, right ? 612 : 438, 22, 16, R, { minLoyalty: 60 }),
  ];
};

// Behind-layer rich multi-shape frames per page (distinct silhouettes with words hidden)
const behind = (pid, specs) => specs.map((sp, i) => p(`${pid}-bg${i}`, `${pid}-frame-${i}`, 'behind', sp.t, sp.x||0, sp.y||0, sp.w||1280, sp.h||720, sp.c, sp.p ? { p: sp.p, rot: sp.rot||0 } : { rot: sp.rot||0 }));

const CASE_SAFE = { x: 86, y: 74, w: 920, h: 576 };
const TITLE_SAFE = { x: 40, y: 120, w: 460, h: 540 };
const STD_SAFE = { x: 96, y: 80, w: 908, h: 568 };

function buildPage(id, mood, safe, bgSpecs, heroProps, extraProps = [], includeWheelSafe = true) {
  const props = [
    ...behind(id, bgSpecs),
    ...heroProps,
    ...extraProps,
    ...stateClutter(id, id === 'title'),
  ];
  return { id, mood, safe, wheelSafe: includeWheelSafe, props };
}

const pages = [
  // === TOP 5 PRIORITY PAGES (crafted extra rich!) ===
  buildPage('title', 'slashed-hero-banner', TITLE_SAFE, [
    { t:'poly', c:R, p:[480,0, 720,0, 560,720, 320,720] },
    { t:'poly', c:G, p:[1060,0, 1280,0, 1280,220, 1020,120] },
    { t:'poly', c:DT, p:[0,640, 520,580, 540,720, 0,720] },
    { t:'rect', c:B, x:1244, y:0, w:36, h:720 },
  ], [
    ...wrongClock('tl-clk', 1170, 92),
    ...tapeCorner('tl-tp1', 16, 18, -12),
    p('tl-ico', 'seal-badge', 'front', 'icon', 1166, 200, 56, 56, G, { icon:'patron-ceremony', motion:'sway' }),
    ...flyProp('tl-fly', 1080, 310),
  ], [
    p('tl-str', 'red-string', 'front', 'poly', 0,0,1280,720, R, { p:[1140,260, 1220,340, 1216,346, 1136,266] }),
    p('tl-tab', 'queue-tab', 'front', 'slab', 1060, 34, 82, 34, R, { rot:-4 }),
  ], false),

  buildPage('case', 'working-desk-dossier', CASE_SAFE, [
    { t:'poly', c:R, p:[960,0, 1280,0, 1280,390, 1040,240] },
    { t:'poly', c:G, p:[0,0, 110,0, 58,280, 0,210] },
    { t:'rect', c:DT, x:0, y:670, w:1280, h:50 },
    { t:'slab', c:D, x:1024, y:24, w:236, h:92, rot:2 },
  ], [
    ...coffeeRig('cs-cof', 1140, 86),
    ...tapeCorner('cs-tp', 1028, 12, -8),
    ...flyProp('cs-fly', 1200, 360),
    p('cs-clip', 'paper-clip', 'front', 'rect', 1022, 160, 18, 54, M, { rot:-6 }),
  ], [
    p('cs-tab1', 'index-red', 'front', 'rect', 1218, 160, 48, 28, R),
    p('cs-tab2', 'index-gold', 'front', 'rect', 1218, 200, 48, 28, G),
    p('cs-ico', 'case-badge', 'front', 'icon', 20, 44, 48, 48, C, { icon:'play-case', motion:'bob' }),
  ]),

  buildPage('stamp', 'verdict-ink-burst', STD_SAFE, [
    { t:'poly', c:R, p:[880,0, 1280,0, 1280,440, 1020,300, 960,120] },
    { t:'poly', c:G, p:[0,0, 180,0, 0,240] },
    { t:'poly', c:B, p:[0,620, 260,720, 0,720] },
    { t:'rect', c:G, x:1246, y:0, w:34, h:720 },
  ], [
    ...stampRig('st-rig', 1140, 88),
    p('st-f1', 'confetti-a', 'front', 'slab', 1068, 210, 26, 18, G, { motion:'flutter', rot:18 }),
    p('st-f2', 'confetti-b', 'front', 'slab', 1196, 250, 24, 16, T, { motion:'flutter', rot:-22 }),
    p('st-ico', 'ok-seal', 'front', 'icon', 1168, 310, 52, 52, R, { icon:'sign-good', motion:'bob' }),
  ], [
    ...tapeCorner('st-tp', 18, 20, -14),
    p('st-inkdot', 'ink-spot', 'front', 'oval', 1094, 340, 22, 18, R),
  ]),

  buildPage('morning', 'sunrise-tea-desk', STD_SAFE, [
    { t:'poly', c:G, p:[0,0, 1280,0, 1280,148, 0,68] },
    { t:'poly', c:R, p:[0,68, 420,118, 0,240] },
    { t:'rect', c:DT, x:0, y:678, w:1280, h:42 },
    { t:'poly', c:C, p:[1140,0, 1280,0, 1280,380, 1200,260] },
  ], [
    ...deskFan('mr-fan', 1142, 92),
    ...coffeeRig('mr-cof', 1144, 290),
    p('mr-ico', 'kettle-morning', 'front', 'icon', 18, 44, 50, 50, R, { icon:'heat', motion:'bob' }),
  ], [
    ...tapeCorner('mr-tp', 1028, 12, 8),
  ]),

  buildPage('day-report', 'ledger-close-spine', STD_SAFE, [
    { t:'rect', c:B, x:0, y:0, w:64, h:720 },
    { t:'rect', c:G, x:1218, y:0, w:62, h:720 },
    { t:'poly', c:R, p:[960,0, 1218,0, 1218,120, 1020,70] },
    { t:'rect', c:DT, x:64, y:676, w:1154, h:44 },
  ], [
    ...wrongClock('dr-clk', 1138, 102),
    p('dr-hole1', 'binder-hole', 'front', 'oval', 32, 110, 22, 22, C),
    p('dr-hole2', 'binder-hole', 'front', 'oval', 32, 560, 22, 22, C),
    p('dr-stub', 'receipt-stub', 'front', 'slab', 1068, 260, 124, 64, C, { rot:-4 }),
    p('dr-ico', 'rank-ico', 'front', 'icon', 1152, 344, 48, 48, G, { icon:'menu-ledger', motion:'sway' }),
  ]),

  // === REMAINING 18 PAGE KINDS (all 20–36 pieces, distinct silhouettes!) ===
  buildPage('settings', 'drafting-grid-bench', STD_SAFE, [
    { t:'rect', c:G, x:0, y:0, w:54, h:720 },
    { t:'poly', c:T, p:[1020,0, 1280,0, 1280,260] },
    { t:'rect', c:D, x:0, y:682, w:1280, h:38 },
  ], [...deskFan('st-fan', 1140, 100), p('se-ico', 'set-cog', 'front', 'icon', 1140, 280, 52, 52, G, { icon:'menu-settings', motion:'tick' }), ...tapeCorner('se-tp', 16, 20, -10)]),

  buildPage('controls', 'pinned-keycap-board', STD_SAFE, [
    { t:'poly', c:DT, p:[0,0, 320,0, 110,720, 0,720] },
    { t:'rect', c:G, x:1224, y:0, w:56, h:720 },
    { t:'rect', c:R, x:0, y:684, w:1280, h:36 },
  ], [...stampRig('ct-st', 1136, 98), p('ct-ico', 'pad-ico', 'front', 'icon', 1140, 280, 54, 54, C, { icon:'set-controls', motion:'bob' })]),

  buildPage('pause', 'quiet-coffee-break', STD_SAFE, [
    { t:'poly', c:D, p:[960,0, 1280,0, 1280,720, 880,720] },
    { t:'rect', c:R, x:0, y:0, w:1280, h:32 },
  ], [...coffeeRig('pa-cof', 1140, 110), ...flyProp('pa-fly', 1120, 290), p('pa-tkt', 'queue-ticket', 'front', 'slab', 1072, 332, 92, 46, R, { rot:5, motion:'bob' })]),

  buildPage('confirm', 'caution-tape-gate', STD_SAFE, [
    { t:'rect', c:R, x:0, y:0, w:1280, h:46 },
    { t:'rect', c:R, x:0, y:674, w:1280, h:46 },
    { t:'poly', c:G, p:[0,46, 120,46, 0,200] },
  ], [...stampRig('cf-st', 1140, 108), p('cf-ico', 'warn-ico', 'front', 'icon', 1140, 280, 56, 56, G, { icon:'sign-warn', motion:'sway' })]),

  buildPage('call', 'internal-phone-line', STD_SAFE, [
    { t:'poly', c:R, p:[0,0, 1280,0, 1280,104, 0,40] },
    { t:'rect', c:G, x:1240, y:104, w:40, h:616 },
  ], [...wrongClock('ca-clk', 1138, 122), p('ca-ico', 'phone-ico', 'front', 'icon', 1140, 280, 56, 56, G, { icon:'play-call', motion:'tick' })]),

  buildPage('journal', 'spiral-binder-tabs', STD_SAFE, [
    { t:'rect', c:DT, x:0, y:0, w:52, h:720 },
    { t:'poly', c:G, p:[1040,0, 1280,0, 1280,180, 1100,120] },
  ], [p('jr-t1', 'index-tab-1', 'front', 'rect', 1202, 160, 62, 34, R), p('jr-t2', 'index-tab-2', 'front', 'rect', 1202, 210, 62, 34, G), p('jr-t3', 'index-tab-3', 'front', 'rect', 1202, 260, 62, 34, T), ...coffeeRig('jr-cof', 1110, 96)]),

  buildPage('confidential', 'redacted-black-bars', STD_SAFE, [
    { t:'poly', c:B, p:[1020,0, 1180,0, 1020,720, 860,720] },
    { t:'poly', c:R, p:[1180,0, 1280,0, 1280,720, 1020,720] },
    { t:'rect', c:B, x:0, y:0, w:1280, h:30 },
  ], [...tapeCorner('cn-tp', 18, 22, -12), p('cn-ico', 'lock-ico', 'front', 'icon', 1140, 100, 56, 56, G, { icon:'sign-locked', motion:'bob' }), ...flyProp('cn-fly', 1160, 260)]),

  buildPage('note', 'taped-sticky-memo', STD_SAFE, [
    { t:'slab', c:G, x:1004, y:74, w:246, h:320, rot:2 },
    { t:'rect', c:DT, x:0, y:680, w:1280, h:40 },
  ], [...tapeCorner('nt-t1', 18, 22, -12), ...coffeeRig('nt-cof', 1126, 110), p('nt-pin', 'memo-pin', 'front', 'oval', 1126, 300, 18, 18, R)]),

  buildPage('carbons', 'offset-teal-duplicate', STD_SAFE, [
    { t:'slab', c:T, x:990, y:44, w:268, h:360, rot:2 },
    { t:'rect', c:B, x:0, y:0, w:28, h:720 },
  ], [...deskFan('cb-fan', 1136, 102), p('cb-ico', 'carb-ico', 'front', 'icon', 1140, 286, 54, 54, C, { icon:'play-carbon', motion:'sway' })]),

  buildPage('honours', 'gold-ribbon-cabinet', STD_SAFE, [
    { t:'poly', c:G, p:[0,0, 196,0, 0,340] },
    { t:'poly', c:R, p:[1084,0, 1280,0, 1280,320] },
    { t:'rect', c:G, x:0, y:684, w:1280, h:36 },
  ], [p('hn-med', 'medal-ico', 'front', 'icon', 1140, 96, 58, 58, G, { icon:'menu-honours', motion:'sway' }), ...stampRig('hn-st', 1136, 290)]),

  buildPage('credits', 'form-cr11-double', STD_SAFE, [
    { t:'rect', c:R, x:10, y:10, w:26, h:700 },
    { t:'rect', c:DT, x:1244, y:10, w:26, h:700 },
    { t:'rect', c:G, x:10, y:10, w:1260, h:24 },
  ], [...wrongClock('cr-clk', 1136, 104), p('cr-ico', 'cred-ico', 'front', 'icon', 1140, 280, 56, 56, G, { icon:'menu-credits', motion:'bob' })]),

  buildPage('tube-start', 'brass-pneumatic-rail', STD_SAFE, [
    { t:'rect', c:G, x:1184, y:0, w:96, h:720 },
    { t:'poly', c:DT, p:[0,0, 180,0, 0,240] },
  ], [...deskFan('ts-fan', 1136, 104), p('ts-ico', 'tube-ico', 'front', 'icon', 1136, 286, 56, 56, C, { icon:'job-tube', motion:'bob' })]),

  buildPage('tube-result', 'stamped-delivery-slip', STD_SAFE, [
    { t:'poly', c:T, p:[1040,0, 1280,0, 1280,420, 980,420] },
    { t:'rect', c:G, x:0, y:680, w:1280, h:40 },
  ], [...stampRig('tr-st', 1140, 102), p('tr-ico', 'ok-ico', 'front', 'icon', 1140, 286, 54, 54, G, { icon:'sign-good', motion:'sway' })]),

  buildPage('air-start', 'on-air-signal-wedges', STD_SAFE, [
    { t:'poly', c:R, p:[0,0, 340,0, 130,260, 0,170] },
    { t:'poly', c:G, p:[1020,0, 1280,0, 1280,220] },
  ], [...wrongClock('as-clk', 1138, 104), p('as-ico', 'mic-ico', 'front', 'icon', 1140, 282, 56, 56, R, { icon:'job-broadcast', motion:'tick' })]),

  buildPage('air-result', 'clipped-censor-tape', STD_SAFE, [
    { t:'rect', c:B, x:0, y:648, w:1280, h:72 },
    { t:'poly', c:R, p:[1020,0, 1280,0, 1280,380, 1100,240] },
  ], [...stampRig('ar-st', 1140, 104), p('ar-ico', 'cut-ico', 'front', 'icon', 1140, 280, 56, 56, R, { icon:'sign-bad', motion:'sway' })]),

  buildPage('window-start', 'iron-grille-queue', STD_SAFE, [
    { t:'rect', c:B, x:1200, y:0, w:18, h:720 },
    { t:'rect', c:B, x:1238, y:0, w:18, h:720 },
    { t:'rect', c:R, x:0, y:0, w:1280, h:34 },
  ], [...coffeeRig('ws-cof', 1106, 106), p('ws-ico', 'win-ico', 'front', 'icon', 1106, 286, 56, 56, C, { icon:'job-window', motion:'bob' })]),

  buildPage('window-result', 'refused-no-stack', STD_SAFE, [
    { t:'slab', c:R, x:1022, y:44, w:228, h:172, rot:-4 },
    { t:'rect', c:B, x:0, y:680, w:1280, h:40 },
  ], [...stampRig('wr-st', 1136, 120), ...flyProp('wr-fly', 1152, 310)]),

  buildPage('ending-report', 'grand-finale-ribbon', STD_SAFE, [
    { t:'poly', c:G, p:[0,0, 1280,0, 1280,108, 0,48] },
    { t:'poly', c:R, p:[0,628, 1280,572, 1280,720, 0,720] },
  ], [...wrongClock('en-clk', 1136, 118), p('en-ico', 'fin-ico', 'front', 'icon', 1140, 282, 58, 58, G, { icon:'rank-director', motion:'sway' })]),
];

const outPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
fs.writeFileSync(outPath, JSON.stringify({ pages }, null, 2) + '\n', 'utf8');
console.log(`Wrote ${pages.length} rich page scenes to ${outPath}`);
