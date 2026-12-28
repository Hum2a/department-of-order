// Renders full 1280x720 SVG page previews (case page + stamped page, 100% and 120%)
// using the real Layout positions from Flow.cs and Pictures.cs, without Unity.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const pics = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Pictures.json'), 'utf8')).pictures;
const docket = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Docket.json'), 'utf8')).cards;
const outDir = path.join(__dirname, 'out', 'pages');
fs.mkdirSync(outDir, { recursive: true });

const esc = s => String(s || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
function opToSvg(op, ox, oy, s) {
  const fill = '#' + (op.c || '0d0f12');
  if (op.t === 'rect') return `<rect x="${ox + op.x * s}" y="${oy + op.y * s}" width="${op.w * s}" height="${op.h * s}" fill="${fill}"/>`;
  if (op.t === 'slab') {
    const l = (op.lean || 6) * s, x = ox + op.x * s, y = oy + op.y * s, w = op.w * s, h = op.h * s;
    return `<polygon points="${x + l},${y} ${x + w + l},${y} ${x + w - l},${y + h} ${x - l},${y + h}" fill="${fill}"/>`;
  }
  if (op.t === 'poly' && op.p && op.p.length >= 6) {
    const pts = []; for (let i = 0; i < op.p.length; i += 2) pts.push(`${ox + op.p[i] * s},${oy + op.p[i + 1] * s}`);
    return `<polygon points="${pts.join(' ')}" fill="${fill}"/>`;
  }
  if (op.t === 'oval') return `<ellipse cx="${ox + op.x * s}" cy="${oy + op.y * s}" rx="${op.rx * s}" ry="${op.ry * s}" fill="${fill}"/>`;
  if (op.t === 'text') {
    const tx = ox + (op.center ? op.x + op.w / 2 : op.x) * s;
    const ty = oy + (op.y + op.h / 2) * s + (op.px || 12) * s * 0.35;
    return `<text x="${tx}" y="${ty}" fill="${fill}" font-family="Impact, Arial Narrow, sans-serif" font-size="${(op.px || 12) * s}" font-weight="700" text-anchor="${op.center ? 'middle' : 'start'}">${esc(op.s)}</text>`;
  }
  return '';
}

function place(pic, stamped) {
  if (stamped) {
    if (pic.layout === 'left-margin') return { x: 822, y: 180, scale: 1.48 };
    const scale = Math.min(450 / pic.width, 264 / pic.height);
    return { x: 1098 - pic.width * scale, y: 186, scale };
  }
  if (pic.layout === 'left-margin') return { x: 1078, y: 174, scale: 1.38 };
  const cScale = Math.max(1.52 * (pic.width > 180 ? 0.78 : 0.92), 268 / pic.width);
  const scale = Math.min(cScale, 286 / pic.width, 200 / pic.height);
  const x = 1266 - pic.width * scale;
  const y = pic.layout === 'pinned-corner' ? 128 : pic.layout === 'bottom-right-tab' ? 424 : pic.layout === 'top-right-stamp' ? 86 : 198;
  return { x, y, scale };
}

function drawPic(pic, stamped, optIdx) {
  const { x, y, scale } = place(pic, stamped);
  const w = pic.width * scale, h = pic.height * scale;
  const st = stamped ? (pic.states || []).find(s => s.option === optIdx) : null;
  return `<g>
    <rect x="${x + 6}" y="${y + 7}" width="${w}" height="${h}" fill="#0d0f12"/>
    <rect x="${x - 3}" y="${y - 3}" width="${w + 6}" height="${h + 6}" fill="#${pic.border || '0d0f12'}"/>
    <rect x="${x}" y="${y}" width="${w}" height="${h}" fill="#${pic.bg || 'f6ecd4'}"/>
    ${(pic.shapes || []).map(o => opToSvg(o, x, y, scale)).join('')}
    ${st ? (st.shapes || []).map(o => opToSvg(o, x, y, scale)).join('') : ''}
  </g>`;
}

function pageSvg(pic, card, stamped, scalePct) {
  const fsMul = scalePct === 120 ? 1.2 : 1.0;
  const sx = stamped ? 0 : -96;
  const opt = card.options[0];
  const body = stamped ? opt.reply : card.body;
  const bodyW = stamped ? 436 : 902;
  const bodyPx = Math.round(23 * fsMul);
  const charsPerLine = Math.max(20, Math.floor(bodyW / (bodyPx * 0.6)));
  const words = body.split(' '), lines = []; let cur = '';
  for (const w of words) { const n = cur ? cur + ' ' + w : w; if (n.length > charsPerLine) { lines.push(cur); cur = w; } else cur = n; }
  if (cur) lines.push(cur);

  const choices = stamped
    ? [`OPEN NEXT CASE`, `STAND UP`].map((lbl, i) => `<rect x="186" y="${470 + i * 61}" width="906" height="55" fill="${i === 0 ? '#c4291c' : '#24282d'}"/><text x="242" y="${505 + i * 61}" fill="#f6ecd4" font-family="Impact, sans-serif" font-size="22">${esc(lbl)}</text>`).join('')
    : card.options.map((o, i) => `<rect x="${186 + sx}" y="${368 + i * 63}" width="905" height="59" fill="${i === 0 ? '#c4291c' : '#24282d'}"/><text x="${242 + sx}" y="${392 + i * 63}" fill="#f6ecd4" font-family="monospace" font-size="18" font-weight="700">${esc(o.label)}</text><text x="${242 + sx}" y="${416 + i * 63}" fill="#8fd7c4" font-family="monospace" font-size="14">Order ${o.stability >= 0 ? '+' : ''}${o.stability}  Loyalty ${o.loyalty >= 0 ? '+' : ''}${o.loyalty}  Services ${o.services >= 0 ? '+' : ''}${o.services}  Heat ${o.tension >= 0 ? '+' : ''}${o.tension}</text>`).join('');

  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1280 720" width="1280" height="720">
    <rect width="1280" height="720" fill="#181a1f"/>
    <polygon points="-200,40 1500,320 1500,560 -200,260" fill="#c4291c"/>
    <rect x="${142 + sx - 12}" y="${45 + 12}" width="996" height="638" fill="#0d0f12"/>
    <rect x="${142 + sx}" y="45" width="996" height="638" fill="#f6ecd4"/>
    <rect x="${176 + sx}" y="64" width="644" height="34" fill="#c4291c"/>
    <text x="${192 + sx}" y="87" fill="#f6ecd4" font-family="monospace" font-size="15" font-weight="700">${esc((stamped ? 'FILED — ' : 'DESK 04 / ') + 'DAY ' + String(pic.day).padStart(2, '0') + ' / ' + pic.ward.toUpperCase())}</text>
    <rect x="${120 + sx}" y="107" width="992" height="76" fill="#0d0f12"/>
    <text x="${186 + sx}" y="160" fill="#f6ecd4" font-family="Impact, sans-serif" font-size="40">${esc((stamped ? opt.label : card.title).toUpperCase())}</text>
    ${lines.map((l, i) => `<text x="${186 + sx}" y="${222 + i * (bodyPx * 1.15)}" fill="#0d0f12" font-family="monospace" font-size="${bodyPx}">${esc(l)}</text>`).join('')}
    ${stamped ? `<rect x="838" y="43" width="268" height="80" fill="#c4291c"/><text x="972" y="96" fill="#f6ecd4" font-family="Impact, sans-serif" font-size="34" text-anchor="middle">FILED 003</text>` : ''}
    ${choices}
    ${drawPic(pic, stamped, 0)}
    <text x="16" y="706" fill="#f6ecd4" font-family="monospace" font-size="12">${esc(pic.id)} | ${stamped ? 'STAMPED (2.5x+)' : 'CHOOSING (1.5x+)'} | ${scalePct}% text</text>
  </svg>`;
}

const imgs = [];
for (const pic of pics) {
  const card = docket.find(c => c.id === pic.id);
  for (const pct of [100, 120]) {
    for (const stamped of [false, true]) {
      const fn = `${pic.id}-${stamped ? 'stamped' : 'card'}-${pct}.svg`;
      fs.writeFileSync(path.join(outDir, fn), pageSvg(pic, card, stamped, pct), 'utf8');
      imgs.push(`<figure><img src="${fn}" alt="${esc(fn)}"><figcaption>${esc(fn)}</figcaption></figure>`);
    }
  }
}

fs.writeFileSync(path.join(outDir, 'index.html'), `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D58 1280x720 Page Previews</title><style>body{margin:0;padding:14px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;letter-spacing:.04em}main{display:grid;grid-template-columns:repeat(auto-fit,minmax(320px,1fr));gap:14px}figure{margin:0;background:#1e2026;padding:8px;border:1px solid #4a5055}img{width:100%;height:auto;display:block}figcaption{margin-top:6px;font-size:12px;font-family:monospace}</style></head><body><h1>D58 Full-Page Previews (1280x720, 100% &amp; 120%)</h1><main>${imgs.join('')}</main></body></html>`, 'utf8');
console.log(`Generated ${imgs.length} full-page previews -> ${path.join(outDir, 'index.html')}`);
