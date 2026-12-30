// Draws every picture Steam asks for, at its exact size, from the game's own faces and letters.
//   node tools/StoreLab/make-store-art.js [path to chrome.exe]
// Writes launch/steam/art. Valve allows only artwork and the game's name on these, so there is no other word on any of them.
const fs=require('fs'),path=require('path'),os=require('os'),{execFileSync}=require('child_process');
const {root,poly,letters,length,person,n}=require('./paper.js');
const out=path.join(root,'launch','steam','art'),chrome=process.argv[2]||'C:/Program Files/Google/Chrome/Application/chrome.exe';
const INK='#0d0f12',RED='#c4291c',DEEP='#8f1d17',CREAM='#f6ecd4',GOLD='#e8ac57',MINT='#92d4c2',NIGHT='#17252f',SLATE='#22343f';
let seed=7;const rnd=()=>(seed=(seed*16807)%2147483647)/2147483647;

// The city behind them: towers with a few lit windows, and one long banner with the seal.
function city(w,h,floor,k,dim=1){
  let g=`<rect width="${w}" height="${h}" fill="${NIGHT}"/>`;seed=11;
  for(let pass=0;pass<2;pass++)for(let x=-60*k;x<w;){
    const tw=(90+rnd()*110)*k,th=floor*(pass?.38+rnd()*.34:.62+rnd()*.42),top=floor-th;
    g+=poly([[x,top+8*k],[x+tw,top],[x+tw,h],[x,h]],pass?INK:SLATE);
    for(let y=top+26*k;y<floor-20*k;y+=30*k)for(let a=x+14*k;a<x+tw-20*k;a+=24*k)if(rnd()<(pass?.2:.26))g+=`<rect x="${n(a)}" y="${n(y)}" width="${n(11*k)}" height="${n(16*k)}" fill="${GOLD}" opacity="${n((pass?.85:.4)*dim)}"/>`;
    x+=tw+(pass?26:8)*k;
  }
  return g;
}
function dots(x,y,cols,rows,gap,fill,dir=1){
  let g='';for(let r=0;r<rows;r++)for(let c=0;c<cols;c++){const s=gap*.42*(1-c/cols);if(s>.6)g+=`<circle cx="${n(x+dir*(c*gap+(r%2)*gap/2))}" cy="${n(y+r*gap*.86)}" r="${n(s)}" fill="${fill}"/>`;}
  return g;
}
const seal=(x,y,s,a=RED,b=CREAM)=>`<g transform="translate(${n(x)} ${n(y)})"><rect width="${s}" height="${s}" fill="${b}"/><rect x="${n(s*.1)}" y="${n(s*.1)}" width="${n(s*.8)}" height="${n(s*.8)}" fill="${a}"/><rect x="${n(s*.24)}" y="${n(s*.24)}" width="${n(s*.52)}" height="${n(s*.52)}" fill="${b}"/><rect x="${n(s*.36)}" y="${n(s*.36)}" width="${n(s*.28)}" height="${n(s*.28)}" fill="${a}"/></g>`;
// Forms in the air. Some carry a tick box, one a seal.
function forms(list,k){
  return list.map(([x,y,r,s,kind])=>`<g transform="translate(${n(x)} ${n(y)}) rotate(${r}) scale(${n(s*k)})">${poly([[5,7],[70,3],[75,93],[2,97]],INK)}${poly([[0,0],[66,-3],[70,86],[-3,90]],CREAM)}<rect x="9" y="10" width="34" height="7" fill="${RED}"/>${[26,37,48].map(q=>`<rect x="9" y="${q}" width="${q===48?30:48}" height="4" fill="#b7aa8c"/>`).join('')}${kind?seal(36,58,22):`<rect x="10" y="62" width="14" height="14" fill="none" stroke="${INK}" stroke-width="3"/>`}</g>`).join('');
}
// The Founder's loaf, about to be stamped. Origin at the middle of its underside.
function loaf(x,y,s){
  return `<g transform="translate(${n(x)} ${n(y)}) scale(${n(s)})"><path d="M-104 6 C-122 -70 -70 -112 0 -112 C70 -112 122 -70 104 6 Z" fill="${CREAM}" stroke="${CREAM}" stroke-width="14" stroke-linejoin="round"/>
  <path d="M-104 6 C-122 -70 -70 -112 0 -112 C70 -112 122 -70 104 6 Z" fill="${GOLD}"/><path d="M34 6 C96 -10 92 -84 40 -106 C96 -94 118 -58 104 6 Z" fill="#c98439"/>
  ${poly([[-62,-86],[-44,-97],[-30,-72],[-46,-66]],'#f7cd87')}${poly([[-14,-101],[6,-104],[14,-78],[-4,-75]],'#f7cd87')}
  <rect x="-112" y="2" width="224" height="17" fill="${INK}"/>
  ${poly([[-54,-56],[-16,-43],[-18,-35],[-56,-47]],INK)}${poly([[50,-56],[12,-43],[14,-35],[52,-47]],INK)}
  <ellipse cx="-34" cy="-29" rx="11" ry="9" fill="${CREAM}"/><ellipse cx="32" cy="-29" rx="11" ry="9" fill="${CREAM}"/><circle cx="-32" cy="-31" r="5" fill="${INK}"/><circle cx="30" cy="-31" r="5" fill="${INK}"/>
  ${poly([[-7,-32],[5,-32],[9,-15],[-10,-15]],'#b9742f')}${poly([[-20,-4],[0,-10],[20,-4],[18,0],[0,-5],[-18,0]],INK)}<circle cx="-58" cy="-14" r="9" fill="${RED}" opacity=".75"/><circle cx="56" cy="-14" r="9" fill="${RED}" opacity=".75"/></g>`;
}
// A rubber stamp as big as a person, coming down at a slant.
function stamp(x,y,s,turn){
  const body=`${poly([[-26,-214],[26,-214],[17,-96],[-17,-96]],'#7a3b22')}${poly([[4,-214],[26,-214],[17,-96],[3,-96]],'#5a2817')}<ellipse cx="0" cy="-222" rx="43" ry="37" fill="#9a4c2b"/><ellipse cx="-13" cy="-234" rx="14" ry="9" fill="#c9794f"/>
  ${poly([[-34,-100],[34,-100],[92,-52],[-92,-52]],'#2a333b')}${poly([[10,-100],[34,-100],[92,-52],[30,-52]],'#151b20')}<rect x="-98" y="-54" width="196" height="30" fill="${INK}"/><rect x="-98" y="-54" width="196" height="7" fill="#46535d"/>${poly([[-92,-24],[92,-24],[86,0],[-86,0]],RED)}${poly([[-86,-8],[86,-8],[84,0],[-84,0]],DEEP)}`;
  return `<g transform="translate(${n(x)} ${n(y)}) rotate(${turn}) scale(${n(s)})"><g stroke="${CREAM}" stroke-width="13" stroke-linejoin="round">${body.replace(/fill="[^"]*"/g,`fill="${CREAM}"`)}</g>${body}</g>`;
}
const burst=(x,y,r,k,fill)=>poly(Array.from({length:28},(_,i)=>{const a=i*Math.PI/14,q=r*(i%2?.72:1)*(1+((i*29)%7-3)*.035);return [x+Math.cos(a)*q*k,y+Math.sin(a)*q*.62*k];}),fill);

