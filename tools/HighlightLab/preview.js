// Writes tools/HighlightLab/preview.html: every D106 source text with its marks, in play order,
// filterable by file and day. Zero dependencies; open the file directly in a browser.
// Usage: node tools/HighlightLab/preview.js [output.html]
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const res = path.join(repo, 'Assets', 'DepartmentOfOrder', 'Content', 'Resources');
const read = n => JSON.parse(fs.readFileSync(path.join(res, n + '.json'), 'utf8').replace(/^\uFEFF/, ''));
const deck = JSON.parse(fs.readFileSync(path.join(__dirname, 'marks.json'), 'utf8').replace(/^\uFEFF/, ''));
const docket = read('Docket'), lines = read('Lines'), speeches = read('Speeches'), aftermath = read('Aftermath'),
  carbons = read('Carbons'), grievances = read('Grievances'), finales = read('Finales'), overheard = read('Overheard'), phrases = read('Phrases');
const marks = new Map((deck.marks || []).map(r => [r.at, r.words || []]));
const esc = s => String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');

const rows = [];
let order = 0;
function add(at, src, file, group, day, label, style = '') {
  if (typeof src !== 'string' || !src.length) return;
  rows.push({ at, src, file, group, day: day == null ? null : day, dayLabel: day == null ? 'No day' : String(day), label, style, words: marks.get(at) || [], order: order++ });
}
// Docket cards carry no day field: 13 setup cards on day 1, then 7 cards (open.D ... close.D) for days 2–10.
const docketDay = idx => idx <= 12 ? 1 : Math.min(10, 2 + Math.floor((idx - 13) / 7));
docket.cards.forEach((c, idx) => {
  const day = docketDay(idx);
  add(`docket/${c.id}/body`, c.body, 'Docket.json', `Docket / ${c.id}`, day, `${c.title} — body`);
  c.options.forEach((o, i) => add(`docket/${c.id}/options.${i}.reply`, o.reply, 'Docket.json', `Docket / ${c.id}`, day, `${c.title} — reply ${i + 1}: ${o.label}`, 'reply'));
});
for (const l of lines.lines) add(`lines/${l.id}/text`, l.text, 'Lines.json', 'Lines', null, `${l.speaker} · ${l.id}`, 'line');
for (const sp of speeches.speeches) {
  add(`speeches/${sp.day}/title`, sp.title, 'Speeches.json', `Speech day ${sp.day}`, sp.day, `Day ${sp.day} title`);
  add(`speeches/${sp.day}/by`, sp.by, 'Speeches.json', `Speech day ${sp.day}`, sp.day, `Day ${sp.day} byline`);
  sp.parts.forEach((p, i) => add(`speeches/${sp.day}/parts.${i}`, p, 'Speeches.json', `Speech day ${sp.day}`, sp.day, `Day ${sp.day} part ${i + 1}`));
  sp.rules.forEach((r, i) => add(`speeches/${sp.day}/rules.${i}.text`, r.text, 'Speeches.json', `Speech day ${sp.day}`, sp.day, `Day ${sp.day} rule ${i + 1}`));
}
for (const c of aftermath.consequences) {
  for (const f of ['spot', 'label', 'suffers', 'loss']) add(`aftermath/${c.id}/${f}`, c[f], 'Aftermath.json', 'Aftermath', null, `${c.id} · ${f}`);
  (c.stages || []).forEach((st, i) => add(`aftermath/${c.id}/stages.${i}.look`, st.look, 'Aftermath.json', 'Aftermath', null, `${c.id} · look after ${st.after}`));
}
for (const p of aftermath.pairs) add(`aftermath/pair.${p.id}/look`, p.look, 'Aftermath.json', 'Aftermath', null, `pair ${p.id} look`);
for (const s of carbons.sheets) {
  add(`carbons/${s.day}/hint`, s.hint, 'Carbons.json', `Carbon day ${s.day}`, s.day, `Day ${s.day} hint`);
  add(`carbons/${s.day}/text`, s.text, 'Carbons.json', `Carbon day ${s.day}`, s.day, `Day ${s.day} sheet`);
}
for (const d of grievances.days) {
  add(`grievances/${d.day}/title`, d.title, 'Grievances.json', `Window day ${d.day}`, d.day, `Day ${d.day} title`);
  d.slips.forEach((s, i) => {
    add(`grievances/${d.day}/slips.${i}.complaint`, s.complaint, 'Grievances.json', `Window day ${d.day}`, d.day, `Day ${d.day} slip ${i + 1} complaint`);
    add(`grievances/${d.day}/slips.${i}.refusal`, s.refusal, 'Grievances.json', `Window day ${d.day}`, d.day, `Day ${d.day} slip ${i + 1} refusal`);
  });
}
for (const k of Object.keys(finales.labels)) add(`finales/labels/${k}`, finales.labels[k], 'Finales.json', 'Finales', 10, `Finale label · ${k}`);
for (const e of finales.endings) for (const f of ['kicker', 'title', 'epitaph', 'remaining']) add(`finales/${e.id}/${f}`, e[f], 'Finales.json', `Finale ${e.id}`, 10, `${e.id} · ${f}`);
for (const d of finales.departments) {
  add(`finales/${d.id}/name`, d.name, 'Finales.json', `Finale ${d.id}`, 10, `${d.id} · name`);
  add(`finales/${d.id}/text`, d.text, 'Finales.json', `Finale ${d.id}`, 10, `${d.id} · text`);
}
for (const arr of [finales.memories, finales.worst, finales.losses, finales.lossFallbacks])
  for (const item of arr) add(`finales/${item.id}/text`, item.text, 'Finales.json', 'Finales', 10, `${item.id} · text`);
