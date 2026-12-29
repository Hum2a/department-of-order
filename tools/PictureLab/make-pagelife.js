// Generates Assets/DepartmentOfOrder/Content/Resources/PageLife.json (D109 / PRJ-6248, Round 3).
// 24 bold, funny cut-paper page scenes (1280x720):
//   - ONE large main prop (>= 150 px on its longest side) running off the edge in the free margin
//   - 2–3 supporting props that touch or overlap the main prop (zero loose scattered small bits!)
//   - Every page has a DIFFERENT main prop and DIFFERENT silhouette
//   - Strictly honours the NEW layout keep-out zones (12 px clearance for ALL front pieces)
//   - Limits: <= 30 pieces/page, <= 12 live, <= 3 moving at once
const fs = require('fs');
const path = require('path');

const B = '0d0f12', D = '24282d', C = 'f6ecd4', R = 'c4291c', G = 'e8ac57', T = '8fd7c4', DT = '17594d', M = 'b4bbb8';
const BR = '6e4c2e', CR = 'd9c49c';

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

// Helper: regular polygon array for bold gears/seals/rings
function gearPoly(cx, cy, rOut, rIn, teeth, rotDeg = 0) {
  const pts = [];
  const n = teeth * 4;
  for (let i = 0; i < n; i++) {
    const step = i % 4;
    const r = (step === 1 || step === 2) ? rOut : rIn;
    const ang = (rotDeg + (i / n) * 360) * Math.PI / 180;
    pts.push(Math.round(cx + Math.cos(ang) * r), Math.round(cy + Math.sin(ang) * r));
  }
  return pts;
}

// === EXACT ROUND-3 LAYOUT KEEP-OUT ZONES (1280x720) ===
const PAPER_CASE   = { x: 46,  y: 45,  w: 996,  h: 638 }; // x 46..1042, y 45..683
const PAPER_OTHER  = { x: 142, y: 45,  w: 996,  h: 638 }; // x 142..1138, y 45..683
const PAPER_WHEEL  = { x: 48,  y: 42,  w: 1184, h: 636 }; // x 48..1232, y 42..678
const WHEEL_CASE   = { x: 1030, y: 380, w: 248, h: 296 }; // case, call
const WHEEL_STAMP  = { x: 1030, y: 158, w: 248, h: 296 }; // stamp, day-report, journal
const PIC_CASE     = { x: 995,  y: 190, w: 280, h: 175 }; // case picture
const PORT_STAMP   = { x: 1136, y: 527, w: 142, h: 193 }; // stamp, day-report, journal
const PORT_OTHER   = { x: 4,    y: 527, w: 138, h: 193 }; // all other pages
const CAP_OTHER    = { x: 152,  y: 655, w: 986, h: 65 };  // all other pages
const TITLE_ICONS  = { x: 12,   y: 365, w: 38,  h: 275 }; // title menu icons x 12..50, y 365..640
const TITLE_MENU   = { x: 50,   y: 80,  w: 410, h: 580 }; // title menu text column

const KO_CASE  = [PAPER_CASE, WHEEL_CASE, PIC_CASE];
const KO_CALL  = [PAPER_CASE, WHEEL_CASE];
const KO_STAMP = [PAPER_CASE, WHEEL_STAMP, PORT_STAMP];
const KO_OTHER = [PAPER_OTHER, PORT_OTHER, CAP_OTHER];
const KO_TITLE = [TITLE_ICONS, TITLE_MENU];
const KO_WHEEL = [PAPER_WHEEL];

// Build page cleanly with explicit keep-out array & mainProp id.
const page = (id, mood, mainProp, safe, keepOut, props) => ({ id, mood, mainProp, safe, keepOut, props });

