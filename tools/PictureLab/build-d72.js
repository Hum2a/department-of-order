// Generates D72 (PRJ-2644): quiet speaker letterheads for the 32 non-case cards (calls, openings, closings, memos).
// Produces Assets/DepartmentOfOrder/Content/Resources/Letterheads.json + blind-ID contact sheet.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const docket = JSON.parse(fs.readFileSync(path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Docket.json'), 'utf8'));
const outJson = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Letterheads.json');
const outHtml = path.join(__dirname, 'out', 'letterheads-sheet.html');
fs.mkdirSync(path.dirname(outHtml), { recursive: true });

const caseIds = new Set([
  'loaf','salt','bell','lift','seal10',
  'glass','power','chair','stair','spoon','plate','casting','jar','glass8','press',
  'minutes','seats','ink','ribbon','rent','draft','key','dial','fare','sleep','whistle','course','bill','proof','seals','carbon',
  'span','hammer','lease','awning','platform','route','coat','folio','margin','quorum','minute10','ledger10','name10'
]);

function speakerOf(c) {
  const s = String(c.speaker || '').toUpperCase();
  if (s.includes('VALE')) return 'vale';
  if (s.includes('MALK') || s.includes('ATTENDANCE')) return 'malk';
  if (s.includes('SABLE')) return 'sable';
  if (s.includes('NIMA')) return 'nima';
  if (s.includes('PELL')) return 'pell';
  if (s.includes('QUEN')) return 'quen';
  if (s.includes('RUSK')) return 'rusk';
  if (s.includes('ILK')) return 'ilk';
  if (s.includes('TARO')) return 'taro';
  return 'malk';
}

function kindOf(c) {
  if (c.id.startsWith('open.') || c.id === 'arrival') return 'morning';
  if (c.id.startsWith('call.') || c.id === 'copy' || c.id === 'sable') return 'call';
  return 'report';
}

// Distinct quiet mark per speaker (SVG preview + data tokens for UI rendering)
const marks = {
  vale:  { name: 'Ruler margin', accent: 'c4291c', note: 'Twin ruler-straight vertical red rules & ledger square tab', svg: '<rect x="10" y="0" width="3" height="120" fill="#c4291c"/><rect x="16" y="0" width="1.5" height="120" fill="#0d0f12"/><rect x="160" y="0" width="30" height="14" fill="#0d0f12"/>' },
  malk:  { name: 'Triplicate slip', accent: '24282d', note: 'Three slightly skewed carbon sheets slipping out of alignment', svg: '<rect x="12" y="10" width="166" height="96" fill="#d9ccae" transform="rotate(-2 95 58)"/><rect x="12" y="10" width="166" height="96" fill="#b4bbb8" transform="rotate(1.5 95 58)"/><rect x="12" y="10" width="166" height="96" fill="#f6ecd4" stroke="#0d0f12" stroke-width="2"/>' },
  sable: { name: 'Executive banner', accent: '0d0f12', note: 'Oversized black-and-gold top header occupying a third of the sheet', svg: '<rect x="0" y="0" width="190" height="40" fill="#0d0f12"/><rect x="0" y="38" width="190" height="5" fill="#e8ac57"/><rect x="82" y="8" width="26" height="24" fill="#c4291c"/><rect x="89" y="14" width="12" height="12" fill="#f6ecd4"/>' },
  nima:  { name: 'Hot pan ring', accent: '9c2216', note: 'Warm terracotta ring mark from a hot soup pot in the corner', svg: '<circle cx="152" cy="84" r="24" fill="none" stroke="#9c2216" stroke-width="5" opacity="0.65"/><circle cx="150" cy="86" r="20" fill="none" stroke="#e8ac57" stroke-width="2" opacity="0.6"/>' },
  pell:  { name: 'Key tag stub', accent: '17594d', note: 'Green perforated corner stub with brass punch hole', svg: '<rect x="140" y="0" width="50" height="26" fill="#17594d"/><circle cx="172" cy="13" r="5" fill="#f6ecd4"/><line x1="0" y1="26" x2="190" y2="26" stroke="#17594d" stroke-width="2" stroke-dasharray="5 4"/>' },
  quen:  { name: 'Punched ticket', accent: 'e8ac57', note: 'Diagonal ochre tram stripe with twin punched edge notches', svg: '<rect x="0" y="0" width="18" height="120" fill="#e8ac57"/><circle cx="0" cy="36" r="6" fill="#121114"/><circle cx="0" cy="84" r="6" fill="#121114"/><rect x="18" y="0" width="3" height="120" fill="#0d0f12"/>' },
  rusk:  { name: 'Cut newsprint', accent: '8fd7c4', note: 'Teal slanted corner fold and coarse ink bar', svg: '<polygon points="148,0 190,0 190,42" fill="#8fd7c4"/><polygon points="148,0 148,42 190,42" fill="#d9ccae"/><rect x="12" y="102" width="76" height="6" fill="#0d0f12"/>' },
  ilk:   { name: 'Galley rule', accent: 'c4291c', note: 'Heavy brass typesetting bar with crisp alignment ticks', svg: '<rect x="0" y="0" width="190" height="10" fill="#0d0f12"/><rect x="16" y="10" width="3" height="10" fill="#c4291c"/><rect x="46" y="10" width="3" height="10" fill="#0d0f12"/><rect x="76" y="10" width="3" height="10" fill="#c4291c"/><rect x="106" y="10" width="3" height="10" fill="#0d0f12"/><rect x="136" y="10" width="3" height="10" fill="#c4291c"/>' },
  taro:  { name: 'Foundry plate', accent: '24282d', note: 'Dark iron bottom rivet bar and diagonal warning corner', svg: '<rect x="0" y="104" width="190" height="16" fill="#24282d"/><circle cx="14" cy="112" r="3" fill="#e8ac57"/><circle cx="95" cy="112" r="3" fill="#e8ac57"/><circle cx="176" cy="112" r="3" fill="#e8ac57"/>' }
};

