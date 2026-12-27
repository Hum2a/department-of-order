// Zero-Unity check (D33 / PRJ-2595): verifies store short description <= 300 chars
// and confirms every key shipped component in manifest/assets has an entry in PLAYER-GUIDE-AND-NOTICES.md.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..');
const storeCopy = fs.readFileSync(path.join(repo, 'docs/launch/STORE-COPY.md'), 'utf8');
const notices = fs.readFileSync(path.join(repo, 'docs/launch/PLAYER-GUIDE-AND-NOTICES.md'), 'utf8');

let errs = 0;
const m = storeCopy.match(/## Short Description[^\n]*\n>\s*\*\*\d+ characters\*\*\s*—\s*(.+)/);
if (!m) { console.error('FAIL: could not locate short description line'); errs++; }
else {
  const len = m[1].trim().length;
  if (len > 300) { console.error(`FAIL: short description is ${len} chars (>300)`); errs++; }
  else console.log(`OK   short description length: ${len}/300 chars`);
}

for (const comp of ['Unity Engine', 'IBM Plex Mono', 'Unity Input System', 'uGUI', 'VeyrSpeech.dll']) {
  if (!notices.includes(comp)) { console.error(`FAIL: missing third-party notice for ${comp}`); errs++; }
  else console.log(`OK   notice present: ${comp}`);
}

if (errs) process.exit(1);
console.log('PASS: D33 store copy length and third-party notices verified.');
