// Single-source-of-truth HTML preview for D104: plays REAL frames exported by Validation/WheelChecks.cs
// directly from Core/WheelShow.Evaluate (zero duplicate animation math).
const fs = require('fs');
const path = require('path');

const outDir = path.resolve(__dirname, 'out/wheel-show');
const framesPath = path.join(outDir, 'frames.json');
if (!fs.existsSync(framesPath)) {
  console.error('Run dotnet run --project Validation/Verify.csproj first to export frames.json');
  process.exit(1);
}
const data = JSON.parse(fs.readFileSync(framesPath, 'utf8'));

const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D104 — Real WheelShow.Evaluate Frames Preview</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:6px; margin:10px 0 12px; }
  button { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  svg { background:#0d0f12; border:3px solid #e8ac57; display:block; max-width:100%; }
  .meta { font-family:monospace; font-size:12px; color:#e8ac57; margin-top:8px; }
</style></head>
<body>
<h1>D104 &mdash; Real Exported Frames (from C# WheelShow.Evaluate)</h1>
<div class="bar" id="variants"></div>
<div class="bar">
  <button id="s-1" class="on">1x speed</button><button id="s-05">0.5x</button><button id="s-025">0.25x</button>
  <button id="t-rm">Reduced motion</button><button id="b-replay">Replay</button>
</div>
<svg id="svg" viewBox="0 0 640 420" width="640" height="420"></svg>
<div class="meta" id="meta"></div>
<script>
const SCENARIOS = ${JSON.stringify(data.scenarios)};
const visR = f => 0.16 + 0.84 * Math.max(0, Math.min(1, f));
const oct = (h, c) => \`\${-h+c},\${-h} \${h-c},\${-h} \${h},\${-h+c} \${h},\${h-c} \${h-c},\${h} \${-h+c},\${h} \${-h},\${h-c} \${-h},\${-h+c}\`;
let cur = SCENARIOS[1], speed = 1, rm = false, start = performance.now()/1000;
const vb = document.getElementById('variants');
SCENARIOS.forEach(sc => {
  const b = document.createElement('button'); b.textContent = sc.name; if (sc===cur) b.className='on';
  b.onclick = () => { cur=sc; start=performance.now()/1000; [...vb.children].forEach(x=>x.classList.toggle('on',x===b)); };
  vb.appendChild(b);
});
const setSpd = (s, id) => { speed=s; ['s-1','s-05','s-025'].forEach(x=>document.getElementById(x).classList.toggle('on',x===id)); };
document.getElementById('s-1').onclick = () => setSpd(1,'s-1');
document.getElementById('s-05').onclick = () => setSpd(0.5,'s-05');
document.getElementById('s-025').onclick = () => setSpd(0.25,'s-025');
document.getElementById('t-rm').onclick = e => { rm=!rm; e.target.classList.toggle('on',rm); start=performance.now()/1000; };
document.getElementById('b-replay').onclick = () => { start=performance.now()/1000; };

function tick(now) {
  const t = Math.min(cur.dur, (now/1000 - start) * speed);
  const idx = rm ? cur.frames.length - 1 : Math.min(cur.frames.length - 1, Math.floor((t / cur.dur) * (cur.frames.length - 1)));
  const f = cur.frames[idx];
  const cx = 320 + f.ox, cy = 225 + f.oy, r = 92;
  let out = \`<g transform="translate(\${cx},\${cy}) rotate(\${f.rot}) scale(\${f.sc})">\`;
  if (f.pa > 0.05) out += \`<polygon points="-138,-112 142,-124 132,126 -134,116" fill="\${cur.id==='promo'?'#e8ac57':'#c4291c'}" opacity="\${f.pa}"/>\`;
  out += \`<polygon points="\${oct(124,17)}" fill="#0d0f12"/><polygon points="\${oct(120,16)}" fill="#e8ac57"/><polygon points="\${oct(114,14)}" fill="#f6ecd4"/>\`;
  const outer=[], pts=[]; let tc = 0;
  for (let i=0;i<6;i++) {
    const ang = (-90 + i*60)*Math.PI/180;
    outer.push([Math.cos(ang)*r, Math.sin(ang)*r]);
    pts.push([Math.cos(ang)*r*visR(f.sp[i].f), Math.sin(ang)*r*visR(f.sp[i].f)]);
    const v = f.sp[i].v;
    if ((i===0&&v<2)||(i===1&&v<36)||(i===2&&v<40)||(i===3&&v<36)||(i===4&&v>=65)||(i===5&&v<42)) tc++;
  }
  out += \`<polygon points="\${outer.map(p=>p.join(',')).join(' ')}" fill="#24282d"/>\`;
  out += \`<polygon points="\${pts.map(p=>p.join(',')).join(' ')}" fill="\${tc>=3?'#c4291ccc':'#17594dcc'}"/>\`;
  for (let i=0;i<6;i++) {
    const sp = f.sp[i], ang = (-90+i*60)*Math.PI/180;
    out += \`<line x1="0" y1="0" x2="\${outer[i][0]}" y2="\${outer[i][1]}" stroke="#0d0f12" stroke-width="2"/>\`;
    if (sp.et) out += \`<polygon points="\${pts[i][0]-12},\${pts[i][1]-6} \${pts[i][0]},\${pts[i][1]+9} \${pts[i][0]+14},\${pts[i][1]-7}" fill="#c4291c"/>\`;
    if (sp.lt) out += \`<rect x="\${pts[i][0]-14}" y="\${pts[i][1]-6}" width="28" height="12" fill="#d9c49c" stroke="#0d0f12"/>\`;
    if (sp.d !== 0) {
      const tx = Math.cos(ang)*(r+36), ty = Math.sin(ang)*(r+36);
      out += \`<rect x="\${tx-28}" y="\${ty-10}" width="56" height="20" fill="\${sp.g?'#17594d':'#c4291c'}" stroke="#0d0f12" stroke-width="2"/>\`;
      out += \`<text x="\${tx}" y="\${ty+4}" text-anchor="middle" font-family="monospace" font-weight="700" font-size="11" fill="#f6ecd4">\${sp.d>0?'+':''}\${sp.d} (\${sp.v})</text>\`;
    }
  }
  out += '</g>';
  if (f.st || rm) out += \`<rect x="220" y="18" width="200" height="32" fill="\${cur.id==='promo'?'#e8ac57':'#c4291c'}" stroke="#0d0f12" stroke-width="3"/><text x="320" y="40" text-anchor="middle" font-family="Impact,sans-serif" font-size="18" fill="\${cur.id==='promo'?'#0d0f12':'#f6ecd4'}">\${cur.stamp}</text>\`;
  document.getElementById('svg').innerHTML = out;
  document.getElementById('meta').textContent = \`Scenario: \${cur.name} | real C# frame \${idx+1}/\${cur.frames.length} | t=\${f.t.toFixed(2)}s | rot=\${f.rot.toFixed(1)}° sc=\${f.sc.toFixed(2)}\`;
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);
</script></body></html>`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated single-source D104 preview ->', path.join(outDir, 'index.html'));
