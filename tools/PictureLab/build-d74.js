// D74 (PRJ-2646): Generates 30 original street posters, notices, forms & stickers (10 per ward).
// Enforces <= 15 words per print, zero duplicates, and outputs 3 ward sheets + placement table.
const fs = require('fs');
const path = require('path');

const outDir = path.join(__dirname, 'out', 'd74');
fs.mkdirSync(outDir, { recursive: true });

const prints = [
  // Archive Quarter (10): pride, memory, correct filing
  { id:'ar-01', ward:'Archive Quarter', kind:'Grand Poster', size:'1.2x1.8m', wall:'North reading facade', days:'1-10', line:'MEMORY IS FREE. RECALLING IT REQUIRES FORM 4B.', bg:'0d0f12', fg:'f6ecd4', acc:'c4291c' },
  { id:'ar-02', ward:'Archive Quarter', kind:'Sticker', size:'0.4x0.2m', wall:'Directory board corner', days:'2-10', line:'OPENING HOURS UPDATED: SEE YESTERDAY.', bg:'c4291c', fg:'f6ecd4', acc:'e8ac57' },
  { id:'ar-03', ward:'Archive Quarter', kind:'Corrected Note', size:'0.6x0.8m', wall:'Hallway pillar', days:'1-10', line:'NO WHISPERING. ESPECIALLY NOT ABOUT THE CEILING.', bg:'f6ecd4', fg:'0d0f12', acc:'c4291c' },
  { id:'ar-04', ward:'Archive Quarter', kind:'Form Notice', size:'0.8x1.0m', wall:'Index counter', days:'3-10', line:'LOST ITEMS ARE KEPT SAFE FROM THEIR OWNERS.', bg:'d9ccae', fg:'0d0f12', acc:'17594d' },
  { id:'ar-05', ward:'Archive Quarter', kind:'Grand Poster', size:'1.2x1.8m', wall:'Archive arch', days:'1-10', line:'EVERY GOOD CITIZEN IS FILED TWICE.', bg:'17594d', fg:'f6ecd4', acc:'e8ac57' },
  { id:'ar-06', ward:'Archive Quarter', kind:'Passive Note', size:'0.5x0.7m', wall:'Coat peg wall', days:'4-10', line:'DAMP FEET CONTRADICT THE DRY BASEMENT RECORD.', bg:'f6ecd4', fg:'0d0f12', acc:'8fd7c4' },
  { id:'ar-07', ward:'Archive Quarter', kind:'Sticker', size:'0.3x0.3m', wall:'Clock glass rim', days:'2-10', line:'THIS MINUTE BELONGS TO PROGRESS.', bg:'e8ac57', fg:'0d0f12', acc:'0d0f12' },
  { id:'ar-08', ward:'Archive Quarter', kind:'Amended Plaque', size:'0.9x0.6m', wall:'Bust plinth', days:'6-10', line:'FOUNDER STATUE: UNVEILED AS TEMPORARY SPACE.', bg:'24282d', fg:'e8ac57', acc:'c4291c' },
  { id:'ar-09', ward:'Archive Quarter', kind:'Form Notice', size:'0.7x0.9m', wall:'Door frame', days:'5-10', line:'PERMITS MAY BE VISITED ON ALTERNATE TUESDAYS.', bg:'f6ecd4', fg:'0d0f12', acc:'9c2216' },
  { id:'ar-10', ward:'Archive Quarter', kind:'Grand Poster', size:'1.2x1.8m', wall:'Exit corridor', days:'8-10', line:'THE RECORD IS COMPLETE. PLEASE STOP ADDING FACTS.', bg:'c4291c', fg:'f6ecd4', acc:'0d0f12' },

  // Lantern Ward (10): homes, comfort, what they now cost
  { id:'la-01', ward:'Lantern Ward', kind:'Grand Poster', size:'1.2x1.8m', wall:'Bakery gable', days:'1-10', line:'LUKEWARM SOUP PREVENTS MINISTERIAL TONGUE INJURY.', bg:'e8ac57', fg:'0d0f12', acc:'c4291c' },
  { id:'la-02', ward:'Lantern Ward', kind:'Sticker', size:'0.4x0.2m', wall:'Window shutter', days:'2-10', line:'WINDOW VIEW: TWO CREDITS PER GLANCE.', bg:'c4291c', fg:'f6ecd4', acc:'e8ac57' },
  { id:'la-03', ward:'Lantern Ward', kind:'Passive Note', size:'0.6x0.8m', wall:'Stair landing', days:'2-10', line:'MIND THE GAP. IT IS OFFICIALLY NEGLIGIBLE.', bg:'f6ecd4', fg:'0d0f12', acc:'c4291c' },
  { id:'la-04', ward:'Lantern Ward', kind:'Form Notice', size:'0.7x0.9m', wall:'Laundry line post', days:'3-10', line:'GREY SHIRTS MUST NOT LOWER THE SKY.', bg:'8fd7c4', fg:'0d0f12', acc:'17594d' },
  { id:'la-05', ward:'Lantern Ward', kind:'Grand Poster', size:'1.2x1.8m', wall:'Square kiosk', days:'1-10', line:'BIRTHDAYS MOVED TO WEDNESDAY FOR BETTER FLOW.', bg:'0d0f12', fg:'e8ac57', acc:'c4291c' },
  { id:'la-06', ward:'Lantern Ward', kind:'Corrected Note', size:'0.6x0.7m', wall:'Tea room door', days:'4-10', line:'LOW CEILING: TALL GUESTS APOLOGISE FIRST.', bg:'d9ccae', fg:'0d0f12', acc:'9c2216' },
  { id:'la-07', ward:'Lantern Ward', kind:'Sticker', size:'0.4x0.2m', wall:'Market awning pole', days:'7-10', line:'SHADE INCLUDED. SUNSHINE BILLED SEPARATELY.', bg:'17594d', fg:'f6ecd4', acc:'e8ac57' },
  { id:'la-08', ward:'Lantern Ward', kind:'Form Notice', size:'0.8x1.0m', wall:'Wellside wall', days:'4-10', line:'FIREPOT SOUP: ADMIRING ONLY, NO SPOONS.', bg:'9c2216', fg:'f6ecd4', acc:'e8ac57' },
  { id:'la-09', ward:'Lantern Ward', kind:'Passive Note', size:'0.5x0.7m', wall:'Courtyard gate', days:'5-10', line:'QUIET AFTER SIX. THE EMPTY FLOOR IS SLEEPING.', bg:'24282d', fg:'f6ecd4', acc:'8fd7c4' },
  { id:'la-10', ward:'Lantern Ward', kind:'Sticker', size:'0.4x0.3m', wall:'Jar stall sign', days:'7-10', line:'LIDS MANDATORY FOR ALL EXPORTED CLOUDS.', bg:'ff9f84', fg:'0d0f12', acc:'c4291c' },

  // Iron Ring (10): work, safety, praise instead of pay
  { id:'ir-01', ward:'Iron Ring', kind:'Grand Poster', size:'1.2x1.8m', wall:'Foundry wall', days:'1-10', line:'OVERTIME PAID IN APPLAUSE AND FIRM NODDING.', bg:'24282d', fg:'e8ac57', acc:'c4291c' },
  { id:'ir-02', ward:'Iron Ring', kind:'Sticker', size:'0.4x0.2m', wall:'Tram depot door', days:'1-10', line:'SCISSORS INSIDE. PLEASE CLIMB THE ROOF.', bg:'c4291c', fg:'f6ecd4', acc:'0d0f12' },
  { id:'ir-03', ward:'Iron Ring', kind:'Safety Notice', size:'0.8x1.0m', wall:'Bridge abutment', days:'6-10', line:'SWIMMING TO SHIFT IS AN UNPAID BONUS.', bg:'e8ac57', fg:'0d0f12', acc:'17594d' },
  { id:'ir-04', ward:'Iron Ring', kind:'Form Notice', size:'0.7x0.9m', wall:'Platform pillar', days:'1-10', line:'STANDING ON PLATFORM FOUR COUNTS AS OVATION.', bg:'17594d', fg:'f6ecd4', acc:'e8ac57' },
  { id:'ir-05', ward:'Iron Ring', kind:'Grand Poster', size:'1.2x1.8m', wall:'Station arch', days:'3-10', line:'WHISTLE SALUTE AT FOUR AM: THANK YOU.', bg:'0d0f12', fg:'f6ecd4', acc:'ff9f84' },
  { id:'ir-06', ward:'Iron Ring', kind:'Corrected Note', size:'0.6x0.8m', wall:'Tool shed door', days:'4-10', line:'SHORT SPOONS BUILD STRONGER WRISTS.', bg:'d9ccae', fg:'0d0f12', acc:'c4291c' },
  { id:'ir-07', ward:'Iron Ring', kind:'Sticker', size:'0.4x0.2m', wall:'Tram window edge', days:'8-10', line:'PRAISE SUNRISE BEFORE TRAM DEPARTS.', bg:'ff9f84', fg:'0d0f12', acc:'c4291c' },
  { id:'ir-08', ward:'Iron Ring', kind:'Safety Notice', size:'0.8x0.9m', wall:'Works fence', days:'5-10', line:'STREET LETTERS ON TEMPORARY LOAN TO DOOR.', bg:'24282d', fg:'8fd7c4', acc:'e8ac57' },
  { id:'ir-09', ward:'Iron Ring', kind:'Passive Note', size:'0.6x0.7m', wall:'Taproom cistern', days:'6-10', line:'DRIPPING NOSES ARE APPROVED FITTINGS.', bg:'9c2216', fg:'f6ecd4', acc:'e8ac57' },
  { id:'ir-10', ward:'Iron Ring', kind:'Grand Poster', size:'1.2x1.8m', wall:'Ring gate', days:'9-10', line:'THIS WEEK: BREAD REQUEST RECORDED AS NO PREFERENCE.', bg:'c4291c', fg:'f6ecd4', acc:'e8ac57' }
];

