// Builds the 72 Steam achievement pictures (36 achieved + 36 not yet earned) at 256x256 PNG.
// Uses Windows' installed System.Drawing through PowerShell; downloads nothing.
// Icons are authored on a 100 x 100 grid as flat paper shapes and scaled to 256 px.
// Run: node tools/PictureLab/build-achievements.js
const fs = require('fs');
const path = require('path');
const cp = require('child_process');
const os = require('os');

const repo = path.resolve(__dirname, '..', '..');
const outDir = path.join(repo, 'launch', 'achievements', 'icons');
const book = JSON.parse(fs.readFileSync(path.join(repo, 'launch', 'achievements', 'achievements.json'), 'utf8'));

const INK = '0d0f12', DIM = '24282d', CREAM = 'f6ecd4', GOLD = 'e8ac57', GOLD_D = 'b9792d',
  RED = 'c4291c', RED_D = '9c2216', TEAL = '8fd7c4', TEAL_D = '17594d', MUTED = 'b4bbb8',
  SLATE = '4a5055', CORAL = 'ff9f84', BLUE = '2c6a9e', BLUE_D = '1c4468', BLUE_L = '4d8fc4',
  GREEN = '2d7f6b', PALE = 'd9ccae', BROWN = '6b4522';

const P = (c, pts) => ({ t: 'poly', c, p: pts });
const R = (c, x, y, w, h) => ({ t: 'rect', c, x, y, w, h });
const O = (c, x, y, rx, ry) => ({ t: 'ellipse', c, x, y, rx, ry: ry == null ? rx : ry });
function rotate(pts, deg, cx = 50, cy = 50) {
  const a = deg * Math.PI / 180, cs = Math.cos(a), sn = Math.sin(a), out = [];
  for (let i = 0; i < pts.length; i += 2) {
    const dx = pts[i] - cx, dy = pts[i + 1] - cy;
    out.push(cx + dx * cs - dy * sn, cy + dx * sn + dy * cs);
  }
  return out;
}
function star(cx, cy, ro, ri, n = 5, deg = -90) {
  const pts = [];
  for (let i = 0; i < n * 2; i++) {
    const a = (deg + i * 180 / n) * Math.PI / 180, r = i % 2 === 0 ? ro : ri;
    pts.push(cx + Math.cos(a) * r, cy + Math.sin(a) * r);
  }
  return pts;
}
function arrowUp(len, wid, headW, headL) {
  // points from tip at y=50-len to tail at y=50
  const y0 = 50 - len, y1 = 50;
  return [50, y0, 50 + headW / 2, y0 + headL, 50 + wid / 2, y0 + headL, 50 + wid / 2, y1, 50 - wid / 2, y1, 50 - wid / 2, y0 + headL, 50 - headW / 2, y0 + headL];
}
function fanCards(colors, w = 14, h = 62) {
  const out = [];
  const angles = [-40, -20, 0, 20, 40];
  for (let i = 0; i < angles.length; i++) {
    let pts = [50 - w / 2, 88, 50 + w / 2, 88, 50 + w / 2, 88 - h, 50 - w / 2, 88 - h];
    out.push(P(colors[i % colors.length], rotate(pts, angles[i], 50, 88)));
  }
  return out;
}

