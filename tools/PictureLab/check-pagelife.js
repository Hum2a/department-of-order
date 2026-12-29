// Zero-Unity check for D109 (PRJ-6248, Round 3):
//   - All 24 page kinds present (including "wheel")
//   - Distinct mood & mainProp per page
//   - Main prop >= 150 px on its longest side
//   - Limits: <= 30 pieces/page, <= 12 live/page
//   - Every FRONT piece stays >= 12 px clear of EVERY keep-out box on that page
const fs = require('fs');
const path = require('path');

const jsonPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
const pages = JSON.parse(fs.readFileSync(jsonPath, 'utf8')).pages || [];

const required = [
  'title','settings','controls','pause','confirm','case','call','stamp',
  'day-report','journal','wheel','confidential','note','carbons','honours','credits',
  'morning','tube-start','tube-result','air-start','air-result','window-start',
  'window-result','ending-report'
];

function boundsOf(pr) {
  if (pr.t === 'poly' && pr.p && pr.p.length >= 6) {
    let x1 = 9999, y1 = 9999, x2 = -9999, y2 = -9999;
    for (let i = 0; i < pr.p.length; i += 2) {
      x1 = Math.min(x1, pr.p[i]); x2 = Math.max(x2, pr.p[i]);
      y1 = Math.min(y1, pr.p[i+1]); y2 = Math.max(y2, pr.p[i+1]);
    }
    return { x1, y1, x2, y2, w: x2 - x1, h: y2 - y1 };
  }
  const x1 = pr.t === 'oval' ? pr.x - pr.w / 2 : pr.x;
  const y1 = pr.t === 'oval' ? pr.y - pr.h / 2 : pr.y;
  return { x1, y1, x2: x1 + pr.w, y2: y1 + pr.h, w: pr.w, h: pr.h };
}

let errs = 0;
const fail = m => { console.error('FAIL:', m); errs++; };

if (pages.length !== 24) fail(`expected 24 pages, found ${pages.length}`);
const byId = new Map(pages.map(p => [p.id, p]));
for (const id of required) if (!byId.has(id)) fail(`missing page kind: ${id}`);

const moods = new Set();
const mainProps = new Set();

for (const pg of pages) {
  if (moods.has(pg.mood)) fail(`${pg.id}: duplicate mood '${pg.mood}'`);
  moods.add(pg.mood);
  if (!pg.mainProp) fail(`${pg.id}: missing mainProp`);
  if (mainProps.has(pg.mainProp)) fail(`${pg.id}: duplicate mainProp '${pg.mainProp}'`);
  mainProps.add(pg.mainProp);

  const props = pg.props || [];
  if (props.length > 30) fail(`${pg.id}: ${props.length} props (> 30)`);
  const live = props.filter(p => p.motion && p.motion !== 'none').length;
  if (live > 12) fail(`${pg.id}: ${live} live props (> 12)`);

  // Verify mainProp exists and is >= 150 px on its longest side
  const mp = props.find(p => p.id === pg.mainProp);
  if (!mp) fail(`${pg.id}: mainProp '${pg.mainProp}' not found in props`);
  else {
    const mb = boundsOf(mp);
    const longest = Math.max(mb.w, mb.h);
    if (longest < 150) fail(`${pg.id}: mainProp '${pg.mainProp}' longest side is ${longest.toFixed(0)} px (< 150 px)`);
  }

  // Verify EVERY front prop clears EVERY keep-out box by >= 12 px
  const kos = pg.keepOut || [];
  if (!kos.length) fail(`${pg.id}: missing keepOut rects`);
  for (const pr of props) {
    if (pr.layer !== 'front') continue;
    const b = boundsOf(pr);
    for (let k = 0; k < kos.length; k++) {
      const r = kos[k];
      const hit = b.x1 < r.x + r.w + 12 && b.x2 > r.x - 12 &&
                  b.y1 < r.y + r.h + 12 && b.y2 > r.y - 12;
      if (hit) fail(`${pg.id}.${pr.id}: front piece [${Math.round(b.x1)}..${Math.round(b.x2)}, ${Math.round(b.y1)}..${Math.round(b.y2)}] encroaches within 12px of keepOut[${k}] [${r.x}..${r.x+r.w}, ${r.y}..${r.y+r.h}]`);
    }
  }
}

if (errs) { console.error(`FAILED: ${errs} PageLife error(s).`); process.exit(1); }
const minP = Math.min(...pages.map(p => p.props.length)), maxP = Math.max(...pages.map(p => p.props.length));
console.log(`PASS: all ${pages.length} round-3 page scenes verified (${minP}-${maxP} pieces/page, <=30 max, <=12 live, mainProp >=150 px, 12 px clear of all keep-out rects).`);
