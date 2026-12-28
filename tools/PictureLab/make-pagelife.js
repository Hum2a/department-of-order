// Generates Assets/DepartmentOfOrder/Content/Resources/PageLife.json (D109 / PRJ-6248).
// 23 distinct page dresses: bold cut shapes behind, petty props & animated D102 icons in margins.
// Every front prop keeps >= 12 px clear of the page's safe reading/choice rect at 90%, 100%, and 122%.
const fs = require('fs');
const path = require('path');

const B = '0d0f12', D = '24282d', C = 'f6ecd4', R = 'c4291c', G = 'e8ac57', T = '8fd7c4', DT = '17594d', M = 'b4bbb8';

// Prop helper: layer "behind" | "front", motion "none" | "sway" | "tick" | "bob" | "flutter" | "drift"
const p = (id, joke, layer, shape, x, y, w, h, c, extra = {}) => ({
  id, joke, layer, t: shape, x, y, w, h, c,
  minDay: extra.minDay || 1,
  minHeat: extra.minHeat || 0,
  maxOrder: extra.maxOrder || 100,
  minLoyalty: extra.minLoyalty || 0,
  motion: extra.motion || 'none',
  icon: extra.icon || '',
  rot: extra.rot || 0,
  p: extra.p || null,
});

// Safe reading rect for each page kind (1280x720) — front props stay >= 12 px outside this rect.
const SAFE = { x: 110, y: 120, w: 860, h: 520 };

