// Zero-Unity accessibility check (D79 / PRJ-2651):
// Verifies measured WCAG contrast >= 4.5:1 on key UI text pairs and flash Repeat rates <= 3 Hz.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const lin = c => { c /= 255; return c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4); };
const lum = h => {
  h = h.replace('#', '').slice(0, 6);
  return 0.2126 * lin(parseInt(h.slice(0, 2), 16))
       + 0.7152 * lin(parseInt(h.slice(2, 4), 16))
       + 0.0722 * lin(parseInt(h.slice(4, 6), 16));
};
const ratio = (a, b) => { const la = lum(a), lb = lum(b); return (Math.max(la, lb) + 0.05) / (Math.min(la, lb) + 0.05); };

let errs = 0;
const checkPair = (name, fg, bg, min = 4.5) => {
  const r = ratio(fg, bg);
  if (r < min) { console.error(`FAIL contrast ${name}: ${r.toFixed(2)}:1 (< ${min}:1)`); errs++; }
  else console.log(`OK   contrast ${name}: ${r.toFixed(2)}:1`);
};

checkPair('Cream on Base', 'f6ecd4', '0d0f12');
checkPair('Base on Cream', '0d0f12', 'f6ecd4');
checkPair('Cream on Red', 'f6ecd4', 'c4291c');
checkPair('DarkGreen on Cream (Honours locked)', '17594d', 'f6ecd4');
checkPair('Muted on 3a3f46 (Honours ?)', 'b4bbb8', '3a3f46');
checkPair('Base on Gold (Grille Stamp one!)', '0d0f12', 'e8ac57');
checkPair('Teal on Base', '8fd7c4', '0d0f12');
checkPair('Error on Base', 'ff9f84', '0d0f12');

// Check Honours.cs does not regress to Teal on Cream
const honours = fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Gameplay/Honours.cs'), 'utf8');
if (/won\?Red:Teal/.test(honours)) { console.error('FAIL: Honours.cs uses low-contrast Teal on Cream'); errs++; }

// Check flash Repeat intervals <= 3 Hz (>= 0.334s period)
for (const fn of ['Tube.cs', 'Air.cs', 'Grille.cs', 'Honours.cs']) {
  const p = path.join(repo, 'Assets/DepartmentOfOrder/Gameplay', fn);
  if (!fs.existsSync(p)) continue;
  const txt = fs.readFileSync(p, 'utf8');
  for (const m of txt.matchAll(/Mathf\.Repeat\([^,]+,\s*([0-9.]+)f?\)/g)) {
    const period = parseFloat(m[1]);
    if (period > 0 && period < 0.334) {
      console.error(`FAIL flash rate in ${fn}: ${m[0]} (${(1 / period).toFixed(2)} Hz > 3 Hz)`);
      errs++;
    }
  }
}

if (errs) { console.error(`FAILED: ${errs} accessibility error(s).`); process.exit(1); }
console.log('PASS: D79 accessibility contrast, regression, and flash checks green.');
