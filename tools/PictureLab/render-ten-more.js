// Zero-dependency preview renderer for tools/PictureLab/ten-more.json (D58 Part C preview-only).
// Generates 37 individual SVGs (10 before + 27 option states) and one phone-readable contact sheet.
const fs = require('fs');
const path = require('path');

const jsonPath = path.join(__dirname, 'ten-more.json');
const outDir = path.join(__dirname, 'out', 'ten-more');
fs.mkdirSync(outDir, { recursive: true });

const deck = JSON.parse(fs.readFileSync(jsonPath, 'utf8'));

function esc(s) {
  return String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
}

function opToSvg(op) {
  const fill = '#' + (op.c || '0d0f12');
  switch (op.t) {
    case 'rect':
      return `<rect x="${op.x}" y="${op.y}" width="${op.w}" height="${op.h}" fill="${fill}"/>`;
    case 'slab': {
      const lean = op.lean || 6;
      const x = op.x, y = op.y, w = op.w, h = op.h;
      const pts = `${x + lean},${y} ${x + w + lean},${y} ${x + w - lean},${y + h} ${x - lean},${y + h}`;
      return `<polygon points="${pts}" fill="${fill}"/>`;
    }
    case 'poly': {
      if (!op.p || op.p.length < 6) return '';
      const pts = [];
      for (let i = 0; i < op.p.length; i += 2) pts.push(`${op.p[i]},${op.p[i + 1]}`);
      return `<polygon points="${pts.join(' ')}" fill="${fill}"/>`;
    }
    case 'oval':
      return `<ellipse cx="${op.x}" cy="${op.y}" rx="${op.rx}" ry="${op.ry}" fill="${fill}"/>`;
    case 'text': {
      const tx = op.center ? op.x + op.w / 2 : op.x;
      const anchor = op.center ? 'middle' : 'start';
      const ty = op.y + op.h / 2 + (op.px || 12) * 0.35;
      return `<text x="${tx}" y="${ty}" fill="${fill}" font-family="Impact, Arial Narrow, sans-serif" font-size="${op.px || 12}" font-weight="700" text-anchor="${anchor}">${esc(op.s)}</text>`;
    }
    default:
      return '';
  }
}

function renderSvg(pic, state) {
  const border = '#' + (pic.border || '0d0f12');
  const bg = '#' + (pic.bg || 'f6ecd4');
  const body = (pic.shapes || []).map(opToSvg).join('\n  ');
  const overlay = state ? (state.shapes || []).map(opToSvg).join('\n  ') : '';
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="-4 -4 ${pic.width + 14} ${pic.height + 15}" width="${pic.width + 14}" height="${pic.height + 15}" role="img" aria-label="${esc(pic.title + (state ? ' — ' + state.tag : ' — before filing'))}">
  <rect x="6" y="7" width="${pic.width}" height="${pic.height}" fill="#0d0f12"/>
  <rect x="-3" y="-3" width="${pic.width + 6}" height="${pic.height + 6}" fill="${border}"/>
  <rect x="0" y="0" width="${pic.width}" height="${pic.height}" fill="${bg}"/>
  ${body}
  ${overlay}
</svg>`;
}

let svgCount = 0;
const rows = [];
for (const pic of deck.pictures) {
  const baseName = `${pic.id}-before.svg`;
  fs.writeFileSync(path.join(outDir, baseName), renderSvg(pic, null), 'utf8');
  svgCount++;
  const cells = [`<figure><img src="${baseName}" alt="${esc(pic.title)} before filing"><figcaption>BEFORE FILING</figcaption></figure>`];
  for (const st of pic.states || []) {
    const fn = `${pic.id}-opt-${st.option}.svg`;
    fs.writeFileSync(path.join(outDir, fn), renderSvg(pic, st), 'utf8');
    svgCount++;
    cells.push(`<figure><img src="${fn}" alt="${esc(pic.title)} — ${esc(st.tag)}"><figcaption>OPT ${st.option + 1}: ${esc(st.tag)}</figcaption></figure>`);
  }
  rows.push(`<section class="case">
    <div class="meta"><strong>DAY ${String(pic.day).padStart(2, '0')}</strong><span>${esc(pic.layout)}</span></div>
    <h2>${esc(pic.title)} <code>(${esc(pic.id)})</code></h2>
    <p class="joke">${esc(pic.joke)}</p>
    <div class="strip">${cells.join('\n      ')}</div>
  </section>`);
}

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>D58 Ten More Cases — Preview Contact Sheet</title>
<style>
  body { margin: 0; padding: 16px; background: #121114; color: #f6ecd4; font-family: system-ui, -apple-system, sans-serif; }
  h1 { margin: 0 0 6px; font-family: Impact, Arial Narrow, sans-serif; letter-spacing: .04em; text-transform: uppercase; }
  .sub { margin: 0 0 18px; color: #d9ccae; font-size: 14px; }
  .badge { display: inline-block; background: #c4291c; color: #f6ecd4; font-size: 11px; font-weight: 700; padding: 3px 8px; letter-spacing: .06em; text-transform: uppercase; margin-bottom: 10px; }
  .case { background: #f6ecd4; color: #0d0f12; padding: 14px; margin-bottom: 18px; border-left: 8px solid #c4291c; box-shadow: 6px 6px 0 #000; }
  .meta { display: flex; flex-wrap: wrap; gap: 8px 16px; font-size: 12px; text-transform: uppercase; letter-spacing: .05em; color: #c4291c; font-weight: 700; }
  h2 { margin: 4px 0 4px; font-size: 20px; }
  .joke { margin: 0 0 12px; font-size: 13px; color: #24282d; font-style: italic; }
  code { font-size: 13px; color: #4a5055; }
  .strip { display: grid; grid-template-columns: repeat(auto-fit, minmax(150px, 1fr)); gap: 12px; align-items: end; }
  figure { margin: 0; background: #e7ddc4; padding: 8px; border: 2px solid #0d0f12; }
  figure img { display: block; width: 100%; height: auto; }
  figcaption { margin-top: 6px; font-size: 11px; font-weight: 700; letter-spacing: .04em; text-align: center; }
</style>
</head>
<body>
  <span class="badge">Preview Only &middot; Not Yet In Game</span>
  <h1>D58 Ten More Cases — Contact Sheet</h1>
  <p class="sub">Zero words inside the art. Every option transforms the scene itself. Generated by <code>tools/PictureLab/render-ten-more.js</code> from <code>tools/PictureLab/ten-more.json</code>.</p>
  ${rows.join('\n  ')}
</body>
</html>
`;

const sheetPath = path.join(outDir, 'contact-sheet.html');
fs.writeFileSync(sheetPath, html, 'utf8');
console.log(`Rendered ${deck.pictures.length} cases (${svgCount} SVGs) -> ${sheetPath}`);