// Each icon is authored to fill its square with a few large, bold cut-paper shapes.
const ICONS = {
  'long-appointment': { bg: INK, shapes: [
    O(GOLD, 50, 34, 29, 29),
    R(RED_D, 22, 46, 12, 22), R(RED_D, 66, 46, 12, 22),
    R(RED, 34, 28, 32, 38), R(CREAM, 38, 32, 24, 22),
    R(GOLD, 28, 60, 44, 12), R(CREAM, 32, 72, 7, 18), R(CREAM, 61, 72, 7, 18)
  ]},
  'three-keys': { bg: RED_D, shapes: [
    O(GOLD, 50, 21, 18, 18), O(RED_D, 50, 21, 9, 9),
    O(GOLD, 24, 38, 11, 11), O(RED_D, 24, 38, 5, 5), R(GOLD, 20, 44, 8, 40), R(GOLD, 26, 72, 13, 8),
    O(CREAM, 50, 36, 11, 11), O(RED_D, 50, 36, 5, 5), R(CREAM, 46, 42, 8, 44), R(CREAM, 52, 74, 13, 8),
    O(TEAL, 76, 38, 11, 11), O(RED_D, 76, 38, 5, 5), R(TEAL, 72, 44, 8, 40), R(TEAL, 62, 72, 13, 8)
  ]},
  'acting-grace': { bg: TEAL_D, shapes: [
    P(RED, [8, 10, 92, 10, 84, 56, 50, 88, 16, 56]),
    P(CREAM, [22, 28, 78, 28, 75, 42, 25, 42]),
    O(GOLD, 50, 58, 17, 17), O(RED_D, 50, 58, 6, 6)
  ]},
  'unlit-office': { bg: DIM, shapes: [
    R(MUTED, 48, 0, 4, 18), O(SLATE, 50, 42, 11, 13), P(TEAL_D, [38, 16, 62, 16, 80, 42, 20, 42]),
    R(GOLD, 6, 74, 88, 10), R(GOLD_D, 12, 84, 76, 16), R(RED, 22, 60, 36, 14), R(CREAM, 27, 65, 26, 4), O(CREAM, 76, 70, 8, 4)
  ]},
  'queue-theory': { bg: TEAL_D, shapes: [
    R(RED, 12, 16, 13, 42), O(CORAL, 18.5, 14, 8, 8),
    R(GOLD, 31, 20, 13, 38), O(GOLD, 37.5, 17, 8, 8),
    R(CREAM, 50, 16, 13, 42), O(CORAL, 56.5, 14, 8, 8),
    R(TEAL, 69, 20, 13, 38), O(TEAL, 75.5, 17, 8, 8),
    P(CREAM, [7, 52, 93, 52, 86, 86, 14, 86]),
    R(GOLD, 20, 86, 10, 8), R(GOLD, 70, 86, 10, 8), R(TEAL_D, 18, 60, 64, 8)
  ]},
  'blue-binding': { bg: DIM, shapes: [
    R(CREAM, 22, 10, 58, 80), R(BLUE, 22, 10, 18, 80), R(BLUE_L, 22, 10, 6, 80),
    R(GOLD, 50, 28, 22, 6), R(GOLD, 50, 42, 16, 6), R(GOLD, 50, 56, 22, 6),
    O(RED, 62, 72, 9, 9), O(RED_D, 62, 72, 4, 4)
  ]},
  'crimson-order': { bg: CREAM, shapes: [
    P(RED, star(50, 44, 36, 32, 18, -90)), O(RED_D, 50, 44, 22, 22),
    P(GOLD, [39, 33, 61, 33, 61, 55, 39, 55]),
    P(RED, [36, 68, 50, 68, 45, 94, 30, 86]), P(RED, [50, 68, 64, 68, 70, 86, 55, 94])
  ]},
  'something-in-tin': { bg: TEAL_D, shapes: [
    O(GOLD, 50, 23, 14), O(GOLD_D, 50, 23, 7), O(GOLD, 33, 37, 14), O(GOLD_D, 33, 37, 7), O(CREAM, 67, 37, 14), O(GOLD, 67, 37, 7),
    R(RED, 17, 50, 66, 40), R(MUTED, 12, 44, 76, 10), R(CREAM, 28, 62, 44, 18), R(RED_D, 34, 69, 32, 4)
  ]},
  'travelling-desk': { bg: CREAM, shapes: [
    P(INK, [36, 28, 36, 16, 64, 16, 64, 28, 58, 28, 58, 22, 42, 22, 42, 28]),
    R(RED, 14, 34, 72, 30), R(GOLD, 9, 26, 82, 12), R(RED_D, 30, 44, 40, 8),
    O(INK, 27, 72, 12, 12), O(CREAM, 27, 72, 5, 5), O(INK, 73, 72, 12, 12), O(CREAM, 73, 72, 5, 5)
  ]},
  'long-spoons': { bg: RED, shapes: [
    P(CREAM, [12, 60, 88, 60, 72, 92, 28, 92]), O(CREAM, 50, 60, 38, 11), O(CORAL, 50, 60, 31, 7),
    P(GOLD, [86, 3, 95, 9, 56, 62, 47, 57]), P(GOLD_D, [86, 3, 95, 9, 88, 19, 79, 13]), R(RED_D, 36, 74, 28, 6)
  ]},
  'second-entrance': { bg: CREAM, shapes: [
    R(INK, 12, 12, 34, 78), R(TEAL_D, 54, 12, 34, 78),
    R(RED, 6, 44, 88, 12), O(GOLD, 34, 50, 6, 6), O(GOLD, 66, 50, 6, 6),
    R(GOLD, 26, 68, 6, 10), R(GOLD, 68, 68, 6, 10)
  ]},
  'travelling-office': { bg: INK, shapes: [
    P(GOLD, [35, 34, 35, 20, 65, 20, 65, 34, 58, 34, 58, 27, 42, 27, 42, 34]),
    R(GOLD, 14, 34, 72, 42), R(RED, 44, 34, 12, 42), R(GOLD_D, 14, 62, 72, 14),
    O(CREAM, 72, 58, 8, 8), O(RED, 72, 58, 3.5, 3.5)
  ]},
  'painted-sunrise': { bg: DIM, shapes: [
    R(GOLD, 12, 10, 76, 80), R(CREAM, 19, 17, 62, 66), O(RED, 50, 52, 23, 23),
    R(INK, 19, 55, 62, 28), P(GOLD, [50, 22, 57, 36, 50, 50, 43, 36])
  ]},
  'clapper-keeper': { bg: CREAM, shapes: [
    O(RED, 50, 15, 8, 8), P(GOLD, [24, 72, 30, 42, 40, 24, 50, 18, 60, 24, 70, 42, 76, 72]),
    R(GOLD_D, 17, 68, 66, 11), O(INK, 50, 85, 12, 12), O(CREAM, 50, 72, 15, 7)
  ]},
  'market-stop': { bg: INK, shapes: [
    R(CREAM, 17, 30, 5, 40), R(CREAM, 78, 30, 5, 40),
    ...[0, 1, 2, 3, 4].map(i => P(i % 2 ? CREAM : RED, [18 + i * 12.8, 12, 30.8 + i * 12.8, 12, 27.2 + i * 15.2, 36, 12 + i * 15.2, 36])),
    O(CORAL, 36, 53, 7), O(GOLD, 50, 52, 7), O(CORAL, 64, 53, 7), R(TEAL, 11, 57, 78, 14),
    R(CREAM, 0, 82, 100, 6), O(GOLD, 50, 85, 11), O(INK, 50, 85, 5)
  ]},
  'middle-ambition': { bg: INK, shapes: [
    R(MUTED, 8, 66, 24, 24), R(GOLD, 38, 46, 24, 44), R(TEAL, 68, 26, 24, 64),
    P(RED, [40,46,40,38,50,34,60,38,60,46]), O(CREAM, 50, 28, 6.5, 6.5),
    R(RED_D, 8, 88, 84, 5)
  ]},
  'personal-furniture': { bg: DIM, shapes: [
    R(RED_D, 16, 46, 15, 30), R(RED_D, 69, 46, 15, 30), R(RED, 25, 20, 50, 40),
    R(GOLD, 28, 58, 44, 14), R(INK, 30, 74, 8, 12), R(INK, 62, 74, 8, 12),
    P(CREAM, [50, 28, 61, 40, 50, 52, 39, 40])
  ]},
  'modesty-triplicate': { bg: TEAL_D, shapes: [
    P(GOLD_D, rotate([18, 18, 60, 12, 68, 62, 26, 70], -8, 44, 42)),
    P(RED, rotate([24, 20, 68, 18, 72, 68, 28, 70], 5, 48, 44)),
    P(CREAM, rotate([28, 24, 72, 22, 76, 74, 32, 78], -3, 52, 50)),
    P(RED, rotate([38, 40, 66, 38, 67, 50, 39, 52], -3, 52, 50))
  ]},
  'edible-ministry': { bg: INK, shapes: [
    O(CREAM, 50, 80, 41, 9), P(CORAL, [18, 44, 82, 44, 76, 78, 24, 78]),
    P(CREAM, [16, 40, 84, 40, 76, 54, 60, 48, 48, 56, 36, 48, 24, 54]), O(RED, 50, 26, 9, 9)
  ]},
  'walking-authority': { bg: CREAM, shapes: [
    P(INK, [40, 32, 54, 26, 66, 86, 52, 90]), O(GOLD, 40, 20, 20, 20), O(RED, 40, 20, 9, 9),
    P(RED, [52, 80, 76, 86, 74, 94, 50, 88])
  ]},
  'same-window-twice': { bg: DIM, shapes: [
    R(GOLD, 10, 10, 80, 80), R(TEAL, 17, 17, 66, 66), R(INK, 46, 17, 8, 66), R(INK, 17, 46, 66, 8),
    O(GOLD, 37.5, 31, 11, 11), O(GOLD_D, 37.5, 31, 5, 5), O(GOLD, 68, 31, 11, 11), O(GOLD_D, 68, 31, 5, 5)
  ]},
  'second-oath': { bg: TEAL_D, shapes: [
    ...[[CREAM, 12, 1], [GOLD, 60, -1]].flatMap(([c, x, s]) => [
      ...[24, 16, 14, 20].map((y, i) => R(c, x + i * 7.3, y, 6, 36)), R(c, x, 46, 28, 28),
      P(c, s > 0 ? [x + 26, 58, x + 34, 42, x + 39, 46, x + 28, 70] : [x + 2, 58, x - 6, 42, x - 11, 46, x, 70]), R(RED, x - 3, 74, 34, 26), R(INK, x - 3, 74, 34, 5)])
  ]},
  'removable-name': { bg: INK, shapes: [
    P(GOLD, rotate([8, 26, 90, 20, 94, 76, 12, 82], 4, 50, 50)),
    P(CREAM, rotate([16, 33, 83, 28, 86, 68, 19, 73], 4, 50, 50)),
    O(INK, 24, 42, 4.5, 4.5), O(INK, 78, 37, 4.5, 4.5),
    P(RED, rotate([36, 45, 69, 42, 70, 53, 37, 56], 4, 50, 50))
  ]},
  'belt-and-stamp': { bg: RED, shapes: [
    P(INK, [4, 30, 96, 24, 96, 46, 4, 52]),
    R(GOLD, 24, 27, 36, 32), R(RED_D, 30, 33, 24, 20), R(GOLD, 40, 24, 6, 38),
    O(GOLD, 80, 64, 9, 9), R(GOLD, 77, 70, 6, 9), R(CREAM, 68, 78, 24, 9)
  ]},
  'first-file': { bg: TEAL_D, shapes: [
    P(CREAM, [18, 10, 82, 18, 74, 90, 10, 82]), P(GOLD_D, [66, 15, 82, 18, 78, 36]),
    O(RED, 45, 50, 20, 20), P(GOLD, star(45, 50, 12, 4.5, 5, -90))
  ]},
  'first-envelope': { bg: RED, shapes: [
    O(GOLD, 78, 20, 12, 12), O(GOLD_D, 78, 20, 5, 5),
    P(CREAM, [8, 34, 86, 34, 86, 86, 8, 86]), P(RED_D, [8, 34, 47, 58, 86, 34]),
    O(GOLD, 47, 60, 11, 11), O(RED_D, 47, 60, 4, 4)
  ]},
  'commissioner': { bg: INK, shapes: [
    P(RED, [30, 8, 48, 8, 44, 42, 30, 42]), P(RED_D, [52, 8, 70, 8, 70, 42, 56, 42]),
    O(GOLD, 50, 58, 31, 31), O(GOLD_D, 50, 58, 21, 21), O(RED, 50, 58, 15, 15),
    O(CREAM, 50, 58, 8, 8), O(INK, 50, 58, 3.5, 3.5)
  ]},
  'director': { bg: RED_D, shapes: [
    P(INK, [68, 5, 92, 20, 53, 76, 29, 61]), P(GOLD, [36, 51, 60, 66, 53, 76, 29, 61]), P(CREAM, [30, 63, 50, 76, 17, 95]),
    P(GOLD, star(26, 27, 19, 8, 5, -90)), P(MUTED, [76, 14, 80, 17, 50, 60, 46, 57])
  ]},
  'post-commended': { bg: TEAL_D, shapes: [
    P(GOLD, [16, 66, 56, 18, 84, 42, 44, 90]), P(RED, [48, 22, 60, 16, 86, 40, 78, 50]),
    O(CREAM, 39, 55, 10, 10), O(INK, 39, 55, 4, 4),
    R(CREAM, 6, 78, 26, 5), R(CREAM, 68, 6, 24, 5)
  ]},
  'air-commended': { bg: INK, shapes: [
    O(GOLD, 50, 42, 43, 43), O(TEAL, 50, 42, 37, 37), O(INK, 50, 42, 30, 30),
    O(CREAM, 50, 33, 15, 19), R(GOLD, 44, 48, 12, 26), R(GOLD, 30, 73, 40, 9),
    R(RED, 40, 42, 20, 5)
  ]},
  'window-commended': { bg: TEAL_D, shapes: [
    R(GOLD, 12, 10, 76, 80), R(MUTED, 19, 17, 62, 66), R(TEAL, 24, 22, 24, 26), R(TEAL, 52, 22, 24, 26),
    R(GOLD_D, 24, 54, 52, 25), R(INK, 34, 62, 32, 9),
    O(RED, 76, 72, 19, 19), O(RED_D, 76, 72, 13, 13), R(CREAM, 67, 69, 18, 6)
  ]},
  'steady-desk': { bg: INK, shapes: [
    R(CREAM, 10, 16, 80, 74), R(RED, 10, 16, 80, 20), R(MUTED, 26, 8, 7, 18), R(MUTED, 67, 8, 7, 18),
    ...[0, 1].flatMap(j => [0, 1, 2, 3, 4].map(i => R(j ? TEAL_D : GOLD, 17 + i * 14, 45 + j * 21, 10, 14)))
  ]},
  'first-carbon': { bg: TEAL_D, shapes: [
    P(BLUE, [28, 10, 86, 16, 80, 88, 22, 82]), P(CREAM, [14, 18, 72, 24, 66, 94, 8, 88]),
    O(BLUE, 39, 56, 16, 16), O(CREAM, 39, 56, 7, 7), R(BLUE_D, 35, 62, 8, 18)
  ]},
  'all-carbons': { bg: INK, shapes: [
    ...fanCards([BLUE_D, BLUE, BLUE_L, BLUE, BLUE_D]),
    R(GOLD, 10, 68, 80, 9), O(GOLD, 50, 72.5, 12, 12), O(RED, 50, 72.5, 5, 5)
  ]},
  'empty-tin': { bg: RED, shapes: [
    P(GOLD, [50, 4, 94, 16, 88, 36, 44, 24]), R(CREAM, 14, 40, 72, 40),
    O(INK, 50, 41, 36, 11), R(GOLD, 14, 54, 72, 11), O(INK, 50, 71, 28, 6)
  ]},
  'four-endings': { bg: INK, shapes: [
    P(CORAL, rotate(arrowUp(48, 16, 38, 18), 0)), P(GOLD, rotate(arrowUp(48, 16, 38, 18), 90)),
    P(TEAL, rotate(arrowUp(48, 16, 38, 18), 180)), P(CREAM, rotate(arrowUp(48, 16, 38, 18), 270)),
    O(RED, 50, 50, 14, 14), O(CREAM, 50, 50, 6, 6)
  ]}
};

