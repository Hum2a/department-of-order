// D106 / Dot D105 address contract. Zero-dependency checks for Highlights.json.
// docs/HIGHLIGHTS.md on dot/D105-highlight-ink defines the addresses, nth and kinds.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const res = path.join(repo, 'Assets', 'DepartmentOfOrder', 'Content', 'Resources');
const read = n => JSON.parse(fs.readFileSync(path.join(res, n + '.json'), 'utf8').replace(/^\uFEFF/, ''));
const deck = JSON.parse(fs.readFileSync(path.join(__dirname, 'marks.json'), 'utf8').replace(/^\uFEFF/, ''));
const docket = read('Docket'), lines = read('Lines'), speeches = read('Speeches'), aftermath = read('Aftermath'),
  carbons = read('Carbons'), grievances = read('Grievances'), finales = read('Finales'), overheard = read('Overheard'), phrases = read('Phrases');

const KINDS = ['name', 'thing', 'rule', 'cost', 'clue'];
const FILE_NAME = { docket: 'Docket.json', lines: 'Lines.json', speeches: 'Speeches.json', aftermath: 'Aftermath.json', carbons: 'Carbons.json', grievances: 'Grievances.json', finales: 'Finales.json', overheard: 'Overheard.json', phrases: 'Phrases.json' };

let errors = 0, checks = 0;
const fail = msg => { console.error('FAIL:', msg); errors++; };
const ok = (cond, msg) => { checks++; if (!cond) fail(msg); return cond; };

// Complete source dictionary from docs/HIGHLIGHTS.md (all families, including optional fields).
const sources = new Map();        // address -> literal source text
const required = new Map();       // address -> { file, day, max, style, group }
const addSource = (at, text) => { if (typeof text === 'string') sources.set(at, text); };
function req(at, file, day, max, style, group, value) {
  if (typeof value !== 'string' || value.length === 0) return;
  addSource(at, value);
  required.set(at, { file, day, max, style, group });
}

for (const c of docket.cards) {
  addSource(`docket/${c.id}/title`, c.title);
  addSource(`docket/${c.id}/body`, c.body);
  if (c.body) req(`docket/${c.id}/body`, 'docket', c.day, 3, 'docket-body', 'Docket', c.body);
  c.options.forEach((o, i) => {
    addSource(`docket/${c.id}/options.${i}.label`, o.label);
    addSource(`docket/${c.id}/options.${i}.reply`, o.reply);
    addSource(`docket/${c.id}/options.${i}.echo`, o.echo);
    if (o.reply) req(`docket/${c.id}/options.${i}.reply`, 'docket', c.day, 1, 'reply', 'Docket', o.reply);
  });
}
for (let di = 0; di < docket.calendar.length; di++) {
  const d = docket.calendar[di];
  const base = `docket/day.${di + 1}`;
  for (const f of ['title', 'source', 'news', 'rumour', 'update', 'opening', 'after', 'decree', 'rule', 'reason', 'pencil']) addSource(`${base}/${f}`, d[f]);
  (d.headlines || []).forEach((h, i) => addSource(`${base}/headlines.${i}`, h));
  (d.offers || []).forEach((h, i) => addSource(`${base}/offers.${i}`, h));
}
for (const l of lines.lines) { addSource(`lines/${l.id}/text`, l.text); req(`lines/${l.id}/text`, 'lines', null, 2, 'spoken', 'Lines', l.text); }
for (const sp of speeches.speeches) {
  const base = `speeches/${sp.day}`;
  for (const f of ['title', 'by']) { addSource(`${base}/${f}`, sp[f]); req(`${base}/${f}`, 'speeches', sp.day, 1, 'label', 'Speeches', sp[f]); }
  (sp.parts || []).forEach((p, i) => req(`${base}/parts.${i}`, 'speeches', sp.day, 1, 'speech-part', 'Speeches', p));
  (sp.rules || []).forEach((r, i) => req(`${base}/rules.${i}.text`, 'speeches', sp.day, 1, 'rule', 'Speeches', r.text));
}
for (const c of aftermath.consequences) {
  for (const f of ['spot', 'label', 'suffers', 'loss']) {
    addSource(`aftermath/${c.id}/${f}`, c[f]);
    req(`aftermath/${c.id}/${f}`, 'aftermath', null, 1, 'caption', 'Aftermath', c[f]);
  }
  (c.stages || []).forEach((st, i) => req(`aftermath/${c.id}/stages.${i}.look`, 'aftermath', null, 1, 'caption', 'Aftermath', st.look));
}
for (const p of aftermath.pairs) req(`aftermath/pair.${p.id}/look`, 'aftermath', null, 1, 'caption', 'Aftermath', p.look);
for (const s of carbons.sheets) {
  req(`carbons/${s.day}/hint`, 'carbons', s.day, 1, 'caption', 'Carbons', s.hint);
  req(`carbons/${s.day}/text`, 'carbons', s.day, 1, 'note', 'Carbons', s.text);
}
for (const d of grievances.days) {
  req(`grievances/${d.day}/title`, 'grievances', d.day, 1, 'title', 'Grievances', d.title);
  d.slips.forEach((s, i) => {
    req(`grievances/${d.day}/slips.${i}.complaint`, 'grievances', d.day, 1, 'grievance', 'Grievances', s.complaint);
    req(`grievances/${d.day}/slips.${i}.refusal`, 'grievances', d.day, 1, 'grievance', 'Grievances', s.refusal);
  });
}
for (const [k, v] of Object.entries(finales.labels || {})) {
  addSource(`finales/labels/${k}`, v);
  req(`finales/labels/${k}`, 'finales', null, 1, 'label', 'Finales', v);
}
for (const e of finales.endings) for (const f of ['kicker', 'title', 'epitaph', 'remaining']) {
  addSource(`finales/${e.id}/${f}`, e[f]);
  req(`finales/${e.id}/${f}`, 'finales', null, 1, 'finale', 'Finales', e[f]);
}
for (const d of finales.departments) {
  addSource(`finales/${d.id}/name`, d.name); addSource(`finales/${d.id}/text`, d.text);
  req(`finales/${d.id}/name`, 'finales', null, 1, 'finale', 'Finales', d.name);
  req(`finales/${d.id}/text`, 'finales', null, 1, 'finale', 'Finales', d.text);
}
for (const arr of [finales.memories, finales.worst, finales.losses, finales.lossFallbacks])
  for (const item of arr) { addSource(`finales/${item.id}/text`, item.text); req(`finales/${item.id}/text`, 'finales', null, 1, 'finale', 'Finales', item.text); }
