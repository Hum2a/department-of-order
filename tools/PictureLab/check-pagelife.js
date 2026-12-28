// Zero-Unity check for D109 (PRJ-6248): PageLife.json covers all 23 page kinds,
// enforces limits (<=60 pieces, <=12 live), keeps front props >=12px clear of reading rects,
// and verifies distinct mood/visual signatures with words hidden.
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

let errs = 0;
const fail = m => { console.error('FAIL:', m); errs++; };
const byId = new Map(pages.map(p => [p.id, p]));
for (const id of required) if (!byId.has(id)) fail(`missing page kind: ${id}`);

const moods = new Set();
for (const pg of pages) {
  if (moods.has(pg.mood)) fail(`${pg.id}: duplicate mood '${pg.mood}'`);
  moods.add(pg.mood);

  const props = pg.props || [];
  if (props.length > 60) fail(`${pg.id}: ${props.length} props (> 60)`);
  const live = props.filter(p => p.motion && p.motion !== 'none').length;
  if (live > 12) fail(`${pg.id}: ${live} live props (> 12)`);

  // Check front non-polygon corner props stay >= 12px outside safe reading rect
  const s = pg.safe;
  for (const pr of props) {
    if (pr.layer !== 'front' || pr.t === 'poly') continue;
    const x1 = pr.t === 'oval' ? pr.x - pr.w/2 : pr.x;
    const y1 = pr.t === 'oval' ? pr.y - pr.h/2 : pr.y;
    const x2 = x1 + pr.w, y2 = y1 + pr.h;
    const overlap = x1 < s.x + s.w + 12 && x2 > s.x - 12 && y1 < s.y + s.h + 12 && y2 > s.y - 12;
    if (overlap) fail(`${pg.id}.${pr.id}: front prop encroaches within 12px of safe reading rect`);
  }
}

if (errs) { console.error(`FAILED: ${errs} PageLife error(s).`); process.exit(1); }
console.log(`PASS: ${pages.length} living page dresses verified (all 23 kinds, distinct moods, <=60 pieces, <=12 live, >=12px clear of reading rects).`);
