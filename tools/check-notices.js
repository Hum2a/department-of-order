// Zero-Unity check (D33 / D93 / PRJ-5390):
// 1. Verifies store short description <= 300 chars and key entries in PLAYER-GUIDE-AND-NOTICES.md.
// 2. When given a build folder (`node tools/check-notices.js <buildDir>`), scans EVERY shipped file
//    (excluding Evidence-*, _BackUpThisFolder_ButDontShipItWithYourGame, and project-owned outputs)
//    and FAILS if any third-party file is not covered by docs/NOTICES.md.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..');
const storeCopy = fs.readFileSync(path.join(repo, 'docs/launch/STORE-COPY.md'), 'utf8');
const guide = fs.readFileSync(path.join(repo, 'docs/launch/PLAYER-GUIDE-AND-NOTICES.md'), 'utf8');
const notices = fs.readFileSync(path.join(repo, 'docs/NOTICES.md'), 'utf8');

let errs = 0;
const m = storeCopy.match(/## Short Description[^\n]*\n>\s*\*\*\d+ characters\*\*\s*—\s*(.+)/);
if (!m) { console.error('FAIL: could not locate short description line'); errs++; }
else {
  const len = m[1].trim().length;
  if (len > 300) { console.error(`FAIL: short description is ${len} chars (>300)`); errs++; }
  else console.log(`OK   short description length: ${len}/300 chars`);
}

for (const comp of ['Unity Engine', 'IBM Plex Mono', 'Input System', 'Mono', 'Direct3D 12', 'DirectStorage', 'Visual C++']) {
  if (!guide.includes(comp)) { console.error(`FAIL: missing summary notice in PLAYER-GUIDE-AND-NOTICES.md for ${comp}`); errs++; }
}
for (const keyToken of ['UnityPlayer.dll', 'UnityCrashHandler64.exe', 'mono-2.0-bdwgc.dll', 'D3D12Core.dll', 'dstorage.dll', 'concrt140.dll', 'msvcp140.dll', 'vcruntime140.dll', 'IBM Plex Mono', 'System.Text.Json.dll']) {
  if (!notices.includes(keyToken)) { console.error(`FAIL: missing required notice token in docs/NOTICES.md: ${keyToken}`); errs++; }
}

const buildDir = process.argv[2];
if (buildDir) {
  const absBuild = path.resolve(buildDir);
  if (!fs.existsSync(absBuild)) { console.error('FAIL: build dir not found:', absBuild); process.exit(1); }
  const walk = dir => {
    let res = [];
    for (const ent of fs.readdirSync(dir, { withFileTypes: true })) {
      const full = path.join(dir, ent.name);
      if (ent.isDirectory()) res = res.concat(walk(full));
      else res.push(full);
    }
    return res;
  };
  const files = walk(absBuild)
    .map(f => path.relative(absBuild, f).replace(/\\/g, '/'))
    .filter(f => !/^Evidence-/.test(f) && !f.includes('_BackUpThisFolder_ButDontShipItWithYourGame'));

  // Rules matching project-authored vs noticed third-party patterns in docs/NOTICES.md
  const isCovered = rel => {
    const base = path.basename(rel);
    // Our own papers, and the licence texts that tools/collect-notices.js checks by hash.
    if (/^(PLAY|ART-LICENSES)\.md$/.test(rel) || rel.startsWith('Third-Party-Notices/')) return true;
    if (rel === 'DepartmentOfOrder.exe' || rel === 'source.txt') return true;
    if (/^DepartmentOfOrder_Data\/Managed\/Veyr\..+\.dll$/.test(rel)) return true;
    if (/^DepartmentOfOrder_Data\/(app\.info|boot\.config|globalgamemanagers.*|level\d+|sharedassets.*|resources.*|RuntimeInitializeOnLoads\.json|ScriptingAssemblies\.json)$/.test(rel)) return true;
    if (base === 'UnityPlayer.dll' || base === 'UnityCrashHandler64.exe' || base === 'lib_burst_generated.dll') return notices.includes('UnityPlayer.dll');
    if (/^DepartmentOfOrder_Data\/Resources\/unity( default resources|_builtin_extra)$/.test(rel)) return notices.includes('unity default resources');
    if (/^DepartmentOfOrder_Data\/Managed\/UnityEngine(\..+)?\.dll$/.test(rel)) return notices.includes('UnityEngine.*.dll');
    if (/^DepartmentOfOrder_Data\/Managed\/Unity\..+\.dll$/.test(rel)) return notices.includes('Unity.InputSystem.dll') && notices.includes('Unity.Burst.dll');
    if (/^MonoBleedingEdge\//.test(rel)) return notices.includes('mono-2.0-bdwgc.dll') && notices.includes('MonoBleedingEdge/etc/mono');
    if (/^DepartmentOfOrder_Data\/Managed\/(Microsoft\.|Mono\.|mscorlib|netstandard|System)/.test(rel)) return notices.includes('mscorlib.dll') && notices.includes('System.Text.Json.dll');
    if (/^D3D12\/D3D12Core\.dll$/i.test(rel)) return notices.includes('D3D12Core.dll');
    if (/^dstorage(core)?\.dll$/i.test(rel)) return notices.includes('dstorage.dll') && notices.includes('dstoragecore.dll');
    if (/^(concrt140|msvcp140.*|vcruntime140.*)\.dll$/i.test(rel)) return notices.includes('concrt140.dll') && notices.includes('msvcp140.dll') && notices.includes('vcruntime140.dll');
    return false;
  };

  let uncovered = [];
  for (const rel of files) {
    if (!isCovered(rel)) uncovered.push(rel);
  }
  if (uncovered.length > 0) {
    console.error(`FAIL: ${uncovered.length} shipped file(s) lack a notice in docs/NOTICES.md:`);
    for (const u of uncovered.slice(0, 20)) console.error('  -', u);
    errs++;
  } else {
    console.log(`PASS: all ${files.length} shipped files in ${buildDir} are accounted for in docs/NOTICES.md.`);
  }
}

if (errs) process.exit(1);
console.log('PASS: D93 legal notices check green.');
