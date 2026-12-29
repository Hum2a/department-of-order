// Generates standalone HTML preview for all 24 D109 round-3 living page scenes:
//   - Single-page live inspector with real keep-out overlays (paper, wheel, picture, portrait, caption, title icons)
//   - 24-page contact sheet view so every silhouette can be compared side by side at a glance
//   - Matches UI/PageDress.cs shape rules exactly (filled ovals, rects, slabs, polys)
const fs = require('fs');
const path = require('path');

const pages = JSON.parse(fs.readFileSync(path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/PageLife.json'), 'utf8')).pages;
const outDir = path.resolve(__dirname, 'out/pagelife');
fs.mkdirSync(outDir, { recursive: true });

const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D109 Round 3 — 24 Bold Cut-Paper Page Scenes</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:6px; margin:8px 0 12px; align-items:center; }
  button, select { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  #single { background:#0d0f12; border:3px solid #e8ac57; display:block; max-width:100%; }
  .grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(300px,1fr)); gap:12px; margin-top:12px; }
  .card { background:#1e1d23; border:2px solid #4a5055; padding:6px; cursor:pointer; }
  .card:hover { border-color:#e8ac57; }
  .card svg { width:100%; height:auto; display:block; background:#0d0f12; }
  .lbl { font-family:monospace; font-size:11px; color:#e8ac57; margin-top:4px; display:flex; justify-content:space-between; }
  .meta { font-family:monospace; font-size:12px; color:#e8ac57; margin-top:8px; }
</style></head>
<body>
<h1>D109 Round 3 &mdash; 24 Bold Cut-Paper Page Scenes</h1>
<div class="bar">
  <select id="sel"></select>
  <button id="v-single" class="on">Full page view</button>
  <button id="v-grid">All 24 contact sheet</button>
  <button id="t-ko" class="on">Show keep-out guides</button>
  <button id="t-still">Reduced motion</button>
  <button id="t-hc">High contrast</button>
</div>
<svg id="single" viewBox="0 0 1280 720" width="1120" height="630"></svg>
<div class="meta" id="meta"></div>
<div class="grid" id="grid" style="display:none"></div>
<script>
const PAGES = ${JSON.stringify(pages)};
let pg = PAGES[0], mode = 'single', showKo = true, still = false, hc = false;
const sel = document.getElementById('sel');
PAGES.forEach((p, i) => {
  const o = document.createElement('option');
  o.value = i; o.textContent = \`\${i+1}. \${p.id} (\${p.props.length} pcs — \${p.mood})\`;
  sel.appendChild(o);
});
sel.onchange = e => { pg = PAGES[+e.target.value]; mode = 'single'; syncView(); };
const syncView = () => {
  document.getElementById('single').style.display = mode === 'single' ? 'block' : 'none';
  document.getElementById('meta').style.display = mode === 'single' ? 'block' : 'none';
  document.getElementById('grid').style.display = mode === 'grid' ? 'grid' : 'none';
  document.getElementById('v-single').classList.toggle('on', mode === 'single');
  document.getElementById('v-grid').classList.toggle('on', mode === 'grid');
  if (mode === 'grid') buildGrid();
};
document.getElementById('v-single').onclick = () => { mode='single'; syncView(); };
document.getElementById('v-grid').onclick = () => { mode='grid'; syncView(); };
document.getElementById('t-ko').onclick = e => { showKo=!showKo; e.target.classList.toggle('on',showKo); if(mode==='grid') buildGrid(); };
document.getElementById('t-still').onclick = e => { still=!still; e.target.classList.toggle('on',still); };
document.getElementById('t-hc').onclick = e => { hc=!hc; e.target.classList.toggle('on',hc); if(mode==='grid') buildGrid(); };

function drawProp(pr, t) {
  const col = '#' + pr.c;
  const dx = (!still && pr.motion==='drift') ? Math.sin(t*0.7)*8 : 0;
  const dy = (!still && pr.motion==='bob') ? Math.sin(t*1.8)*3.5 : 0;
  const rot = (pr.rot||0) + (!still && pr.motion==='sway' ? Math.sin(t*1.4)*3 : (!still && pr.motion==='tick' ? (((t*1.5|0)%2)?-2.5:2.5) : 0));
  if (pr.t==='poly' && pr.p) return \`<polygon points="\${pr.p.join(' ')}" fill="\${col}"/>\`;
  if (pr.t==='rect' || pr.t==='slab') return \`<rect x="\${pr.x+dx}" y="\${pr.y+dy}" width="\${pr.w}" height="\${pr.h}" fill="\${col}" transform="rotate(\${rot} \${pr.x+pr.w/2} \${pr.y+pr.h/2})"/>\`;
  if (pr.t==='oval') return \`<ellipse cx="\${pr.x+dx}" cy="\${pr.y+dy}" rx="\${pr.w/2}" ry="\${pr.h/2}" fill="\${col}"/>\`;
  return '';
}

function renderPageSVG(p, t) {
  if (hc) return \`<rect width="1280" height="720" fill="#000"/><rect x="\${p.safe.x}" y="\${p.safe.y}" width="\${p.safe.w}" height="\${p.safe.h}" fill="#fff"/>\`;
  let s = \`<rect width="1280" height="720" fill="#181a1f"/>\`;
  s += p.props.filter(x=>x.layer==='behind').map(x=>drawProp(x,t)).join('');
  // Paper rect
  const sr = p.safe;
  s += \`<rect x="\${sr.x}" y="\${sr.y}" width="\${sr.w}" height="\${sr.h}" fill="#f6ecd4" stroke="#0d0f12" stroke-width="4" opacity="0.96"/>\`;
  s += \`<text x="\${sr.x+24}" y="\${sr.y+48}" font-family="Impact,sans-serif" font-size="30" fill="#0d0f12">\${p.id.toUpperCase()}</text>\`;
  s += \`<text x="\${sr.x+24}" y="\${sr.y+78}" font-family="monospace" font-size="14" fill="#24282d">\${p.mood} · \${p.props.length} pcs · main: \${p.mainProp}</text>\`;
  if (showKo) {
    for (const r of (p.keepOut || [])) {
      s += \`<rect x="\${r.x}" y="\${r.y}" width="\${r.w}" height="\${r.h}" fill="none" stroke="#e8ac57" stroke-width="2.5" stroke-dasharray="10 6"/>\`;
    }
  }
  s += p.props.filter(x=>x.layer==='front').map(x=>drawProp(x,t)).join('');
  return s;
}

function buildGrid() {
  const g = document.getElementById('grid');
  g.innerHTML = '';
  PAGES.forEach((p, i) => {
    const div = document.createElement('div');
    div.className = 'card';
    div.innerHTML = \`<svg viewBox="0 0 1280 720">\${renderPageSVG(p, 0.5)}</svg><div class="lbl"><span>\${i+1}. \${p.id}</span><span>\${p.props.length} pcs</span></div>\`;
    div.onclick = () => { pg = p; sel.value = i; mode = 'single'; syncView(); };
    g.appendChild(div);
  });
}

function tick(now) {
  if (mode === 'single') {
    const t = now / 1000;
    document.getElementById('single').innerHTML = renderPageSVG(pg, t);
    document.getElementById('meta').textContent = \`Page: \${pg.id} | Main prop: \${pg.mainProp} | Pieces: \${pg.props.length}/30 | Live: \${pg.props.filter(x=>x.motion!=='none').length}/12\`;
  }
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);
</script></body></html>`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated round-3 24-page D109 preview ->', path.join(outDir, 'index.html'));
