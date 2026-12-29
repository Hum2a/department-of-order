// Generates interactive HTML preview for D103 showing THREE distinct wheel designs
// on the REAL Flow.cs case page layout (x=100..1005, y=368 choices, picture on right).
const fs = require('fs');
const path = require('path');

const iconsPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/Icons.json');
const icons = JSON.parse(fs.readFileSync(iconsPath, 'utf8')).icons.filter(i => i.group === 'measures');
const outDir = path.resolve(__dirname, 'out/wheel');
fs.mkdirSync(outDir, { recursive: true });

const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D103 — Three Stat Wheel Designs on Real Flow.cs Case Layout</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:6px; margin:8px 0 10px; }
  button { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  .controls { display:grid; grid-template-columns:repeat(auto-fit,minmax(160px,1fr)); gap:8px; margin-bottom:10px; background:#1e1d23; padding:10px; border-left:5px solid #e8ac57; }
  label { display:flex; flex-direction:column; font-size:12px; gap:2px; }
  svg { background:#0d0f12; border:3px solid #e8ac57; display:block; max-width:100%; }
  .note { font-size:12px; color:#d9ccae; max-width:960px; margin-top:8px; line-height:1.45; }
</style></head>
<body>
<h1>D103 &mdash; Three Stat Wheel Designs (Real Flow.cs Case Page Layout)</h1>
<div class="bar">
  <button id="d-a" class="on">Design A: Brass &amp; Seal Dial (chosen)</button>
  <button id="d-b">Design B: Stamped Docket Card</button>
  <button id="d-c">Design C: Torn Survey Disc</button>
  <button id="m-page" class="on">Page (248 px)</button>
  <button id="m-badge">Badge (88 px)</button>
  <button id="m-full">Full overlay</button>
  <button id="t-sz">122% text</button>
  <button id="t-hc">High contrast</button>
</div>
<div class="controls" id="sliders"></div>
<svg id="svg" viewBox="0 0 1280 720" width="1024" height="576"></svg>
<p class="note"><strong>Why Design A (Brass &amp; Seal Dial) was chosen:</strong> The bevelled octagonal gold bezel and corner rivets feel like a heavy Ministry instrument bolted beside Desk 04, while staying calm teal until 3+ spokes enter trouble (no more all-red Day 1 wheel). All six numbers sit strictly inside the dial at 90%, 100%, and 122% text scale.</p>
<script>
const NAMES = ['Credits','Order','Loyalty','Services','Heat','Trust'];
const ICONS = ${JSON.stringify(icons)};
let vals = [12, 55, 45, 50, 34, 40]; // Real Day 1 Shift(391) starting values!
let design = 'A', mode = 'page', ts = 1.0, hc = false;
const inTrouble = (i, v) => i===0?v<2:i===1?v<36:i===2?v<40:i===3?v<36:i===4?v>=65:v<42;
const tFill = i => i===0?2/14:i===1?0.36:i===2?0.40:i===3?0.36:i===4?0.35:0.42;
const fillOf = (i, v) => i===0?Math.min(1,Math.max(0,v/14)):i===4?(100-v)/100:v/100;
const visR = f => 0.16 + 0.84 * Math.max(0, Math.min(1, f));

const sl = document.getElementById('sliders');
NAMES.forEach((n, i) => {
  const lbl = document.createElement('label');
  lbl.innerHTML = \`<span>\${n}: <b id="v\${i}">\${vals[i]}</b></span><input type="range" min="0" max="\${i===0?20:100}" value="\${vals[i]}">\`;
  lbl.querySelector('input').oninput = e => { vals[i]=+e.target.value; document.getElementById('v'+i).textContent=vals[i]; draw(); };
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

const oct = (cx, cy, h, c) => \`\${cx-h+c},\${cy-h} \${cx+h-c},\${cy-h} \${cx+h},\${cy-h+c} \${cx+h},\${cy+h-c} \${cx+h-c},\${cy+h} \${cx-h+c},\${cy+h} \${cx-h},\${cy+h-c} \${cx-h},\${cy-h+c}\`;

function drawWheel(cx, cy, sz) {
  const cream = hc?'#fff':'#f6ecd4', base = hc?'#000':'#0d0f12', red = hc?'#a31208':'#c4291c', gold = '#e8ac57';
  const pad = sz==='badge'?44:sz==='page'?124:264;
  const r = sz==='badge'?31:sz==='page'?54:138;
  const iconSz = sz==='badge'?14:sz==='page'?22:32;
  const iconOrb = r + (sz==='badge'?8:sz==='page'?18:34);
  const lblOrb = r + (sz==='badge'?0:sz==='page'?42:72);
  let out = '';
  if (design === 'A') {
    const bv = pad * 0.14;
    out += \`<polygon points="\${oct(cx+5,cy+6,pad,bv)}" fill="\${base}"/>\`;
    out += \`<polygon points="\${oct(cx,cy,pad+1,bv)}" fill="\${base}"/>\`;
    out += \`<polygon points="\${oct(cx,cy,pad-4,bv*0.9)}" fill="\${gold}"/>\`;
    out += \`<polygon points="\${oct(cx,cy,pad-10,bv*0.8)}" fill="\${cream}"/>\`;
  } else if (design === 'B') {
    out += \`<rect x="\${cx-pad+6}" y="\${cy-pad+6}" width="\${pad*2}" height="\${pad*2}" fill="\${base}"/>\`;
    out += \`<rect x="\${cx-pad}" y="\${cy-pad}" width="\${pad*2}" height="\${pad*2}" fill="\${cream}" stroke="\${base}" stroke-width="5"/>\`;
    out += \`<rect x="\${cx-pad}" y="\${cy-pad}" width="\${pad*2}" height="18" fill="\${red}"/>\`;
  } else {
    out += \`<circle cx="\${cx+4}" cy="\${cy+5}" r="\${pad}" fill="\${base}"/>\`;
    out += \`<circle cx="\${cx}" cy="\${cy}" r="\${pad}" fill="\${cream}" stroke="\${base}" stroke-width="6" stroke-dasharray="22 5"/>\`;
  }
  const outer=[], mid=[], tr=[], vp=[]; let tc = 0;
  for (let i=0;i<6;i++) {
    const ang = (-93 + i*60)*Math.PI/180;
    const f = fillOf(i, vals[i]); if (inTrouble(i, vals[i])) tc++;
    outer.push([cx+Math.cos(ang)*r, cy+Math.sin(ang)*r]);
    mid.push([cx+Math.cos(ang)*r*visR(0.65), cy+Math.sin(ang)*r*visR(0.65)]);
    tr.push([cx+Math.cos(ang)*r*visR(tFill(i)), cy+Math.sin(ang)*r*visR(tFill(i))]);
    vp.push([cx+Math.cos(ang)*r*visR(f), cy+Math.sin(ang)*r*visR(f)]);
  }
  out += \`<polygon points="\${outer.map(p=>p.join(',')).join(' ')}" fill="#24282d"/>\`;
  out += \`<polygon points="\${mid.map(p=>p.join(',')).join(' ')}" fill="#343a40"/>\`;
  out += \`<polygon points="\${tr.map(p=>p.join(',')).join(' ')}" fill="\${red}33"/>\`;
  out += \`<polygon points="\${vp.map(p=>p.join(',')).join(' ')}" fill="\${tc>=3?red+'cc':'#17594dcc'}"/>\`;
  for (let i=0;i<6;i++) {
    const ang = (-93+i*60)*Math.PI/180, trb = inTrouble(i, vals[i]);
    out += \`<line x1="\${cx}" y1="\${cy}" x2="\${outer[i][0]}" y2="\${outer[i][1]}" stroke="\${trb?red:base}" stroke-width="\${trb?3:1.8}"/>\`;
    out += trb
      ? \`<rect x="\${vp[i][0]-5.5}" y="\${vp[i][1]-5.5}" width="11" height="11" fill="\${red}"/><rect x="\${vp[i][0]-2}" y="\${vp[i][1]-2}" width="4" height="4" fill="\${cream}"/>\`
      : \`<rect x="\${vp[i][0]-3}" y="\${vp[i][1]-3}" width="6" height="6" fill="\${gold}"/>\`;
    if (sz !== 'badge') {
      out += iconSVG(ICONS[i], cx+Math.cos(ang)*iconOrb, cy+Math.sin(ang)*iconOrb, iconSz);
      const lw = (sz==='full'?104:44)*ts, lh = (sz==='full'?28:18)*ts;
      let lx = cx + Math.cos(ang)*lblOrb - lw/2, ly = cy + Math.sin(ang)*lblOrb - lh/2;
      if (sz==='page') { if(i===0) ly-=5; if(i===3) ly+=5; }
      lx = Math.max(cx-pad+6, Math.min(cx+pad-6-lw, lx));
      ly = Math.max(cy-pad+6, Math.min(cy+pad-6-lh, ly));
      const txt = (i===0&&vals[i]>14?vals[i]+'+':vals[i]) + (trb&&sz==='page'?'!':'');
      if (trb) out += \`<rect x="\${lx}" y="\${ly}" width="\${lw}" height="\${lh}" fill="\${red}"/>\`;
      out += \`<text x="\${lx+lw/2}" y="\${ly+lh*0.72}" text-anchor="middle" font-family="monospace" font-weight="700" font-size="\${(sz==='full'?15:13)*ts}" fill="\${trb?cream:base}">\${sz==='full'?NAMES[i]+' '+txt:txt}</text>\`;
    }
  }
  return out;
}

function draw() {
  let s = \`<rect width="1280" height="720" fill="#0d0f12"/>\`;
  if (mode === 'full') {
    s += \`<rect x="48" y="42" width="1184" height="636" fill="#f6ecd4"/><rect x="68" y="58" width="1144" height="48" fill="#0d0f12"/>\`;
    s += \`<text x="86" y="90" font-family="Impact,sans-serif" font-size="24" fill="#f6ecd4">CITY LEDGER / DAY 01 / CLERK</text>\`;
    s += drawWheel(400, 368, 'full');
  } else {
    // REAL Flow.cs case page coordinates (shiftX = -86 -> x = 100..1005, choices y = 368 + i*63)
    s += \`<rect x="86" y="70" width="918" height="580" fill="#f6ecd4"/>\`;
    s += \`<rect x="100" y="94" width="890" height="54" fill="#0d0f12"/><text x="118" y="130" font-family="Impact,sans-serif" font-size="26" fill="#f6ecd4">01 THE CEREMONIAL LOAF (Flow.cs x=100..1005)</text>\`;
    for (let k=0;k<3;k++) {
      const y = 368 + k*63;
      s += \`<rect x="100" y="\${y}" width="905" height="59" fill="\${k===0?'#c4291c':'#0d0f12'}"/><text x="118" y="\${y+36}" font-family="monospace" font-weight="700" font-size="16" fill="#f6ecd4">OPTION 0\${k+1} (x=100, w=905, y=\${y})</text>\`;
    }
    s += \`<rect x="1022" y="148" width="234" height="218" fill="#e8ac57" stroke="#0d0f12" stroke-width="4"/><text x="1139" y="262" text-anchor="middle" font-family="Impact,sans-serif" font-size="18" fill="#0d0f12">CASE PICTURE</text>\`;
    s += drawWheel(mode==='badge'?1214:1144, mode==='badge'?650:548, mode);
  }
  document.getElementById('svg').innerHTML = s;
}
const b = (id, fn) => document.getElementById(id).onclick = e => { fn(e.target); draw(); };
b('d-a', t => { design='A'; ['d-a','d-b','d-c'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('d-b', t => { design='B'; ['d-a','d-b','d-c'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('d-c', t => { design='C'; ['d-a','d-b','d-c'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('m-page', t => { mode='page'; ['m-page','m-badge','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('m-badge', t => { mode='badge'; ['m-page','m-badge','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('m-full', t => { mode='full'; ['m-page','m-badge','m-full'].forEach(x=>document.getElementById(x).classList.toggle('on',x===t.id)); });
b('t-sz', t => { ts=ts===1?1.22:1; t.classList.toggle('on',ts>1); });
b('t-hc', t => { hc=!hc; t.classList.toggle('on',hc); });
draw();
</script></body></html>`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated D103 3-design preview ->', path.join(outDir, 'index.html'));