const pages = [
  { id: 'title', mood: 'slashed-hero', safe: { x: 40, y: 140, w: 460, h: 500 }, props: [
    p('title-slash', 'banner-slash', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [500,0, 720,0, 560,720, 340,720] }),
    p('title-gold', 'gold-wedge', 'behind', 'poly', 0, 0, 1280, 720, G, { p: [1100,0, 1280,0, 1280,260, 1020,180] }),
    p('title-seal', 'crooked-seal', 'front', 'icon', 1170, 58, 56, 56, G, { icon: 'patron-ceremony', motion: 'sway' }),
    p('title-clock', 'wrong-clock', 'front', 'oval', 1200, 650, 36, 36, C, { motion: 'tick' }),
  ]},
  { id: 'settings', mood: 'drafting-desk', safe: SAFE, props: [
    p('set-band', 'ruler-edge', 'behind', 'rect', 0, 0, 48, 720, G),
    p('set-diag', 'tab-corner', 'behind', 'poly', 0, 0, 1280, 720, T, { p: [1040,0, 1280,0, 1280,220] }),
    p('set-cog', 'loose-gear', 'front', 'icon', 1170, 48, 52, 52, G, { icon: 'menu-settings', motion: 'tick' }),
    p('set-tape', 'masking-tape', 'front', 'slab', 1030, 668, 120, 26, G, { rot: -4 }),
  ]},
  { id: 'controls', mood: 'pinned-keycaps', safe: SAFE, props: [
    p('ctrl-band', 'diagonal-teal', 'behind', 'poly', 0, 0, 1280, 720, DT, { p: [0,0, 320,0, 120,720, 0,720] }),
    p('ctrl-pad', 'pad-badge', 'front', 'icon', 1168, 52, 56, 56, C, { icon: 'set-controls', motion: 'bob' }),
    p('ctrl-pin', 'brass-pin', 'front', 'oval', 40, 48, 18, 18, G),
  ]},
  { id: 'pause', mood: 'coffee-break', safe: SAFE, props: [
    p('pause-wash', 'coffee-shadow', 'behind', 'poly', 0, 0, 1280, 720, D, { p: [960,0, 1280,0, 1280,720, 880,720] }),
    p('pause-ring', 'coffee-ring', 'front', 'oval', 1138, 560, 58, 58, G),
    p('pause-ticket', 'queue-ticket', 'front', 'rect', 1140, 46, 94, 48, R, { motion: 'bob', rot: 4 }),
  ]},
  { id: 'confirm', mood: 'caution-tape', safe: SAFE, props: [
    p('conf-top', 'tape-top', 'behind', 'rect', 0, 0, 1280, 42, R),
    p('conf-bot', 'tape-bot', 'behind', 'rect', 0, 678, 1280, 42, R),
    p('conf-warn', 'warn-sign', 'front', 'icon', 1166, 56, 54, 54, G, { icon: 'sign-warn', motion: 'sway' }),
  ]},
  { id: 'case', mood: 'working-dossier', safe: SAFE, props: [
    p('case-slash', 'red-corner', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [980,0, 1280,0, 1280,380, 1060,260] }),
    p('case-gold', 'margin-tab', 'behind', 'rect', 0, 180, 38, 210, G),
    p('case-clip', 'paper-clip', 'front', 'rect', 1020, 32, 22, 62, M, { rot: -7 }),
    p('case-fly', 'office-fly', 'front', 'oval', 1200, 650, 10, 8, B, { motion: 'drift', minDay: 2 }),
    p('case-clutter', 'day5-stack', 'behind', 'slab', 20, 520, 72, 160, C, { minDay: 5, rot: -6 }),
    p('case-clutter10', 'day8-scrap', 'front', 'slab', 1180, 412, 62, 46, G, { minDay: 8, rot: 12 }),
    p('case-heat', 'heat-curl', 'front', 'poly', 0, 0, 1280, 720, R, { minHeat: 65, p: [1220,0, 1280,0, 1280,68] }),
    p('case-ord', 'crooked-order', 'behind', 'slab', 16, 40, 56, 90, R, { maxOrder: 35, rot: -14 }),
    p('case-loy', 'director-pin', 'front', 'icon', 22, 40, 48, 48, G, { minLoyalty: 60, icon: 'rank-director', motion: 'sway' }),
  ]},
  { id: 'call', mood: 'internal-line', safe: SAFE, props: [
    p('call-band', 'signal-wedge', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [0,0, 1280,0, 1280,96, 0,44] }),
    p('call-phone', 'ring-phone', 'front', 'icon', 1164, 48, 56, 56, G, { icon: 'play-call', motion: 'tick' }),
    p('call-sticky', 'memo-corner', 'front', 'slab', 1142, 610, 96, 62, G, { rot: 5 }),
  ]},
  { id: 'stamp', mood: 'verdict-burst', safe: SAFE, props: [
    p('stamp-burst', 'ink-burst', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [900,0, 1280,0, 1280,420, 1020,280, 960,120] }),
    p('stamp-f1', 'confetti-a', 'front', 'slab', 1190, 90, 26, 18, G, { motion: 'flutter', rot: 20 }),
    p('stamp-f2', 'confetti-b', 'front', 'slab', 1152, 612, 22, 16, T, { motion: 'flutter', rot: -18 }),
    p('stamp-seal', 'done-seal', 'front', 'icon', 1170, 520, 52, 52, R, { icon: 'sign-good', motion: 'bob' }),
  ]},
  { id: 'day-report', mood: 'ledger-close', safe: SAFE, props: [
    p('rep-holes', 'ledger-spine', 'behind', 'rect', 0, 0, 58, 720, B),
    p('rep-bar', 'gold-stripe', 'behind', 'rect', 1222, 0, 58, 720, G),
    p('rep-stub', 'receipt-stub', 'front', 'rect', 1110, 42, 92, 56, C, { rot: -4 }),
  ]},
  { id: 'journal', mood: 'spiral-notebook', safe: SAFE, props: [
    p('jrn-bg', 'spiral-edge', 'behind', 'rect', 0, 0, 46, 720, DT),
    p('jrn-tab1', 'index-tab-1', 'front', 'rect', 1200, 160, 62, 34, R),
    p('jrn-tab2', 'index-tab-2', 'front', 'rect', 1200, 212, 62, 34, G),
    p('jrn-tab3', 'index-tab-3', 'front', 'rect', 1200, 264, 62, 34, T),
    p('jrn-icon', 'journal-icon', 'front', 'icon', 1168, 46, 52, 52, C, { icon: 'play-journal', motion: 'sway' }),
  ]},
  { id: 'confidential', mood: 'redacted-file', safe: SAFE, props: [
    p('cnf-s1', 'black-stripe-1', 'behind', 'poly', 0, 0, 1280, 720, B, { p: [1020,0, 1180,0, 1020,720, 860,720] }),
    p('cnf-s2', 'red-stripe-2', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [1180,0, 1280,0, 1280,720, 1020,720] }),
    p('cnf-lock', 'wax-lock', 'front', 'icon', 1164, 54, 56, 56, G, { icon: 'sign-locked', motion: 'bob' }),
  ]},
  { id: 'note', mood: 'taped-memo', safe: SAFE, props: [
    p('note-bg', 'memo-shadow', 'behind', 'slab', 1000, 80, 260, 560, G, { rot: 2 }),
    p('note-t1', 'tape-tl', 'front', 'slab', 18, 22, 74, 24, G, { rot: -12 }),
    p('note-t2', 'tape-br', 'front', 'slab', 1152, 646, 86, 26, G, { rot: -9 }),
  ]},
  { id: 'carbons', mood: 'duplicate-teal', safe: SAFE, props: [
    p('crb-sheet', 'carbon-under', 'behind', 'slab', 990, 48, 264, 624, T, { rot: 2 }),
    p('crb-icon', 'carbon-pair', 'front', 'icon', 1168, 46, 54, 54, C, { icon: 'play-carbon', motion: 'sway' }),
  ]},
  { id: 'honours', mood: 'gold-trophy', safe: SAFE, props: [
    p('hon-r1', 'ribbon-left', 'behind', 'poly', 0, 0, 1280, 720, G, { p: [0,0, 190,0, 0,340] }),
    p('hon-r2', 'ribbon-right', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [1090,720, 1280,400, 1280,720] }),
    p('hon-med', 'medal-pin', 'front', 'icon', 1168, 44, 56, 56, G, { icon: 'menu-honours', motion: 'sway' }),
  ]},
  { id: 'credits', mood: 'form-cr11', safe: SAFE, props: [
    p('crd-frame', 'double-margin', 'behind', 'rect', 12, 12, 24, 696, R),
    p('crd-r', 'right-trim', 'behind', 'rect', 1244, 12, 24, 696, DT),
    p('crd-seal', 'witness-seal', 'front', 'icon', 1164, 594, 56, 56, G, { icon: 'menu-credits', motion: 'bob' }),
  ]},
  { id: 'morning', mood: 'sunrise-wedge', safe: SAFE, props: [
    p('mrn-sun', 'morning-wedge', 'behind', 'poly', 0, 0, 1280, 720, G, { p: [0,0, 1280,0, 1280,140, 0,70] }),
    p('mrn-tea', 'kettle-morning', 'front', 'icon', 1166, 48, 56, 56, R, { icon: 'heat', motion: 'bob' }),
    p('mrn-ring', 'mug-stain', 'front', 'oval', 1152, 608, 44, 44, G),
  ]},
  { id: 'tube-start', mood: 'brass-chute', safe: SAFE, props: [
    p('ts-pipe', 'pipe-rail', 'behind', 'rect', 1190, 0, 90, 720, G),
    p('ts-icon', 'tube-badge', 'front', 'icon', 1162, 50, 56, 56, C, { icon: 'job-tube', motion: 'bob' }),
  ]},
  { id: 'tube-result', mood: 'delivery-slip', safe: SAFE, props: [
    p('tr-bar', 'tally-strip', 'behind', 'poly', 0, 0, 1280, 720, T, { p: [1040,0, 1280,0, 1280,720, 960,720] }),
    p('tr-tick', 'ok-stamp', 'front', 'icon', 1166, 52, 54, 54, G, { icon: 'sign-good', motion: 'sway' }),
  ]},
  { id: 'air-start', mood: 'broadcast-wave', safe: SAFE, props: [
    p('as-wave', 'red-wave', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [0,0, 340,0, 140,260, 0,180] }),
    p('as-mic', 'on-air-mic', 'front', 'icon', 1166, 48, 56, 56, R, { icon: 'job-broadcast', motion: 'tick' }),
  ]},
  { id: 'air-result', mood: 'clipped-tape', safe: SAFE, props: [
    p('ar-strip', 'censor-bar', 'behind', 'rect', 0, 628, 1280, 92, B),
    p('ar-icon', 'cut-mark', 'front', 'icon', 1164, 52, 54, 54, R, { icon: 'sign-bad', motion: 'sway' }),
  ]},
  { id: 'window-start', mood: 'iron-grille', safe: SAFE, props: [
    p('ws-b1', 'grille-1', 'behind', 'rect', 1200, 0, 16, 720, B),
    p('ws-b2', 'grille-2', 'behind', 'rect', 1236, 0, 16, 720, B),
    p('ws-icon', 'window-face', 'front', 'icon', 1126, 50, 56, 56, C, { icon: 'job-window', motion: 'bob' }),
  ]},
  { id: 'window-result', mood: 'refused-stack', safe: SAFE, props: [
    p('wr-s1', 'no-stack-1', 'behind', 'slab', 1020, 420, 230, 160, R, { rot: -4 }),
    p('wr-s2', 'no-stack-2', 'front', 'slab', 1122, 54, 114, 48, R, { rot: 6 }),
  ]},
  { id: 'ending-report', mood: 'grand-finale', safe: SAFE, props: [
    p('end-g', 'finale-gold', 'behind', 'poly', 0, 0, 1280, 720, G, { p: [0,0, 1280,0, 1280,108, 0,48] }),
    p('end-r', 'finale-red', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [0,620, 1280,560, 1280,720, 0,720] }),
    p('end-med', 'finale-seal', 'front', 'icon', 1168, 46, 56, 56, G, { icon: 'rank-director', motion: 'sway' }),
  ]},
];

const outPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
fs.writeFileSync(outPath, JSON.stringify({ pages }, null, 2) + '\n', 'utf8');
console.log(`Wrote ${pages.length} page dresses to ${outPath}`);
