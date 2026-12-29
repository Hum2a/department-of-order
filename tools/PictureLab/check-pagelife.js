// Checks PageLife.json: every page known to the game, a sensible number of pieces and moving things, only the
// Ministry's own colours, and nothing that stops dead at the edge of a 16:9 screen, which a wide one would show.
const fs = require('fs'), path = require('path');
const pages = JSON.parse(fs.readFileSync(path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json'), 'utf8')).pages;
const game = fs.readFileSync(path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Gameplay/Faces.cs'), 'utf8');
const inks = new Set(['0d0f12', '24282d', 'f6ecd4', 'c4291c', 'e8ac57', '8fd7c4', '17594d', 'b4bbb8', '6e4c2e', 'd9c49c', '8b1c27', 'b9792d', '66727a']);
const moves = new Set(['none', 'sway', 'tick', 'needle', 'bob', 'rise', 'flutter', 'carriage']);
let bad = 0; const fail = m => { console.error('FAIL: ' + m); bad++; };
for (const pg of pages) {
  if (!game.includes(`"${pg.id}"`)) fail(`${pg.id}: no page in the game asks for it`);
  if (pg.props.length > 60) fail(`${pg.id}: ${pg.props.length} pieces`);
  const live = new Map();
  for (const q of pg.props) {
    if (!inks.has(q.c)) fail(`${q.id}: colour ${q.c}`);
    if (!moves.has(q.motion)) fail(`${q.id}: motion ${q.motion}`);
    if (q.t === 'poly' ? q.p.length < 6 || q.p.some(v => !Number.isFinite(v)) : !(q.w > 0 && q.h > 0)) fail(`${q.id}: no shape`);
    const kind = q.motion + q.px + '/' + q.py;
    if (live.has(q.joke) && live.get(q.joke) !== kind) fail(`${q.id}: ${q.joke} would come apart when it moves`);
    live.set(q.joke, kind);
    const xs = q.t === 'poly' ? q.p.filter((_, i) => i % 2 === 0) : q.t === 'oval' ? [q.x - q.w / 2, q.x + q.w / 2] : [q.x, q.x + q.w];
    const a = Math.min(...xs), b = Math.max(...xs);
    const ys = q.t === 'poly' ? q.p.filter((_, i) => i % 2) : [0, q.h];
    if ((a === 0 || b === 1280) && Math.max(...ys) - Math.min(...ys) > 150) fail(`${q.id}: ${q.joke} stops dead at the screen edge`);
  }
  if ([...live.values()].filter(v => !v.startsWith('none')).length > 3) fail(`${pg.id}: more than three things move`);
}
if (bad) process.exit(1);
console.log(`PASS: ${pages.length} pages, ${pages.reduce((n, p) => n + p.props.length, 0)} pieces.`);