// Verify every achievement has an icon, then render through installed PowerShell System.Drawing.
const missing = book.filter(b => !ICONS[b.id]);
if (missing.length) { console.error('Missing icons:', missing.map(b => b.id).join(', ')); process.exit(1); }
fs.mkdirSync(outDir, { recursive: true });

const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'doo-ach-'));
const jobs = [];
for (const entry of book) {
  const icon = ICONS[entry.id];
  jobs.push({ file: path.join(repo, 'launch', 'achievements', entry.pictures.achieved), earned: true, bg: icon.bg, shapes: icon.shapes });
  jobs.push({ file: path.join(repo, 'launch', 'achievements', entry.pictures.unachieved), earned: false, bg: 'e7ddc4', shapes: icon.shapes });
}
const jobFile = path.join(tmp, 'jobs.json');
fs.writeFileSync(jobFile, JSON.stringify(jobs), 'utf8');
const ps = `
Add-Type -AssemblyName System.Drawing
$jobs = Get-Content -Raw -Encoding UTF8 '${jobFile.replace(/'/g, "''")}' | ConvertFrom-Json
function Col([string]$hex) { return [System.Drawing.ColorTranslator]::FromHtml('#' + $hex) }
foreach ($job in $jobs) {
  $bmp = New-Object System.Drawing.Bitmap 256,256
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
  $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
  $g.Clear((Col $job.bg))
  if (-not $job.earned) {
    $ring1 = New-Object System.Drawing.Pen ((Col 'bd8d7f'), 8)
    $ring2 = New-Object System.Drawing.Pen ((Col 'bd8d7f'), 2)
    $g.DrawEllipse($ring1, 16, 16, 224, 224)
    $g.DrawEllipse($ring2, 35, 35, 186, 186)
    $ring1.Dispose(); $ring2.Dispose()
  }
  foreach ($sh in $job.shapes) {
    if ($job.earned) {
      $brush = New-Object System.Drawing.SolidBrush ((Col $sh.c))
      if ($sh.t -eq 'rect') { $g.FillRectangle($brush, [single]($sh.x*2.56), [single]($sh.y*2.56), [single]($sh.w*2.56), [single]($sh.h*2.56)) }
      elseif ($sh.t -eq 'ellipse') { $g.FillEllipse($brush, [single](($sh.x-$sh.rx)*2.56), [single](($sh.y-$sh.ry)*2.56), [single]($sh.rx*2*2.56), [single]($sh.ry*2*2.56)) }
      else {
        $pts = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
        for ($i=0; $i -lt $sh.p.Length; $i+=2) { $pts.Add([System.Drawing.PointF]::new([single]($sh.p[$i]*2.56), [single]($sh.p[$i+1]*2.56))) }
        if ($pts.Count -ge 3) { $g.FillPolygon($brush, $pts.ToArray()) }
      }
      $brush.Dispose()
    } else {
      $pen = New-Object System.Drawing.Pen ((Col '24282d'), 6.5)
      $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
      if ($sh.t -eq 'rect') { $g.DrawRectangle($pen, [single]($sh.x*2.56), [single]($sh.y*2.56), [single]($sh.w*2.56), [single]($sh.h*2.56)) }
      elseif ($sh.t -eq 'ellipse') { $g.DrawEllipse($pen, [single](($sh.x-$sh.rx)*2.56), [single](($sh.y-$sh.ry)*2.56), [single]($sh.rx*2*2.56), [single]($sh.ry*2*2.56)) }
      else {
        $pts = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
        for ($i=0; $i -lt $sh.p.Length; $i+=2) { $pts.Add([System.Drawing.PointF]::new([single]($sh.p[$i]*2.56), [single]($sh.p[$i+1]*2.56))) }
        if ($pts.Count -ge 3) { $g.DrawPolygon($pen, $pts.ToArray()) }
      }
      $pen.Dispose()
    }
  }
  $g.Dispose()
  $bmp.Save($job.file, [System.Drawing.Imaging.ImageFormat]::Png)
  $bmp.Dispose()
}
Write-Output ("Rendered " + $jobs.Count + " achievement pictures")
`;
const psFile = path.join(tmp, 'render.ps1');
fs.writeFileSync(psFile, ps, 'utf8');
const res = cp.spawnSync('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', psFile], { encoding: 'utf8' });
if (res.stdout) process.stdout.write(res.stdout);
if (res.stderr) process.stderr.write(res.stderr);
if (res.status !== 0) { console.error('PowerShell render failed with exit ' + res.status); process.exit(res.status || 1); }

