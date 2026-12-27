// D75 (PRJ-2647): Final store-art suite from approved Concept A ("APPROVED on the Last Loaf").
// Recomposes each Steam & itch.io size for its exact aspect ratio (never crops).
// Exports exact-size SVGs + automated size/format checker + dark/light store preview sheet.
const fs = require('fs');
const path = require('path');

const outDir = path.join(__dirname, 'out', 'd75', 'exports');
fs.mkdirSync(outDir, { recursive: true });

const loaf = (cx, cy, s, stampText = 'APPROVED', showStamp = true) => `
  <g transform="translate(${cx},${cy}) scale(${s})">
    <ellipse cx="0" cy="14" rx="220" ry="130" fill="#0d0f12"/>
    <ellipse cx="-8" cy="0" rx="210" ry="122" fill="#e8ac57"/>
    <rect x="-130" y="-50" width="240" height="10" fill="#9c2216"/>
    <rect x="-90" y="-14" width="40" height="14" fill="#0d0f12"/>
    <rect x="34" y="-14" width="40" height="14" fill="#0d0f12"/>
    <rect x="-62" y="50" width="108" height="14" fill="#0d0f12"/>
    ${showStamp ? `<g transform="rotate(-11 10 -6)">
      <rect x="-230" y="-78" width="480" height="128" fill="#c4291c" opacity="0.94"/>
      <rect x="-216" y="-64" width="452" height="100" fill="none" stroke="#f6ecd4" stroke-width="8"/>
      <text x="10" y="6" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="68" font-weight="700" text-anchor="middle" letter-spacing="6">${stampText}</text>
    </g>` : ''}
  </g>`;

const assets = [
  {
    file: 'steam-main-1232x706.svg', w: 1232, h: 706, label: 'Steam Main Capsule (1232×706)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1232 706" width="1232" height="706">
      <rect width="1232" height="706" fill="#0d0f12"/>
      <polygon points="-80,460 1320,240 1320,760 -80,760" fill="#c4291c"/>
      <polygon points="80,86 730,52 752,616 102,650" fill="#f6ecd4"/>
      ${loaf(420, 396, 0.96)}
      <polygon points="690,150 1188,124 1168,288 670,314" fill="#0d0f12"/>
      <text x="932" y="218" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="76" font-weight="700" text-anchor="middle" letter-spacing="3">DEPARTMENT</text>
      <text x="932" y="286" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="62" font-weight="700" text-anchor="middle" letter-spacing="6">OF ORDER</text>
      <rect x="708" y="338" width="430" height="44" fill="#c4291c"/>
      <text x="923" y="369" fill="#f6ecd4" font-family="monospace" font-size="22" font-weight="700" text-anchor="middle" letter-spacing="2">PETTY POWER. BIG STAMPS.</text>
    </svg>`
  },
  {
    file: 'steam-header-920x430.svg', w: 920, h: 430, label: 'Steam Header Capsule (920×430)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 920 430" width="920" height="430">
      <rect width="920" height="430" fill="#0d0f12"/>
      <polygon points="-40,290 960,120 960,460 -40,460" fill="#c4291c"/>
      <polygon points="44,44 470,28 486,386 58,402" fill="#f6ecd4"/>
      ${loaf(264, 224, 0.72)}
      <polygon points="454,82 886,62 872,226 440,246" fill="#0d0f12"/>
      <text x="664" y="150" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="62" font-weight="700" text-anchor="middle" letter-spacing="2">DEPARTMENT</text>
      <text x="664" y="210" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="52" font-weight="700" text-anchor="middle" letter-spacing="5">OF ORDER</text>
      <rect x="468" y="274" width="386" height="36" fill="#c4291c"/>
      <text x="661" y="299" fill="#f6ecd4" font-family="monospace" font-size="18" font-weight="700" text-anchor="middle" letter-spacing="1.5">PETTY POWER. BIG STAMPS.</text>
    </svg>`
  },
  {
    file: 'steam-small-462x174.svg', w: 462, h: 174, label: 'Steam Small Capsule (462×174)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 462 174" width="462" height="174">
      <rect width="462" height="174" fill="#0d0f12"/>
      <polygon points="0,120 462,40 462,174 0,174" fill="#c4291c"/>
      <polygon points="14,16 178,10 184,158 20,164" fill="#f6ecd4"/>
      ${loaf(98, 92, 0.32)}
      <text x="318" y="78" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="38" font-weight="700" text-anchor="middle" letter-spacing="1">DEPARTMENT</text>
      <text x="318" y="124" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="36" font-weight="700" text-anchor="middle" letter-spacing="3">OF ORDER</text>
    </svg>`
  },
  {
    file: 'steam-vertical-748x896.svg', w: 748, h: 896, label: 'Steam Vertical Capsule (748×896)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 748 896" width="748" height="896">
      <rect width="748" height="896" fill="#0d0f12"/>
      <polygon points="-40,540 800,320 800,920 -40,920" fill="#c4291c"/>
      <polygon points="56,64 692,40 676,260 40,284" fill="#0d0f12"/>
      <text x="374" y="148" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="94" font-weight="700" text-anchor="middle" letter-spacing="3">DEPARTMENT</text>
      <text x="374" y="236" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="82" font-weight="700" text-anchor="middle" letter-spacing="6">OF ORDER</text>
      <polygon points="84,320 664,296 686,770 106,794" fill="#f6ecd4"/>
      ${loaf(382, 560, 1.05)}
      <rect x="148" y="808" width="452" height="44" fill="#0d0f12"/>
      <text x="374" y="838" fill="#f6ecd4" font-family="monospace" font-size="22" font-weight="700" text-anchor="middle" letter-spacing="2">PETTY POWER. BIG STAMPS.</text>
    </svg>`
  },
  {
    file: 'steam-background-1438x810.svg', w: 1438, h: 810, label: 'Steam Page Background (1438×810)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1438 810" width="1438" height="810">
      <rect width="1438" height="810" fill="#0d0f12"/>
      <polygon points="-120,620 1560,120 1560,310 -120,810" fill="#c4291c" opacity="0.22"/>
      <polygon points="-120,240 1560,720 1560,860 -120,380" fill="#24282d" opacity="0.55"/>
      <rect x="64" y="64" width="180" height="180" fill="#e8ac57" opacity="0.08"/>
      <rect x="1200" y="560" width="180" height="180" fill="#c4291c" opacity="0.14"/>
      ${loaf(210, 620, 0.55, 'FILE', false)}
    </svg>`
  },
  {
    file: 'itch-cover-630x500.svg', w: 630, h: 500, label: 'itch.io Cover (630×500)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 630 500" width="630" height="500">
      <rect width="630" height="500" fill="#0d0f12"/>
      <polygon points="-40,340 670,180 670,520 -40,520" fill="#c4291c"/>
      <polygon points="44,166 586,144 602,456 60,478" fill="#f6ecd4"/>
      ${loaf(316, 326, 0.78)}
      <polygon points="34,24 596,12 586,140 24,152" fill="#0d0f12"/>
      <text x="310" y="84" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="68" font-weight="700" text-anchor="middle" letter-spacing="2">DEPARTMENT</text>
      <text x="310" y="132" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="44" font-weight="700" text-anchor="middle" letter-spacing="5">OF ORDER</text>
    </svg>`
  },
  {
    file: 'press-logo-1200x400.svg', w: 1200, h: 400, label: 'Press-Kit Logo (1200×400 transparent)',
    svg: `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 400" width="1200" height="400">
      <polygon points="60,86 1140,46 1116,326 36,366" fill="#0d0f12"/>
      <rect x="92" y="114" width="164" height="164" fill="#c4291c"/>
      <rect x="130" y="152" width="88" height="88" fill="#e8ac57"/>
      <rect x="152" y="174" width="44" height="44" fill="#f6ecd4"/>
      <text x="694" y="198" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="118" font-weight="700" text-anchor="middle" letter-spacing="4">DEPARTMENT</text>
      <text x="694" y="292" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="88" font-weight="700" text-anchor="middle" letter-spacing="10">OF ORDER</text>
    </svg>`
  }
];

