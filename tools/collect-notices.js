// D51 / PRJ-2606. Gathers the exact third-party texts that ship beside the game.
// The texts are not committed here: they are copied from the pinned Unity install or
// fetched from the publisher, then checked against tools/notices.json. A changed text
// stops the package until somebody reads it.
//   node tools/collect-notices.js            collect into Builds/Notices, or re-check it
//   node tools/collect-notices.js --check D  check folder D only, never using the network
//   node tools/collect-notices.js --pin      record new hashes after reading the changes
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');

const repo = path.resolve(__dirname, '..');
const listPath = path.join(__dirname, 'notices.json');
const list = JSON.parse(fs.readFileSync(listPath, 'utf8'));
const pin = process.argv.includes('--pin');
const at = process.argv.indexOf('--check');
const out = path.resolve(at > 0 ? process.argv[at + 1] : path.join(repo, 'Builds/Notices'));
const editor = process.env.UNITY_EDITOR_DIR || path.join(process.env.ProgramFiles || 'C:/Program Files', 'Unity/Hub/Editor', list.unity, 'Editor');
const sha = b => crypto.createHash('sha256').update(b).digest('hex');
const die = m => { console.error('FAIL: ' + m); process.exit(1); };

const decode = s => s.replace(/&#(\d+);/g, (_, n) => String.fromCodePoint(+n)).replace(/&#x([0-9a-f]+);/gi, (_, n) => String.fromCodePoint(parseInt(n, 16)))
  .replace(/&nbsp;/g, '\u00a0').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&rsquo;/g, '\u2019').replace(/&amp;/g, '&');
// Legal pages carry menus and scripts, so keep only the licence wording.
const extract = {
  nuget: h => { const m = h.match(/<pre class="license-file-contents[^>]*>([\s\S]*?)<\/pre>/); return m && decode(m[1].replace(/<[^>]+>/g, '')).replace(/\r\n/g, '\n').trim() + '\n'; },
  unity: h => {
    const m = h.match(/<h1[^>]*>Unity Companion License [\s\S]*?<p>\(10\.29\.2024\)<\/p>/);
    return m && [...m[0].matchAll(/<(h1|p)\b[^>]*>([\s\S]*?)<\/\1>/g)].map(x => decode(x[2].replace(/<[^>]+>/g, '')).trim()).filter(Boolean).join('\n\n') + '\n';
  },
};

async function fetchText(t) {
  if (t.editor) {
    const p = path.join(editor, t.editor);
    if (!fs.existsSync(p)) die(`${t.file}: not in the Unity ${list.unity} install (${t.editor})`);
    return fs.readFileSync(p);
  }
  if (t.repo) return Buffer.from(fs.readFileSync(path.join(repo, t.repo), 'utf8').replace(/\r\n/g, '\n'));
  const r = await fetch(t.url, { signal: AbortSignal.timeout(30000) });
  if (!r.ok) die(`${t.file}: ${t.url} answered ${r.status}`);
  const body = Buffer.from(await r.arrayBuffer());
  if (!t.extract) return body;
  const text = extract[t.extract](body.toString('utf8'));
  if (!text) die(`${t.file}: the page layout changed. Read ${t.url} and update the extractor.`);
  return Buffer.from(text);
}

const index = () => 'Department of Order: third-party notices\n\nThe game uses the components below. Each text is an exact copy from the source shown.\nThese terms cover those components only, not the game itself.\n\n'
  + list.texts.map(t => `${t.file}\n  Covers: ${t.covers}\n  Source: ${t.url || (t.editor ? `Unity ${list.unity} install, ${t.editor}` : t.repo)}\n  SHA-256: ${t.sha256}\n`).join('\n');

(async () => {
  const version = fs.readFileSync(path.join(repo, 'ProjectSettings/ProjectVersion.txt'), 'utf8');
  if (!version.startsWith(`m_EditorVersion: ${list.unity}`)) die(`the project no longer uses Unity ${list.unity}. Collect that version's notices first.`);
  if (at < 0) {
    fs.mkdirSync(out, { recursive: true });
    await Promise.all(list.texts.map(async t => {
      const p = path.join(out, t.file);
      if (!pin && fs.existsSync(p) && sha(fs.readFileSync(p)) === t.sha256) return;
      const b = await fetchText(t);
      if (pin) t.sha256 = sha(b);
      else if (sha(b) !== t.sha256) die(`${t.file}: the text changed at its source. Read it, then run --pin.`);
      fs.mkdirSync(path.dirname(p), { recursive: true });
      fs.writeFileSync(p, b);
    }));
    if (pin) fs.writeFileSync(listPath, JSON.stringify(list, null, 2) + '\n');
    fs.writeFileSync(path.join(out, 'INDEX.txt'), index());
  }
  if (!fs.existsSync(out)) die(`no notices folder at ${out}`);
  const want = new Set(['INDEX.txt', ...list.texts.map(t => t.file)]);
  const have = fs.readdirSync(out, { recursive: true, withFileTypes: true }).filter(e => e.isFile())
    .map(e => path.relative(out, path.join(e.parentPath, e.name)).replace(/\\/g, '/'));
  for (const f of want) if (!have.includes(f)) die(`missing ${f}`);
  for (const f of have) if (!want.has(f)) die(`unexpected ${f}`);
  for (const t of list.texts) if (sha(fs.readFileSync(path.join(out, t.file))) !== t.sha256) die(`${t.file} differs from the reviewed text`);
  if (fs.readFileSync(path.join(out, 'INDEX.txt'), 'utf8') !== index()) die('INDEX.txt is out of date');
  console.log(`OK   ${list.texts.length} third-party texts match their reviewed copies`);
})().catch(e => die(e.message));
