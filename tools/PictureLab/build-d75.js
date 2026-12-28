// D75 (PRJ-2647): Generates 3 original store-art concepts in pure SVG (no AI/stock/external fonts).
// Outputs full-size 1232x706 + 231x87 legibility checks on both dark and light store backgrounds.
const fs = require('fs');
const path = require('path');

const outDir = path.join(__dirname, 'out', 'd75');
fs.mkdirSync(outDir, { recursive: true });

const conceptA = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1232 706" width="1232" height="706">
  <rect width="1232" height="706" fill="#0d0f12"/>
  <polygon points="-80,460 1320,240 1320,760 -80,760" fill="#c4291c"/>
  <polygon points="80,86 730,52 752,616 102,650" fill="#f6ecd4"/>
  <!-- Giant golden loaf with Founder's grumpy face -->
  <ellipse cx="420" cy="410" rx="220" ry="130" fill="#0d0f12"/>
  <ellipse cx="412" cy="396" rx="210" ry="122" fill="#e8ac57"/>
  <rect x="290" y="346" width="240" height="10" fill="#9c2216"/>
  <rect x="330" y="382" width="40" height="14" fill="#0d0f12"/>
  <rect x="454" y="382" width="40" height="14" fill="#0d0f12"/>
  <rect x="358" y="446" width="108" height="14" fill="#0d0f12"/>
  <!-- Giant stamp slamming APPROVED -->
  <g transform="rotate(-11 430 390)">
    <rect x="190" y="310" width="480" height="128" fill="#c4291c" opacity="0.93"/>
    <rect x="204" y="324" width="452" height="100" fill="none" stroke="#f6ecd4" stroke-width="8"/>
    <text x="430" y="394" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="68" font-weight="700" text-anchor="middle" letter-spacing="6">APPROVED</text>
  </g>
  <!-- Title slab -->
  <polygon points="690,150 1188,124 1168,288 670,314" fill="#0d0f12"/>
  <text x="932" y="218" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="76" font-weight="700" text-anchor="middle" letter-spacing="3">DEPARTMENT</text>
  <text x="932" y="286" fill="#e8ac57" font-family="Impact, Arial Narrow, sans-serif" font-size="62" font-weight="700" text-anchor="middle" letter-spacing="6">OF ORDER</text>
  <rect x="708" y="338" width="430" height="44" fill="#c4291c"/>
  <text x="923" y="369" fill="#f6ecd4" font-family="monospace" font-size="22" font-weight="700" text-anchor="middle" letter-spacing="2">PETTY POWER. BIG STAMPS.</text>
</svg>`;

const conceptB = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1232 706" width="1232" height="706">
  <rect width="1232" height="706" fill="#17594d"/>
  <polygon points="0,0 680,0 520,706 0,706" fill="#0d0f12"/>
  <!-- Towering absurd coat filling the frame -->
  <polygon points="100,706 160,180 560,180 620,706" fill="#24282d"/>
  <polygon points="270,180 450,180 360,460" fill="#f6ecd4"/>
  <polygon points="338,196 382,196 374,400 346,400" fill="#c4291c"/>
  <!-- Huge square Ministry lapel badge -->
  <rect x="424" y="284" width="96" height="96" fill="#e8ac57"/>
  <rect x="444" y="304" width="56" height="56" fill="#c4291c"/>
  <rect x="458" y="318" width="28" height="28" fill="#f6ecd4"/>
  <!-- Tiny absurd head -->
  <ellipse cx="360" cy="128" rx="44" ry="50" fill="#f6ecd4"/>
  <rect x="330" y="70" width="60" height="22" fill="#0d0f12"/>
  <rect x="314" y="88" width="92" height="8" fill="#0d0f12"/>
  <rect x="336" y="122" width="18" height="7" fill="#0d0f12"/>
  <rect x="366" y="122" width="18" height="7" fill="#0d0f12"/>
  <rect x="348" y="152" width="24" height="5" fill="#c4291c"/>
  <!-- Title -->
  <rect x="614" y="164" width="566" height="198" fill="#f6ecd4"/>
  <rect x="626" y="176" width="542" height="174" fill="#0d0f12"/>
  <text x="897" y="252" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="78" font-weight="700" text-anchor="middle">DEPARTMENT</text>
  <text x="897" y="324" fill="#c4291c" font-family="Impact, Arial Narrow, sans-serif" font-size="68" font-weight="700" text-anchor="middle" letter-spacing="5">OF ORDER</text>
  <rect x="664" y="392" width="466" height="42" fill="#e8ac57"/>
  <text x="897" y="421" fill="#0d0f12" font-family="monospace" font-size="22" font-weight="700" text-anchor="middle">OFFICIAL USE ONLY</text>
</svg>`;

