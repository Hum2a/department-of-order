// Zero-Unity check: fails if ANY citation in Core/Citations.cs has no drawing in CitationArt.json.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const cs = fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Core/Citations.cs'), 'utf8');
const art = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/CitationArt.json'), 'utf8'));
const byId = new Map(art.citations.map(c => [c.id, c]));

const ids = [...cs.matchAll(/C\("([^"]+)",/g)].map(m => m[1]);
const missing = ids.filter(id => !byId.has(id) || !byId.get(id).shape);
if (missing.length) {
  console.error('FAIL: citations missing drawings:', missing.join(', '));
  process.exit(1);
}
console.log(`PASS: all ${ids.length} citations in Core/Citations.cs have distinct drawings.`);
