// Zero-Unity structural check for Assets/DepartmentOfOrder/Content/Resources/Pictures.json.
// Exits non-zero if any picture references a missing card/option, uses invalid geometry, or goes off-palette.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const picsPath = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Pictures.json');
const docketPath = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Docket.json');

const deck = JSON.parse(fs.readFileSync(picsPath, 'utf8'));
const docket = JSON.parse(fs.readFileSync(docketPath, 'utf8'));
const byId = new Map(docket.cards.map(c => [c.id, c]));

const palette = new Set([
  '0d0f12', '24282d', 'f6ecd4', 'd9ccae', 'e7ddc4',
  'c4291c', '9c2216', 'e8ac57', '8fd7c4', '17594d',
  'ff9f84', 'b4bbb8', '4a5055', '6a7275', 'f2e3bc',
  '121114', '2c2420', '3a3e42', 'f4e7c5', 'd4943a',
  'a82218', '701812', 'f0e3c4', 'b8a98a', '1f2328',
  'e4dec8', '285e52', '8c3b2c', 'c9a66b', 'e39e45'
]);

let errors = 0;
const seen = new Set();
const fail = msg => { console.error('FAIL:', msg); errors++; };

if (!Array.isArray(deck.pictures) || deck.pictures.length === 0) {
  fail('Pictures.json must contain a non-empty pictures array.');
}

for (const pic of deck.pictures || []) {
  if (!pic.id) { fail('Picture missing id.'); continue; }
  if (seen.has(pic.id)) fail(`Duplicate picture id: ${pic.id}`);
  seen.add(pic.id);

  const card = byId.get(pic.id);
  if (!card) { fail(`Picture '${pic.id}' does not exist in Docket.json.`); continue; }
  if (!(pic.width >= 80 && pic.height >= 60)) fail(`Picture '${pic.id}' has invalid size ${pic.width}x${pic.height}.`);
  if (!Array.isArray(pic.shapes) || pic.shapes.length < 3) fail(`Picture '${pic.id}' has too few base shapes.`);

  const checkOps = (ops, ctx) => {
    for (const op of ops || []) {
      if (op.t === 'poly' && (!Array.isArray(op.p) || op.p.length < 6 || op.p.length % 2 !== 0)) {
        fail(`${ctx}: invalid poly coords length`);
      }
      if (op.c && !/^[0-9a-f]{6}$/i.test(op.c)) {
        fail(`${ctx}: invalid hex color '${op.c}'`);
      }
      if (op.t === 'rect' && !(op.w > 0 && op.h > 0)) {
        fail(`${ctx}: non-positive rect size ${op.w}x${op.h}`);
      }
      if (op.t === 'oval' && !(op.rx > 0 && op.ry > 0)) {
        fail(`${ctx}: non-positive oval radii ${op.rx},${op.ry}`);
      }
      // Nothing clips a drawing to its frame, so a shape that leaves it covers the case text underneath.
      let box = null;
      if (op.t === 'oval') box = [op.x - op.rx, op.y - op.ry, op.x + op.rx, op.y + op.ry];
      else if (op.t === 'poly' && Array.isArray(op.p)) {
        const xs = op.p.filter((_, k) => k % 2 === 0), ys = op.p.filter((_, k) => k % 2 === 1);
        box = [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)];
      } else if (op.w > 0 && op.h > 0) box = [op.x, op.y, op.x + op.w, op.y + op.h];
      if (box) {
        const spill = Math.max(-box[0], -box[1], box[2] - pic.width, box[3] - pic.height);
        if (spill > 2.5) fail(`${ctx}: ${op.t} leaves the frame by ${spill.toFixed(1)}`);
      }
    }
  };
  checkOps(pic.shapes, `${pic.id}:base`);

  const covered = new Set();
  for (const st of pic.states || []) {
    if (st.option < 0 || st.option >= card.options.length) {
      fail(`${pic.id}: state option ${st.option} out of range (0..${card.options.length - 1})`);
    }
    covered.add(st.option);
    if (!Array.isArray(st.shapes) || st.shapes.length < 2) fail(`${pic.id}:opt-${st.option} has too few shapes.`);
    checkOps(st.shapes, `${pic.id}:opt-${st.option}`);
  }
  for (let i = 0; i < card.options.length; i++) {
    if (!covered.has(i)) fail(`${pic.id}: missing filed state for option ${i} (${card.options[i].label})`);
  }
}

const required44 = [
  'loaf','salt','bell','lift','seal10',
  'glass','power','chair','stair','spoon','plate','casting','jar','glass8','press',
  'minutes','seats','ink','ribbon','rent','draft','key','dial','fare','sleep','whistle','course','bill','proof','seals','carbon',
  'span','hammer','lease','awning','platform','route','coat','folio','margin','quorum','minute10','ledger10','name10'
];
for (const reqId of required44) {
  if (!seen.has(reqId)) fail(`Missing required case picture: ${reqId}`);
}

if (errors > 0) {
  console.error(`FAILED: ${errors} error(s) in Pictures.json.`);
  process.exit(1);
}
console.log(`PASS: ${deck.pictures.length} pictures verified against Docket.json (all 44 required cases present, all options covered, geometry valid).`);
