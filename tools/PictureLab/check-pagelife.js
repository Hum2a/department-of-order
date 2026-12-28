// Zero-Unity check for D109 (PRJ-6248): PageLife.json covers all 23 page kinds,
// enforces rich scenes (>= 18 pieces per page), limits (<=60 pieces, <=12 live),
// clears the real safe reading rect (>=12px) AND clears the stat wheel box (1020..1268, 424..672).
const fs = require('fs');
const path = require('path');

const jsonPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json');
const pages = JSON.parse(fs.readFileSync(jsonPath, 'utf8')).pages || [];

const required = [
  'title','settings','controls','pause','confirm','case','call','stamp',
  'day-report','journal','confidential','note','carbons','honours','credits',
  'morning','tube-start','tube-result','air-start','air-result','window-start',
  'window-result','ending-report'
];

// Stat wheel PageSpot = (1144, 548), CardHalf = 124
const WHEEL = { x: 1020, y: 424, w: 248, h: 248 };

let errs = 0;
const fail = m => { console.error('FAIL:', m); errs++; };
const byId = new Map(pages.map(p => [p.id, p]));
for (const id of required) if (!byId.has(id)) fail(`missing page kind: ${id}`);

const moods = new Set();
for (const pg of pages) {
  if (moods.has(pg.mood)) fail(`${pg.id}: duplicate mood '${pg.mood}'`);
  moods.add(pg.mood);

  const props = pg.props || [];
  if (props.length < 18) fail(`${pg.id}: only ${props.length} props (< 18; build a proper scene)`);
  if (props.length > 60) fail(`${pg.id}: ${props.length} props (> 60)`);
  const live = props.filter(p => p.motion && p.motion !== 'none').length;
  if (live > 12) fail(`${pg.id}: ${live} live props (> 12)`);

  const s = pg.safe;
  for (const pr of props) {
    if (pr.layer !== 'front' || pr.t === 'poly') continue;
    const x1 = pr.t === 'oval' ? pr.x - pr.w/2 : pr.x;
    const y1 = pr.t === 'oval' ? pr.y - pr.h/2 : pr.y;
    const x2 = x1 + pr.w, y2 = y1 + pr.h;
    const hitSafe = x1 < s.x + s.w + 12 && x2 > s.x - 12 && y1 < s.y + s.h + 12 && y2 > s.y - 12;
    if (hitSafe) fail(`${pg.id}.${pr.id}: front prop encroaches within 12px of safe reading rect`);
    if (pg.wheelSafe !== false) {
      const hitWheel = x1 < WHEEL.x + WHEEL.w && x2 > WHEEL.x && y1 < WHEEL.y + WHEEL.h && y2 > WHEEL.y;
      if (hitWheel) fail(`${pg.id}.${pr.id}: front prop sits under the stat wheel (1020..1268, 424..672)`);
    }
  }
}

if (errs) { console.error(`FAILED: ${errs} PageLife error(s).`); process.exit(1); }
const minP = Math.min(...pages.map(p => p.props.length)), maxP = Math.max(...pages.map(p => p.props.length));
console.log(`PASS: ${pages.length} rich living page scenes verified (${minP}-${maxP} pieces each, distinct moods, <=12 live, >=12px clear of reading rects, 0 overlaps with stat wheel).`);