// The game's own display case hangs the same pictures.
const round = v => Math.round(v * 100) / 100;
const flat = s => s.t === 'poly' ? { t: 'poly', c: s.c, p: s.p.map(round) } : s.t === 'rect' ? { t: 'rect', c: s.c, x: round(s.x), y: round(s.y), w: round(s.w), h: round(s.h) } : { t: 'oval', c: s.c, x: s.x, y: s.y, rx: s.rx, ry: s.ry };
fs.writeFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/CitationArt.json'),
  '{"citations":[\n' + book.map(e => JSON.stringify({ id: e.id, ground: ICONS[e.id].bg, shapes: ICONS[e.id].shapes.map(flat) })).join(',\n') + '\n]}\n');

// Contact sheet: every picture at full 256 px, 64 px and 32 px, on a light and a dark wall.
const sheetHtml = makeSheet(book);
fs.writeFileSync(path.join(repo, 'launch', 'achievements', 'contact-sheet.html'), sheetHtml, 'utf8');
console.log('Wrote launch/achievements/icons (72 PNGs) and launch/achievements/contact-sheet.html');

function makeSheet(entries) {
  const esc = s => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
  const imgs = (e, size) => `<span class="pair"><img src="${esc(e.pictures.achieved)}" width="${size}" height="${size}" alt="${esc(e.name)} earned"><img src="${esc(e.pictures.unachieved)}" width="${size}" height="${size}" alt="${esc(e.name)} not yet earned"></span>`;
  const wall = (name, dark) => {
    const bg = dark ? '#14171b' : '#f6ecd4', fg = dark ? '#f6ecd4' : '#0d0f12', dim = dark ? '#b4bbb8' : '#4a5055';
    const full = entries.map(e => `<figure class="full"><div class="pair">${imgs(e, 256)}</div><figcaption><b>${esc(e.steam_api_name)}</b><br>${esc(e.name)}</figcaption></figure>`).join('\n');
    const strip = (size, cls) => entries.map((e, i) => `<figure class="${cls}">${imgs(e, size)}<figcaption>${size === 32 ? String(i + 1).padStart(2, '0') : esc(e.steam_api_name.replace(/^HONOUR_/, '').replace(/_/g, ' '))}</figcaption></figure>`).join('\n');
    return `<section id="${name}-full" class="wall ${name} full-wall" style="background:${bg};color:${fg}">
<div class="wallhead"><span class="kicker">${name === 'light' ? 'Light wall' : 'Dark wall'}</span><h2>Full size &middot; 256 &times; 256 px</h2><p>Each pair: <b>earned</b> on the left, <b>not yet earned</b> on the right.</p></div>
<div class="fullGrid">${full}</div>
</section>
<section id="${name}-small" class="wall ${name} small-wall" style="background:${bg};color:${fg};border-color:${dim}">
<div class="wallhead"><span class="kicker">${name === 'light' ? 'Light wall' : 'Dark wall'}</span><h2>Small sizes</h2></div>
<h3>64 &times; 64 px</h3>
<div class="small64">${strip(64, 's64')}</div>
<h3>32 &times; 32 px</h3>
<div class="small32">${strip(32, 's32')}</div>
</section>`;
  };
  return `<!doctype html><html lang="en"><head><meta charset="utf-8"><title>Department of Order - achievements contact sheet</title>
<style>
  *{box-sizing:border-box}
  html{background:#2b2e33}
  body{margin:0;font-family:system-ui,"Segoe UI",sans-serif}
  .wall{width:1740px;margin:0 auto;padding:32px 32px 44px}
  .wallhead .kicker{display:inline-block;font-size:11px;letter-spacing:.18em;text-transform:uppercase;font-weight:700;padding:4px 8px;border-radius:3px;background:#c4291c;color:#f6ecd4}
  h2{font-size:26px;line-height:1.1;margin:10px 0 4px;letter-spacing:.04em;text-transform:uppercase}
  .wallhead p{margin:0;font-size:13px}
  h3{font-size:15px;margin:20px 0 8px;letter-spacing:.08em;text-transform:uppercase}
  figure{margin:0}
  figcaption{font-size:11px;line-height:1.25;margin-top:5px;overflow-wrap:anywhere}
  .pair{display:flex;gap:8px}
  .pair img{display:block;flex:none}
  .fullGrid{display:grid;grid-template-columns:repeat(3, 1fr);gap:24px 20px;margin-top:26px}
  .full figcaption{max-width:520px}
  .full-wall{border-bottom:12px solid #c4291c}
  .small-wall{border-bottom:12px solid #c4291c}
  .small64{display:grid;grid-template-columns:repeat(9, 1fr);gap:12px 12px}
  .small32{display:grid;grid-template-columns:repeat(12, 1fr);gap:12px 10px}
  .s64 .pair{gap:4px} .s64 figcaption{font-size:8px;max-width:132px}
  .s32 .pair{gap:4px} .s32 figcaption{font-size:7px;max-width:68px;line-height:1.1;margin-top:3px}
  body.only-one .wall{display:none}
  body.only-one .wall.shown{display:block}
</style></head><body>${wall('light', false)}${wall('dark', true)}
<script>
  const only = new URLSearchParams(location.search).get('only');
  if (only) { document.body.className = 'only-one'; document.querySelectorAll('.wall').forEach(w => { if (w.id === only) w.classList.add('shown'); }); }
</script></body></html>`;
}
