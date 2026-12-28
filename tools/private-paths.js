// D51 / PRJ-2606. The C# compiler writes the full path of each symbol file into the
// libraries it makes, which would put this PC's user folder in every copy of the game.
//   node tools/private-paths.js <buildDir>          shorten those paths to a file name, then check
//   node tools/private-paths.js <folder> --check    check only
const fs = require('fs');
const path = require('path');
const dir = path.resolve(process.argv[2] || '.');
if (!process.argv[2] || !fs.existsSync(dir)) { console.error('FAIL: give an existing folder'); process.exit(1); }

const files = fs.readdirSync(dir, { recursive: true, withFileTypes: true }).filter(e => e.isFile())
  .map(e => path.join(e.parentPath, e.name))
  .filter(f => !/^(Evidence-|[^\\/]*(BackUpThisFolder|DoNotShip|BurstDebug))/.test(path.relative(dir, f)));

if (!process.argv.includes('--check')) {
  let changed = 0;
  for (const f of files.filter(f => /^Veyr\..+\.dll$/.test(path.basename(f)))) {
    const b = fs.readFileSync(f);
    let dirty = false;
    // A symbol record is "RSDS", a 16-byte id, a 4-byte age, then a path ending in zero.
    for (let i = b.indexOf('RSDS'); i >= 0; i = b.indexOf('RSDS', i + 4)) {
      const start = i + 24, end = b.indexOf(0, start);
      const old = end > start ? b.toString('utf8', start, end) : '';
      if (!/^[A-Za-z]:[\\/].+\.pdb$/i.test(old)) continue;
      const short = Buffer.from(path.win32.basename(old));
      b.fill(0, start, end);          // Same length, so nothing else in the file moves.
      short.copy(b, start);
      dirty = true;
    }
    if (dirty) { fs.writeFileSync(f, b); changed++; }
  }
  console.log(`OK   shortened symbol paths in ${changed} libraries`);
}

// Unity's own build machines use these two account names.
const theirs = /^(bokken|builduser)$/i;
const bad = files.filter(f => {
  const b = fs.readFileSync(f);
  return [b.toString('latin1'), b.toString('utf16le'), b.subarray(1).toString('utf16le')].some(t =>
    [...t.matchAll(/[A-Za-z]:[\\/]+Users[\\/]+([A-Za-z0-9._-]+)/g)].some(m => !theirs.test(m[1])));
});
if (bad.length) { console.error('FAIL: a private folder path is in:\n  ' + bad.map(f => path.relative(dir, f)).join('\n  ')); process.exit(1); }
console.log(`OK   no private folder paths in ${files.length} files`);