const conceptC = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1232 706" width="1232" height="706">
  <rect width="1232" height="706" fill="#f6ecd4"/>
  <polygon points="0,0 1232,0 1232,290 0,360" fill="#0d0f12"/>
  <rect x="0" y="560" width="1232" height="146" fill="#c4291c"/>
  <!-- Queue of hatted citizens stretching across -->
  <g fill="#0d0f12">
    <polygon points="90,560 110,430 170,430 190,560"/><circle cx="140" cy="396" r="24"/><rect x="112" y="370" width="56" height="10"/>
    <polygon points="240,560 264,452 316,452 340,560"/><circle cx="290" cy="418" r="24"/><ellipse cx="290" cy="396" rx="28" ry="12"/>
    <polygon points="390,560 408,426 472,426 490,560"/><circle cx="440" cy="392" r="24"/><rect x="418" y="346" width="44" height="32"/><rect x="406" y="374" width="68" height="8"/>
    <polygon points="540,560 562,444 618,444 640,560"/><circle cx="590" cy="410" r="24"/><rect x="562" y="384" width="56" height="10"/>
    <polygon points="690,560 712,438 768,438 790,560"/><circle cx="740" cy="404" r="24"/><ellipse cx="740" cy="382" rx="28" ry="12"/>
    <polygon points="840,560 860,446 920,446 940,560"/><circle cx="890" cy="412" r="24"/><rect x="862" y="386" width="56" height="10"/>
  </g>
  <!-- Tall stamp booth -->
  <rect x="990" y="310" width="180" height="250" fill="#17594d"/>
  <rect x="1020" y="350" width="120" height="90" fill="#e8ac57"/>
  <rect x="1020" y="448" width="120" height="18" fill="#0d0f12"/>
  <text x="616" y="166" fill="#f6ecd4" font-family="Impact, Arial Narrow, sans-serif" font-size="112" font-weight="700" text-anchor="middle" letter-spacing="4">DEPARTMENT OF ORDER</text>
  <text x="616" y="246" fill="#e8ac57" font-family="monospace" font-size="30" font-weight="700" text-anchor="middle" letter-spacing="5">PLEASE TAKE A NUMBER</text>
</svg>`;

fs.writeFileSync(path.join(outDir, 'concept-a-loaf.svg'), conceptA, 'utf8');
fs.writeFileSync(path.join(outDir, 'concept-b-sable.svg'), conceptB, 'utf8');
fs.writeFileSync(path.join(outDir, 'concept-c-queue.svg'), conceptC, 'utf8');

const html = `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>D75 Store Art — Three Concepts</title>
<style>
  body{margin:0;padding:18px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}
  h1{font-family:Impact,sans-serif;letter-spacing:.04em;margin:0 0 6px}
  p.sub{color:#d9ccae;font-size:13px;margin:0 0 20px}
  section{margin-bottom:26px;padding:14px;background:#1b1d22;border-left:6px solid #c4291c}
  h2{margin:0 0 8px;font-family:Impact,sans-serif;letter-spacing:.04em}
  .full{width:100%;max-width:740px;height:auto;display:block;border:2px solid #0d0f12}
  .row{display:flex;flex-wrap:wrap;gap:18px;margin-top:12px;align-items:center}
  .thumb{padding:12px;display:inline-flex;flex-direction:column;gap:4px;font-size:11px;font-family:monospace}
  .thumb.dark{background:#171a21;color:#d9ccae}
  .thumb.light{background:#f0ece2;color:#0d0f12}
  .thumb img{width:231px;height:87px;object-fit:cover;border:1px solid rgba(0,0,0,.3)}
  .rec{color:#8fd7c4;font-weight:700}
</style>
</head>
<body>
<h1>D75 — Three Store Art Concepts</h1>
<p class="sub">Pure cut-paper SVG, no AI/stock/external fonts. Shown at 1232×706 ratio and 231×87 small capsule size on dark and light store backgrounds. Waiting for Humza's pick before exporting all Steam/itch.io sizes.</p>

<section>
  <h2>Concept A: APPROVED on the Last Loaf <span class="rec">(Recommended)</span></h2>
  <p>Instant half-second visual joke even at 231×87 — the stamped bread loaf tells the game's whole premise without needing a sentence.</p>
  <img class="full" src="concept-a-loaf.svg" alt="Concept A: APPROVED stamped across the last loaf">
  <div class="row">
    <div class="thumb dark"><img src="concept-a-loaf.svg" alt="231x87 dark">231×87 dark store</div>
    <div class="thumb light"><img src="concept-a-loaf.svg" alt="231x87 light">231×87 light store</div>
  </div>
</section>

<section>
  <h2>Concept B: Sable's Tiny Head on a Giant Coat</h2>
  <p>Strong silhouette and sharp executive contrast. Works great for vertical capsules, slightly less immediately funny about what the player does.</p>
  <img class="full" src="concept-b-sable.svg" alt="Concept B: Sable tiny head on giant coat">
  <div class="row">
    <div class="thumb dark"><img src="concept-b-sable.svg" alt="231x87 dark">231×87 dark store</div>
    <div class="thumb light"><img src="concept-b-sable.svg" alt="231x87 light">231×87 light store</div>
  </div>
</section>

<section>
  <h2>Concept C: Queue Spelling the Moment</h2>
  <p>Clean editorial poster vibe with strong title readability across the top. Characters become small at 231×87.</p>
  <img class="full" src="concept-c-queue.svg" alt="Concept C: Queue of hatted citizens waiting at stamp booth">
  <div class="row">
    <div class="thumb dark"><img src="concept-c-queue.svg" alt="231x87 dark">231×87 dark store</div>
    <div class="thumb light"><img src="concept-c-queue.svg" alt="231x87 light">231×87 light store</div>
  </div>
</section>
</body>
</html>
`;
fs.writeFileSync(path.join(outDir, 'index.html'), html, 'utf8');
console.log('Generated 3 D75 store concepts ->', path.join(outDir, 'index.html'));
