// D76 (PRJ-2648): Draws 24 completely distinct cut-paper medals, ribbons, certificates & useless objects
// for OpenCode's 24 citations in Core/Citations.cs (earned + locked grayscale teasing-hint album).
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const cs = fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Core/Citations.cs'), 'utf8');
const outDir = path.join(__dirname, 'out', 'd76');
fs.mkdirSync(outDir, { recursive: true });
const outJson = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/CitationArt.json');

// Parse real citation definitions straight from Core/Citations.cs
const defs = [];
for (const m of cs.matchAll(/C\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"\)/g)) {
  defs.push({ id: m[1], title: m[2], reason: m[3], hint: m[4], kind: m[5] });
}

// 24 completely distinct silhouettes (medals, ribbons, certificates, badges, useless objects)
const art = {
  'long-appointment': '<rect x="18" y="18" width="44" height="34" fill="#17594d"/><rect x="14" y="48" width="52" height="10" fill="#e8ac57"/><rect x="20" y="58" width="6" height="14" fill="#0d0f12"/><rect x="54" y="58" width="6" height="14" fill="#0d0f12"/><circle cx="40" cy="34" r="7" fill="#f6ecd4"/>',
  'three-keys': '<circle cx="40" cy="24" r="14" fill="none" stroke="#e8ac57" stroke-width="5"/><rect x="22" y="34" width="6" height="28" fill="#e8ac57"/><rect x="37" y="38" width="6" height="28" fill="#c4291c"/><rect x="52" y="34" width="6" height="28" fill="#8fd7c4"/>',
  'acting-grace': '<polygon points="10,12 70,12 64,62 40,72 16,62" fill="#c4291c"/><rect x="20" y="24" width="40" height="8" fill="#f6ecd4"/><circle cx="40" cy="48" r="10" fill="#e8ac57"/>',
  'unlit-office': '<rect x="26" y="34" width="28" height="34" fill="#0d0f12"/><rect x="34" y="16" width="12" height="18" fill="#f6ecd4"/><polygon points="40,4 46,16 34,16" fill="#e8ac57"/><rect x="16" y="64" width="48" height="6" fill="#9c2216"/>',
  'queue-theory': '<rect x="8" y="18" width="64" height="44" fill="#f6ecd4" stroke="#0d0f12" stroke-width="4"/><rect x="18" y="30" width="8" height="22" fill="#0d0f12"/><rect x="32" y="30" width="8" height="22" fill="#c4291c"/><rect x="46" y="30" width="8" height="22" fill="#17594d"/><rect x="60" y="30" width="4" height="22" fill="#e8ac57"/>',
  'blue-binding': '<polygon points="40,8 50,28 72,30 56,44 60,66 40,54 20,66 24,44 8,30 30,28" fill="#8fd7c4" stroke="#0d0f12" stroke-width="3"/><circle cx="40" cy="39" r="9" fill="#17594d"/>',
  'crimson-order': '<circle cx="40" cy="40" r="24" fill="#c4291c"/><circle cx="40" cy="40" r="15" fill="#9c2216"/><rect x="32" y="32" width="16" height="16" fill="#e8ac57"/><polygon points="32,60 40,74 48,60" fill="#c4291c"/>',
  'something-in-tin': '<rect x="16" y="24" width="48" height="36" fill="#17594d"/><rect x="12" y="18" width="56" height="8" fill="#e8ac57"/><circle cx="32" cy="44" r="9" fill="#e8ac57"/><circle cx="48" cy="40" r="9" fill="#f6ecd4"/>',
  'travelling-desk': '<rect x="14" y="24" width="52" height="30" fill="#9c2216"/><rect x="14" y="24" width="52" height="8" fill="#e8ac57"/><circle cx="24" cy="60" r="7" fill="#0d0f12"/><circle cx="56" cy="60" r="7" fill="#0d0f12"/><rect x="32" y="14" width="16" height="10" fill="none" stroke="#0d0f12" stroke-width="4"/>',
  'long-spoons': '<rect x="10" y="34" width="46" height="8" fill="#b4bbb8"/><ellipse cx="60" cy="38" rx="14" ry="10" fill="#e8ac57"/><polygon points="10,48 48,48 44,58 14,58" fill="#c4291c"/>',
  'second-entrance': '<rect x="12" y="16" width="22" height="52" fill="#24282d"/><rect x="46" y="16" width="22" height="52" fill="#17594d"/><rect x="8" y="42" width="64" height="6" fill="#c4291c"/><circle cx="28" cy="44" r="3" fill="#e8ac57"/><circle cx="52" cy="44" r="3" fill="#e8ac57"/>',
  'travelling-office': '<rect x="20" y="12" width="40" height="30" fill="#e8ac57"/><rect x="14" y="38" width="52" height="24" fill="#c4291c"/><rect x="28" y="48" width="24" height="6" fill="#f6ecd4"/>',
  'painted-sunrise': '<rect x="10" y="14" width="60" height="48" fill="#f6ecd4" stroke="#e8ac57" stroke-width="5"/><circle cx="40" cy="48" r="16" fill="#c4291c"/><rect x="15" y="48" width="50" height="9" fill="#ff9f84"/>',
  'clapper-keeper': '<path d="M22,46 Q40,8 58,46 Z" fill="#e8ac57"/><circle cx="40" cy="54" r="11" fill="#c4291c"/><rect x="36" y="42" width="8" height="10" fill="#0d0f12"/>',
  'market-stop': '<rect x="12" y="22" width="56" height="36" fill="#17594d"/><circle cx="24" cy="40" r="10" fill="#e8ac57"/><circle cx="56" cy="40" r="10" fill="#c4291c"/><rect x="24" y="38" width="32" height="4" fill="#f6ecd4"/>',
  'middle-ambition': '<polygon points="14,56 40,14 66,56" fill="#e8ac57" stroke="#0d0f12" stroke-width="3"/><rect x="24" y="44" width="32" height="8" fill="#c4291c"/>',
  'personal-furniture': '<rect x="12" y="36" width="56" height="14" fill="#9c2216"/><rect x="22" y="16" width="36" height="22" fill="#e8ac57"/><rect x="32" y="22" width="16" height="10" fill="#c4291c"/>',
  'modesty-triplicate': '<rect x="10" y="14" width="44" height="44" fill="#d9ccae" transform="rotate(-6 32 36)"/><rect x="16" y="18" width="44" height="44" fill="#e8ac57"/><rect x="22" y="22" width="44" height="44" fill="#f6ecd4" stroke="#0d0f12" stroke-width="3"/><rect x="28" y="34" width="32" height="6" fill="#c4291c"/>',
  'edible-ministry': '<rect x="18" y="24" width="44" height="38" fill="#ff9f84"/><rect x="14" y="18" width="52" height="10" fill="#f6ecd4"/><circle cx="56" cy="24" r="10" fill="#121114"/>',
  'walking-authority': '<rect x="36" y="18" width="8" height="48" fill="#0d0f12"/><circle cx="40" cy="18" r="12" fill="#e8ac57"/><rect x="28" y="62" width="24" height="8" fill="#c4291c"/>',
  'same-window-twice': '<rect x="10" y="14" width="60" height="48" fill="#8fd7c4" stroke="#0d0f12" stroke-width="4"/><rect x="38" y="14" width="4" height="48" fill="#0d0f12"/><circle cx="24" cy="38" r="8" fill="#e8ac57"/><circle cx="56" cy="38" r="8" fill="#e8ac57"/>',
  'second-oath': '<rect x="16" y="18" width="22" height="44" fill="#0d0f12"/><rect x="42" y="18" width="22" height="44" fill="#c4291c"/><circle cx="27" cy="26" r="6" fill="#f6ecd4"/><circle cx="53" cy="26" r="6" fill="#e8ac57"/>',
  'removable-name': '<rect x="12" y="26" width="56" height="28" fill="#e8ac57" stroke="#0d0f12" stroke-width="3"/><circle cx="22" cy="26" r="5" fill="#0d0f12"/><circle cx="58" cy="26" r="5" fill="#0d0f12"/><rect x="24" y="37" width="32" height="6" fill="#c4291c"/>',
  'belt-and-stamp': '<rect x="10" y="32" width="60" height="16" fill="#0d0f12"/><rect x="30" y="28" width="20" height="24" fill="#e8ac57"/><circle cx="40" cy="40" r="5" fill="#c4291c"/>'
};

const catalog = defs.map(d => ({ ...d, hasArt: Boolean(art[d.id]), shape: art[d.id] || '' }));
fs.writeFileSync(outJson, JSON.stringify({ citations: catalog }, null, 2) + '\n', 'utf8');

const cards = catalog.map(c => `
  <article class="cit">
    <div class="pair">
      <div class="box"><svg viewBox="0 0 80 80" width="80" height="80">${c.shape}</svg><span>EARNED</span></div>
      <div class="box locked"><svg viewBox="0 0 80 80" width="80" height="80">${c.shape}</svg><span>LOCKED</span></div>
    </div>
    <h3>${c.title}</h3>
    <p class="kind">${c.kind.toUpperCase()} &middot; <code>${c.id}</code></p>
    <p class="reason">${c.reason}</p>
    <p class="hint">Locked hint: "${c.hint}"</p>
  </article>`).join('\n');

fs.writeFileSync(path.join(outDir, 'citations-sheet.html'), `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D76 — 24 Petty Citations Display Case</title><style>body{margin:0;padding:18px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;margin:0 0 6px}p.sub{color:#d9ccae;font-size:13px;margin:0 0 16px}.btn{background:#c4291c;color:#f6ecd4;border:0;padding:7px 14px;font-weight:700;cursor:pointer;margin-bottom:14px}.bw svg{filter:grayscale(1) contrast(1.2)}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(250px,1fr));gap:14px}.cit{background:#f6ecd4;color:#0d0f12;padding:12px;border-left:6px solid #c4291c;box-shadow:5px 5px 0 #000}.pair{display:flex;gap:10px}.box{background:#1b1d22;padding:8px;text-align:center;flex:1}.box span{display:block;font-size:9px;font-family:monospace;color:#8fd7c4;margin-top:4px}.box.locked svg{filter:grayscale(1) brightness(.55) contrast(1.1);opacity:.75}.box.locked span{color:#d9ccae}h3{margin:8px 0 2px;font-size:15px}.kind{margin:0 0 6px;font-size:10px;font-family:monospace;color:#c4291c;font-weight:700}.reason{margin:0 0 6px;font-size:12px}.hint{margin:0;font-size:11px;font-style:italic;color:#4a5055}</style></head><body><h1>D76 — 24 Petty Citations Display Case</h1><p class="sub">Distinct medal, ribbon, certificate, badge, or useless object for each citation in <code>Core/Citations.cs</code>. Earned vs locked grayscale teasing-hint state.</p><button class="btn" onclick="document.body.classList.toggle('bw')">Toggle Black &amp; White</button><main class="grid">${cards}</main></body></html>`, 'utf8');
console.log(`Generated ${catalog.length} citation drawings -> ${outDir}/citations-sheet.html`);
