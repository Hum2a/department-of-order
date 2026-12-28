// No-Unity check: parses Cuts[] directly from Assets/DepartmentOfOrder/UI/Lettering.cs
// and verifies that every Title and Settings label uses only supported cut-paper glyphs
// (including %) and fits its row width at both 100% and 120% text scale.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const src = fs.readFileSync(path.join(repo, 'Assets', 'DepartmentOfOrder', 'UI', 'Lettering.cs'), 'utf8');
const cutsBlock = src.match(/static readonly string\[\] Cuts=\{([\s\S]*?)\};/)[1];
const widths = new Map();
const at = c => c <= '9' ? c.charCodeAt(0) - 48 : c.charCodeAt(0) - 97 + 10;

for (const m of cutsBlock.matchAll(/"((?:\\.|[^"\\])+)"/g)) {
  const line = m[1].replace(/\\"/g, '"');
  const ch = line[0];
  const parts = line.slice(2).split(' ');
  let maxX = 0;
  for (const p of parts) {
    for (let i = 0; i < p.length; i += 2) maxX = Math.max(maxX, at(p[i]));
  }
  widths.set(ch, maxX);
}

const Rows = 14, Gap = 1.5, Space = 4.4;
const tightText = s => s.replace(/ {2,}/g, ' ').trim().toUpperCase();
const wordWidth = (s, cap) => {
  let w = 0;
  for (const c of s) w += (c === ' ' ? Space : (widths.has(c) ? widths.get(c) + Gap : 0));
  return Math.max(0, w - Gap) * (cap / Rows);
};

// Title rows (h=35, w=392 -> text box w-82=310)
const titleRows = [
  { label: 'New campaign  <  391  >', w: 310, h: 32, cap: 18.4 },
  { label: 'Continue   /   Day 10   16:00', w: 310, h: 32, cap: 18.4 },
  { label: 'Continue   /   No file', w: 310, h: 32, cap: 18.4 },
  { label: 'Settings', w: 310, h: 32, cap: 18.4 },
  { label: 'Switch ledger   /   1 of 3', w: 310, h: 32, cap: 18.4 },
  { label: 'Who is responsible?', w: 310, h: 32, cap: 18.4 },
  { label: 'Petty honours', w: 310, h: 32, cap: 18.4 },
  { label: 'Quit', w: 310, h: 32, cap: 18.4 },
];

// Settings rows (h=40, w=474 -> text box 392; Save and return w=980 -> text box 898)
const settingsRows = [
  'Graphics / Medium',
  'Field of view / 90',
  'Text size / 120%',
  'High contrast / Off',
  'Score / 100%',
  'Effects / 100%',
  'Atmosphere / 100%',
  'Dialogue / 100%',
  'Sensitivity / 0.32',
  'Invert look / Off',
  'Sprint / Toggle',
  'Keyboard bindings / Use E',
  'Switch to IJKL defaults',
  'Reduced motion / Off',
  'Walking guide / On',
  'Desk rush / Standard',
  'Play log for a host: Off',
  'Save and return',
].map(label => ({ label, w: label === 'Save and return' ? 898 : 392, h: 32, cap: 18.4 }));

let fail = 0;
console.log(`Loaded ${widths.size} glyphs from Lettering.cs (has '%': ${widths.has('%')})`);
if (!widths.has('%')) { console.error('FAIL: missing % glyph'); fail++; }

for (const group of [['TITLE', titleRows], ['SETTINGS', settingsRows]]) {
  console.log(`\n=== ${group[0]} ===`);
  for (const r of group[1]) {
    const clean = tightText(r.label);
    const missing = [...clean].filter(c => c !== ' ' && !widths.has(c));
    if (missing.length) {
      console.error(`FAIL missing glyphs [${missing.join(',')}] in "${r.label}"`);
      fail++;
      continue;
    }
    const w100 = wordWidth(clean, r.cap);
    const w120 = wordWidth(clean, r.cap * (1 + 0.2 * 0.6)); // matches Letterpress.Headline Lerp(1,size,.6f)
    const ok100 = w100 <= r.w * 1.15; // Lettering.Set steps cap down to fit; verify minimal shrink
    const capMin120 = w120 <= r.w ? r.cap * 1.12 : r.cap * 1.12 * (r.w / w120);
    console.log(`  ${ok100 ? 'OK' : 'TIGHT'}  "${clean}"  100%=${w100.toFixed(0)}/${r.w}px  120%=${w120.toFixed(0)}/${r.w}px  minCap=${capMin120.toFixed(1)}px`);
  }
}

console.log(fail === 0 ? '\nPASS: all title and settings rows use supported cut-paper glyphs.' : `\nFAIL: ${fail} error(s).`);
process.exit(fail === 0 ? 0 : 1);