let errors = 0;
for (const a of assets) {
  const full = path.join(outDir, a.file);
  fs.writeFileSync(full, a.svg.trim() + '\n', 'utf8');
  const txt = fs.readFileSync(full, 'utf8');
  const m = txt.match(/width="(\d+)" height="(\d+)"/);
  if (!m || Number(m[1]) !== a.w || Number(m[2]) !== a.h) {
    console.error(`FAIL size mismatch on ${a.file}`);
    errors++;
  }
}
if (errors) process.exit(1);

const sheet = `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D75 Final Store Art Suite (Concept A)</title><style>body{margin:0;padding:18px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;margin:0 0 6px}p{color:#d9ccae;font-size:13px;margin:0 0 18px}.card{margin-bottom:22px;padding:14px;background:#1b1d22;border-left:6px solid #c4291c}.card h2{margin:0 0 10px;font-size:15px;font-family:monospace;color:#e8ac57}.bg{padding:12px;display:inline-block;margin-right:14px;margin-bottom:8px}.dark{background:#171a21}.light{background:#f0ece2}.bg img{display:block;max-width:520px;height:auto;border:1px solid rgba(255,255,255,.15)}</style></head><body><h1>D75 — Final Store Art Suite (Approved Concept A)</h1><p>All exact Steam &amp; itch.io dimensions verified. Each layout recomposed for its aspect ratio (never cropped).</p>${assets.map(a => `<section class="card"><h2>${a.label} — <code>${a.file}</code></h2><div class="bg dark"><img src="${a.file}" alt="${a.label}"></div><div class="bg light"><img src="${a.file}" alt="${a.label}"></div></section>`).join('')}</body></html>`;
fs.writeFileSync(path.join(outDir, 'store-sheet.html'), sheet, 'utf8');
console.log(`PASS: exported and verified all ${assets.length} exact-size store assets -> ${outDir}`);