// Two lines of title on a torn black slab. `w` is how wide the words may be.
function title(x,y,w,{slab=true,turn=-4,wild=1}={}){
  const top='DEPARTMENT',low='OF ORDER',cap=w/length(top)*14,cap2=cap*1.12,w2=length(low)*cap2/14,h=cap*1.17+cap2;
  let g='';
  if(slab)g+=poly([[-cap*.42,-cap*.32],[w+cap*.5,-cap*.5],[w+cap*.36,cap*1.2],[w2+cap*1.0,cap*1.28],[w2+cap*.78,h+cap*.42],[-cap*.6,h+cap*.55]],RED,`transform="translate(${n(cap*.12)} ${n(cap*.14)})"`)+poly([[-cap*.42,-cap*.32],[w+cap*.5,-cap*.5],[w+cap*.36,cap*1.2],[w2+cap*1.0,cap*1.28],[w2+cap*.78,h+cap*.42],[-cap*.6,h+cap*.55]],INK);
  g+=letters(top,0,0,cap,{tiles:[1,4,8],wild})+letters(low,cap*.1,cap*1.2,cap2,{tiles:[3,6],wild});
  return {svg:`<g transform="translate(${n(x)} ${n(y)}) rotate(${turn})">${g}</g>`,h,cap};
}
// The people, the stamp and the loaf. x is the middle, y the bottom edge, k the size.
function cast(x,y,k,{wideShot=false,tall=false,edge=5}={}){
  if(tall)return burst(x,y-400*k,420,k,GOLD)+person('vale','Smug',x-418*k,y-500*k,2.05*k,{thick:edge})+person('malk','Alarmed',x+98*k,y-505*k,2.05*k,{thick:edge})+person('sable','Delighted',x-232*k,y-690*k,2.9*k,{thick:edge})
    +poly([[x-520*k,y-104*k],[x+520*k,y-134*k],[x+520*k,y+20],[x-520*k,y+20]],INK)+poly([[x-520*k,y-110*k],[x+520*k,y-140*k],[x+520*k,y-130*k],[x-520*k,y-100*k]],CREAM)+loaf(x-6*k,y-112*k,1.12*k)+stamp(x+98*k,y-246*k,1.05*k,9);
  let g=burst(x+30*k,y-190*k,330,k,GOLD);
  if(wideShot)g+=person('veil','Smug',x-590*k,y-272*k,1.5*k,{thick:edge})+person('ilk','Suspicious',x+345*k,y-300*k,1.6*k,{thick:edge});
  g+=person('malk','Alarmed',x+150*k,y-315*k,1.75*k,{thick:edge})+person('vale','Smug',x-420*k,y-330*k,1.85*k,{thick:edge});
  g+=person('sable','Delighted',x-175*k,y-452*k,2.45*k,{thick:edge});
  return g+loaf(x+38*k,y-12*k,.92*k)+stamp(x+150*k,y-122*k,.92*k,17);
}
const field=(w,h,a,b)=>poly([[0,a],[w,b],[w,h],[0,h]],RED)+poly([[0,a-6],[w,b-6],[w,b+3],[0,a+3]],CREAM);
const art={
  'store-main-capsule':[1232,706,()=>city(1232,706,560,1)+field(1232,706,560,330)+dots(1232,430,26,30,17,DEEP,-1)+forms([[1010,40,16,1.05,1],[1140,190,-14,.8],[70,420,-14,1,1],[215,560,18,.8]],1)+cast(806,714,1.16)+title(40,96,600).svg],
  'store-header-capsule':[920,430,()=>city(920,430,340,.7)+field(920,430,350,190)+dots(920,260,20,22,13,DEEP,-1)+forms([[540,24,-14,.9],[842,22,14,1,1],[60,270,-16,1,1],[190,340,15,.8]],.62)+cast(652,434,.7,{edge:6})+title(28,62,400).svg],
  'store-small-capsule':[462,174,()=>`<rect width="462" height="174" fill="${INK}"/>`+poly([[352,0],[462,0],[462,174],[322,174]],RED)+dots(462,0,12,22,9,DEEP,-1)+person('sable','Delighted',312,24,1.12,{thick:5})+title(12,40,346,{slab:false,turn:-2,wild:.7}).svg],
  'store-vertical-capsule':[748,896,()=>city(748,896,640,.95)+field(748,896,640,430)+dots(748,520,22,34,17,DEEP,-1)+forms([[34,300,-16,.95,1],[640,330,15,.9]],1)+cast(374,952,1.0,{tall:true})+title(58,62,622,{turn:-3}).svg],
  'library-capsule':[600,900,()=>city(600,900,640,.9)+field(600,900,650,460)+dots(600,560,18,30,16,DEEP,-1)+forms([[24,330,-16,.85,1],[520,270,15,.8]],1)+cast(300,948,.84,{tall:true})+title(46,72,500,{turn:-3}).svg],
  'library-hero':[3840,1240,()=>city(3840,1240,960,1.9)+field(3840,1240,1010,560)+dots(3840,760,46,46,32,DEEP,-1)+dots(0,1040,40,20,32,DEEP)+forms([[380,240,-18,1.2,1],[760,90,12,.9],[1120,330,-26,.8],[2560,110,20,1],[3180,330,-12,1.15,1],[3560,120,18,.9]],2)+cast(1930,1254,2.12,{wideShot:true,edge:4})],
  'page-background':[1438,810,()=>city(1438,810,640,1.1,.35)+poly([[0,700],[1438,520],[1438,810],[0,810]],'#3c1512')+dots(1438,560,26,20,18,'#2a0f0d',-1)+`<rect width="1438" height="810" fill="${INK}" opacity=".5"/>`]
};
art['library-header']=[920,430,art['store-header-capsule'][2]];
const logoW=1280,logo=()=>{const t=title(100,78,1060,{turn:0});return `<g stroke-linejoin="round">${t.svg}</g>`;};
art['library-logo']=[logoW,470,logo,true];
const icon=s=>`<rect width="${s}" height="${s}" fill="${INK}"/>`+seal(s*.08,s*.08,s*.84);
art['shortcut-icon']=[512,512,()=>icon(512)];
art['app-icon']=[184,184,()=>icon(184)];

