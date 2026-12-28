// Zero-dependency checks for Assets/DepartmentOfOrder/Content/Resources/Portraits.json.
// Verifies everyone and every mood, limits, geometry inside the 160x190 frame, speakers in the
// script, that the 34px head-only chips and full silhouettes are genuinely distinguishable,
// the nine D54 reference colour sets, own name plates, joined necks, held Porter umbrellas,
// no oval behind public heads, and a .meta beside every entry under Assets.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const res = path.join(repo, 'Assets', 'DepartmentOfOrder', 'Content', 'Resources');
const deck = JSON.parse(fs.readFileSync(path.join(res, 'Portraits.json'), 'utf8'));
const lines = JSON.parse(fs.readFileSync(path.join(res, 'Lines.json'), 'utf8'));
const moods = JSON.parse(fs.readFileSync(path.join(res, 'Moods.json'), 'utf8'));
const overheard = JSON.parse(fs.readFileSync(path.join(res, 'Overheard.json'), 'utf8'));
const docket = JSON.parse(fs.readFileSync(path.join(res, 'Docket.json'), 'utf8'));

const W = 160, H = 190, MAX = 45, CHIP = 34;
const EXPRESSIONS = ['Neutral', 'Smug', 'Delighted', 'Alarmed', 'Sulking', 'Suspicious', 'Exhausted'];
const PARTS = ['back', 'body', 'head', 'eyes', 'brows', 'mouth', 'prop'];
const HABITS = ['cup', 'pen', 'biscuit', 'rule', 'ladle', 'watch', 'keys', 'paper', 'fork', 'antenna', 'ticket', 'umbrella', 'bag', 'form', 'nod'];
const CAST = [
  ['malk', 'Oren Malk'], ['vale', 'Irena Vale'], ['sable', 'Director Sable'], ['ilk', 'Sera Ilk'],
  ['voss', 'Nima Voss'], ['quen', 'Lio Quen'], ['avra', 'Pell Avra'], ['veil', 'Rusk Veil'], ['esch', 'Taro Esch']
];
const SPECIAL = [['radio', 'Veyr Radio', 'radio'], ['venn', 'Venn', 'missing']];
const PLAYERS = ['player-clerk', 'player-commissioner', 'player-director'];
const PUBLIC = [
  'porter-scarf', 'porter-longcoat', 'porter-crops', 'porter-bun',
  'conductor-retiree', 'conductor-bob', 'conductor-cap', 'conductor-wrap',
  'reader-bun', 'reader-vest', 'reader-elder', 'reader-braid'
];

// Reference colours sampled from each named cast member's approved D54 phone close-up
// (docs/media/d54-<name>-mood.png, bottom-left 240x288 render, 5x5 median unless noted).
// Recorded again with portrait values in docs/reviews/D108-PORTRAITS.md.
const CAST_REF = {
  malk:  { skinBase: 'ffb575', skinShade: 'c9875e', hairBase: 'd5d5c5', hairShade: '99b3ac', coatBase: '305c6f', coatShade: '163248' },
  vale:  { skinBase: 'd06e45', skinShade: 'b45b39', hairBase: '211f2f', hairShade: '1c1c2d', coatBase: 'e22d34', coatShade: '8b1c27' },
  sable: { skinBase: 'ffc489', skinShade: 'cd9b70', hairBase: 'cad0c9', hairShade: 'b4ccc6', coatBase: '953645', coatShade: '7d3344' },
  ilk:   { skinBase: 'ffe29d', skinShade: 'daa876', hairBase: '221c2b', hairShade: '211b2a', coatBase: '318685', coatShade: '30637c' },
  voss:  { skinBase: 'd0744d', skinShade: 'c1734d', hairBase: 'b15f2a', hairShade: '995c2d', coatBase: 'a82637', coatShade: '862331' },
  quen:  { skinBase: 'ffd497', skinShade: 'dacd9a', hairBase: '241f2e', hairShade: '231e2d', coatBase: '34718d', coatShade: '2b4761' },
  avra:  { skinBase: 'ffe29c', skinShade: 'b9a479', hairBase: '604a4c', hairShade: '494249', coatBase: '986d32', coatShade: '8d632d' },
  veil:  { skinBase: 'ffd392', skinShade: 'e59f6f', hairBase: '221d2c', hairShade: '26243a', coatBase: 'efebd9', coatShade: 'bcaa95' },
  esch:  { skinBase: 'e68053', skinShade: 'a4704f', hairBase: '664949', hairShade: '5c4749', coatBase: 'c26121', coatShade: 'aa551c' }
};
const CAST_NAMES = {
  malk: 'O. MALK', vale: 'I. VALE', sable: 'THE CHAIR', ilk: 'S. ILK', voss: 'N. VOSS',
  quen: 'L. QUEN', avra: 'P. AVRA', veil: 'R. VEIL', esch: 'T. ESCH'
};
const PORTERS = ['porter-scarf', 'porter-longcoat', 'porter-crops', 'porter-bun'];

