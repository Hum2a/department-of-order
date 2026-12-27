// Turns the 24 honour drawings in CitationArt.json into the flat shapes the game draws (rect, poly, oval).
const fs = require('fs'), path = require('path');
const file = path.resolve(__dirname, '..', '..', 'Assets/DepartmentOfOrder/Content/Resources/CitationArt.json');
const book = JSON.parse(fs.readFileSync(file, 'utf8')), PAPER = 'f6ecd4';
const r2 = v => Math.round(v * 100) / 100;
for (const c of book.citations) {
  const out = [];
  for (const m of c.shape.matchAll(/<(\w+)([^>]*?)\/?>/g)) {
    const a = {}; for (const k of m[2].matchAll(/([\w-]+)="([^"]*)"/g)) a[k[1]] = k[2];
    const n = k => parseFloat(a[k]), fill = a.fill === 'none' ? PAPER : a.fill.slice(1), line = a.stroke && a.stroke.slice(1), w = line ? n('stroke-width') / 2 : 0;
    const oval = (x, y, rx, ry, col) => out.push({ t: 'oval', c: col, x: r2(x), y: r2(y), rx: r2(rx), ry: r2(ry) });
    const rect = (x, y, wide, tall, col) => out.push({ t: 'rect', c: col, x: r2(x), y: r2(y), w: r2(wide), h: r2(tall) });
    const poly = (p, col) => out.push({ t: 'poly', c: col, p: p.map(r2) });
    if (m[1] === 'circle' || m[1] === 'ellipse') {
      const rx = n(m[1] === 'circle' ? 'r' : 'rx'), ry = n(m[1] === 'circle' ? 'r' : 'ry');
      if (line) oval(n('cx'), n('cy'), rx + w, ry + w, line);
      oval(n('cx'), n('cy'), rx - w, ry - w, fill);
    } else if (m[1] === 'rect') {
      const [x, y, wide, tall] = ['x', 'y', 'width', 'height'].map(n);
      if (a.transform) {
        const [deg, cx, cy] = a.transform.match(/-?[\d.]+/g).map(Number), t = deg * Math.PI / 180;
        poly([[x, y], [x + wide, y], [x + wide, y + tall], [x, y + tall]].flatMap(([px, py]) =>
          [cx + (px - cx) * Math.cos(t) - (py - cy) * Math.sin(t), cy + (px - cx) * Math.sin(t) + (py - cy) * Math.cos(t)]), fill);
      } else { if (line) rect(x - w, y - w, wide + 2 * w, tall + 2 * w, line); rect(x + w, y + w, wide - 2 * w, tall - 2 * w, fill); }
    } else if (m[1] === 'polygon') {
      const p = a.points.trim().split(/[\s,]+/).map(Number), mid = [0, 1].map(k => p.filter((_, i) => i % 2 === k).reduce((s, v) => s + v, 0) / (p.length / 2));
      const grow = by => p.map((v, i) => { const j = i - i % 2, len = Math.hypot(p[j] - mid[0], p[j + 1] - mid[1]); return v + (v - mid[i % 2]) * by / len; });
      if (line) poly(grow(w * 1.6), line);
      poly(line ? grow(-w * 1.6) : p, fill);
    } else if (m[1] === 'path') {
      const [x0, y0, qx, qy, x1, y1] = a.d.match(/-?[\d.]+/g).map(Number), p = [];
      for (let i = 0; i <= 10; i++) { const t = i / 10, u = 1 - t; p.push(u * u * x0 + 2 * u * t * qx + t * t * x1, u * u * y0 + 2 * u * t * qy + t * t * y1); }
      poly(p, fill);
    } else throw new Error(c.id + ' uses ' + m[1]);
  }
  if (!out.length) throw new Error(c.id + ' has no shapes');
  c.shapes = out;
}
fs.writeFileSync(file, JSON.stringify(book, null, 1) + '\n');
console.log('PASS: ' + book.citations.length + ' honours, ' + book.citations.reduce((s, c) => s + c.shapes.length, 0) + ' shapes');