fs.mkdirSync(out,{recursive:true});
const tmp=fs.mkdtempSync(path.join(os.tmpdir(),'store-art-'));
for(const [name,[w,h,draw,clear]] of Object.entries(art)){
  const page=path.join(tmp,name+'.html'),png=path.join(out,name+(name==='app-icon'?'.jpg':'.png')); // Valve takes the app icon as JPG only
  fs.writeFileSync(page,`<body style="margin:0;background:${clear?'transparent':INK}"><svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}" style="display:block">${draw()}</svg>`);
  execFileSync(chrome,['--headless','--disable-gpu','--hide-scrollbars','--force-device-scale-factor=1','--user-data-dir='+path.join(tmp,'profile'),...(clear?['--default-background-color=00000000']:[]),`--window-size=${w},${h}`,'--screenshot='+png,'file:///'+page.replace(/\\/g,'/')],{stdio:'ignore'});
  const b=fs.readFileSync(png);if(name==='app-icon'){if(b[0]!==0xff||b[1]!==0xd8)throw Error('app-icon is not a JPG');console.log(name+' JPG');continue;}
  if(b.readUInt32BE(16)!==w||b.readUInt32BE(20)!==h)throw Error(`${name} came out ${b.readUInt32BE(16)}x${b.readUInt32BE(20)}`);
  console.log(`${name} ${w}x${h} ${Math.round(b.length/1024)} KiB`);
}
fs.rmSync(tmp,{recursive:true,force:true});
