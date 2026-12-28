// Generates a self-contained animated HTML preview for all 40 D102 Ministry icons.
// Shows 24/48/96 px on cream, black, and red, with Idle/Hit/Reduced-motion/High-contrast/Hide-labels toggles.
const fs = require('fs');
const path = require('path');

const jsonPath = path.resolve(__dirname, '../../Assets/DepartmentOfOrder/Content/Resources/Icons.json');
const outDir = path.resolve(__dirname, 'out/icons');
fs.mkdirSync(outDir, { recursive: true });
const data = JSON.parse(fs.readFileSync(jsonPath, 'utf8'));

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>D102 — 40 Animated Ministry Icons</title>
<style>
  :root { --bg:#141317; --card:#1e1d23; --cream:#f6ecd4; --base:#0d0f12; --red:#c4291c; --gold:#e8ac57; }
  * { box-sizing:border-box; }
  body { margin:0; padding:18px; background:var(--bg); color:var(--cream); font-family:system-ui,sans-serif; }
  h1 { font-family:Impact,sans-serif; margin:0 0 6px; letter-spacing:0.03em; }
  .bar { display:flex; flex-wrap:wrap; gap:8px; margin:12px 0 18px; align-items:center; }
  button { background:#2a2830; color:var(--cream); border:2px solid var(--cream); padding:6px 12px; font-weight:700; cursor:pointer; }
  button.on { background:var(--red); border-color:#fff; color:#fff; }
  .grid { display:grid; grid-template-columns:repeat(auto-fill,minmax(250px,1fr)); gap:12px; }
  .card { background:var(--card); border-top:4px solid var(--red); padding:10px; }
  .head { display:flex; justify-content:space-between; align-items:baseline; margin-bottom:6px; }
  .name { font-family:Impact,sans-serif; font-size:17px; letter-spacing:0.03em; }
  .grp { font-size:10px; font-family:monospace; color:var(--gold); text-transform:uppercase; }
  .joke { font-size:11px; color:#d9ccae; min-height:28px; margin-bottom:8px; }
  body.hide-labels .name, body.hide-labels .joke { filter:blur(6px); user-select:none; }
  .swatches { display:grid; grid-template-columns:repeat(3,1fr); gap:6px; }
  .sw { display:flex; flex-direction:column; align-items:center; justify-content:center; padding:8px 4px; gap:4px; border:1px solid #000; }
  .sw.cream { background:var(--cream); color:var(--base); }
  .sw.black { background:var(--base); color:var(--cream); }
  .sw.red { background:var(--red); color:var(--cream); }
  body.hc .sw.cream { background:#fff; }
  body.hc .sw.black { background:#000; }
  body.hc .sw.red { background:#a31208; }
  .sizes { display:flex; align-items:center; justify-content:center; gap:6px; margin-top:8px; background:var(--cream); padding:6px; }
  .sz { font-size:9px; font-family:monospace; color:#333; }
</style>
</head>
<body>
<h1>D102 &mdash; 40 Animated Ministry Icons</h1>
<div class="bar">
  <button id="b-idle" class="on">Idle loops</button>
  <button id="b-hit">Trigger HIT</button>
  <button id="b-still">Reduced motion (Still)</button>
  <button id="b-hc">High contrast</button>
  <button id="b-hide">Cover labels (quiz)</button>
</div>
<div class="grid" id="grid"></div>
<script>
const ICONS = ${JSON.stringify(data.icons)};
let mode = 'idle', hitStart = 0, hc = false;

const hcMap = c => {
  if (!hc) return '#' + c;
  if (c === '0d0f12' || c === '24282d') return '#000000';
  if (c === 'f6ecd4' || c === 'b4bbb8') return '#ffffff';
  if (c === 'c4291c') return '#a31208';
  return '#' + c;
};

function evalPose(keys, dur, part, t, m) {
  if (m === 'still' || !keys || !part) return {dx:0,dy:0,rot:0,sx:1,sy:1};
  const tt = m === 'idle' ? ((t % dur) + dur) % dur : Math.max(0, Math.min(dur, t));
  let prev = null, next = null;
  for (const k of keys) {
    if (k.part !== part) continue;
    if (k.time <= tt && (!prev || k.time >= prev.time)) prev = k;
    if (k.time >= tt && (!next || k.time <= next.time)) next = k;
  }
  if (!prev && !next) return {dx:0,dy:0,rot:0,sx:1,sy:1};
  if (!prev) return next;
  if (!next || Math.abs(next.time - prev.time) < 1e-4) return prev;
  let u = (tt - prev.time) / (next.time - prev.time);
  u = u * u * (3 - 2 * u);
  return {
    dx: prev.dx + (next.dx - prev.dx) * u,
    dy: prev.dy + (next.dy - prev.dy) * u,
    rot: prev.rot + (next.rot - prev.rot) * u,
    sx: (prev.sx||1) + ((next.sx||1) - (prev.sx||1)) * u,
    sy: (prev.sy||1) + ((next.sy||1) - (prev.sy||1)) * u,
  };
}

function shapeSVG(s, pose) {
  const col = hcMap(s.c);
  let cx = 32, cy = 32, el = '';
  if (s.t === 'rect') {
    cx = s.x + s.w/2; cy = s.y + s.h/2;
    el = \`<rect x="\${s.x}" y="\${s.y}" width="\${s.w}" height="\${s.h}" fill="\${col}"/>\`;
  } else if (s.t === 'slab') {
    cx = s.x + s.w/2; cy = s.y + s.h/2;
    const l = s.lean || 0;
    el = \`<polygon points="\${s.x+l},\${s.y} \${s.x+s.w+l},\${s.y} \${s.x+s.w-l},\${s.y+s.h} \${s.x-l},\${s.y+s.h}" fill="\${col}"/>\`;
  } else if (s.t === 'oval') {
    cx = s.x; cy = s.y;
    el = \`<ellipse cx="\${s.x}" cy="\${s.y}" rx="\${s.rx}" ry="\${s.ry}" fill="\${col}"/>\`;
  } else if (s.t === 'poly') {
    let sx=0, sy=0, n=s.p.length/2;
    for (let i=0;i<s.p.length;i+=2){sx+=s.p[i];sy+=s.p[i+1];}
    cx = sx/n; cy = sy/n;
    el = \`<polygon points="\${s.p.join(' ')}" fill="\${col}"/>\`;
  }
  if (!s.part || (pose.dx===0 && pose.dy===0 && pose.rot===0 && pose.sx===1 && pose.sy===1)) return el;
  return \`<g transform="translate(\${cx+pose.dx},\${cy+pose.dy}) rotate(\${pose.rot}) scale(\${pose.sx},\${pose.sy}) translate(\${-cx},\${-cy})">\${el}</g>\`;
}

function renderIcon(ic, t, m) {
  const keys = m === 'hit' ? ic.hit : ic.idle;
  const dur = m === 'hit' ? ic.hitDuration : ic.idleDuration;
  const inner = ic.shapes.map(s => shapeSVG(s, evalPose(keys, dur, s.part, t, m))).join('');
  return inner;
}

const grid = document.getElementById('grid');
const svgs = [];
ICONS.forEach((ic, idx) => {
  const card = document.createElement('div');
  card.className = 'card';
  card.innerHTML = \`
    <div class="head"><span class="name">\${ic.name}</span><span class="grp">\${ic.group}</span></div>
    <div class="joke">\${ic.joke}</div>
    <div class="swatches">
      <div class="sw cream"><svg viewBox="0 0 64 64" width="48" height="48" data-i="\${idx}"></svg></div>
      <div class="sw black"><svg viewBox="0 0 64 64" width="48" height="48" data-i="\${idx}"></svg></div>
      <div class="sw red"><svg viewBox="0 0 64 64" width="48" height="48" data-i="\${idx}"></svg></div>
    </div>
    <div class="sizes">
      <svg viewBox="0 0 64 64" width="24" height="24" data-i="\${idx}"></svg><span class="sz">24</span>
      <svg viewBox="0 0 64 64" width="48" height="48" data-i="\${idx}"></svg><span class="sz">48</span>
      <svg viewBox="0 0 64 64" width="96" height="96" data-i="\${idx}"></svg><span class="sz">96</span>
    </div>\`;
  grid.appendChild(card);
  card.querySelectorAll('svg').forEach(el => svgs.push({el, ic}));
});

function tick(now) {
  const sec = now / 1000;
  const t = mode === 'hit' ? sec - hitStart : sec;
  for (const {el, ic} of svgs) el.innerHTML = renderIcon(ic, t, mode);
  if (mode === 'hit' && t > 0.45) { mode = 'idle'; document.getElementById('b-idle').classList.add('on'); document.getElementById('b-hit').classList.remove('on'); }
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);

const setActive = id => { ['b-idle','b-hit','b-still'].forEach(b => document.getElementById(b).classList.toggle('on', b===id)); };
document.getElementById('b-idle').onclick = () => { mode='idle'; setActive('b-idle'); };
document.getElementById('b-hit').onclick = () => { mode='hit'; hitStart=performance.now()/1000; setActive('b-hit'); };
document.getElementById('b-still').onclick = () => { mode='still'; setActive('b-still'); };
document.getElementById('b-hc').onclick = e => { hc=!hc; document.body.classList.toggle('hc',hc); e.target.classList.toggle('on',hc); };
document.getElementById('b-hide').onclick = e => { document.body.classList.toggle('hide-labels'); e.target.classList.toggle('on'); };
</script>
</body>
</html>`;

const outPath = path.join(outDir, 'index.html');
fs.writeFileSync(outPath, html, 'utf8');
console.log('Generated D102 preview ->', outPath);