for (const st of finales.stages || []) {
  (st.things || []).forEach((t, j) => addSource(`finales/stage.${st.ending}.${j}`, '')); // technical direction only
}
for (const r of overheard.remarks) r.lines.forEach((l, i) => req(`overheard/${r.id}/lines.${i}.text`, 'overheard', null, 1, 'caption', 'Overheard', l.text));
for (const p of phrases.phrases) req(`phrases/${p.id}/text`, 'phrases', null, 2, 'phrase', 'Phrases', p.text);

// Parse and validate the data.
ok(deck && Array.isArray(deck.marks), 'Highlights.json must have a marks array');
const seenAt = new Set();
const counts = {};
const kindCounts = {};
for (const file of Object.keys(FILE_NAME)) counts[file] = { texts: 0, decided: 0, marked: 0, marks: 0, byKind: Object.fromEntries(KINDS.map(k => [k, 0])) };
for (const [at, info] of required) counts[info.file].texts++;
for (const row of deck.marks || []) {
  ok(row && typeof row.at === 'string' && Array.isArray(row.words), 'each mark row needs at and words');
  if (!row || typeof row.at !== 'string') continue;
  ok(!seenAt.has(row.at), `duplicate address ${row.at}`);
  seenAt.add(row.at);
  const addr = row.at.split('/');
  ok(addr.length === 3 && FILE_NAME[addr[0]], `bad address ${row.at}`);
  if (!sources.has(row.at)) { fail(`address does not resolve in the sources: ${row.at}`); continue; }
  const src = sources.get(row.at);
  const info = required.get(row.at) || { file: addr[0], max: 1, style: 'optional', group: addr[0] };
  const c = counts[info.file]; c.decided++;
  if (row.words.length) { c.marked++; c.marks += row.words.length; }
  else continue;
  ok(row.words.length <= info.max, `${row.at}: ${row.words.length} marks exceeds limit ${info.max} (${info.style})`);
  const taken = new Array(src.length).fill(false);
  let usedLetters = 0;
  for (const m of row.words) {
    if (!m || typeof m.text !== 'string' || typeof m.kind !== 'string') { fail(`${row.at}: missing text/kind`); continue; }
    ok(KINDS.includes(m.kind), `${row.at}: unknown kind '${m.kind}'`);
    const text = m.text, nth = m.nth === undefined ? 1 : m.nth;
    ok(Number.isInteger(nth) && nth >= 1, `${row.at}: bad nth ${nth}`);
    ok(text.trim() === text && text.length > 0, `${row.at}: mark text has outer whitespace or is empty`);
    ok(!/[{}]/.test(text), `${row.at}: mark text contains a placeholder brace`);
    const words = text.trim().split(/\s+/).filter(Boolean);
    ok(words.length >= 1 && words.length <= 7, `${row.at}: '${text}' is ${words.length} words (must be 1..7)`);
    ok(text.length < src.trim().length && text !== src.trim(), `${row.at}: '${text}' marks a whole text`);
    let pos = -1, from = 0;
    for (let k = 0; k < nth; k++) { pos = src.indexOf(text, from); if (pos < 0) break; from = pos + text.length; }
    ok(pos >= 0, `${row.at}: '${text}' does not occur at nth ${nth}`);
    if (pos >= 0) {
      let overlap = false;
      for (let j = pos; j < pos + text.length; j++) { if (taken[j]) overlap = true; taken[j] = true; }
      ok(!overlap, `${row.at}: '${text}' overlaps another mark`);
    }
    usedLetters += text.replace(/\s/g, '').length;
    if (KINDS.includes(m.kind) && c.byKind) { c.byKind[m.kind]++; kindCounts[m.kind] = (kindCounts[m.kind] || 0) + 1; }
  }
  const letters = src.replace(/\s/g, '').length;
  // A long passage keeps to two fifths. A short line may give half of itself to one good phrase.
  const cap = Math.floor((letters < 90 ? .56 : .4) * letters);
  ok(usedLetters <= cap, `${row.at}: marks cover ${usedLetters}/${letters} letters, more than ${cap}`);
}
// Required coverage: every addressed source text must have an explicit decision (empty words = deliberately none).
for (const [at, info] of required) ok(seenAt.has(at), `required source is not decided: ${at}`);
// Docket: at most three marks for a case with any one reply (body + reply).
for (const c of docket.cards) {
  const body = (deck.marks.find(r => r && r.at === `docket/${c.id}/body`) || { words: [] }).words.length;
  c.options.forEach((_, i) => {
    const row = deck.marks.find(r => r && r.at === `docket/${c.id}/options.${i}.reply`);
    const reply = row ? row.words.length : 0;
    ok(body + reply <= 3, `docket/${c.id}: body + reply.${i} has ${body + reply} marks (max 3)`);
  });
}
// What the game reads: whole passages with the places to mark in them. A passage that is filled in at run time
// ("{0}") is kept as the piece between the blanks. The complaints window is a matching game, so it gets no ink.
const NO_INK = ['grievances'];
const flat = s => s.replace(/\s+/g, ' ');
const passages = new Map();
for (const row of deck.marks || []) {
  if (!row.words || !row.words.length || NO_INK.includes(row.at.split('/')[0]) || !sources.has(row.at)) continue;
  const src = sources.get(row.at);
  let from = 0;
  for (const raw of src.split(/\{[^}]*\}/)) {
    const start = src.indexOf(raw, from); from = start + raw.length;
    const lead = raw.length - raw.trimStart().length, text = flat(raw.trim()), ink = [];
    for (const m of row.words) {
      let pos = -1, at = 0;
      for (let k = 0; k < (m.nth || 1); k++) { pos = src.indexOf(m.text, at); at = pos + m.text.length; }
      const local = pos - start - lead;
      if (local < 0 || pos + m.text.length > start + raw.length) continue;
      ink.push({ at: flat(raw.trim().slice(0, local)).length, size: flat(m.text).length, kind: m.kind });
    }
    if (!ink.length) continue;
    ink.sort((a, b) => a.at - b.at);
    ok(text.length >= 12, `${row.at}: '${text}' is too short to be told apart from other words`);
    const same = passages.get(text);
    ok(!same || JSON.stringify(same) === JSON.stringify(ink), `${row.at}: the same words are marked differently elsewhere`);
    passages.set(text, ink);
  }
}
const baked = '{"passages":[\n' + [...passages].map(([text, ink]) => JSON.stringify({ text, ink })).join(',\n') + '\n]}\n';
const out = path.join(res, 'Highlights.json');
if (process.argv.includes('--bake')) fs.writeFileSync(out, baked);
ok(fs.existsSync(out) && fs.readFileSync(out, 'utf8').replace(/\r/g, '') === baked, 'Highlights.json is out of date: run node tools/HighlightLab/check.js --bake');