const entries = docket.cards.filter(c => !caseIds.has(c.id)).map(c => {
  const speaker = speakerOf(c);
  const kind = kindOf(c);
  const day = c.day ?? 1;
  const wear = day >= 8 ? 3 : day >= 5 ? 2 : day >= 3 ? 1 : 0;
  return { id: c.id, day, kind, speaker, mark: marks[speaker].name, accent: marks[speaker].accent, wear, replyMark: kind === 'call' ? 'notch' : kind === 'morning' ? 'fold' : 'seal' };
});

fs.writeFileSync(outJson, JSON.stringify({ speakers: Object.fromEntries(Object.entries(marks).map(([k, v]) => [k, { name: v.name, accent: v.accent, note: v.note }])), letterheads: entries }, null, 2) + '\n', 'utf8');

const cardsHtml = entries.map(e => {
  const m = marks[e.speaker];
  const bg = e.wear >= 3 ? '#e7ddc4' : e.wear >= 2 ? '#ede3ca' : '#f6ecd4';
  const kindBar = e.kind === 'morning' ? '<rect x="0" y="114" width="190" height="6" fill="#e8ac57"/>'
    : e.kind === 'call' ? '<polygon points="0,0 28,0 0,28" fill="#c4291c"/>'
    : '<rect x="148" y="96" width="34" height="16" fill="#0d0f12"/><text x="165" y="107" fill="#f6ecd4" font-size="8" font-family="monospace" text-anchor="middle">FILE</text>';
  const wearSvg = (e.wear >= 1 ? '<circle cx="174" cy="16" r="6" fill="#c4291c" opacity="0.5"/>' : '')
    + (e.wear >= 2 ? '<rect x="150" y="108" width="24" height="6" fill="#9c2216" transform="rotate(-12 162 111)"/>' : '')
    + (e.wear >= 3 ? '<rect x="8" y="106" width="22" height="6" fill="#0d0f12" opacity="0.35"/>' : '');
  return `<figure class="lh">
    <svg viewBox="0 0 190 120" width="190" height="120" xmlns="http://www.w3.org/2000/svg">
      <rect width="190" height="120" fill="${bg}"/>
      ${m.svg}
      <rect x="28" y="44" width="118" height="6" fill="#0d0f12" opacity="0.7"/>
      <rect x="28" y="56" width="96" height="4" fill="#24282d" opacity="0.45"/>
      <rect x="28" y="65" width="108" height="4" fill="#24282d" opacity="0.45"/>
      <rect x="28" y="74" width="72" height="4" fill="#24282d" opacity="0.45"/>
      ${kindBar}
      ${wearSvg}
    </svg>
    <figcaption><strong>${e.id}</strong> &middot; D${String(e.day).padStart(2,'0')} &middot; ${e.kind} &middot; wear ${e.wear}<br><span>${m.name}</span></figcaption>
  </figure>`;
}).join('\n');

fs.writeFileSync(outHtml, `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D72 — 32 Speaker Letterheads (Names Hidden)</title><style>body{margin:0;padding:16px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;margin:0 0 6px}p{color:#d9ccae;font-size:13px;margin:0 0 16px}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(196px,1fr));gap:12px}.lh{margin:0;background:#1e2026;padding:8px;border:1px solid #4a5055}svg{width:100%;height:auto;display:block;border:2px solid #0d0f12}figcaption{font-size:10px;font-family:monospace;margin-top:6px;color:#d9ccae}figcaption span{color:#e8ac57}</style></head><body><h1>D72 — 32 Conversation, Call, Opening &amp; Report Letterheads</h1><p>Names hidden inside artwork so each speaker is recognizable by mark alone. Paper wears from Day 1 to Day 10.</p><main class="grid">${cardsHtml}</main></body></html>`, 'utf8');
console.log(`Generated ${entries.length} letterheads -> ${outJson} and ${outHtml}`);
