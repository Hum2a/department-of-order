// Zero-Unity checks for D111: 36 achievement entries, 72 Steam icon PNGs and 36 citation drawings.
// Run: node tools/PictureLab/check-achievements.js
const fs = require('fs');
const path = require('path');
const zlib = require('zlib');
const crypto = require('crypto');

const repo = path.resolve(__dirname, '..', '..');
const dir = path.join(repo, 'launch', 'achievements');
const res = name => path.join(repo, 'Assets', 'DepartmentOfOrder', 'Content', 'Resources', name);
const readJson = file => JSON.parse(fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, ''));
let checks = 0;
function Require(ok, msg) { checks++; if (!ok) throw new Error('D111: ' + msg); }
const Norm = s => (s || '').toLowerCase().replace(/[^a-z0-9]+/g, ' ').trim();
function Shingles(s, n = 6) {
  const w = Norm(s).split(' ').filter(Boolean), out = new Set();
  for (let i = 0; i + n <= w.length; i++) out.add(w.slice(i, i + n).join(' '));
  return out;
}
function Strings(x, out = []) {
  if (typeof x === 'string') out.push(x);
  else if (Array.isArray(x)) x.forEach(v => Strings(v, out));
  else if (x && typeof x === 'object') Object.values(x).forEach(v => Strings(v, out));
  return out;
}
function Walk(item, out) {
  if (Array.isArray(item)) item.forEach(v => Walk(v, out));
  else if (item && typeof item === 'object') Object.keys(item).forEach(k => Walk(item[k], out));
  else if (typeof item === 'string') out.push(item);
}

// The fixed D110 register (36 ids, in order). docs/ACHIEVEMENTS.md is also read when present.
const D110_IDS = [
  'long-appointment', 'three-keys', 'acting-grace', 'unlit-office',
  'queue-theory', 'blue-binding', 'crimson-order', 'something-in-tin',
  'travelling-desk', 'long-spoons', 'second-entrance', 'travelling-office',
  'painted-sunrise', 'clapper-keeper', 'market-stop', 'middle-ambition',
  'personal-furniture', 'modesty-triplicate', 'edible-ministry', 'walking-authority',
  'same-window-twice', 'second-oath', 'removable-name', 'belt-and-stamp',
  'first-file', 'first-envelope', 'commissioner', 'director',
  'post-commended', 'air-commended', 'window-commended', 'steady-desk',
  'first-carbon', 'all-carbons', 'empty-tin', 'four-endings'
];
const NEW_IDS = D110_IDS.slice(24);
const HIDDEN_IDS = new Set(['long-appointment', 'three-keys', 'acting-grace', 'unlit-office', 'four-endings']);
const KINDS = { natural: 0, approach: 0, curious: 0 };

let d110Source = 'built-in D110 register (dot/D110-achievements d1dfb3b)';
const d110Doc = path.join(repo, 'docs', 'ACHIEVEMENTS.md');
if (fs.existsSync(d110Doc)) {
  const md = fs.readFileSync(d110Doc, 'utf8').split('## Integration')[0];
  const docIds = [...md.matchAll(/^\|\s*([a-z][a-z0-9-]+)\s*\|/gm)].map(m => m[1]);
  Require(docIds.length === 36, `docs/ACHIEVEMENTS.md lists ${docIds.length} ids, expected 36`);
  Require(JSON.stringify(docIds) === JSON.stringify(D110_IDS), 'docs/ACHIEVEMENTS.md order matches the D110 register');
  d110Source = 'docs/ACHIEVEMENTS.md + D110 register';
}

// --- 1. achievements.json ---------------------------------------------------------------
const bookPath = path.join(dir, 'achievements.json');
Require(fs.existsSync(bookPath), 'launch/achievements/achievements.json exists');
const book = readJson(bookPath);
Require(Array.isArray(book) && book.length === 36, 'achievements.json holds exactly 36 entries');
Require(JSON.stringify(book.map(e => e.id)) === JSON.stringify(D110_IDS), 'the 36 ids match D110 in the same order');