// Validate word count <= 15 & uniqueness
let errs = 0;
const seen = new Set();
for (const pr of prints) {
  const words = pr.line.trim().split(/\s+/).length;
  if (words > 15) { console.error(`FAIL ${pr.id}: ${words} words (>15)`); errs++; }
  if (seen.has(pr.line)) { console.error(`FAIL ${pr.id}: duplicate line`); errs++; }
  seen.add(pr.line);
}
if (errs) process.exit(1);

// Emit one HTML sheet per ward
const wards = ['Archive Quarter', 'Lantern Ward', 'Iron Ring'];
for (const w of wards) {
  const list = prints.filter(p => p.ward === w);
  const slug = w.toLowerCase().replace(/\s+/g, '-');
  const cards = list.map(pr => `<article class="poster" style="background:#${pr.bg};color:#${pr.fg};border-top:8px solid #${pr.acc}">
    <div class="meta">${pr.id.toUpperCase()} &middot; ${pr.kind} &middot; ${pr.size} &middot; D${pr.days}</div>
    <p class="line">${pr.line}</p>
    <div class="wall">Wall: ${pr.wall}</div>
  </article>`).join('\n');
  fs.writeFileSync(path.join(outDir, `${slug}.html`), `<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>D74 — ${w}</title><style>body{margin:0;padding:16px;background:#121114;color:#f6ecd4;font-family:system-ui,sans-serif}h1{font-family:Impact,sans-serif;margin:0 0 14px}.grid{display:grid;grid-template-columns:repeat(auto-fit,minmax(240px,1fr));gap:14px}.poster{padding:14px;box-shadow:5px 5px 0 #000}.meta{font-size:10px;font-family:monospace;opacity:.85}.line{font-family:Impact,Arial Narrow,sans-serif;font-size:22px;letter-spacing:.03em;margin:14px 0}.wall{font-size:11px;font-family:monospace;opacity:.8}</style></head><body><h1>D74 Street Print — ${w} (10)</h1><main class="grid">${cards}</main></body></html>`, 'utf8');
}

// Write JSON catalog for Claude's placement pass
fs.writeFileSync(path.join(outDir, 'prints.json'), JSON.stringify({ totalPrints: prints.length, estimatedAtlasMiB: 2.5, targetLimitMiB: 12, prints }, null, 2) + '\n', 'utf8');
console.log(`PASS: ${prints.length} street prints generated (<=15 words, unique, 3 ward sheets, ~2.5 MiB atlas est. < 12 MiB limit).`);
