// Zero-Unity check for D102 (PRJ-6241): 40 animated Ministry icons in Icons.json.
const fs = require('fs');
const path = require('path');

const jsonPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/Icons.json');
const data = JSON.parse(fs.readFileSync(jsonPath, 'utf8'));
const icons = data.icons || [];

const required = [
  // 6 measures
  'credits','order','loyalty','services','heat','trust',
  // 3 patrons
  'patron-ceremony','patron-works','patron-ledger',
  // 3 ranks
  'rank-clerk','rank-commissioner','rank-director',
  // 3 desk jobs
  'job-tube','job-broadcast','job-window',
  // 7 menu rows
  'menu-new','menu-continue','menu-settings','menu-ledger','menu-credits','menu-honours','menu-quit',
  // 8 play
  'play-case','play-call','play-envelope','play-journal','play-carbon','play-exit','play-lift','play-talk',
  // 6 settings
  'set-sound','set-music','set-voice','set-screen','set-controls','set-comfort',
  // 4 signs
  'sign-good','sign-bad','sign-warn','sign-locked',
];

const lin = c => { c /= 255; return c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4); };
const lum = h => {
  h = h.replace('#', '').slice(0, 6);
  return 0.2126 * lin(parseInt(h.slice(0, 2), 16))
       + 0.7152 * lin(parseInt(h.slice(2, 4), 16))
       + 0.0722 * lin(parseInt(h.slice(4, 6), 16));
};
const ratio = (a, b) => { const la = lum(a), lb = lum(b); return (Math.max(la, lb) + 0.05) / (Math.min(la, lb) + 0.05); };

let errs = 0;
const fail = msg => { console.error('FAIL:', msg); errs++; };

if (icons.length !== 40) fail(`expected 40 icons, got ${icons.length}`);
const byId = new Map();
for (const ic of icons) {
  if (!ic.id) { fail('icon missing id'); continue; }
  if (byId.has(ic.id)) fail(`duplicate icon id: ${ic.id}`);
  byId.set(ic.id, ic);
}
for (const id of required) if (!byId.has(id)) fail(`missing required icon: ${id}`);

const grounds = { cream: 'f6ecd4', black: '0d0f12', red: 'c4291c' };
const signatures = new Set();

for (const ic of icons) {
  const shapes = ic.shapes || [];
  if (shapes.length === 0 || shapes.length > 14)
    fail(`${ic.id}: shape count ${shapes.length} (must be 1..14)`);

  const parts = new Set();
  let maxContrast = { cream: 1, black: 1, red: 1 };
  let minX = 999, maxX = -999, minY = 999, maxY = -999;

  for (const s of shapes) {
    if (s.part) parts.add(s.part);
    for (const [gn, gc] of Object.entries(grounds)) {
      const r = ratio(s.c, gc);
      if (r > maxContrast[gn]) maxContrast[gn] = r;
    }
    if (s.t === 'rect' || s.t === 'slab') {
      const l = s.t === 'slab' ? Math.abs(s.lean || 0) : 0;
      minX = Math.min(minX, s.x - l); maxX = Math.max(maxX, s.x + s.w + l);
      minY = Math.min(minY, s.y); maxY = Math.max(maxY, s.y + s.h);
    } else if (s.t === 'oval') {
      minX = Math.min(minX, s.x - s.rx); maxX = Math.max(maxX, s.x + s.rx);
      minY = Math.min(minY, s.y - s.ry); maxY = Math.max(maxY, s.y + s.ry);
    } else if (s.t === 'poly') {
      if (!s.p || s.p.length < 6 || s.p.length % 2 !== 0) fail(`${ic.id}: invalid poly`);
      for (let i = 0; i < (s.p || []).length; i += 2) {
        minX = Math.min(minX, s.p[i]); maxX = Math.max(maxX, s.p[i]);
        minY = Math.min(minY, s.p[i + 1]); maxY = Math.max(maxY, s.p[i + 1]);
      }
    } else {
      fail(`${ic.id}: unknown shape type '${s.t}'`);
    }
  }

  if (parts.size > 4) fail(`${ic.id}: ${parts.size} moving parts (> 4)`);
  if (minX < 0 || minY < 0 || maxX > 64 || maxY > 64)
    fail(`${ic.id}: out of 64x64 grid (${minX.toFixed(1)},${minY.toFixed(1)}..${maxX.toFixed(1)},${maxY.toFixed(1)})`);

  for (const [gn, r] of Object.entries(maxContrast)) {
    if (r < 3.0) fail(`${ic.id}: low contrast on ${gn} (${r.toFixed(2)}:1 < 3.0)`);
  }

  // Idle duration & smooth loop closure
  if (!(ic.idleDuration >= 1.5 && ic.idleDuration <= 4.0))
    fail(`${ic.id}: idleDuration ${ic.idleDuration} outside 1.5..4.0 s`);
  if (!(ic.hitDuration > 0 && ic.hitDuration < 0.4))
    fail(`${ic.id}: hitDuration ${ic.hitDuration} must be < 0.4 s`);

  const checkClosed = (keys, dur, label) => {
    const byPart = new Map();
    for (const k of (keys || [])) {
      if (!byPart.has(k.part)) byPart.set(k.part, []);
      byPart.get(k.part).push(k);
    }
    if (byPart.size === 0) fail(`${ic.id}: no ${label} keyframes`);
    for (const [p, arr] of byPart.entries()) {
      arr.sort((a, b) => a.time - b.time);
      const a = arr[0], b = arr[arr.length - 1];
      if (Math.abs(a.time) > 0.001 || Math.abs(b.time - dur) > 0.001)
        fail(`${ic.id}.${p} (${label}): must span 0..${dur}`);
      for (const f of ['dx','dy','rot']) {
        if (Math.abs((a[f] || 0) - (b[f] || 0)) > 0.01)
          fail(`${ic.id}.${p} (${label}): ${f} does not close smoothly (${a[f]} vs ${b[f]})`);
      }
      for (const f of ['sx','sy']) {
        if (Math.abs((a[f] ?? 1) - (b[f] ?? 1)) > 0.01)
          fail(`${ic.id}.${p} (${label}): ${f} does not close smoothly`);
      }
    }
  };
  checkClosed(ic.idle, ic.idleDuration, 'idle');
  checkClosed(ic.hit, ic.hitDuration, 'hit');

  // Verify silhouette isn't identical to another icon (ignore colours!)
  const sig = shapes.map(s => `${s.t}:${s.x||''},${s.y||''},${s.w||''},${s.h||''},${s.rx||''},${(s.p||[]).join(',')}`).join('|');
  if (signatures.has(sig)) fail(`${ic.id}: duplicate colour-blind silhouette`);
  signatures.add(sig);
}

if (errs) { console.error(`FAILED: ${errs} icon error(s).`); process.exit(1); }
console.log(`PASS: ${icons.length} Ministry icons verified (shapes <= 14, parts <= 4, 64x64 grid, contrast on cream/black/red, smooth loops, unique silhouettes).`);