const pages = [
  // 1. TITLE — Giant Ministry Pedestal Clock Tower & Flag bleeding off right edge
  page('title', 'monument-clock-tower', 'title-tower', TITLE_MENU, KO_TITLE, [
    // Bold angled crimson slash behind right scene
    p('title-slash', 'banner-slash', 'behind', 'poly', 0, 0, 1280, 720, R, { p: [590,0, 860,0, 680,720, 410,720] }),
    // MAIN PROP (behind + edge-bleeding): tall pedestal clock tower (360 x 610)
    p('title-tower-sh', 'clock-tower', 'behind', 'rect', 936, 120, 354, 610, B),
    p('title-tower', 'clock-tower', 'behind', 'rect', 920, 110, 360, 620, D),
    p('title-cap', 'clock-tower', 'behind', 'poly', 880, 50, 410, 80, G, { p: [880,120, 1100,48, 1300,120] }),
    p('title-face-rim', 'clock-tower', 'behind', 'oval', 1098, 286, 232, 232, B),
    p('title-face', 'clock-tower', 'behind', 'oval', 1098, 286, 200, 200, C),
    p('title-h12', 'clock-tower', 'front', 'rect', 1092, 198, 12, 24, B),
    p('title-h6', 'clock-tower', 'front', 'rect', 1092, 350, 12, 24, B),
    p('title-hand-hr', 'clock-tower', 'front', 'rect', 1090, 224, 16, 70, R, { rot: -42, motion: 'tick' }),
    p('title-hand-mn', 'clock-tower', 'front', 'rect', 1093, 204, 10, 90, B, { rot: 118, motion: 'tick' }),
    p('title-pivot', 'clock-tower', 'front', 'oval', 1098, 286, 22, 22, G),
    // SUPPORTING PROP 1: Waving red/gold pennant overlapping tower top-left
    p('title-pole', 'tower-flag', 'front', 'rect', 892, 14, 12, 150, B),
    p('title-flag', 'tower-flag', 'front', 'poly', 730, 18, 166, 74, R, { p: [730,22, 896,18, 896,86, 730,72, 768,48], motion: 'sway' }),
    // SUPPORTING PROP 2: Crooked Ministry seal badge overlapping tower base
    p('title-seal-rim', 'base-seal', 'front', 'rect', 846, 520, 154, 154, B, { rot: -8 }),
    p('title-seal', 'base-seal', 'front', 'rect', 858, 532, 130, 130, G, { rot: -8 }),
    p('title-seal-in', 'base-seal', 'front', 'rect', 884, 558, 78, 78, R, { rot: -8 }),
    // SUPPORTING PROP 3: Tiny office clerk hat silhouette peeking off bottom-right
    p('title-window', 'tower-arch', 'front', 'rect', 1044, 464, 110, 140, G),
    p('title-arch-in', 'tower-arch', 'front', 'rect', 1058, 478, 82, 116, B),
  ]),

  // 2. CASE — Giant Spring Binder Clip biting top-right corner + Overflowing Folder
  page('case', 'giant-binder-clip', 'case-clip-body', PAPER_CASE, KO_CASE, [
    // Bold behind folder fan spilling off top-right & bottom-left
    p('case-fan-r', 'folder-fan', 'behind', 'poly', 860, 0, 440, 420, R, { p: [940,-10, 1300,-10, 1300,340, 960,260] }),
    p('case-fan-l', 'folder-fan', 'behind', 'poly', -10, 320, 160, 420, G, { p: [-10,360, 140,320, 110,730, -10,730] }),
    // MAIN PROP (front upper-right + behind underlap, >= 180 px): oversized metallic spring binder clip!
    p('case-clip-wire1', 'binder-clip', 'front', 'poly', 1110, -16, 130, 110, M, { p: [1110,-16, 1134,-16, 1190,82, 1166,82], motion: 'sway' }),
    p('case-clip-wire2', 'binder-clip', 'front', 'poly', 1200, -16, 90, 110, M, { p: [1258,-16, 1284,-16, 1228,82, 1204,82], motion: 'sway' }),
    p('case-clip-body', 'binder-clip', 'front', 'slab', 1068, 62, 198, 104, B, { rot: -5 }),
    p('case-clip-hi', 'binder-clip', 'front', 'rect', 1084, 78, 164, 18, D, { rot: -5 }),
    p('case-clip-red', 'binder-clip', 'front', 'rect', 1086, 114, 160, 26, R, { rot: -5 }),
    // SUPPORTING PROP 1: Oversized cream URGENT tag tucked under the clip edge
    p('case-tag', 'urgent-tag', 'behind', 'rect', 980, 120, 180, 86, C, { rot: 6 }),
    // SUPPORTING PROP 2: Crooked coffee ring peeking behind left edge of paper
    p('case-ring', 'coffee-ring', 'behind', 'oval', 40, 230, 130, 130, BR),
    p('case-ring-in', 'coffee-ring', 'behind', 'oval', 40, 230, 98, 98, D),
    // SUPPORTING PROP 3: Heat curl corner (only when Heat >= 65) + low-Order tilt tab
    p('case-heat', 'heat-curl', 'front', 'poly', 0, 0, 32, 32, R, { minHeat: 65, p: [0,0, 32,0, 0,32] }),
  ]),

  // 3. CALL — Giant Rotary Desk Telephone running off right edge
  page('call', 'giant-desk-phone', 'call-base', PAPER_CASE, KO_CALL, [
    // Bold signal wedge behind top edge
    p('call-wave', 'signal-wedge', 'behind', 'poly', 0, 0, 1280, 180, R, { p: [0,-10, 1290,-10, 1290,150, 0,58] }),
    // MAIN PROP (front upper-right, ~220 px wide!): boxy red Ministry telephone
    p('call-base-sh', 'desk-phone', 'front', 'slab', 1072, 116, 224, 184, B, { rot: 4 }),
    p('call-base', 'desk-phone', 'front', 'slab', 1064, 108, 226, 182, R, { rot: 4 }),
    p('call-dial-rim', 'desk-phone', 'front', 'oval', 1178, 212, 122, 122, B),
    p('call-dial', 'desk-phone', 'front', 'oval', 1178, 212, 98, 98, C),
    p('call-hole1', 'desk-phone', 'front', 'oval', 1178, 174, 18, 18, B),
    p('call-hole2', 'desk-phone', 'front', 'oval', 1212, 200, 18, 18, B),
    p('call-hole3', 'desk-phone', 'front', 'oval', 1144, 200, 18, 18, B),
    p('call-hole4', 'desk-phone', 'front', 'oval', 1178, 248, 18, 18, R),
    // SUPPORTING PROP 1: Rattling chunky handset jumping above base
    p('call-handset-b', 'phone-handset', 'front', 'slab', 1058, 36, 228, 56, B, { rot: -4, motion: 'bob' }),
    p('call-handset', 'phone-handset', 'front', 'slab', 1068, 44, 208, 38, G, { rot: -4, motion: 'bob' }),
    // SUPPORTING PROP 2: Thick black coiled cord plunging downward behind stat wheel
    p('call-cord', 'phone-cord', 'behind', 'poly', 1020, 220, 270, 220, B, { p: [1080,220, 1110,220, 1050,380, 1020,380] }),
    // SUPPORTING PROP 3: Gold "LINE OPEN" pennant tucked behind bottom-left of paper
    p('call-tab', 'line-tab', 'behind', 'rect', -12, 460, 120, 140, G, { rot: -5 }),
  ]),

  // 4. STAMP — Giant Heavy Rubber Stamper slamming into an Ink Pad top-right
  page('stamp', 'giant-stamper-burst', 'stamp-foot', PAPER_CASE, KO_STAMP, [
    // Bold explosive red burst behind right edge
    p('stamp-burst', 'ink-burst', 'behind', 'poly', 860, -10, 440, 480, R, { p: [900,-10, 1300,-10, 1300,470, 1000,320, 920,160] }),
    // MAIN PROP (front top-right, 210 px wide x 136 px tall!): massive wooden-handle stamper!
    p('stamp-pad', 'ink-pad', 'front', 'rect', 1068, 106, 206, 36, B),
    p('stamp-ink', 'ink-pad', 'front', 'rect', 1078, 112, 186, 20, R),
    p('stamp-foot', 'rubber-stamp', 'front', 'slab', 1074, 70, 194, 42, B, { rot: -3, motion: 'bob' }),
    p('stamp-foot-r', 'rubber-stamp', 'front', 'rect', 1086, 82, 170, 18, G, { rot: -3, motion: 'bob' }),
    p('stamp-stem', 'rubber-stamp', 'front', 'rect', 1144, 18, 52, 58, B, { motion: 'bob' }),
    p('stamp-knob', 'rubber-stamp', 'front', 'oval', 1170, 14, 102, 56, R, { motion: 'bob' }),
    // SUPPORTING PROP 1: Bold crimson ink smear jutting behind the paper top-right
    p('stamp-smear', 'ink-smear', 'behind', 'oval', 1050, 120, 260, 110, R),
    // SUPPORTING PROP 2: Stacked gold confetti slabs tumbling down left side behind paper
    p('stamp-c1', 'stamp-confetti', 'behind', 'slab', -12, 80, 110, 90, G, { rot: 14 }),
    p('stamp-c2', 'stamp-confetti', 'behind', 'slab', -10, 520, 130, 120, T, { rot: -12 }),
  ]),

  // 5. DAY-REPORT — Giant Spiral Ledger Spine & Oversized Yellow Pencil
  page('day-report', 'giant-pencil-ledger', 'dr-pencil', PAPER_CASE, KO_STAMP, [
    // Tall dark ledger spine along left edge under paper
    p('dr-spine', 'ledger-spine', 'behind', 'rect', -10, -10, 96, 740, B),
    p('dr-ring1', 'binder-ring', 'behind', 'oval', 36, 120, 68, 36, G),
    p('dr-ring2', 'binder-ring', 'behind', 'oval', 36, 300, 68, 36, G),
    p('dr-ring3', 'binder-ring', 'behind', 'oval', 36, 480, 68, 36, G),
    // MAIN PROP (front top-right, 224 px wide!): giant diagonal yellow Ministry pencil!
    p('dr-pencil', 'giant-pencil', 'front', 'rect', 1094, 48, 210, 46, B, { rot: -8 }),
    p('dr-pencil-body', 'giant-pencil', 'front', 'rect', 1102, 56, 154, 30, G, { rot: -8 }),
    p('dr-pencil-ferrule', 'giant-pencil', 'front', 'rect', 1256, 56, 22, 30, M, { rot: -8 }),
    p('dr-pencil-eraser', 'giant-pencil', 'front', 'rect', 1278, 56, 26, 30, R, { rot: -8 }),
    p('dr-pencil-tip', 'giant-pencil', 'front', 'poly', 1056, 48, 44, 46, C, { p: [1096,56, 1096,86, 1058,72], rot: -8 }),
    // SUPPORTING PROP 1: Bold gold header strip bleeding behind right top
    p('dr-stripe', 'ledger-trim', 'behind', 'rect', 1020, -10, 270, 170, G),
    // SUPPORTING PROP 2: Crooked stamped slip tucked under bottom-right behind portrait
    p('dr-slip', 'day-slip', 'behind', 'slab', 1010, 560, 150, 160, T, { rot: -5 }),
  ]),

  // 6. JOURNAL — Giant Bookmark Ribbon & Oversized Brass Key
  page('journal', 'giant-ribbon-key', 'jr-ribbon', PAPER_CASE, KO_STAMP, [
    // Deep teal cloth backing running off right edge
    p('jr-cloth', 'cloth-cover', 'behind', 'rect', 990, -10, 300, 740, DT),
    // MAIN PROP (front top-right, 210 px wide x 110 px tall!): oversized brass key laying across top margin
    p('jr-key-bow', 'brass-key', 'front', 'oval', 1220, 74, 88, 88, B),
    p('jr-key-bow-in', 'brass-key', 'front', 'oval', 1220, 74, 62, 62, G),
    p('jr-key-hole', 'brass-key', 'front', 'oval', 1220, 74, 24, 24, DT),
    p('jr-key-shaft', 'brass-key', 'front', 'rect', 1060, 62, 134, 24, G),
    p('jr-key-tooth1', 'brass-key', 'front', 'rect', 1072, 84, 20, 34, G),
    p('jr-key-tooth2', 'brass-key', 'front', 'rect', 1108, 84, 20, 26, G),
    // SUPPORTING PROP 1: Wide red notched bookmark ribbon running down from top edge behind wheel
    p('jr-ribbon', 'bookmark-ribbon', 'behind', 'poly', 1060, -10, 90, 240, R, { p: [1060,-10, 1146,-10, 1146,200, 1103,164, 1060,200], motion: 'sway' }),
    // SUPPORTING PROP 2: Index tabs stacked neatly along left edge behind paper
    p('jr-tab1', 'index-tab', 'behind', 'rect', -8, 120, 92, 64, R),
    p('jr-tab2', 'index-tab', 'behind', 'rect', -8, 204, 92, 64, G),
    p('jr-tab3', 'index-tab', 'behind', 'rect', -8, 288, 92, 64, T),
  ]),

  // 7. WHEEL (NEW 24th page!) — Giant Brass Survey Caliper & Compass Arc behind the full sheet
  page('wheel', 'giant-brass-caliper', 'wh-arc', PAPER_WHEEL, KO_WHEEL, [
    // MAIN PROP (behind full wheel sheet, sweeping off BOTH edges!): huge notched gold compass/caliper ring
    p('wh-arc', 'brass-caliper', 'behind', 'poly', -30, -30, 520, 520, G, { p: gearPoly(80, 120, 290, 238, 12, 10) }),
    p('wh-arc-in', 'brass-caliper', 'behind', 'oval', 80, 120, 360, 360, B),
    p('wh-arm-r', 'brass-caliper', 'behind', 'poly', 940, 340, 380, 400, R, { p: [1180,320, 1320,260, 1320,760, 1020,740] }),
    p('wh-arm-g', 'brass-caliper', 'behind', 'rect', 1236, 40, 54, 620, G),
    // SUPPORTING PROP 1: Crisp black mounting brackets on left/right thin outer margins
    p('wh-br-tl', 'dial-bracket', 'front', 'rect', 0, 80, 34, 96, B),
    p('wh-br-tr', 'dial-bracket', 'front', 'rect', 1246, 540, 34, 96, R),
    p('wh-br-bot', 'dial-bracket', 'front', 'rect', 540, 692, 200, 28, G),
  ]),

  // 8. SETTINGS — Giant 8-tooth Gold Gear Cog & Spanner Wrench bleeding off right edge
  page('settings', 'giant-gear-wrench', 'se-cog', PAPER_OTHER, KO_OTHER, [
    p('se-bg', 'draft-band', 'behind', 'rect', 1120, -10, 170, 740, DT),
    // MAIN PROP (behind + front overlap, 280 px!): huge toothed gear cog bleeding off right edge
    p('se-cog', 'giant-cog', 'behind', 'poly', 1020, 80, 320, 320, G, { p: gearPoly(1210, 260, 185, 138, 8, 12), motion: 'tick' }),
    p('se-cog-in', 'giant-cog', 'behind', 'oval', 1210, 260, 160, 160, B),
    // SUPPORTING PROP 1: Heavy black spanner wrench overlapping right margin
    p('se-wrench', 'spanner', 'front', 'slab', 1164, 340, 54, 240, B, { rot: 12 }),
    p('se-wrench-hi', 'spanner', 'front', 'rect', 1178, 360, 24, 180, M, { rot: 12 }),
    // SUPPORTING PROP 2: Drafting ruler strip running down left margin
    p('se-ruler', 'ruler', 'front', 'rect', 12, 80, 68, 340, G),
    p('se-rk1', 'ruler', 'front', 'rect', 12, 130, 34, 10, B),
    p('se-rk2', 'ruler', 'front', 'rect', 12, 200, 48, 10, B),
    p('se-rk3', 'ruler', 'front', 'rect', 12, 270, 34, 10, B),
    p('se-rk4', 'ruler', 'front', 'rect', 12, 340, 48, 10, B),
  ]),

  // 9. CONTROLS — Giant Directional Cross & Red Button Slab tilted off left edge
  page('controls', 'giant-control-pad', 'ct-pad', PAPER_OTHER, KO_OTHER, [
    // MAIN PROP (behind + front left margin, 260 px tall!): massive tilted game controller slab
    p('ct-pad', 'control-pad', 'behind', 'slab', -40, 90, 220, 340, B, { rot: -8 }),
    p('ct-face', 'control-pad', 'behind', 'slab', -22, 114, 184, 290, C, { rot: -8 }),
    p('ct-dpad-v', 'dpad-cross', 'front', 'rect', 42, 130, 38, 128, B),
    p('ct-dpad-h', 'dpad-cross', 'front', 'rect', -2, 174, 124, 38, B),
    // SUPPORTING PROP 1: Oversized shiny red action button right below cross
    p('ct-btn-rim', 'action-btn', 'front', 'oval', 60, 336, 98, 98, B),
    p('ct-btn', 'action-btn', 'front', 'oval', 60, 336, 76, 76, R, { motion: 'bob' }),
    // SUPPORTING PROP 2: Thick sweeping power cord looping off bottom-right behind paper
    p('ct-cord', 'pad-cord', 'behind', 'poly', 1100, 120, 200, 480, R, { p: [1120,120, 1290,180, 1290,620, 1160,560] }),
  ]),

  // 10. PAUSE — Giant Steaming Coffee Mug & Stacked Biscuits on right edge
  page('pause', 'giant-mug-biscuits', 'pa-mug', PAPER_OTHER, KO_OTHER, [
    // Bold dark saucer shadow behind right margin
    p('pa-saucer', 'coffee-mug', 'behind', 'oval', 1200, 380, 260, 260, BR),
    // MAIN PROP (front right margin, 210 px tall!): steaming teal mug + handle
    p('pa-handle', 'coffee-mug', 'front', 'oval', 1176, 290, 44, 86, B),
    p('pa-mug', 'coffee-mug', 'front', 'rect', 1170, 210, 126, 172, T),
    p('pa-mug-rim', 'coffee-mug', 'front', 'oval', 1233, 212, 126, 44, B),
    p('pa-mug-brew', 'coffee-mug', 'front', 'oval', 1233, 212, 98, 30, BR),
    // SUPPORTING PROP 1: Big curling cream steam puffs rising off top-right
    p('pa-st1', 'mug-steam', 'front', 'oval', 1210, 130, 54, 72, C, { motion: 'bob' }),
    p('pa-st2', 'mug-steam', 'front', 'oval', 1246, 62, 46, 56, C, { motion: 'drift' }),
    // SUPPORTING PROP 2: Two fat stacked gold biscuits sitting against the mug base
    p('pa-b1', 'biscuit-stack', 'front', 'slab', 1158, 404, 120, 42, G, { rot: -4 }),
    p('pa-b2', 'biscuit-stack', 'front', 'slab', 1164, 442, 122, 42, CR, { rot: 3 }),
    // SUPPORTING PROP 3: Crooked coaster tab peeking off left margin
    p('pa-left', 'tea-coaster', 'behind', 'rect', -20, 140, 180, 220, G, { rot: -6 }),
  ]),

  // 11. CONFIRM — Giant Diagonal Striped Caution Barrier Arm
  page('confirm', 'giant-barrier-gate', 'cf-arm', PAPER_OTHER, KO_OTHER, [
    // Bold top & bottom crimson alert strips under paper
    p('cf-top', 'alert-band', 'behind', 'rect', 0, -4, 1280, 48, R),
    p('cf-bot', 'alert-band', 'behind', 'rect', 0, 676, 1280, 48, R),
    // MAIN PROP (behind + front left margin, 320 px!): giant barrier post & striped arm
    p('cf-post', 'barrier-post', 'front', 'rect', 22, 120, 74, 340, B),
    p('cf-arm', 'barrier-arm', 'behind', 'slab', -20, 140, 260, 74, G, { rot: -16, motion: 'sway' }),
    p('cf-str1', 'barrier-arm', 'front', 'slab', 6, 148, 42, 58, R, { rot: -16, motion: 'sway' }),
    p('cf-str2', 'barrier-arm', 'front', 'slab', 66, 134, 42, 58, R, { rot: -16, motion: 'sway' }),
    // SUPPORTING PROP 1: Oversized gold warning light cap on top of post
    p('cf-lamp-b', 'alert-lamp', 'front', 'oval', 59, 98, 78, 78, B),
    p('cf-lamp', 'alert-lamp', 'front', 'oval', 59, 98, 56, 56, R, { motion: 'bob' }),
    // SUPPORTING PROP 2: Giant warning triangle tucked behind right side
    p('cf-tri', 'warn-tri', 'behind', 'poly', 1080, 180, 230, 260, G, { p: [1200,140, 1310,410, 1090,410] }),
  ]),

  // 12. CONFIDENTIAL — Giant Brass Padlock & Diagonal Black Redaction Bars
  page('confidential', 'giant-redacted-lock', 'cn-body', PAPER_OTHER, KO_OTHER, [
    // Sweeping black & red redaction slashes behind right edge
    p('cn-bar1', 'redaction', 'behind', 'poly', 1000, -10, 300, 740, B, { p: [1080,-10, 1220,-10, 1080,730, 940,730] }),
    p('cn-bar2', 'redaction', 'behind', 'poly', 1120, -10, 200, 740, R, { p: [1220,-10, 1310,-10, 1180,730, 1080,730] }),
    // MAIN PROP (front right edge, 210 px tall!): oversized heavy brass padlock
    p('cn-shackle', 'giant-padlock', 'front', 'poly', 1170, 140, 120, 130, B, { p: [1174,250, 1174,174, 1204,136, 1252,136, 1280,174, 1280,250, 1258,250, 1258,184, 1240,162, 1216,162, 1198,184, 1198,250] }),
    p('cn-body', 'giant-padlock', 'front', 'rect', 1156, 244, 138, 168, B),
    p('cn-gold', 'giant-padlock', 'front', 'rect', 1168, 256, 114, 144, G),
    p('cn-hole', 'giant-padlock', 'front', 'oval', 1225, 314, 34, 34, B),
    p('cn-slot', 'giant-padlock', 'front', 'rect', 1216, 326, 18, 42, B),
    // SUPPORTING PROP 1: Bold red wax seal tucked against bottom of lock
    p('cn-wax', 'wax-seal', 'front', 'oval', 1200, 446, 86, 86, R, { motion: 'bob' }),
    p('cn-wax-in', 'wax-seal', 'front', 'oval', 1200, 446, 54, 54, B),
  ]),

  // 13. NOTE — Giant Tilted Yellow Sticky Note & Oversized Metallic Paperclip
  page('note', 'giant-sticky-clip', 'nt-note', PAPER_OTHER, KO_OTHER, [
    // MAIN PROP (behind + right edge, 260 px!): huge tilted yellow sticky note sticking out right
    p('nt-note', 'sticky-note', 'behind', 'slab', 1020, 110, 290, 320, G, { rot: 6 }),
    p('nt-curl', 'sticky-note', 'behind', 'poly', 1120, 360, 190, 80, CR, { p: [1130,360, 1310,360, 1270,440] }),
    // SUPPORTING PROP 1: Oversized metallic paperclip clamping top-right of note
    p('nt-clip-b', 'giant-clip', 'front', 'rect', 1178, 86, 48, 168, B, { rot: -10 }),
    p('nt-clip-m', 'giant-clip', 'front', 'rect', 1188, 96, 28, 148, M, { rot: -10 }),
    p('nt-clip-cut', 'giant-clip', 'front', 'rect', 1196, 114, 12, 112, G, { rot: -10 }),
    // SUPPORTING PROP 2: Chunky red pushpin holding top-left margin
    p('nt-pin-b', 'pushpin', 'front', 'oval', 64, 118, 66, 66, B),
    p('nt-pin', 'pushpin', 'front', 'oval', 64, 118, 48, 48, R, { motion: 'bob' }),
    p('nt-pin-hi', 'pushpin', 'front', 'oval', 54, 108, 16, 16, C),
  ]),

  // 14. CARBONS — Giant Fanned Teal Duplicate Sheets & Black Ink Roller
  page('carbons', 'giant-carbon-roller', 'cb-sheet', PAPER_OTHER, KO_OTHER, [
    // MAIN PROP (behind right edge, 300 px!): fanned teal & black carbon sheets
    p('cb-sheet-b', 'carbon-stack', 'behind', 'slab', 1040, 60, 260, 440, B, { rot: 5 }),
    p('cb-sheet', 'carbon-stack', 'behind', 'slab', 1020, 82, 268, 420, T, { rot: 3 }),
    // SUPPORTING PROP 1: Heavy black ink brayer roller resting on right margin
    p('cb-handle', 'ink-roller', 'front', 'rect', 1198, 360, 26, 148, R),
    p('cb-roll-b', 'ink-roller', 'front', 'rect', 1156, 252, 118, 86, B, { motion: 'bob' }),
    p('cb-roll-hi', 'ink-roller', 'front', 'rect', 1168, 268, 94, 18, M, { motion: 'bob' }),
    // SUPPORTING PROP 2: Offset teal smear stripe on left margin
    p('cb-left', 'carbon-smear', 'behind', 'rect', -10, 180, 160, 260, T, { rot: -4 }),
  ]),

  // 15. HONOURS — Giant Gold Ministry Medal & Sweeping Red/Teal Sash
  page('honours', 'giant-medal-sash', 'hn-med', PAPER_OTHER, KO_OTHER, [
    // Sweeping wide diagonal sash behind top-left
    p('hn-sash-r', 'award-sash', 'behind', 'poly', -10, -10, 220, 520, R, { p: [-10,-10, 190,-10, 120,480, -10,480] }),
    p('hn-sash-t', 'award-sash', 'behind', 'poly', 60, -10, 120, 520, T, { p: [70,-10, 130,-10, 76,480, 16,480] }),
    // MAIN PROP (front upper-left, 180 px!): huge scalloped brass medallion!
    p('hn-med', 'giant-medal', 'behind', 'poly', -14, 160, 170, 200, B, { p: gearPoly(64, 286, 82, 64, 10, 0), motion: 'sway' }),
    p('hn-med-g', 'giant-medal', 'behind', 'oval', 64, 286, 124, 124, G, { motion: 'sway' }),
    p('hn-med-r', 'giant-medal', 'behind', 'rect', 42, 264, 44, 44, R, { motion: 'sway' }),
    // SUPPORTING PROP 1: Bold gold star burst peeking right behind paper
    p('hn-star', 'gold-burst', 'behind', 'poly', 1080, 80, 220, 340, G, { p: gearPoly(1210, 240, 160, 96, 7, 15) }),
  ]),

  // 16. CREDITS — Giant Fountain Pen & Dripping Crimson Wax Seal
  page('credits', 'giant-fountain-pen', 'cr-pen', PAPER_OTHER, KO_OTHER, [
    // Formal double-trimmed frame behind paper
    p('cr-trim-l', 'formal-trim', 'behind', 'rect', 0, -10, 58, 740, R),
    p('cr-trim-r', 'formal-trim', 'behind', 'rect', 1222, -10, 68, 740, DT),
    // MAIN PROP (front right margin, 300 px tall!): oversized angled fountain pen
    p('cr-pen', 'fountain-pen', 'front', 'slab', 1184, 70, 54, 260, B, { rot: 6 }),
    p('cr-pen-band', 'fountain-pen', 'front', 'rect', 1182, 236, 58, 24, G, { rot: 6 }),
    p('cr-nib', 'fountain-pen', 'front', 'poly', 1180, 326, 60, 96, G, { p: [1182,326, 1238,326, 1206,418], rot: 6 }),
    // SUPPORTING PROP 1: Dripping crimson wax seal resting directly below nib
    p('cr-wax', 'wax-blob', 'front', 'oval', 1210, 496, 108, 108, R),
    p('cr-wax-in', 'wax-blob', 'front', 'oval', 1210, 496, 68, 68, G),
    p('cr-wax-sq', 'wax-blob', 'front', 'rect', 1196, 482, 28, 28, R),
  ]),

  // 17. MORNING — Giant Screaming Red Kettle & Steam Cloud
  page('morning', 'giant-tea-kettle', 'mr-body', PAPER_OTHER, KO_OTHER, [
    // Warm sunrise diagonal wedge behind top edge
    p('mr-sun', 'sunrise-wedge', 'behind', 'poly', 0, -10, 1280, 170, G, { p: [-10,-10, 1290,-10, 1290,156, -10,64] }),
    // MAIN PROP (front right edge, 210 px!): oversized screaming red kettle!
    p('mr-handle', 'tea-kettle', 'front', 'poly', 1168, 168, 92, 92, B, { p: [1168,248, 1178,176, 1244,176, 1252,248, 1232,248, 1228,198, 1194,198, 1190,248] }),
    p('mr-body', 'tea-kettle', 'front', 'oval', 1232, 310, 158, 142, B),
    p('mr-body-r', 'tea-kettle', 'front', 'oval', 1232, 310, 132, 118, R),
    p('mr-spout', 'tea-kettle', 'front', 'poly', 1152, 260, 56, 74, G, { p: [1154,258, 1196,286, 1188,324, 1152,296] }),
    // SUPPORTING PROP 1: Bouncing lid + huge steam cloud rising above
    p('mr-lid', 'kettle-lid', 'front', 'oval', 1226, 232, 68, 28, G, { motion: 'bob' }),
    p('mr-steam1', 'kettle-steam', 'front', 'oval', 1204, 134, 62, 62, C, { motion: 'drift' }),
    p('mr-steam2', 'kettle-steam', 'front', 'oval', 1248, 72, 54, 54, C, { motion: 'drift' }),
  ]),

  // 18. TUBE-START — Giant Brass Pneumatic Pipe Elbow & Launching Canister
  page('tube-start', 'giant-brass-pipe', 'ts-pipe', PAPER_OTHER, KO_OTHER, [
    // MAIN PROP (behind + right edge, 440 px tall!): massive brass pipe running top-to-bottom right
    p('ts-pipe-b', 'brass-pipe', 'behind', 'rect', 1144, -10, 148, 740, B),
    p('ts-pipe', 'brass-pipe', 'behind', 'rect', 1156, -10, 130, 740, G),
    p('ts-flange1', 'brass-pipe', 'front', 'rect', 1150, 180, 134, 34, B),
    p('ts-flange2', 'brass-pipe', 'front', 'rect', 1150, 440, 134, 34, B),
    // SUPPORTING PROP 1: Red canister shooting upward inside/beside flange
    p('ts-cap', 'tube-canister', 'front', 'slab', 1170, 250, 94, 144, R, { motion: 'bob' }),
    p('ts-cap-lbl', 'tube-canister', 'front', 'rect', 1184, 290, 66, 48, C, { motion: 'bob' }),
    // SUPPORTING PROP 2: Teal directional arrow wedge peeking off left
    p('ts-left', 'pipe-arrow', 'behind', 'poly', -10, 180, 170, 200, T, { p: [-10,200, 150,280, -10,360] }),
  ]),

  // 19. TUBE-RESULT — Giant Stacked Canister Trio spilling down left margin
  page('tube-result', 'giant-canister-pile', 'tr-tray', PAPER_OTHER, KO_OTHER, [
    // Bold teal delivery tray behind left side
    p('tr-tray', 'delivery-tray', 'behind', 'poly', -10, 80, 190, 440, T, { p: [-10,80, 170,120, 150,520, -10,520] }),
    // MAIN PROP (front left margin, 180 px+ stack!): three chunky canisters piled crookedly
    p('tr-c1', 'canister-stack', 'front', 'slab', 8, 120, 118, 86, G, { rot: -10 }),
    p('tr-c2', 'canister-stack', 'front', 'slab', 10, 224, 118, 86, R, { rot: 8 }),
    p('tr-c3', 'canister-stack', 'front', 'slab', 6, 328, 118, 86, B, { rot: -6 }),
    // SUPPORTING PROP 1: Bold cream band labels on canisters
    p('tr-l1', 'canister-lbl', 'front', 'rect', 36, 148, 62, 26, C, { rot: -10 }),
    p('tr-l2', 'canister-lbl', 'front', 'rect', 42, 252, 62, 26, C, { rot: 8 }),
    // SUPPORTING PROP 2: Giant gold OK stamp wedge behind right margin
    p('tr-ok', 'ok-wedge', 'behind', 'poly', 1080, 120, 220, 280, G, { p: [1100,260, 1180,360, 1300,120, 1260,90, 1180,280, 1140,220] }),
  ]),

  // 20. AIR-START — Giant Broadcast Microphone on Boom Arm + Jagged Waves
  page('air-start', 'giant-broadcast-mic', 'as-mic', PAPER_OTHER, KO_OTHER, [
    // Bold crimson broadcast wedges radiating behind right edge
    p('as-w1', 'signal-waves', 'behind', 'poly', 980, 40, 320, 220, R, { p: [1040,180, 1300,30, 1300,160] }),
    p('as-w2', 'signal-waves', 'behind', 'poly', 980, 260, 320, 220, G, { p: [1040,260, 1300,340, 1300,460] }),
    // MAIN PROP (front right margin, 220 px tall!): retro boxy microphone head!
    p('as-mic', 'broadcast-mic', 'front', 'oval', 1218, 220, 118, 168, B, { motion: 'bob' }),
    p('as-mic-in', 'broadcast-mic', 'front', 'oval', 1218, 220, 90, 136, C, { motion: 'bob' }),
    p('as-gr1', 'broadcast-mic', 'front', 'rect', 1178, 190, 80, 12, B, { motion: 'bob' }),
    p('as-gr2', 'broadcast-mic', 'front', 'rect', 1178, 224, 80, 12, B, { motion: 'bob' }),
    p('as-gr3', 'broadcast-mic', 'front', 'rect', 1178, 258, 80, 12, B, { motion: 'bob' }),
    // SUPPORTING PROP 1: Heavy black boom arm plunging down to bottom-right
    p('as-arm', 'mic-boom', 'front', 'rect', 1204, 304, 28, 280, B),
    p('as-onair', 'on-air-tag', 'front', 'rect', 1158, 52, 116, 48, R, { motion: 'tick' }),
  ]),

  // 21. AIR-RESULT — Giant Open Censor Scissors & Snipped Ribbon
  page('air-result', 'giant-censor-scissors', 'ar-blade1', PAPER_OTHER, KO_OTHER, [
    // Bold black tape band running along bottom behind paper
    p('ar-band', 'tape-band', 'behind', 'rect', 0, 620, 1280, 110, B),
    // MAIN PROP (front right margin, 260 px!): giant open red-handled censor scissors
    p('ar-blade1', 'censor-scissors', 'front', 'poly', 1150, 80, 140, 260, M, { p: [1174,80, 1214,80, 1260,330, 1220,330], motion: 'sway' }),
    p('ar-blade2', 'censor-scissors', 'front', 'poly', 1150, 80, 140, 260, B, { p: [1258,86, 1286,96, 1204,330, 1170,320], motion: 'sway' }),
    p('ar-pivot', 'censor-scissors', 'front', 'oval', 1218, 210, 26, 26, G),
    p('ar-ring1', 'censor-scissors', 'front', 'oval', 1192, 354, 68, 86, R),
    p('ar-ring1-in', 'censor-scissors', 'front', 'oval', 1192, 354, 36, 52, D),
    p('ar-ring2', 'censor-scissors', 'front', 'oval', 1252, 366, 68, 86, R),
    // SUPPORTING PROP 1: Snipped cream speech ribbon curling off top-right
    p('ar-rib', 'snipped-ribbon', 'behind', 'slab', 1020, 120, 240, 64, C, { rot: -14 }),
  ]),

  // 22. WINDOW-START — Giant Red Queue-Ticket Dispenser curling ticket off left
  page('window-start', 'giant-ticket-dispenser', 'ws-disp', PAPER_OTHER, KO_OTHER, [
    // Iron grille bars running behind right edge
    p('ws-b1', 'iron-grille', 'behind', 'rect', 1196, -10, 24, 740, B),
    p('ws-b2', 'iron-grille', 'behind', 'rect', 1244, -10, 24, 740, B),
    // MAIN PROP (front left margin, 220 px tall!): oversized crimson ticket dispenser
    p('ws-disp', 'ticket-dispenser', 'front', 'oval', 60, 160, 126, 156, B),
    p('ws-disp-r', 'ticket-dispenser', 'front', 'oval', 60, 160, 108, 134, R),
    p('ws-slot', 'ticket-dispenser', 'front', 'rect', 18, 218, 84, 18, B),
    // SUPPORTING PROP 1: Long curling cream queue ticket tongue hanging down
    p('ws-tkt', 'queue-ticket', 'front', 'slab', 22, 232, 76, 172, C, { rot: -4, motion: 'bob' }),
    p('ws-tkt-ln', 'queue-ticket', 'front', 'rect', 34, 274, 52, 16, R, { rot: -4, motion: 'bob' }),
    p('ws-tkt-l2', 'queue-ticket', 'front', 'rect', 34, 314, 42, 12, B, { rot: -4, motion: 'bob' }),
  ]),

  // 23. WINDOW-RESULT — Giant Toppling Stack of Red "NO" Refusal Blocks
  page('window-result', 'giant-no-blocks', 'wr-b1', PAPER_OTHER, KO_OTHER, [
    // Dark counter edge behind bottom
    p('wr-counter', 'counter-edge', 'behind', 'rect', 0, 628, 1280, 102, D),
    // MAIN PROP (front right margin, 320 px tall stack!): toppling tower of crimson NO blocks
    p('wr-b1', 'no-stack', 'front', 'slab', 1152, 100, 156, 86, R, { rot: -12, motion: 'sway' }),
    p('wr-b2', 'no-stack', 'front', 'slab', 1156, 204, 126, 86, B, { rot: 10 }),
    p('wr-b3', 'no-stack', 'front', 'slab', 1152, 308, 126, 86, R, { rot: -7 }),
    p('wr-b4', 'no-stack', 'front', 'slab', 1158, 412, 126, 86, G, { rot: 6 }),
    // SUPPORTING PROP 1: Bold X refusal slashes inside blocks
    p('wr-x1', 'no-stack', 'front', 'rect', 1184, 134, 62, 14, C, { rot: -12, motion: 'sway' }),
    p('wr-x2', 'no-stack', 'front', 'rect', 1188, 238, 62, 14, R, { rot: 10 }),
    p('wr-x3', 'no-stack', 'front', 'rect', 1184, 342, 62, 14, C, { rot: -7 }),
  ]),

  // 24. ENDING-REPORT — Grand Ceremonial Crest Arch & Laurel Sash
  page('ending-report', 'grand-ministry-crest', 'en-arch-l', PAPER_OTHER, KO_OTHER, [
    // Sweeping gold & crimson top/bottom banners behind paper
    p('en-top', 'finale-banner', 'behind', 'poly', -10, -10, 1300, 120, G, { p: [-10,-10, 1290,-10, 1290,118, -10,54] }),
    p('en-bot', 'finale-banner', 'behind', 'poly', -10, 610, 1300, 120, R, { p: [-10,640, 1290,584, 1290,730, -10,730] }),
    // MAIN PROP (front left & right flanking towers, 340 px tall!): stepped ceremonial brass crest pillars
    p('en-arch-l', 'crest-pillar', 'front', 'rect', 14, 110, 74, 360, B),
    p('en-arch-lg', 'crest-pillar', 'front', 'rect', 24, 124, 54, 332, G),
    p('en-arch-r', 'crest-pillar', 'front', 'rect', 1192, 110, 74, 360, B),
    p('en-arch-rg', 'crest-pillar', 'front', 'rect', 1202, 124, 54, 332, R),
    // SUPPORTING PROP 1: Bold crowning star rosettes atop both pillars
    p('en-star-l', 'crest-star', 'front', 'poly', 0, 50, 102, 102, R, { p: gearPoly(51, 96, 46, 30, 6, 0), motion: 'sway' }),
    p('en-star-r', 'crest-star', 'front', 'poly', 1178, 50, 102, 102, G, { p: gearPoly(1229, 96, 46, 30, 6, 30), motion: 'sway' }),
  ]),
];

const outPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
fs.writeFileSync(outPath, JSON.stringify({ pages }, null, 2) + '\n', 'utf8');
console.log(`Wrote ${pages.length} bold round-3 page scenes to ${outPath}`);