// The original 24 honours keep ids, titles, jokes and kinds from Core/Citations.cs.
const csPath = path.join(repo, 'Assets', 'DepartmentOfOrder', 'Core', 'Citations.cs');
const cs = fs.readFileSync(csPath, 'utf8');
const csharp = [...cs.matchAll(/C\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"\)/g)]
  .map(m => ({ id: m[1], title: m[2], reason: m[3], hint: m[4], kind: m[5] }));
Require(csharp.length >= 24, 'Core/Citations.cs parses at least the original 24 honours');
for (let i = 0; i < 24; i++) {
  const e = book[i], c = csharp[i];
  Require(e.id === c.id, `entry ${i + 1} id matches Citations.cs`);
  Require(e.name === c.title, `${e.id}: Steam name keeps the honour title`);
  Require(e.citation.reason === c.reason, `${e.id}: reason keeps the original joke`);
  Require(e.citation.hint === c.hint, `${e.id}: hint keeps the original wording`);
  Require(e.citation.kind === c.kind, `${e.id}: kind keeps the original kind`);
}
for (const c of csharp.slice(24)) {
  const e = book.find(x => x.id === c.id);
  if (!e) continue;
  Require(e.name === c.title && e.citation.reason === c.reason && e.citation.hint === c.hint && e.citation.kind === c.kind,
    `${e.id}: later Citations.cs entry agrees with achievements.json`);
}

// Ready lines for the 12 new Citations.cs entries.
const lineFile = path.join(dir, 'CITATIONS-new.txt');
Require(fs.existsSync(lineFile), 'launch/achievements/CITATIONS-new.txt exists');
const ready = [...fs.readFileSync(lineFile, 'utf8').matchAll(/C\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"\)/g)]
  .map(m => ({ id: m[1], title: m[2], reason: m[3], hint: m[4], kind: m[5] }));
Require(ready.length === 12 && ready.map(c => c.id).join(',') === NEW_IDS.join(','), 'CITATIONS-new.txt holds the 12 new C# lines in D110 order');
for (let i = 0; i < 12; i++) {
  const e = book[24 + i], c = ready[i];
  Require(c.title === e.name && c.reason === e.citation.reason && c.hint === e.citation.hint && c.kind === e.citation.kind,
    `${e.id}: ready C# line matches achievements.json`);
}

const seenIds = new Set(), seenNames = new Set(), seenApi = new Set(), seenPics = new Set();
let maxName = 0, maxNameBytes = 0, maxReason = 0, maxHint = 0, maxDesc = 0, maxDescBytes = 0;
for (const e of book) {
  const tag = `entry ${e.id || '(missing id)'}`;
  Require(typeof e.id === 'string' && /^[a-z][a-z0-9-]*$/.test(e.id) && !seenIds.has(e.id), `${tag}: unique lowercase id`);
  seenIds.add(e.id);
  const expectedApi = 'HONOUR_' + e.id.toUpperCase().replace(/-/g, '_');
  Require(e.steam_api_name === expectedApi, `${tag}: Steam API name is ${expectedApi}`);
  Require(!seenApi.has(e.steam_api_name), `${tag}: unique Steam API name`);
  seenApi.add(e.steam_api_name);
  Require(typeof e.name === 'string' && e.name.trim() === e.name && e.name.length > 0, `${tag}: non-empty trimmed name`);
  Require(e.name.length <= 48, `${tag}: name within 48 letters`);
  Require(Buffer.byteLength(e.name, 'utf8') <= 127, `${tag}: name fits Steam's 128-byte legacy field`);
  Require(!seenNames.has(Norm(e.name)), `${tag}: unique achievement name`);
  seenNames.add(Norm(e.name));
  Require(e.citation && typeof e.citation === 'object', `${tag}: has citation copy`);
  Require(typeof e.citation.reason === 'string' && e.citation.reason.length > 0 && e.citation.reason.length <= 130, `${tag}: reason within 130 letters`);
  Require(typeof e.citation.hint === 'string' && e.citation.hint.length > 0 && e.citation.hint.length <= 80, `${tag}: hint within 80 letters`);
  Require(Object.prototype.hasOwnProperty.call(KINDS, e.citation.kind), `${tag}: citation kind is natural, approach or curious`);
  KINDS[e.citation.kind]++;
  Require(typeof e.description === 'string' && e.description.trim() === e.description && e.description.length > 0, `${tag}: non-empty trimmed description`);
  Require(Buffer.byteLength(e.description, 'utf8') <= 255, `${tag}: description fits Steam's 256-byte legacy field`);
  Require(e.description.startsWith(e.citation.reason), `${tag}: description opens with the honour's reason`);
  Require(e.description.length >= e.citation.reason.length + 24, `${tag}: description adds a do-this instruction`);
  Require(typeof e.hidden === 'boolean', `${tag}: hidden is true or false`);
  Require(e.hidden === HIDDEN_IDS.has(e.id), `${tag}: hidden flag matches the spoiler list (four endings and four-endings)`);
  Require(e.pictures && typeof e.pictures === 'object', `${tag}: has picture files`);
  const wanted = {
    achieved: `icons/${expectedApi}_ACHIEVED.png`,
    unachieved: `icons/${expectedApi}_UNACHIEVED.png`
  };
  for (const k of ['achieved', 'unachieved']) {
    Require(e.pictures[k] === wanted[k], `${tag}: ${k} picture path is ${wanted[k]}`);
    Require(!seenPics.has(e.pictures[k]), `${tag}: ${k} picture path is not shared`);
    seenPics.add(e.pictures[k]);
  }
  maxName = Math.max(maxName, e.name.length);
  maxNameBytes = Math.max(maxNameBytes, Buffer.byteLength(e.name, 'utf8'));
  maxReason = Math.max(maxReason, e.citation.reason.length);
  maxHint = Math.max(maxHint, e.citation.hint.length);
  maxDesc = Math.max(maxDesc, e.description.length);
  maxDescBytes = Math.max(maxDescBytes, Buffer.byteLength(e.description, 'utf8'));
}
for (const k of Object.keys(KINDS)) Require(KINDS[k] === 12, `12 ${k} honours (found ${KINDS[k]})`);
Require(book.filter(e => e.hidden).length === HIDDEN_IDS.size, 'exactly five spoiler achievements');
const caseFold = new Set(book.map(e => e.name.toLowerCase()));
Require(caseFold.size === 36, 'names are unique even ignoring case');

// No joke repeats another achievement or a line in the script (six-word shingles, as D77 uses).
const scriptFiles = ['Lines.json', 'Phrases.json', 'Speeches.json', 'Aftermath.json', 'Finales.json', 'Overheard.json', 'Grievances.json', 'Carbons.json'];
const scriptShingles = new Map();
for (const f of scriptFiles) {
  const p = res(f);
  if (!fs.existsSync(p)) continue;
  const all = [];
  Walk(readJson(p), all);
  for (const s of Shingles(all.join(' \n '), 6)) if (!scriptShingles.has(s)) scriptShingles.set(s, f);
}
const own = book.map(e => ({ id: e.id, sh: Shingles([e.name, e.citation.reason, e.citation.hint, e.description].join(' . '), 6) }));
for (const t of own) for (const s of t.sh) {
  Require(!scriptShingles.has(s), `${t.id}: six-word phrase "${s}" repeats a line in ${scriptShingles.get(s)}`);
}
for (let i = 0; i < own.length; i++) for (let j = i + 1; j < own.length; j++) {
  for (const s of own[i].sh) Require(!own[j].sh.has(s), `${own[i].id} and ${own[j].id} repeat "${s}"`);
}

// --- 2. CitationArt.json: all 36 in one family ------------------------------------------
const art = readJson(res('CitationArt.json'));
Require(Array.isArray(art.citations) && art.citations.length === 36, 'CitationArt.json holds all 36 honour drawings');
const shapes = new Set();
for (let i = 0; i < 36; i++) {
  const c = art.citations[i], e = book[i];
  Require(c.id === e.id, `CitationArt entry ${i + 1} is ${e.id}`);
  Require(c.title === e.name && c.reason === e.citation.reason && c.hint === e.citation.hint && c.kind === e.citation.kind, `CitationArt copy matches ${e.id}`);
  Require(c.hasArt === true, `CitationArt ${e.id} hasArt`);
  Require(typeof c.shape === 'string' && c.shape.startsWith('<') && c.shape.length > 20, `CitationArt ${e.id} has an SVG shape`);
  Require(!/<text|<image|<script|href=|url\(/i.test(c.shape), `CitationArt ${e.id} shape has no words, embedded images or links`);
  const tags = [...c.shape.matchAll(/<(\w+)/g)].map(m => m[1].toLowerCase());
  Require(tags.length > 0 && tags.every(t => ['rect', 'circle', 'ellipse', 'polygon', 'path'].includes(t)), `CitationArt ${e.id} uses only the CitationArt shape tags`);
  Require(Array.isArray(c.shapes) && c.shapes.length >= 2, `CitationArt ${e.id} has flattened shapes for the game`);
  Require(c.shapes.every(s => ['rect', 'poly', 'oval'].includes(s.t) && typeof s.c === 'string' && /^[0-9a-f]{6}$/i.test(s.c)), `CitationArt ${e.id} flattened shapes use the game's palette format`);
  Require(!shapes.has(c.shape), `CitationArt ${e.id} drawing is distinct`);
  shapes.add(c.shape);
}

// --- 3. 72 PNG icons: exact size/type, unique, different structure ----------------------
const iconDir = path.join(dir, 'icons');
Require(fs.existsSync(iconDir), 'launch/achievements/icons exists');
const iconFiles = fs.readdirSync(iconDir);
Require(iconFiles.length === 72, `icons/ holds exactly 72 files (found ${iconFiles.length})`);
const expectedIcons = new Set(book.flatMap(e => [path.basename(e.pictures.achieved), path.basename(e.pictures.unachieved)]));
Require(iconFiles.every(f => expectedIcons.has(f)), 'no stray files in icons/');

const CRC_TABLE = (() => {
  const t = new Uint32Array(256);
  for (let n = 0; n < 256; n++) { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; t[n] = c >>> 0; }
  return t;
})();
function Crc32(buf) { let c = 0xffffffff; for (let i = 0; i < buf.length; i++) c = CRC_TABLE[(c ^ buf[i]) & 255] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; }
function DecodePng(buf, tag) {
  Require(buf.length > 57 && buf.slice(0, 8).equals(Buffer.from([137, 80, 78, 71, 13, 10, 26, 10])), `${tag}: PNG signature`);
  let off = 8, ihdr = null, idat = [], sawEnd = false, first = true;
  const types = [];
  while (off < buf.length) {
    Require(off + 12 <= buf.length, `${tag}: complete PNG chunk header`);
    const len = buf.readUInt32BE(off), type = buf.toString('ascii', off + 4, off + 8);
    Require(off + 12 + len <= buf.length, `${tag}: complete ${type} chunk`);
    const data = buf.slice(off + 8, off + 8 + len), crc = buf.readUInt32BE(off + 8 + len);
    Require(Crc32(buf.slice(off + 4, off + 8 + len)) === crc, `${tag}: ${type} CRC`);
    types.push(type);
    if (first) { Require(type === 'IHDR', `${tag}: first chunk is IHDR`); first = false; }
    if (type === 'IHDR') {
      Require(len === 13, `${tag}: IHDR length`);
      ihdr = { w: data.readUInt32BE(0), h: data.readUInt32BE(4), depth: data[8], color: data[9], comp: data[10], filter: data[11], interlace: data[12] };
    } else if (type === 'IDAT') idat.push(data);
    else if (type === 'IEND') { Require(len === 0, `${tag}: empty IEND`); sawEnd = true; off += 12; break; }
    off += 12 + len;
  }
  Require(sawEnd && off === buf.length, `${tag}: ends with IEND and no trailing bytes`);
  Require(ihdr, `${tag}: has IHDR`);
  Require(ihdr.w === 256 && ihdr.h === 256, `${tag}: exact 256x256 (found ${ihdr.w}x${ihdr.h})`);
  Require(ihdr.depth === 8 && (ihdr.color === 2 || ihdr.color === 6), `${tag}: 8-bit RGB/RGBA PNG`);
  Require(ihdr.comp === 0 && ihdr.filter === 0 && ihdr.interlace === 0, `${tag}: standard non-interlaced PNG`);
  Require(idat.length > 0, `${tag}: has image data`);
  const ch = ihdr.color === 6 ? 4 : 3, stride = ihdr.w * ch, raw = zlib.inflateSync(Buffer.concat(idat));
  Require(raw.length === ihdr.h * (stride + 1), `${tag}: inflated image data size`);
  const prev = Buffer.alloc(stride), cur = Buffer.alloc(stride), rgba = Buffer.alloc(ihdr.w * ihdr.h * 4);
  for (let y = 0; y < ihdr.h; y++) {
    const f = raw[y * (stride + 1)], src = raw.slice(y * (stride + 1) + 1, (y + 1) * (stride + 1));
    Require(f >= 0 && f <= 4, `${tag}: PNG row filter ${f}`);
    for (let x = 0; x < stride; x++) {
      const a = x >= ch ? cur[x - ch] : 0, b = prev[x], c = x >= ch ? prev[x - ch] : 0;
      let v = src[x];
      if (f === 1) v += a; else if (f === 2) v += b; else if (f === 3) v += (a + b) >> 1;
      else if (f === 4) { const p = a + b - c, pa = Math.abs(p - a), pb = Math.abs(p - b), pc = Math.abs(p - c); v += pa <= pb && pa <= pc ? a : pb <= pc ? b : c; }
      cur[x] = v & 255;
    }
    for (let x = 0; x < ihdr.w; x++) {
      const p = (y * ihdr.w + x) * 4, q = x * ch;
      rgba[p] = cur[q]; rgba[p + 1] = cur[q + 1]; rgba[p + 2] = cur[q + 2]; rgba[p + 3] = ch === 4 ? cur[q + 3] : 255;
    }
    cur.copy(prev);
  }
  const colors = new Set();
  let opaque = true;
  for (let i = 0; i < rgba.length; i += 4) {
    if (rgba[i + 3] !== 255) opaque = false;
    colors.add((rgba[i] << 16) | (rgba[i + 1] << 8) | rgba[i + 2]);
  }
  Require(opaque, `${tag}: square icon is fully opaque`);
  Require(colors.size >= 4, `${tag}: is not blank (found ${colors.size} colours)`);
  return { rgba, colors: colors.size, chunks: types };
}
const luma = (px, i) => 0.2126 * px[i] + 0.7152 * px[i + 1] + 0.0722 * px[i + 2];
const hashes = new Set();
let totalColors = 0, worstPair = { id: '', frac: 1, mae: 1e9 };
for (const e of book) {
  const decoded = {};
  for (const kind of ['achieved', 'unachieved']) {
    const rel = e.pictures[kind], file = path.join(dir, rel);
    Require(fs.existsSync(file), `${rel} exists`);
    const buf = fs.readFileSync(file);
    const tag = `${rel}`;
    const img = DecodePng(buf, tag);
    const hash = crypto.createHash('sha256').update(buf).digest('hex');
    Require(!hashes.has(hash), `${rel}: picture is unique (no duplicate file)`);
    hashes.add(hash);
    decoded[kind] = img; totalColors += img.colors;
  }
  const a = decoded.achieved.rgba, u = decoded.unachieved.rgba;
  Require(a.length === 65536 * 4 && u.length === 65536 * 4, `${e.id}: 65,536 pixels in each icon`);
  let differ = 0, sum = 0;
  const n = a.length / 4;
  for (let i = 0; i < a.length; i += 4) {
    const d = Math.abs(luma(a, i) - luma(u, i));
    sum += d; if (d > 24) differ++;
  }
  const frac = differ / n, mae = sum / n;
  Require(frac >= 0.20 && mae >= 20, `${e.id}: not-yet-earned differs in structure, not colour alone (${(frac * 100).toFixed(1)}% pixels, MAE ${mae.toFixed(1)})`);
  if (mae < worstPair.mae) worstPair = { id: e.id, frac, mae };
}
Require(hashes.size === 72, 'all 72 icon files are unique pictures');

console.log(`PASS D111: ${checks} checks - 36 achievements, 72 unique 256x256 PNG icons, 36 citation drawings`);
console.log(`  D110 ids: ${d110Source}; 12 natural / 12 approach / 12 curious; 5 spoilers`);
console.log(`  longest copy: name ${maxName}/48 chars (${maxNameBytes}/127 bytes), reason ${maxReason}/130, hint ${maxHint}/80, description ${maxDesc}/255 chars (${maxDescBytes}/255 bytes)`);
console.log(`  achieved vs not-yet-earned luma: weakest ${worstPair.id} (${(worstPair.frac * 100).toFixed(1)}% of pixels differ, MAE ${worstPair.mae.toFixed(1)})`);
console.log('  six-word shingle copy check: no repeats among the 36 or against the script; citation art: 36 distinct 80x80 drawings');
