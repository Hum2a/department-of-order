// Checks launch/steam against Valve's published sizes and limits. node tools/StoreLab/check-steam.js
const fs=require('fs'),path=require('path'),root=path.join(__dirname,'../..'),dir=path.join(root,'launch/steam');
const bad=[],need=(ok,why)=>{if(!ok)bad.push(why)};
function size(file){
  const b=fs.readFileSync(file);
  if(b.readUInt32BE(0)===0x89504e47)return{kind:'png',w:b.readUInt32BE(16),h:b.readUInt32BE(20),alpha:b[25]===6||b[25]===4};
  need(b[0]===0xff&&b[1]===0xd8,`${file} is neither PNG nor JPG`);
  for(let i=2;i<b.length;){const m=b[i+1];if(m>=0xc0&&m<=0xcf&&![0xc4,0xc8,0xcc].includes(m))return{kind:'jpg',w:b.readUInt16BE(i+7),h:b.readUInt16BE(i+5)};i+=2+b.readUInt16BE(i+2);}
  return{};
}
const art={'store-header-capsule.png':[920,430],'store-small-capsule.png':[462,174],'store-main-capsule.png':[1232,706],'store-vertical-capsule.png':[748,896],'page-background.png':[1438,810],'library-capsule.png':[600,900],'library-header.png':[920,430],'library-hero.png':[3840,1240],'library-logo.png':[1280,470],'shortcut-icon.png':[512,512],'app-icon.jpg':[184,184]};
const have=fs.readdirSync(path.join(dir,'art'));
for(const [f,[w,h]] of Object.entries(art)){
  if(!have.includes(f)){bad.push(`art/${f} is missing`);continue;}
  const s=size(path.join(dir,'art',f));need(s.w===w&&s.h===h,`art/${f} is ${s.w}x${s.h}, not ${w}x${h}`);
  need(s.kind===(f.endsWith('.jpg')?'jpg':'png'),`art/${f} is really a ${s.kind}`);
  if(f==='library-logo.png')need(s.alpha,'the library logo has no transparency');
}
for(const f of have)need(art[f],`art/${f} is not on the list`);
const shots=fs.readdirSync(path.join(dir,'screenshots'));need(shots.length>=5,'fewer than five screenshots');
for(const f of shots){const s=size(path.join(dir,'screenshots',f));need(s.w===1920&&s.h===1080,`screenshots/${f} is ${s.w}x${s.h}`);}
const page=fs.readFileSync(path.join(dir,'STORE-PAGE.md'),'utf8'),part=n=>page.split(`<!-- ${n}:start -->`)[1].split(`<!-- ${n}:end -->`)[0].trim();
const short=part('short'),long=part('long');
need(short.length<=300,`the short description is ${short.length} characters`);
need(!/https?:|wishlist|discount|% off|award-winning|coming soon/i.test(short+long),'the description has a link or a sales line');
for(const t of ['h2','list'])need(long.split(`[${t}]`).length===long.split(`[/${t}]`).length,`[${t}] is not closed`);
// The numbers in the copy have to stay true.
const res=path.join(root,'Assets/DepartmentOfOrder/Content/Resources'),docket=JSON.parse(fs.readFileSync(path.join(res,'Docket.json'),'utf8'));
const cases=docket.cards.length,options=docket.cards.reduce((n,c)=>n+c.options.length,0),honours=require(path.join(root,'launch/achievements/achievements.json'));
const count=Array.isArray(honours)?honours.length:honours.achievements.length;
need(long.includes(`${cases} cases with ${options} possible`),`the game has ${cases} cases and ${options} decisions`);
need(long.includes(`${count} petty honours`),`the game has ${count} honours`);
const settings=fs.readFileSync(path.join(root,'ProjectSettings/ProjectSettings.asset'),'utf8'),get=k=>settings.match(new RegExp(`^  ${k}: (.*)$`,'m'))[1].trim();
need(fs.readFileSync(path.join(dir,'CLOUD.md'),'utf8').includes(`${get('companyName')}/${get('productName')}/PublicHours`),'the cloud path does not match the game');
if(bad.length){console.error('FAIL\n'+bad.join('\n'));process.exit(1);}
console.log(`PASS Steam pack: ${Object.keys(art).length} pictures, ${shots.length} screenshots, short description ${short.length} characters, ${cases} cases, ${options} decisions, ${count} honours`);