for (const r of overheard.remarks) {
  const dayRange = r.fromDay && r.toDay && r.fromDay !== r.toDay ? `${r.fromDay}-${r.toDay}` : (r.fromDay || null);
  r.lines.forEach((l, i) => {
    const row = { at: `overheard/${r.id}/lines.${i}.text`, src: l.text, file: 'Overheard.json', group: `Overheard / ${r.ward || 'any ward'} / ${r.phase || 'any'}`, day: null, dayLabel: dayRange ? `Day ${dayRange}` : 'No day', label: `${l.speaker} · ${r.id}`, style: 'caption', words: marks.get(`overheard/${r.id}/lines.${i}.text`) || [], order: order++, days: r.fromDay ? Array.from({ length: r.toDay - r.fromDay + 1 }, (_, k) => r.fromDay + k) : [] };
    rows.push(row);
  });
}
for (const p of phrases.phrases) add(`phrases/${p.id}/text`, p.text, 'Phrases.json', `Phrases / ${p.id.split('.')[0]}`, null, p.id, 'phrase');

function renderMarks(src, words) {
  const ranges = [];
  for (const m of words) {
    if (!m || !m.text) continue;
    const nth = m.nth || 1;
    let pos = -1, from = 0;
    for (let k = 0; k < nth; k++) { pos = src.indexOf(m.text, from); if (pos < 0) break; from = pos + m.text.length; }
    if (pos >= 0) ranges.push({ start: pos, end: pos + m.text.length, kind: m.kind, text: m.text });
  }
  ranges.sort((a, b) => a.start - b.start);
  let out = '', at = 0;
  for (const r of ranges) {
    if (r.start < at) continue;
    out += esc(src.slice(at, r.start)) + `<mark class="k-${esc(r.kind)}" title="${esc(r.kind)}">${esc(src.slice(r.start, r.end))}</mark>`;
    at = r.end;
  }
  out += esc(src.slice(at));
  return out.replace(/\n/g, '<br>');
}

const files = [...new Set(rows.map(r => r.file))];
const fileOptions = files.map(f => `<option value="${esc(f)}">${esc(f)}</option>`).join('');
const rowsHtml = rows.map(r => {
  const days = r.days && r.days.length ? r.days.join(',') : (r.day == null ? '' : String(r.day));
  const marked = r.words.length > 0;
  return `<article class="row ${marked ? '' : 'none'}" data-file="${esc(r.file)}" data-days="${esc(days)}" data-marked="${marked ? '1' : '0'}" data-search="${esc((r.label + ' ' + r.at + ' ' + r.src).toLowerCase())}">
  <div class="meta"><span class="file">${esc(r.file)}</span><span>${esc(r.group)}</span><span class="day">${esc(r.dayLabel)}</span><code>${esc(r.at)}</code><span class="tag">${r.words.length ? r.words.map(w => w.kind).join(' · ') : 'none'}</span></div>
  <div class="label">${esc(r.label)}</div>
  <div class="text">${renderMarks(r.src, r.words)}</div>
</article>`;
}).join('\n');

