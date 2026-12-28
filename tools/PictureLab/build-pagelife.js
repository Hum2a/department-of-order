// Generates standalone HTML preview for all 23 D109 living page scenes using REAL PageLife.json
// AND REAL D102 Icons.json, matching UI/PageDress.cs shape rules exactly (filled ovals, rects, slabs, polys, icons).
const fs = require('fs');
const path = require('path');

const pages = JSON.parse(fs.readFileSync(path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json'), 'utf8')).pages;
const icons = JSON.parse(fs.readFileSync(path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/Icons.json'), 'utf8')).icons;
const outDir = path.resolve(__dirname, 'out/pagelife');
fs.mkdirSync(outDir, { recursive: true });

const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D109 — Rich Living Pages Preview (Real Icons + Wheel Safe Zone)</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:6px; margin:8px 0 12px; }
  button, select { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  svg { background:#0d0f12; border:3px solid #e8ac57; display:block; max-width:100%; }
  .meta { font-family:monospace; font-size:12px; color:#e8ac57; margin-top:8px; }
</style></head>
<body>
<h1>D109 &mdash; 23 Rich Living Page Scenes (Real Game Shapes &amp; Icons)</h1>
<div class="bar">
  <select id="sel"></select>
  <button id="d1" class="on">Day 1</button><button id="d5">Day 5</button><button id="d10">Day 10</button>
  <button id="city-ok" class="on">Good/Loyal</button><button id="city-bad">Low Order</button><button id="city-hot">High Heat</button>
  <button id="t-after" class="on">After (dressed)</button><button id="t-still">Reduced motion</button><button id="t-hc">High contrast</button>
</div>
<svg id="svg" viewBox="0 0 1280 720" width="1024" height="576"></svg>
<div class="meta" id="meta"></div>
<script>
const PAGES = ${JSON.stringify(pages)};
const ICONS = Object.fromEntries(${JSON.stringify(icons)}.map(i => [i.id, i]));
let pg = PAGES[1], day = 1, city = 'ok', after = true, still = false, hc = false;
const sel = document.getElementById('sel');
PAGES.forEach((p, i) => { const o = document.createElement('option'); o.value=i; o.textContent=\`\${p.id} (\${p.props.length} pieces — \${p.mood})\`; if(p===pg) o.selected=true; sel.appendChild(o); });
sel.onchange = e => pg = PAGES[+e.target.value];
const setBtn = (ids, on) => ids.forEach(i => document.getElementById(i).classList.toggle('on', i===on));
document.getElementById('d1').onclick = () => { day=1; setBtn(['d1','d5','d10'],'d1'); };
document.getElementById('d5').onclick = () => { day=5; setBtn(['d1','d5','d10'],'d5'); };
document.getElementById('d10').onclick = () => { day=10; setBtn(['d1','d5','d10'],'d10'); };
document.getElementById('city-ok').onclick = () => { city='ok'; setBtn(['city-ok','city-bad','city-hot'],'city-ok'); };
document.getElementById('city-bad').onclick = () => { city='bad'; setBtn(['city-ok','city-bad','city-hot'],'city-bad'); };
document.getElementById('city-hot').onclick = () => { city='hot'; setBtn(['city-ok','city-bad','city-hot'],'city-hot'); };
document.getElementById('t-after').onclick = e => { after=!after; e.target.classList.toggle('on',after); };
document.getElementById('t-still').onclick = e => { still=!still; e.target.classList.toggle('on',still); };
document.getElementById('t-hc').onclick = e => { hc=!hc; e.target.classList.toggle('on',hc); };

function renderIcon(id, x, y, w) {
  const ic = ICONS[id]; if (!ic) return '';
  const sc = w / 64;
  return \`<g transform="translate(\${x},\${y}) scale(\${sc})">\` + ic.shapes.map(s => {
    const col = '#' + s.c;
    if (s.t==='rect') return \`<rect x="\${s.x}" y="\${s.y}" width="\${s.w}" height="\${s.h}" fill="\${col}"/>\`;
    if (s.t==='slab') { const l=s.lean||0; return \`<polygon points="\${s.x+l},\${s.y} \${s.x+s.w+l},\${s.y} \${s.x+s.w-l},\${s.y+s.h} \${s.x-l},\${s.y+s.h}" fill="\${col}"/>\`; }
    if (s.t==='oval') return \`<ellipse cx="\${s.x}" cy="\${s.y}" rx="\${s.rx}" ry="\${s.ry}" fill="\${col}"/>\`;
    if (s.t==='poly') return \`<polygon points="\${s.p.join(' ')}" fill="\${col}"/>\`;
    return '';
  }).join('') + '</g>';
}

function shape(pr, t) {
  const dx = (!still && pr.motion==='drift') ? Math.sin(t*0.7)*10 : 0;
  const dy = (!still && pr.motion==='bob') ? Math.sin(t*1.8)*3 : 0;
  const rot = (pr.rot||0) + (city==='bad'?-4:0) + (!still && pr.motion==='sway'?Math.sin(t*1.4)*3.5:0);
  const col = '#' + pr.c;
  if (pr.t==='poly' && pr.p) return \`<polygon points="\${pr.p.join(' ')}" fill="\${col}"/>\`;
  if (pr.t==='rect' || pr.t==='slab') return \`<rect x="\${pr.x+dx}" y="\${pr.y+dy}" width="\${pr.w}" height="\${pr.h}" fill="\${col}" transform="rotate(\${rot} \${pr.x+pr.w/2} \${pr.y+pr.h/2})"/>\`;
  if (pr.t==='oval') return \`<ellipse cx="\${pr.x+dx}" cy="\${pr.y+dy}" rx="\${pr.w/2}" ry="\${pr.h/2}" fill="\${col}"/>\`;
  if (pr.t==='icon') return \`<g transform="rotate(\${rot} \${pr.x+pr.w/2} \${pr.y+pr.h/2})">\${renderIcon(pr.icon, pr.x+dx, pr.y+dy, pr.w)}</g>\`;
  return '';
}

function tick(now) {
  const t = now/1000;
  const ord = city==='bad'?30:55, heat = city==='hot'?68:34, loy = city==='ok'?62:45;
  const active = (after && !hc) ? pg.props.filter(pr => day>=pr.minDay && heat>=pr.minHeat && ord<=pr.maxOrder && loy>=pr.minLoyalty) : [];
  let s = \`<rect width="1280" height="720" fill="\${hc?'#000':'#0d0f12'}"/>\`;
  s += active.filter(p=>p.layer==='behind').map(p=>shape(p,t)).join('');
  const sr = pg.safe;
  s += \`<rect x="\${sr.x}" y="\${sr.y}" width="\${sr.w}" height="\${sr.h}" fill="\${hc?'#fff':'#f6ecd4'}" stroke="#0d0f12" stroke-width="5"/>\`;
  s += \`<text x="\${sr.x+28}" y="\${sr.y+54}" font-family="Impact,sans-serif" font-size="30" fill="#0d0f12">\${pg.id.toUpperCase()} / REAL SAFE RECT</text>\`;
  s += \`<text x="\${sr.x+28}" y="\${sr.y+86}" font-family="monospace" font-size="15" fill="#24282d">Mood: \${pg.mood} · Day \${day} · Shown: \${active.length}/\${pg.props.length} · Ord \${ord} · Heat \${heat} · Loy \${loy}</text>\`;
  if (pg.wheelSafe !== false) s += \`<rect x="1020" y="424" width="248" height="248" fill="none" stroke="#e8ac57" stroke-width="3" stroke-dasharray="10 6"/><text x="1144" y="552" text-anchor="middle" font-family="monospace" font-size="13" fill="#e8ac57">STAT WHEEL DOCK</text>\`;
  s += active.filter(p=>p.layer==='front').map(p=>shape(p,t)).join('');
  document.getElementById('svg').innerHTML = s;
  document.getElementById('meta').textContent = \`Page: \${pg.id} | Pieces shown: \${active.length} | High contrast: \${hc?'ON (clean)':'OFF'} | Reduced motion: \${still?'ON':'OFF'}\`;
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);
</script></body></html>`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated real-shape D109 preview ->', path.join(outDir, 'index.html'));
