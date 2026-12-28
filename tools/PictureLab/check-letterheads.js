// Zero-Unity check: every single one of the 76 cards in Docket.json has either a case picture (44) or a letterhead (32).
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const docket = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Docket.json'), 'utf8'));
const lh = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Letterheads.json'), 'utf8'));

const caseIds = new Set([
  'loaf','salt','bell','lift','seal10',
  'glass','power','chair','stair','spoon','plate','casting','jar','glass8','press',
  'minutes','seats','ink','ribbon','rent','draft','key','dial','fare','sleep','whistle','course','bill','proof','seals','carbon',
  'span','hammer','lease','awning','platform','route','coat','folio','margin','quorum','minute10','ledger10','name10'
]);
const lhIds = new Set(lh.letterheads.map(x => x.id));

const missing = [];
for (const c of docket.cards) {
  if (!caseIds.has(c.id) && !lhIds.has(c.id)) missing.push(c.id);
}
if (missing.length) {
  console.error('FAIL: cards with neither picture nor letterhead:', missing.join(', '));
  process.exit(1);
}
console.log(`PASS: all ${docket.cards.length} cards covered (${caseIds.size} case pictures + ${lhIds.size} letterheads).`);