const totalRequired = required.size;
const totalDecided = [...seenAt].filter(a => required.has(a)).length;
const totalMarked = Object.values(counts).reduce((n, c) => n + c.marked, 0);
const totalMarks = Object.values(counts).reduce((n, c) => n + c.marks, 0);
if (errors > 0) {
  console.error(`FAILED: ${errors} highlight error(s) across ${checks} checks.`);
  process.exit(1);
}
console.log(`PASS D106: ${deck.marks.length} records cover ${totalDecided}/${totalRequired} required source texts (${totalMarked} marked rows, ${totalMarks} marks); every mark exists, has a known kind, 1–7 words, no overlap, ≤ two fifths of a passage or half a short line and respects its per-text limit.`);
console.log('Counts by file (texts / decided / marked rows / marks) and by kind:');
for (const file of Object.keys(FILE_NAME)) {
  const c = counts[file];
  const ks = KINDS.filter(k => c.byKind[k]).map(k => `${k}:${c.byKind[k]}`).join(' ') || '-';
  console.log(`  ${FILE_NAME[file].padEnd(17)} ${String(c.texts).padStart(4)} / ${String(c.decided).padStart(4)} / ${String(c.marked).padStart(3)} / ${String(c.marks).padStart(3)}   ${ks}`);
}
console.log('By kind: ' + KINDS.map(k => `${k} ${kindCounts[k] || 0}`).join(', '));
