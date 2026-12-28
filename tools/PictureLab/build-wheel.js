// Generates standalone interactive HTML preview for D103 stat wheel (Badge / Page / Full + Layout A & B).
const fs = require('fs');
const path = require('path');

const iconsPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/Icons.json');
const icons = JSON.parse(fs.readFileSync(iconsPath, 'utf8')).icons.filter(i => i.group === 'measures');
const outDir = path.resolve(__dirname, 'out/wheel');
fs.mkdirSync(outDir, { recursive: true });

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D103 — Ministry Stat Wheel Preview</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .controls { display:grid; grid-template-columns:repeat(auto-fit,minmax(170px,1fr)); gap:8px; margin:10px 0 14px; background:#1e1d23; padding:10px; border-left:5px solid #c4291c; }
  label { display:flex; flex-direction:column; font-size:12px; gap:2px; }
  .bar { display:flex; flex-wrap:wrap; gap:8px; margin-bottom:12px; }
  button { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  .stage { background:#0d0f12; border:3px solid #c4291c; overflow:auto; display:inline-block; }
  .note { font-size:12px; color:#d9ccae; max-width:900px; margin-top:8px; }
</style>
</head>
<body>
<h1>D103 &mdash; Ministry Stat Wheel (Badge / Page / Full)</h1>
<div class="bar">
  <button id="m-badge">Badge (92 px)</button>
  <button id="m-page" class="on">Page (210 px)</button>
  <button id="m-full">Full overlay</button>
  <button id="l-a" class="on">Layout A (bottom-right, preferred)</button>
  <button id="l-b">Layout B (top-right rail)</button>
  <button id="t-hc">High contrast</button>
  <button id="t-rm">Reduced motion</button>
  <button id="t-sz">122% text</button>
</div>
<div class="controls" id="sliders"></div>
<div class="stage"><svg id="svg" viewBox="0 0 1280 720" width="1024" height="576"></svg></div>
<p class="note" id="desc"></p>
<p class="note"><strong>Layout recommendation:</strong> <strong>Layout A</strong> (bottom-right dock, centre <code>1148, 540</code>) stays clear of the right-side case picture (<code>x &gt;= 980, y 128..392</code>) AND clear of all choice rows (<code>x 110..950, y &gt;= 368</code>). Layout B crowds the case picture on pinned-corner cards.</p>
<script>
const NAMES = ['Credits','Order','Loyalty','Services','Heat','Trust'];
const ICONS = ${JSON.stringify(icons)};
const COMMENTS = [
  ['The biscuit tin echoes. Sable is listening.','Enough coins to keep the kettle lukewarm.','Suspiciously solvent. Audit recommended.'],
  ['Queues now bend into decorative spirals.','Citizens walk in a polite, dull rectangle.','Every pavement tile is aligned to Tuesday.'],
  ['Portrait dustings are falling behind quota.','The Ministry is tolerated on dry mornings.','Applause starts before the joke is read.'],
  ['The tap squeaks twice and offers a theory.','Trams arrive roughly within the right hour.','Public water briefly exceeds room temperature.'],
  ['The kettle lid is negotiating with the ceiling.','A manageable murmur outside the grille.','Unnervingly calm. Someone lost the siren.'],
  ['Promises are filed under Fiction (Pending).','Signatures dry before anyone notices.','People believe the sign about the lift.']
];
let vals = [12, 55, 45, 50, 34, 40];
let preview = [-3, 4, -2, 8, -4, 3];
let mode = 'page', layout = 'A', hc = false, rm = false, ts = 1.0;

const inTrouble = (i, v) => i===0?v<2:i===1?v<36:i===2?v<40:i===3?v<36:i===4?v>=65:v<42;
const tFill = i => i===0?2/14:i===1?0.36:i===2?0.40:i===3?0.36:i===4?0.35:0.42;
const fillOf = (i, v) => i===0?Math.min(1,Math.max(0,v/14)):i===4?(100-v)/100:v/100;

const sl = document.getElementById('sliders');
NAMES.forEach((n, i) => {
  const max = i===0?20:100;
  const lbl = document.createElement('label');
  lbl.innerHTML = \`<span>\${n}: <b id="v\${i}">\${vals[i]}</b></span><input type="range" min="0" max="\${max}" value="\${vals[i]}">\`;
  lbl.querySelector('input').oninput = e => { vals[i] = +e.target.value; document.getElementById('v'+i).textContent = vals[i]; draw(); };
  sl.appendChild(lbl);
});

function iconSVG(ic, cx, cy, sz) {
  const sc = sz / 64;
  return \`<g transform="translate(\${cx-sz/2},\${cy-sz/2}) scale(\${sc})">\` + ic.shapes.map(s => {
    const col = '#' + s.c;
    if (s.t==='rect') return \`<rect x="\${s.x}" y="\${s.y}" width="\${s.w}" height="\${s.h}" fill="\${col}"/>\`;
    if (s.t==='slab') { const l=s.lean||0; return \`<polygon points="\${s.x+l},\${s.y} \${s.x+s.w+l},\${s.y} \${s.x+s.w-l},\${s.y+s.h} \${s.x-l},\${s.y+s.h}" fill="\${col}"/>\`; }
    if (s.t==='oval') return \`<ellipse cx="\${s.x}" cy="\${s.y}" rx="\${s.rx}" ry="\${s.ry}" fill="\${col}"/>\`;
    if (s.t==='poly') return \`<polygon points="\${s.p.join(' ')}" fill="\${col}"/>\`;
    return '';
  }).join('') + '</g>';
}

function drawWheel(cx, cy, size) {
  const cream = hc?'#ffffff':'#f6ecd4', base = hc?'#000000':'#0d0f12', red = hc?'#a31208':'#c4291c';
  const r = size==='badge'?34:size==='page'?64:152;
  const pad = size==='badge'?44:size==='page'?106:236;
  const iconSz = size==='badge'?14:size==='page'?22:34;
  const iconOrb = r + (size==='badge'?9:size==='page'?19:36);
  const lblOrb = r + (size==='badge'?0:size==='page'?42:74);
  const outer=[], tr=[], vp=[], pp=[];
  let tc = 0, worst = 0, wf = 9;
  for (let i=0;i<6;i++) {
    const ang = (-93 + i*60) * Math.PI / 180;
    const f = fillOf(i, vals[i]), pf = fillOf(i, Math.max(0, Math.min(100, vals[i]+preview[i])));
    if (f < wf) { wf = f; worst = i; }
    if (inTrouble(i, vals[i])) tc++;
    outer.push([cx+Math.cos(ang)*r, cy+Math.sin(ang)*r]);
    tr.push([cx+Math.cos(ang)*r*tFill(i), cy+Math.sin(ang)*r*tFill(i)]);
    vp.push([cx+Math.cos(ang)*r*f, cy+Math.sin(ang)*r*f]);
    pp.push([cx+Math.cos(ang)*r*pf, cy+Math.sin(ang)*r*pf]);
  }
  const fCol = tc>0 ? red+'cc' : '#17594dcc';
  let out = \`<rect x="\${cx-pad+5}" y="\${cy-pad+6}" width="\${pad*2}" height="\${pad*2}" fill="\${base}"/>\`;
  out += \`<rect x="\${cx-pad-2}" y="\${cy-pad-2}" width="\${pad*2+4}" height="\${pad*2+4}" fill="\${base}"/>\`;
  out += \`<rect x="\${cx-pad}" y="\${cy-pad}" width="\${pad*2}" height="\${pad*2}" fill="\${cream}"/>\`;
  out += \`<polygon points="\${outer.map(p=>p.join(',')).join(' ')}" fill="#24282d"/>\`;
  out += \`<polygon points="\${tr.map(p=>p.join(',')).join(' ')}" fill="\${red}44"/>\`;
  out += \`<polygon points="\${vp.map(p=>p.join(',')).join(' ')}" fill="\${fCol}"/>\`;
  out += \`<polygon points="\${pp.map(p=>p.join(',')).join(' ')}" fill="none" stroke="#e8ac57" stroke-width="2.5" stroke-dasharray="6 4"/>\`;
  for (let i=0;i<6;i++) {
    const ang = (-93 + i*60) * Math.PI / 180;
    const trb = inTrouble(i, vals[i]);
    out += \`<line x1="\${cx}" y1="\${cy}" x2="\${outer[i][0]}" y2="\${outer[i][1]}" stroke="\${base}" stroke-width="2"/>\`;
    out += trb
      ? \`<rect x="\${vp[i][0]-5}" y="\${vp[i][1]-5}" width="10" height="10" fill="\${red}"/><rect x="\${vp[i][0]-2}" y="\${vp[i][1]-2}" width="4" height="4" fill="\${cream}"/>\`
      : \`<rect x="\${vp[i][0]-3}" y="\${vp[i][1]-3}" width="6" height="6" fill="#e8ac57"/>\`;
    if (size !== 'badge') {
      out += iconSVG(ICONS[i], cx+Math.cos(ang)*iconOrb, cy+Math.sin(ang)*iconOrb, iconSz);
      const txt = (i===0&&vals[i]>14?vals[i]+'+':vals[i]) + (trb?'!':'');
      out += \`<text x="\${cx+Math.cos(ang)*lblOrb}" y="\${cy+Math.sin(ang)*lblOrb+4}" text-anchor="middle" font-family="monospace" font-weight="700" font-size="\${(size==='full'?16:13)*ts}" fill="\${trb?red:base}">\${size==='full'?NAMES[i]+' '+txt:txt}</text>\`;
    }
  }
  document.getElementById('desc').textContent = \`Accessible summary: \${NAMES.map((n,i)=>n+' '+(i===0&&vals[i]>14?vals[i]+'+':vals[i])).join(', ')}. Weakest: \${NAMES[worst]}. Trouble count: \${tc}.\`;
  return out;
}

function draw() {
  const svg = document.getElementById('svg');
  const cream = hc?'#ffffff':'#f6ecd4', base = hc?'#000000':'#0d0f12', red = hc?'#a31208':'#c4291c';
  let s = \`<rect width="1280" height="720" fill="\${base}"/>\`;
  if (mode === 'full') {
    s += \`<rect x="48" y="42" width="1184" height="636" fill="\${cream}"/>\`;
    s += \`<rect x="68" y="58" width="1144" height="48" fill="\${base}"/><text x="86" y="90" font-family="Impact,sans-serif" font-size="24" fill="\${cream}">CITY LEDGER / DAY 04 / COMMISSIONER</text>\`;
    s += drawWheel(440, 368, 'full');
    s += \`<rect x="740" y="128" width="456" height="466" fill="\${base}"/><rect x="744" y="132" width="448" height="458" fill="\${cream}"/>\`;
    for (let i=0;i<6;i++) {
      const trb = inTrouble(i, vals[i]), tier = trb?0:(fillOf(i,vals[i])>=0.65?2:1);
      const y = 150 + i*64;
      s += iconSVG(ICONS[i], 772, y+22, 30);
      s += \`<text x="796" y="\${y+18}" font-family="monospace" font-weight="700" font-size="\${15*ts}" fill="\${trb?red:base}">\${NAMES[i]} \${i===0&&vals[i]>14?vals[i]+'+':vals[i]}\${trb?' [TROUBLE]':''}</text>\`;
      s += \`<text x="796" y="\${y+38}" font-family="monospace" font-size="\${12*ts}" fill="#24282d">\${COMMENTS[i][tier]}</text>\`;
    }
    s += \`<text x="968" y="566" text-anchor="middle" font-family="monospace" font-weight="700" font-size="16" fill="\${base}">Ceremony 42   Works 38   Ledger 35</text>\`;
  } else {
    // Real case-page mock footprint
    s += \`<rect x="52" y="64" width="908" height="584" fill="\${cream}"/>\`;
    s += \`<rect x="76" y="88" width="858" height="56" fill="\${base}"/><text x="96" y="125" font-family="Impact,sans-serif" font-size="28" fill="\${cream}">01 THE CEREMONIAL LOAF</text>\`;
    s += \`<rect x="980" y="128" width="276" height="240" fill="#e8ac57" stroke="\${base}" stroke-width="5"/><text x="1118" y="252" text-anchor="middle" font-family="Impact,sans-serif" font-size="20" fill="\${base}">CASE PICTURE (x&gt;=980)</text>\`;
    for (let k=0;k<3;k++) {
      const y = 368 + k*78;
      s += \`<rect x="86" y="\${y}" width="844" height="62" fill="\${k===0?red:base}"/><text x="108" y="\${y+38}" font-family="monospace" font-weight="700" font-size="18" fill="\${cream}">OPTION 0\${k+1} (y&gt;=368)</text>\`;
    }
    if (mode === 'badge') s += drawWheel(1214, 650, 'badge');
    else s += drawWheel(layout==='A'?1148:1148, layout==='A'?540:250, 'page');
  }
  svg.innerHTML = s;
}

const bind = (id, fn) => document.getElementById(id).onclick = e => { fn(e.target); draw(); };
bind('m-badge', b => { mode='badge'; ['m-badge','m-page','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===b.id)); });
bind('m-page', b => { mode='page'; ['m-badge','m-page','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===b.id)); });
bind('m-full', b => { mode='full'; ['m-badge','m-page','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===b.id)); });
bind('l-a', b => { layout='A'; document.getElementById('l-a').classList.add('on'); document.getElementById('l-b').classList.remove('on'); });
bind('l-b', b => { layout='B'; document.getElementById('l-b').classList.add('on'); document.getElementById('l-a').classList.remove('on'); });
bind('t-hc', b => { hc=!hc; b.classList.toggle('on',hc); });
bind('t-rm', b => { rm=!rm; b.classList.toggle('on',rm); });
bind('t-sz', b => { ts=ts===1?1.22:1; b.classList.toggle('on',ts>1); });
draw();
</script>
</body>
</html>`;
const outPath = path.join(outDir, 'index.html');
fs.writeFileSync(outPath, html, 'utf8');
console.log('Generated D103 stat wheel preview ->', outPath);
