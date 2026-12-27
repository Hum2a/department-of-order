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

const args = process.argv.slice(2);
const argVal = (flag, fallback) => {
  const i = args.indexOf(flag);
  return i >= 0 && args[i + 1] ? args[i + 1].replace('#', '') : fallback;
};
const strictCvd = args.includes('--strict-cvd');
const redHex = argVal('--red', 'c4291c');
const fgHex = argVal('--fg', 'f6ecd4');

const rgb = h => { h = h.replace('#', '').slice(0, 6); return [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)]; };
const toHex = ([r, g, b]) => [r, g, b].map(v => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, '0')).join('');
const cvd = {
  protan: ([r, g, b]) => [0.567 * r + 0.433 * g, 0.558 * r + 0.442 * g, 0.242 * g + 0.758 * b],
  deutan: ([r, g, b]) => [0.625 * r + 0.375 * g, 0.7 * r + 0.3 * g, 0.3 * g + 0.7 * b],
  tritan: ([r, g, b]) => [0.95 * r + 0.05 * g, 0.433 * g + 0.567 * b, 0.475 * g + 0.525 * b],
};

let errs = 0;
const checkPair = (name, fg, bg, min = 4.5) => {
  const r = ratio(fg, bg);
  if (r < min) { console.error(`FAIL contrast ${name}: ${r.toFixed(2)}:1 (< ${min}:1)`); errs++; }
  else console.log(`OK   contrast ${name}: ${r.toFixed(2)}:1`);
};

checkPair('Cream on Base', fgHex, '0d0f12');
checkPair('Base on Cream', '0d0f12', fgHex);
checkPair('Cream on Red', fgHex, redHex);
for (const k of ['protan', 'deutan', 'tritan']) {
  const r = ratio(toHex(cvd[k](rgb(fgHex))), toHex(cvd[k](rgb(redHex))));
  const ok = r >= 4.5;
  if (!ok && strictCvd) { console.error(`FAIL CVD (${k}) ${fgHex} on ${redHex}: ${r.toFixed(2)}:1 (< 4.5:1)`); errs++; }
  else console.log(`${ok ? 'OK  ' : 'WARN'} CVD (${k}) ${fgHex} on ${redHex}: ${r.toFixed(2)}:1`);
}
checkPair('DarkGreen on Cream (Honours locked)', '17594d', fgHex);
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
