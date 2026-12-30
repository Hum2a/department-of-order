// The game's own letters and faces, as SVG. Everything is read from the game's files, so the store matches the game.
const fs=require('fs'),path=require('path');
const root=path.join(__dirname,'..','..'),game=path.join(root,'Assets','DepartmentOfOrder');
const cuts={};
for(const m of fs.readFileSync(path.join(game,'UI','Lettering.cs'),'utf8').matchAll(/^\s+"((?:\\"|.)) ([0-9a-j ]+)"[,}]/gm)){
  const at=c=>c<='9'?+c:c.charCodeAt(0)-87;
  cuts[m[1].replace('\\','')]=m[2].split(' ').map(s=>{const p=[];for(let i=0;i<s.length;i+=2)p.push([at(s[i]),at(s[i+1])]);return p;});
}
const wide=c=>c===' '?4.4:Math.max(...cuts[c].flat().map(p=>p[0]));
const portraits=JSON.parse(fs.readFileSync(path.join(game,'Content','Resources','Portraits.json'),'utf8'));
const n=v=>+v.toFixed(2);
const poly=(p,fill,extra='')=>`<polygon points="${p.map(a=>n(a[0])+','+n(a[1])).join(' ')}" fill="${fill}" ${extra}/>`;
function length(text){let w=0;for(const c of text)w+=wide(c)+(c===' '?0:1.5);return w-1.5;}
// Letters sit crooked, and the ones named in `tiles` get a red patch, as on the title page.
function letters(text,x,y,cap,{ink='#f6ecd4',tiles=[],patch='#c4291c',patchInk='#f6ecd4',wild=1}={}){
  const u=cap/14;let out='';
  [...text].forEach((c,i)=>{
    if(c===' '){x+=4.4*u;return;}
    const w=wide(c)*u,turn=(((i*37+text.length*11)%9)-4)*wild,lift=(((i*53)%7)-3)*.012*cap*wild,on=tiles.includes(i);
    let g='';
    if(on)g+=poly([[-1.1*u,-1.3*u],[w+1.2*u,-1*u],[w+.9*u,cap+1.2*u],[-1.3*u,cap+.9*u]],patch);
    for(const s of cuts[c])g+=poly(s.map(p=>[p[0]*u,p[1]*u]),on?patchInk:ink,`stroke="${on?patchInk:ink}" stroke-width=".6"`);
    out+=`<g transform="translate(${n(x)} ${n(y+lift)}) rotate(${n(turn)} ${n(w/2)} ${n(cap/2)})">${g}</g>`;
    x+=w+1.5*u;
  });
  return out;
}
function shape(s){
  const f='#'+s.c;
  if(s.t==='poly'){const p=[];for(let i=0;i<s.p.length;i+=2)p.push([s.p[i],s.p[i+1]]);return poly(p,f);}
  if(s.t==='oval')return `<ellipse cx="${s.x}" cy="${s.y}" rx="${s.rx}" ry="${s.ry}" fill="${f}"/>`;
  if(s.t==='rect')return `<rect x="${s.x}" y="${s.y}" width="${s.w}" height="${s.h}" fill="${f}"/>`;
  if(s.t==='text')return '';
  throw Error('unknown shape '+s.t);
}
// A person at any size with a thick cut-out edge of paper round them. `flip` turns them to face the other way.
function person(id,mood,x,y,scale,{edge='#f6ecd4',thick=5,flip=false,leave=[]}={}){
  const who=portraits.portraits.find(p=>p.id===id),shapes=who.moods.find(m=>m.mood===mood).shapes.filter(s=>!leave.includes(s.part));
  const body=shapes.map(shape).join('');
  const rim=edge?`<g stroke="${edge}" stroke-width="${thick*2}" stroke-linejoin="round">${body.replace(/fill="[^"]*"/g,`fill="${edge}"`)}</g>`:'';
  return `<g transform="translate(${n(x)} ${n(y)}) scale(${n(flip?-scale:scale)} ${n(scale)})${flip?' translate(-160 0)':''}">${rim}${body}</g>`;
}
module.exports={root,poly,letters,length,person,portraits,n};