const markedCount = rows.filter(r => r.words.length).length;
const html = `<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>D106 · Highlights preview</title>
<style>
  *{box-sizing:border-box} body{margin:0;background:#161b1f;color:#f6ecd4;font-family:system-ui,"Segoe UI",sans-serif}
  header{position:sticky;top:0;z-index:5;background:#0d0f12;border-bottom:5px solid #c4291c;padding:14px 22px}
  h1{margin:0 0 4px;font-size:20px;letter-spacing:.05em;text-transform:uppercase} .sub{color:#b4bbb8;font-size:12px;margin:0 0 10px}
  .controls{display:flex;flex-wrap:wrap;gap:12px;align-items:center;font-size:13px} select,input{font:inherit;background:#24282d;color:#f6ecd4;border:1px solid #4a5055;border-radius:3px;padding:4px 7px}
  #count{color:#e8ac57;font-weight:700} main{padding:16px 22px 80px;max-width:1180px}
  .row{background:#f6ecd4;color:#0d0f12;border-left:8px solid #c4291c;box-shadow:5px 5px 0 #000;padding:10px 14px 12px;margin:0 0 12px}
  .row.none{border-left-color:#4a5055;background:#e7ddc4}
  .meta{display:flex;flex-wrap:wrap;gap:5px 12px;font-size:10px;text-transform:uppercase;letter-spacing:.04em;color:#4a5055;align-items:center}
  .meta code{font-size:10px;color:#6a7275;text-transform:none;letter-spacing:0}
  .meta .file{color:#c4291c;font-weight:800} .meta .tag{margin-left:auto;color:#4a5055}
  .label{font-size:12px;font-weight:700;margin:4px 0 3px}
  .text{font-size:17px;line-height:1.45;font-family:"IBM Plex Mono","Cascadia Mono",Consolas,monospace;white-space:normal;overflow-wrap:anywhere}
  mark{color:inherit;padding:0 2px;border-radius:1px}
  .k-name{font-weight:800;text-decoration:underline;text-decoration-thickness:1px;text-underline-offset:2px}
  .k-thing{background:#e8ac57;box-decoration-break:clone}
  .k-rule{font-weight:800;text-decoration:underline double #c4291c;text-decoration-thickness:2px;text-underline-offset:3px}
  .k-cost{background:#a31208;color:#f6ecd4;box-decoration-break:clone}
  .k-clue{text-decoration:underline dashed #17594d;text-underline-offset:3px;background:#8fd7c444;box-decoration-break:clone}
  .hide{display:none}
</style></head><body>
<header>
  <h1>Department of Order · D106 highlights preview</h1>
  <p class="sub">${rows.length} source texts, ${markedCount} marked rows, ${rows.reduce((n, r) => n + r.words.length, 0)} marks. In play order: Docket → Lines → Speeches → Aftermath → Carbons → Grievances → Finales → Overheard → Phrases. Empty border-grey rows are deliberate “none” decisions.</p>
  <div class="controls">
    <label>File <select id="file"><option value="">All files</option>${fileOptions}</select></label>
    <label>Day <select id="day"><option value="">All days</option>${Array.from({ length: 10 }, (_, i) => `<option value="${i + 1}">Day ${i + 1}</option>`).join('')}</select></label>
    <label>Search <input id="search" type="search" placeholder="words, id, speaker…"></label>
    <label><input id="onlyMarked" type="checkbox"> marked only</label>
    <span id="count"></span>
  </div>
</header>
<main id="rows">${rowsHtml}</main>
<script>
const rows=[...document.querySelectorAll('.row')], fileSel=document.getElementById('file'), daySel=document.getElementById('day'), search=document.getElementById('search'), only=document.getElementById('onlyMarked'), count=document.getElementById('count');
function apply(){
  const f=fileSel.value, d=daySel.value, q=search.value.trim().toLowerCase(), om=only.checked; let shown=0, marks=0;
  for(const row of rows){
    const okFile=!f||row.dataset.file===f;
    const okDay=!d||(row.dataset.days?row.dataset.days.split(',').includes(d):false);
    const okQ=!q||row.dataset.search.includes(q);
    const okM=!om||row.dataset.marked==='1';
    const ok=okFile&&okDay&&okQ&&okM;
    row.classList.toggle('hide',!ok);
    if(ok){shown++; if(row.dataset.marked==='1') marks+=row.querySelectorAll('mark').length;}
  }
  count.textContent=shown+' shown · '+marks+' marks';
}
fileSel.addEventListener('change',apply); daySel.addEventListener('change',apply); search.addEventListener('input',apply); only.addEventListener('change',apply);
apply();
</script></body></html>
`;
const out = path.resolve(process.argv[2] || path.join(__dirname, 'preview.html'));
fs.writeFileSync(out, html, 'utf8');
console.log(`Wrote ${rows.length} rows (${markedCount} marked) -> ${out}`);