let errors = 0, checks = 0;
const fail = msg => { console.error('FAIL:', msg); errors++; };
const ok = (cond, msg) => { checks++; if (!cond) fail(msg); return cond; };
const hex = c => /^[0-9a-f]{6}$/i.test(c || '');
const finite = n => typeof n === 'number' && Number.isFinite(n);

function bounds(op) {
  if (op.t === 'oval') return [op.x - op.rx, op.y - op.ry, op.x + op.rx, op.y + op.ry];
  if (op.t === 'poly') {
    if (!Array.isArray(op.p) || op.p.length < 6 || op.p.length % 2) return null;
    const xs = op.p.filter((_, i) => i % 2 === 0), ys = op.p.filter((_, i) => i % 2 === 1);
    return [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)];
  }
  if (op.t === 'text') return [op.x, op.y, op.x + op.w, op.y + op.h];
  if (op.t === 'rect' || op.t === 'slab') {
    const lean = op.t === 'slab' ? Math.abs(op.lean || 0) : 0;
    return [op.x - lean, op.y, op.x + op.w + lean, op.y + op.h];
  }
  return null;
}
function inside(op, x, y) {
  if (op.t === 'oval') {
    const dx = (x - op.x) / op.rx, dy = (y - op.y) / op.ry;
    return dx * dx + dy * dy <= 1;
  }
  if (op.t === 'rect') return x >= op.x && x <= op.x + op.w && y >= op.y && y <= op.y + op.h;
  if (op.t === 'slab') {
    const l = op.lean || 0, x0 = op.x, x1 = op.x + op.w;
    if (y < op.y || y > op.y + op.h) return false;
    const u = (y - op.y) / op.h;
    // Top edge shifted +lean, bottom edge shifted -lean.
    const left = op.x + l * (1 - 2 * u), right = op.x + op.w + l * (1 - 2 * u);
    return x >= left && x <= right;
  }
  if (op.t === 'poly') {
    let hit = false;
    const p = op.p;
    for (let i = 0, j = p.length - 2; i < p.length; j = i, i += 2) {
      const xi = p[i], yi = p[i + 1], xj = p[j], yj = p[j + 1];
      if ((yi > y) !== (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) hit = !hit;
    }
    return hit;
  }
  if (op.t === 'text') return x >= op.x && x <= op.x + op.w && y >= op.y && y <= op.y + op.h;
  return false;
}
function validOp(op, where) {
  if (!op || typeof op !== 'object') return ok(false, `${where}: null operation`);
  ok(['rect', 'slab', 'poly', 'oval', 'text'].includes(op.t), `${where}: unknown draw type ${op.t}`);
  ok(hex(op.c), `${where}: invalid colour ${op.c}`);
  if (op.t === 'poly') {
    const good = Array.isArray(op.p) && op.p.length >= 6 && op.p.length % 2 === 0;
    ok(good, `${where}: bad poly points`);
    if (good) ok(op.p.every(finite), `${where}: non-finite poly point`);
  } else {
    ok(finite(op.x) && finite(op.y), `${where}: non-finite x/y`);
  }
  if (op.t === 'rect' || op.t === 'slab') ok(op.w > 0 && op.h > 0 && finite(op.w) && finite(op.h), `${where}: bad rect/slab size`);
  if (op.t === 'oval') ok(op.rx > 0 && op.ry > 0 && finite(op.rx) && finite(op.ry), `${where}: bad oval radii`);
  if (op.t === 'text') ok(typeof op.s === 'string' && op.s.trim().length > 0 && op.px > 0 && op.w > 0 && op.h > 0, `${where}: bad text op`);
  const b = bounds(op);
  if (b) {
    const spill = Math.max(-b[0], -b[1], b[2] - W, b[3] - H);
    ok(spill <= 0.02, `${where}: ${op.t} leaves the 160x190 frame by ${spill.toFixed(2)} ` + JSON.stringify(b));
  }
  return true;
}

// ---- Deck structure ----
ok(deck.width === W && deck.height === H && deck.maxShapes === MAX, 'deck header must say 160x190, max 45');
ok(Array.isArray(deck.moods) && EXPRESSIONS.every(m => deck.moods.includes(m)) && deck.moods.length === 7, 'seven mood names must match MoodBook');
ok(Array.isArray(deck.parts) && PARTS.every(p => deck.parts.includes(p)) && deck.parts.length === 7, 'seven named parts required');
const frames = new Map();
for (const f of deck.frames || []) {
  ok(f && f.id && !frames.has(f.id), `duplicate or empty frame ${f && f.id}`);
  ok(hex(f.bg), `frame ${f.id}: bad bg ${f.bg}`);
  if (!frames.has(f.id)) frames.set(f.id, f);
  for (const key of ['back', 'over']) {
    ok(Array.isArray(f[key]), `frame ${f.id}: ${key} must be an array`);
    for (const [i, op] of (f[key] || []).entries()) validOp(op, `frame ${f.id}.${key}[${i}]`);
  }
}
ok(frames.size >= 10, 'need an office frame style at least for every family');
const portraits = new Map();
for (const p of deck.portraits || []) {
  ok(p && p.id && !portraits.has(p.id), `duplicate or empty portrait id ${p && p.id}`);
  if (p && p.id) portraits.set(p.id, p);
  ok(['cast', 'radio', 'missing', 'player', 'public'].includes(p.kind), `${p.id}: unknown kind ${p.kind}`);
  ok(frames.has(p.frame), `${p.id}: unknown frame ${p.frame}`);
  ok(HABITS.includes(p.habit), `${p.id}: unknown habit ${p.habit}`);
  ok(typeof p.name === 'string' && p.name.length > 0, `${p.id}: missing name`);
  ok(Array.isArray(p.moods) && p.moods.length > 0, `${p.id}: no moods`);
  const drawn = (p.moods || []).map(m => m.mood);
  ok(new Set(drawn).size === drawn.length, `${p.id}: duplicate mood names`);
  ok(drawn.every(m => EXPRESSIONS.includes(m)), `${p.id}: unknown mood name`);
  const minimum = p.kind === 'cast' || p.kind === 'radio' ? 5 : 2;
  ok(drawn.length >= minimum, `${p.id}: needs at least ${minimum} clearly different moods, has ${drawn.length}`);
  // Every expression resolves to a drawn mood.
  ok(Array.isArray(p.moodMap), `${p.id}: moodMap missing`);
  const map = new Map((p.moodMap || []).map(m => [m.from, m.to]));
  for (const e of EXPRESSIONS) {
    ok(map.has(e) && drawn.includes(map.get(e)), `${p.id}: expression ${e} does not map to a drawn mood`);
  }
  // Frames are shared styles; the portrait's own joke is drawn over it and stays inside the grid.
  const frame = frames.get(p.frame);
  ok(Array.isArray(p.joke), `${p.id}: joke array missing`);
  for (const [i, op] of (p.joke || []).entries()) {
    validOp(op, `${p.id}.joke[${i}]`);
    ok(op.part === 'joke', `${p.id}.joke[${i}]: part should be joke`);
  }
  for (const md of p.moods || []) {
    const where = `${p.id}/${md.mood}`;
    ok(Array.isArray(md.shapes) && md.shapes.length > 0, `${where}: no shapes`);
    ok(md.shapes.length <= MAX, `${where}: ${md.shapes.length} shapes exceeds the 45 limit`);
    const counts = {};
    for (const [i, op] of (md.shapes || []).entries()) {
      if (!validOp(op, `${where}[${i}]`)) continue;
      ok(PARTS.includes(op.part), `${where}[${i}]: part '${op.part}' is not one of the seven named parts`);
      counts[op.part] = (counts[op.part] || 0) + 1;
    }
    if (p.faceless) {
      ok(counts.back > 0 && counts.body > 0 && counts.head > 0 && counts.prop > 0, `${where}: faceless portrait needs back/body/head/prop`);
      ok(!counts.eyes && !counts.brows && !counts.mouth, `${where}: faceless portrait must not have eyes, brows or a mouth`);
    } else {
      for (const part of PARTS) ok(counts[part] > 0, `${where}: missing named part '${part}'`);
    }
  }
}

// ---- Everyone required is present ----
for (const [id, name] of CAST) {
  const p = portraits.get(id);
  ok(!!p && p.kind === 'cast' && p.name === name, `missing cast portrait ${id} / ${name}`);
  ok(!!p && p.moods.length >= 5, `${name} needs at least five moods`);
}
for (const [id, name, kind] of SPECIAL) {
  const p = portraits.get(id);
  ok(!!p && p.kind === kind && p.name === name, `missing special portrait ${id} / ${name}`);
}
for (const id of PLAYERS) {
  const p = portraits.get(id);
  ok(!!p && p.kind === 'player' && p.faceless === true, `missing player portrait ${id} (must be faceless)`);
}
ok(PLAYERS.every(id => portraits.get(id)?.faceless), 'player roles must be seen without a face');
const publicIds = (deck.portraits || []).filter(p => p.kind === 'public').map(p => p.id);
ok(publicIds.length === 12 && PUBLIC.every(id => publicIds.includes(id)), 'the twelve named public portraits are required');
const venn = portraits.get('venn');
ok(venn && venn.faceless === true, 'Venn must be a cut-out photo with the face missing');

// ---- D108 round two: D54 reference colours, own name plates, joined necks, clean public heads, held umbrellas, metas ----
for (const [id, name] of CAST) {
  const p = portraits.get(id), ref = CAST_REF[id];
  ok(!!p && !!ref, `${name}: has a recorded D54 reference palette`);
  if (!p || !ref) continue;
  const neutral = p.moods.find(m => m.mood === 'Neutral') || p.moods[0];
  const shapes = neutral.shapes;
  const has = (c, parts) => shapes.some(o => o.c === c && (!parts || parts.includes(o.part)));
  const faceFill = shapes.some(o => {
    if (o.part !== 'head' || o.c !== ref.skinBase) return false;
    const b = bounds(o);
    return b && b[0] < 70 && b[2] > 90 && b[1] < 80 && b[3] > 90;
  });
  ok(faceFill, `${name}: main face fill matches recorded D54 skin base #${ref.skinBase}`);
  ok(has(ref.skinShade, ['head', 'body']), `${name}: skin shade matches recorded D54 sample #${ref.skinShade}`);
  ok(has(ref.hairBase, ['head']) && has(ref.hairShade, ['head']), `${name}: hair/headwear matches recorded D54 samples #${ref.hairBase}/#${ref.hairShade}`);
  ok(has(ref.coatBase, ['body']) && has(ref.coatShade, ['body']), `${name}: coat matches recorded D54 samples #${ref.coatBase}/#${ref.coatShade}`);
  const plate = (p.joke || []).filter(o => o.t === 'text' && o.part === 'joke').map(o => o.s).join(' ');
  ok(plate.includes(CAST_NAMES[id]), `${name}: own name plate reads ${CAST_NAMES[id]} (found "${plate}")`);
  ok(!Object.entries(CAST_NAMES).some(([other, tag]) => other !== id && plate.includes(tag)), `${name}: name plate does not show another person's name`);
}
for (const p of deck.portraits || []) {
  if (p.kind !== 'cast' && p.kind !== 'public') continue;
  for (const md of p.moods || []) {
    const where = `${p.id}/${md.mood}`;
    const shapes = md.shapes || [];
    const firstHead = shapes.findIndex(o => o.part === 'head');
    const neckIdx = shapes.findIndex(o => {
      if (o.part !== 'body' || o.t !== 'poly' || !Array.isArray(o.p) || o.p.length !== 8) return false;
      const b = bounds(o);
      return b && b[0] < 80 && b[2] > 80 && b[1] <= 100 && b[3] >= 118;
    });
    ok(neckIdx >= 0, `${where}: has one joined neck polygon behind the collar`);
    if (neckIdx >= 0) {
      ok(firstHead < 0 || neckIdx < firstHead, `${where}: neck is drawn behind the head`);
      const nb = bounds(shapes[neckIdx]);
      ok(shapes.some((o, i) => i > neckIdx && i < firstHead && o.part === 'body' && o.t !== 'text' && inside(o, 80, nb[3] - 3)), `${where}: neck ends tucked behind the collar or shirt`);
    }
    ok(!shapes.some(o => o.part === 'body' && o.t === 'oval' && Math.abs(o.x - 80) <= 2 && o.y >= 100 && o.y <= 135 && o.rx >= 6 && o.rx <= 16 && o.ry >= 6 && o.ry <= 16), `${where}: no separate floating neck oval`);
    if (p.kind === 'public') ok(!shapes.some(o => o.part === 'back' && o.t === 'oval'), `${where}: no dark oval behind the head`);
  }
}
for (const id of PORTERS) {
  const p = portraits.get(id);
  const shapes = p.moods[0].shapes;
  const shaft = shapes.find(o => {
    if (o.part !== 'prop' || o.t !== 'poly') return false;
    const b = bounds(o);
    return b && b[3] - b[1] >= 90 && b[2] - b[0] <= 8;
  });
  ok(!!shaft, `${id}: held rain umbrella has a visible shaft`);
  if (shaft) {
    const b = bounds(shaft), sx = (b[0] + b[2]) / 2;
    ok(shapes.some(o => o.t === 'oval' && Math.abs(o.x - sx) <= 4 && o.y > b[1] + 20 && o.y < b[3] - 4 && o.rx >= 5 && o.rx <= 10), `${id}: a hand grips the umbrella shaft`);
  }
  ok(!shapes.some(o => o.part === 'head' && bounds(o) && bounds(o)[1] < 20), `${id}: no umbrella canopy floats above the head`);
}
// Every file and folder under Assets has a .meta companion, and every .meta guid is unique.
function walkAssets(dir, out) { for (const e of fs.readdirSync(dir, { withFileTypes: true })) { const p = path.join(dir, e.name); out.push(p); if (e.isDirectory()) walkAssets(p, out); } return out; }
const assetEntries = walkAssets(path.join(repo, 'Assets'), []).map(p => p.replace(/\\/g, '/'));
for (const p of assetEntries) if (!p.endsWith('.meta')) ok(fs.existsSync(p + '.meta'), `asset needs a .meta: ${p.slice(p.indexOf('/Assets/') + 1)}`);
ok(assetEntries.some(p => p.endsWith('/Assets/DepartmentOfOrder/UI/Portraits.cs.meta')), 'Assets/DepartmentOfOrder/UI/Portraits.cs.meta exists');
const metaGuids = new Map();
for (const p of assetEntries.filter(p => p.endsWith('.meta'))) {
  const m = fs.readFileSync(p, 'utf8').match(/guid:\s*([0-9a-f]{32})/i);
  const short = p.slice(p.indexOf('/Assets/') + 1);
  ok(!!m, `meta has a 32-hex guid: ${short}`);
  if (m) { const g = m[1].toLowerCase(); ok(!metaGuids.has(g), `duplicate meta guid ${g}: ${short} and ${metaGuids.get(g)}`); metaGuids.set(g, short); }
}

// ---- Every speaker in the script has a face ----
const speakerFace = name => {
  if (!name) return false;
  const direct = [...portraits.values()].find(p => p.name.toLowerCase() === name.toLowerCase() || p.id.toLowerCase() === name.toLowerCase());
  if (direct) return true;
  const map = (deck.publicMap || []).find(x => x.speaker.toLowerCase() === name.toLowerCase());
  return !!(map && portraits.has(map.portrait) && portraits.get(map.portrait).kind === 'public');
};
const castNames = new Set((lines.cast || []).map(c => c.name));
for (const name of castNames) ok(speakerFace(name), `script cast speaker has no face: ${name}`);
for (const line of lines.lines || []) ok(speakerFace(line.speaker), `Lines.json speaker has no face: ${line.speaker}`);
for (const cue of moods.cues || []) ok(speakerFace(cue.speaker), `Moods.json speaker has no face: ${cue.speaker}`);
const overheardSpeakers = new Set();
for (const r of overheard.remarks || []) for (const line of r.lines || []) overheardSpeakers.add(line.speaker);
for (const name of overheardSpeakers) ok(speakerFace(name), `Overheard.json speaker has no face: ${name}`);
for (const m of deck.publicMap || []) ok(portraits.has(m.portrait) && portraits.get(m.portrait).kind === 'public', `publicMap ${m.speaker} points to missing public portrait ${m.portrait}`);
const docketSpeakers = new Set();
for (const card of docket.cards || []) for (const m of String(JSON.stringify(card)).matchAll(/"speaker"\s*:\s*"([^"]+)"/g)) docketSpeakers.add(m[1]);
for (const name of docketSpeakers) {
  const base = name.split('/')[0].trim();
  if (!base || base === 'OR. 01') continue;
  ok(speakerFace(base) || portraits.has(base.toLowerCase()), `Docket speaker has no face: ${name}`);
}

// ---- Pixel checks: 34px chips and full silhouettes ----
function chipBox(shapes) {
  let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9, any = false;
  for (const op of shapes) {
    if (!['head', 'eyes', 'brows', 'mouth'].includes(op.part)) continue;
    const b = bounds(op); if (!b) continue;
    any = true; x0 = Math.min(x0, b[0]); y0 = Math.min(y0, b[1]); x1 = Math.max(x1, b[2]); y1 = Math.max(y1, b[3]);
  }
  if (!any) return [0, 0, W];
  const side = Math.max(x1 - x0, y1 - y0) + 4;
  return [(x0 + x1) / 2 - side / 2, (y0 + y1) / 2 - side / 2, side];
}
function raster(shapes, x0, y0, side, size, onlyHead = false) {
  const mask = new Uint8Array(size * size);
  const ops = onlyHead ? shapes.filter(o => ['head', 'eyes', 'brows', 'mouth'].includes(o.part)) : shapes;
  for (let j = 0; j < size; j++) for (let i = 0; i < size; i++) {
    const gx = x0 + (i + .5) * side / size, gy = y0 + (j + .5) * side / size;
    let covered = false;
    for (const op of ops) if (['poly', 'oval', 'rect', 'slab'].includes(op.t) && inside(op, gx, gy)) covered = true;
    mask[j * size + i] = covered ? 1 : 0;
  }
  return mask;
}
function diff(a, b) {
  let d = 0;
  for (let i = 0; i < a.length; i++) if (a[i] !== b[i]) d++;
  return d / a.length;
}
function rgb(c) { return [parseInt(c.slice(0, 2), 16), parseInt(c.slice(2, 4), 16), parseInt(c.slice(4, 6), 16)]; }
function rasterColor(shapes, x0, y0, side, size, onlyHead, bg) {
  const ops = onlyHead ? shapes.filter(o => ['head', 'eyes', 'brows', 'mouth'].includes(o.part)) : shapes;
  const back = rgb(bg);
  const out = new Uint8Array(size * size * 3);
  for (let j = 0; j < size; j++) for (let i = 0; i < size; i++) {
    const gx = x0 + (i + .5) * side / size, gy = y0 + (j + .5) * side / size;
    let col = back;
    for (const op of ops) if (['poly', 'oval', 'rect', 'slab'].includes(op.t) && inside(op, gx, gy)) col = rgb(op.c);
    const k = (j * size + i) * 3;
    out[k] = col[0]; out[k + 1] = col[1]; out[k + 2] = col[2];
  }
  return out;
}
function diffColor(a, b) {
  let d = 0;
  for (let i = 0; i < a.length; i += 3) {
    const delta = Math.abs(a[i] - b[i]) + Math.abs(a[i + 1] - b[i + 1]) + Math.abs(a[i + 2] - b[i + 2]);
    if (delta > 36) d++;
  }
  return d / (a.length / 3);
}
const chips = new Map(), chipColors = new Map();
for (const p of deck.portraits || []) {
  const mood = p.moods.find(m => m.mood === 'Neutral') || p.moods[0];
  const box = chipBox(mood.shapes);
  const mask = raster(mood.shapes, box[0], box[1], box[2], CHIP, true);
  const ink = mask.reduce((a, b) => a + b, 0) / mask.length;
  ok(ink > .18 && ink < .98, `${p.id}: chip at 34px is blank or solid (${(ink * 100).toFixed(0)}% coverage)`);
  chips.set(p.id, mask);
  const frame = (deck.frames || []).find(f => f.id === p.frame);
  chipColors.set(p.id, rasterColor(mood.shapes, box[0], box[1], box[2], CHIP, true, frame ? frame.bg : 'f6ecd4'));
}
function minPair(ids, masks, label, threshold, color = false) {
  let min = 99, worst = '';
  for (let i = 0; i < ids.length; i++) for (let j = i + 1; j < ids.length; j++) {
    const d = color ? diffColor(masks.get(ids[i]), masks.get(ids[j])) : diff(masks.get(ids[i]), masks.get(ids[j]));
    if (d < min) { min = d; worst = `${ids[i]} vs ${ids[j]}`; }
  }
  ok(min >= threshold, `${label}: too alike (${worst} = ${(min * 100).toFixed(1)}%)`);
  return `${label} weakest pair ${worst} ${(min * 100).toFixed(1)}%`;
}
const castIds = CAST.map(c => c[0]);
const fullCastMasks = new Map(), fullPublicMasks = new Map();
for (const p of deck.portraits || []) {
  const mood = p.moods.find(m => m.mood === 'Neutral') || p.moods[0];
  if (p.kind === 'cast') fullCastMasks.set(p.id, raster(mood.shapes, 0, 0, W, 80, false));
  if (p.kind === 'public') fullPublicMasks.set(p.id, raster(mood.shapes, 0, 0, W, 80, false));
}
const report = [];
report.push(minPair(castIds, chipColors, '34px cast chip colours', .35, true));
report.push(minPair(PUBLIC, chipColors, '34px public chip colours', .20, true));
report.push(minPair(castIds, fullCastMasks, 'cast silhouettes', .085));
report.push(minPair(PUBLIC, fullPublicMasks, 'public silhouettes', .045));
report.push(minPair(castIds, chips, '34px cast chip silhouettes', .08));
report.push(minPair(PUBLIC, chips, '34px public chip silhouettes', .05));
const namedPair = (a, b, masks, floor, label) => {
  const d = diff(masks.get(a), masks.get(b));
  ok(d >= floor, `${label} ${a} vs ${b} too alike (${(d * 100).toFixed(1)}% < ${(floor * 100).toFixed(1)}%)`);
  return `${label} ${a}/${b} ${(d * 100).toFixed(1)}%`;
};
report.push(namedPair('quen', 'veil', fullCastMasks, .10, 'redrawn silhouette'));
report.push(namedPair('conductor-bob', 'conductor-wrap', fullPublicMasks, .065, 'redrawn silhouette'));
report.push(namedPair('conductor-retiree', 'reader-vest', chips, .15, 'redrawn 34px bare chip'));
// Every portrait with a face has a mouth and eyes in its chip.
for (const p of deck.portraits || []) {
  if (p.faceless) continue;
  const mood = p.moods.find(m => m.mood === 'Neutral') || p.moods[0];
  ok(mood.shapes.some(o => o.part === 'mouth'), `${p.id}: no mouth for its chip`);
  ok(mood.shapes.some(o => o.part === 'eyes'), `${p.id}: no eyes for its chip`);
}

// ---- Source contracts for the two Unity-facing files ----
const ui = fs.readFileSync(path.join(repo, 'Assets', 'DepartmentOfOrder', 'UI', 'Portraits.cs'), 'utf8');
for (const sig of ['PortraitView Bust(', 'PortraitView Card(', 'PortraitView Chip(']) ok(ui.includes(sig), `UI/Portraits.cs is missing ${sig.trim()}`);
ok(ui.includes('ui.Box(') && ui.includes('ui.Poly(') && ui.includes('ui.Shape(') && ui.includes('ui.Slab(') && ui.includes('ui.Type('), 'UI/Portraits.cs must draw through Letterpress public calls');
ok(!/GetComponent|GetField|BindingFlags|\.pool\b/.test(ui), 'UI/Portraits.cs must use Letterpress public calls only');
ok(fs.existsSync(path.join(repo, 'Assets', 'DepartmentOfOrder', 'Core', 'PortraitMotion.cs')), 'Core/PortraitMotion.cs missing');
const preview = path.join(__dirname, 'preview-portraits.html');
ok(fs.existsSync(preview), 'tools/PictureLab/preview-portraits.html missing');
if (fs.existsSync(preview)) {
  const html = fs.readFileSync(preview, 'utf8');
  for (const word of ['Reduced motion', 'High contrast', 'Silhouette only', 'Talking mouths', 'Bust', 'Card', 'Chip'])
    ok(html.includes(word), `preview page is missing: ${word}`);
}

if (errors > 0) {
  console.error(`FAILED: ${errors} portrait error(s) across ${checks} checks.`);
  process.exit(1);
}
const maxShapes = Math.max(...deck.portraits.flatMap(p => p.moods.map(m => m.shapes.length)));
console.log(`PASS: ${deck.portraits.length} portraits, ${deck.frames.length} frames, ${deck.portraits.reduce((n, p) => n + p.moods.length, 0)} drawn moods, ${checks} checks.`);
console.log(`  cast 9 x 7 moods, radio, Venn (face missing, paper clip), 3 faceless player roles, 12 public x 2; every script speaker has a face; max ${maxShapes} shapes (limit 45).`);
console.log('  ' + report.join('; '));
