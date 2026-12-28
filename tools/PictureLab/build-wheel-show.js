// Generates interactive HTML preview for D104 stat-wheel change animations (all 8 variants, 1x/0.5x/0.25x, reduced motion).
const fs = require('fs');
const path = require('path');

const outDir = path.resolve(__dirname, 'out/wheel-show');
fs.mkdirSync(outDir, { recursive: true });

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D104 — Stat Wheel Reactions Preview</title>
<style>
  body { margin:0; padding:16px; background:#141317; color:#f6ecd4; font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:6px; margin:10px 0 12px; }
  button { background:#2a2830; color:#f6ecd4; border:2px solid #f6ecd4; padding:5px 10px; font-weight:700; cursor:pointer; }
  button.on { background:#c4291c; border-color:#fff; color:#fff; }
  svg { background:#0d0f12; border:3px solid #c4291c; display:block; max-width:100%; }
  .meta { font-family:monospace; font-size:12px; color:#e8ac57; margin-top:8px; }
</style>
</head>
<body>
<h1>D104 &mdash; Wheel Reactions (Max 1.1 s)</h1>
<div class="bar" id="variants"></div>
<div class="bar">
  <button id="s-1" class="on">1x speed</button>
  <button id="s-05">0.5x speed</button>
  <button id="s-025">0.25x speed</button>
  <button id="t-rm">Reduced motion</button>
  <button id="b-replay">Replay</button>
</div>
<svg id="svg" viewBox="0 0 640 400" width="640" height="400"></svg>
<div class="meta" id="meta"></div>
<script>
const NAMES = ['Cr','Ord','Loy','Svc','Heat','Tru'];
const SCENARIOS = [
  { id:'small', name:'Small (0.5 s)', before:[12,55,45,50,34,40], after:[12,57,44,52,32,41], stamp:'VERY TIDY', dur:0.5 },
  { id:'big', name:'Big (1.1 s)', before:[12,55,45,50,34,40], after:[9,63,45,59,28,44], stamp:'QUOTA MET', dur:1.1 },
  { id:'trouble', name:'Enter trouble', before:[12,40,42,40,60,44], after:[10,32,37,33,69,39], stamp:'SLIGHTLY BAD', dur:1.1 },
  { id:'healed', name:'Leave trouble', before:[1,32,37,33,69,39], after:[4,44,44,42,58,46], stamp:'CONTAINED', dur:1.1 },
  { id:'mixed', name:'Mixed (tips)', before:[12,55,45,50,34,40], after:[9,46,56,41,44,49], stamp:'SUSPICIOUS', dur:1.1 },
  { id:'morning', name:'Morning (sad)', before:[12,55,45,50,34,40], after:[13,49,40,44,41,37], stamp:'MORNING TAX', dur:1.1 },
  { id:'promo', name:'Promotion', before:[12,55,45,50,34,40], after:[14,62,54,54,30,48], stamp:'PROMOTED!', dur:1.1 },
  { id:'demo', name:'Demotion', before:[12,34,42,44,72,38], after:[10,28,36,38,79,32], stamp:'REASSIGNED', dur:1.1 },
];
let cur = SCENARIOS[1], speed = 1, rm = false, start = performance.now()/1000;
const fill = (i, v) => i===0?Math.min(1,v/14):i===4?(100-v)/100:v/100;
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
  const cx=320, cy=215, r=92;
  const rot = rm ? -3 : (t<0.15 ? -11+t*45 : (t<0.75 ? -2+Math.sin(t*10)*3 : -3));
  const sc = rm ? 1 : (t<0.15 ? 1.25-t*1.2 : (t<0.75 ? 1.08 : 1.08-(t-0.75)*0.22));
  const outer=[], pts=[];
  for (let i=0;i<6;i++) {
    const u = rm ? 1 : Math.max(0, Math.min(1, (t - 0.12 - i*0.07)/0.22));
    const ov = u<0.6 ? (u/0.6)*1.16 : 1.16 - ((u-0.6)/0.4)*0.16;
    const f = Math.max(0, Math.min(1, fill(i,cur.before[i]) + (fill(i,cur.after[i])-fill(i,cur.before[i]))*ov));
    const ang = (-93 + i*60)*Math.PI/180;
    outer.push([Math.cos(ang)*r, Math.sin(ang)*r]);
    pts.push([Math.cos(ang)*r*f, Math.sin(ang)*r*f]);
  }
  let svg = \`<g transform="translate(\${cx},\${cy}) rotate(\${rot}) scale(\${sc})">\`;
  if (!rm && t < 0.85) svg += \`<polygon points="-132,-112 136,-122 124,118 -126,108" fill="#c4291c" opacity="\${Math.max(0,0.85-t)}"/>\`;
  svg += \`<rect x="-126" y="-126" width="252" height="252" fill="#f6ecd4" stroke="#0d0f12" stroke-width="5"/>\`;
  svg += \`<polygon points="\${outer.map(p=>p.join(',')).join(' ')}" fill="#24282d"/>\`;
  svg += \`<polygon points="\${pts.map(p=>p.join(',')).join(' ')}" fill="\${cur.id==='trouble'||cur.id==='demo'?'#c4291ccc':'#17594dcc'}"/>\`;
  for (let i=0;i<6;i++) {
    svg += \`<line x1="0" y1="0" x2="\${outer[i][0]}" y2="\${outer[i][1]}" stroke="#0d0f12" stroke-width="2"/>\`;
    const d = cur.after[i]-cur.before[i];
    if (d !== 0) {
      const ang = (-93+i*60)*Math.PI/180;
      svg += \`<rect x="\${Math.cos(ang)*(r+36)-26}" y="\${Math.sin(ang)*(r+36)-10}" width="52" height="20" fill="\${d>0?'#17594d':'#c4291c'}" stroke="#0d0f12" stroke-width="2"/>\`;
      svg += \`<text x="\${Math.cos(ang)*(r+36)}" y="\${Math.sin(ang)*(r+36)+4}" text-anchor="middle" font-family="monospace" font-weight="700" font-size="11" fill="#f6ecd4">\${d>0?'+':''}\${d} \${d>0?'▲':'▼'}</text>\`;
    }
  }
  svg += '</g>';
  if (cur.id !== 'small' && (rm || (t >= 0.14 && t <= cur.dur * 0.92))) {
    svg += \`<rect x="220" y="20" width="200" height="32" fill="#c4291c" stroke="#0d0f12" stroke-width="3"/><text x="320" y="42" text-anchor="middle" font-family="Impact,sans-serif" font-size="18" fill="#f6ecd4">\${cur.stamp}</text>\`;
  }
  document.getElementById('svg').innerHTML = svg;
  document.getElementById('meta').textContent = \`Scenario: \${cur.name} | t=\${t.toFixed(2)}s / \${cur.dur.toFixed(2)}s | Reduced motion: \${rm?'ON':'OFF'}\`;
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);
</script>
</body>
</html>`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated D104 wheel reactions preview ->', path.join(outDir, 'index.html'));
