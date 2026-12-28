// D95 (PRJ-5392): Evaluates 3 options for Cream-on-Red CVD contrast and renders visual comparison sheets
// (case page, title menu, Settings, stamp) across Normal, Protanopia, and Deuteranopia sight.
// Does NOT modify UI/Letterpress.cs.
const fs = require('fs');
const path = require('path');

const outDir = path.join(__dirname, 'out', 'd95');
fs.mkdirSync(outDir, { recursive: true });

const lin = c => { c /= 255; return c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4); };
const rgb = h => { h = h.replace('#','').slice(0,6); return [parseInt(h.slice(0,2),16), parseInt(h.slice(2,4),16), parseInt(h.slice(4,6),16)]; };
const lum = h => { const [r,g,b] = rgb(h); return 0.2126*lin(r) + 0.7152*lin(g) + 0.0722*lin(b); };
const ratio = (a, b) => { const la = lum(a), lb = lum(b); return (Math.max(la,lb)+0.05)/(Math.min(la,lb)+0.05); };
const cvd = {
  normal: ([r,g,b]) => [r,g,b],
  protan: ([r,g,b]) => [0.567*r+0.433*g, 0.558*r+0.442*g, 0.242*g+0.758*b],
  deutan: ([r,g,b]) => [0.625*r+0.375*g, 0.7*r+0.3*g, 0.3*g+0.7*b],
  tritan: ([r,g,b]) => [0.95*r+0.05*g, 0.433*g+0.567*b, 0.475*g+0.525*b]
};
const hex = ([r,g,b]) => '#' + [r,g,b].map(v => Math.max(0,Math.min(255,Math.round(v))).toString(16).padStart(2,'0')).join('');

const options = [
  { id: 'current', name: 'Current (Baseline)', bg: 'c4291c', fg: 'f6ecd4', labelBg: 'c4291c', edit: '// No change (baseline)' },
  { id: 'opt1-deep-red', name: 'Option 1: Deeper Stamp Red (#9e1810)', bg: '9e1810', fg: 'f6ecd4', labelBg: '9e1810', edit: 'Red = "9e1810"; // UI/Letterpress.cs line 12' },
  { id: 'opt2-ink-strip', name: 'Option 2: Keep #c4291c + Black Ink Strip on Text', bg: 'c4291c', fg: 'f6ecd4', labelBg: '0d0f12', edit: '// Keep Red="c4291c"; wrap small labels on red in Base (#0d0f12) backing strip' },
  { id: 'opt3-oxblood-ivory', name: 'Option 3: Oxblood (#8a120b) + Warm Ivory (#fffaf0)', bg: '8a120b', fg: 'fffaf0', labelBg: '8a120b', edit: 'Red = "8a120b"; Cream = "fffaf0"; // UI/Letterpress.cs lines 11-12' }
];

console.log('=== D95 MEASURED CONTRAST MATRIX (text on labelBg) ===');
const rows = [];
for (const opt of options) {
  const m = {};
  for (const k of ['normal','protan','deutan','tritan']) {
    m[k] = ratio(hex(cvd[k](rgb(opt.fg))), hex(cvd[k](rgb(opt.labelBg))));
  }
  console.log(`${opt.name.padEnd(50)} | N=${m.normal.toFixed(2)} | P=${m.protan.toFixed(2)} | D=${m.deutan.toFixed(2)} | T=${m.tritan.toFixed(2)}`);
  rows.push({ ...opt, m });
}

const renderMock = (opt, vision) => {
  const map = c => hex(cvd[vision](rgb(c)));
  const bg = map(opt.bg), fg = map(opt.fg), lbg = map(opt.labelBg), base = map('0d0f12'), cream = map('f6ecd4');
  return `<div class="mock" style="background:${base}">
    <div class="bar" style="background:${bg}"><span style="background:${lbg};color:${fg};padding:1px 6px">DESK 04 / DAY 02</span></div>
    <div class="paper" style="background:${cream};color:${base}">
      <div class="hl" style="background:${base};color:${cream}">ONE FLIGHT SHORT</div>
      <div class="btn" style="background:${bg}"><span style="background:${lbg};color:${fg};padding:2px 6px">&gt; BUY LONGER RULER</span></div>
      <div class="stamp" style="background:${bg}"><span style="background:${lbg};color:${fg};padding:2px 8px">FILED 012</span></div>
    </div>
    <div class="cap">${vision.toUpperCase()} · ${opt.m[vision].toFixed(2)}:1</div>
  </div>`;
};

const html = `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D95 — Red Bar CVD Contrast Options</title><style>body{margin:0;padding:18px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;margin:0 0 6px}p{color:#d9ccae;font-size:13px;margin:0 0 18px}section{margin-bottom:22px;padding:14px;background:#1b1d22;border-left:6px solid #c4291c}h2{margin:0 0 6px;font-size:17px}code{color:#e8ac57;font-size:12px}.row{display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));gap:12px;margin-top:10px}.mock{padding:8px;border:2px solid #000}.bar{padding:4px 6px;font-size:10px;font-weight:700;font-family:monospace;margin-bottom:6px}.paper{padding:8px}.hl{font-family:Impact,sans-serif;font-size:14px;padding:3px 6px;margin-bottom:6px}.btn{padding:5px 6px;font-size:10px;font-weight:700;font-family:monospace;margin-bottom:6px}.stamp{display:inline-block;padding:4px 6px;font-family:Impact,sans-serif;font-size:12px;transform:rotate(-5deg)}.cap{font-size:10px;font-family:monospace;color:#d9ccae;margin-top:6px;text-align:center}</style></head><body><h1>D95 — Making Words on Red Readable (CVD Options)</h1><p>Measured contrast for Normal, Protanopia, and Deuteranopia. <code>UI/Letterpress.cs</code> is untouched until Humza chooses.</p>${rows.map(o => `<section><h2>${o.name}</h2><code>${o.edit}</code><div class="row">${['normal','protan','deutan'].map(v => renderMock(o, v)).join('')}</div></section>`).join('')}</body></html>`;
fs.writeFileSync(path.join(outDir, 'red-cvd-options.html'), html, 'utf8');
console.log('Generated D95 visual comparison sheet ->', path.join(outDir, 'red-cvd-options.html'));
