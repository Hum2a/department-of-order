// Finds a bare wall, seen from the lane, for each of the thirty street prints. Reads the built scenes.
// Run from the repository root: node tools/PictureLab/walls.js places.json
const fs=require("fs"),root="Assets/DepartmentOfOrder/Generated/";
const prints=JSON.parse(fs.readFileSync("tools/PictureLab/out/d74/prints.json")).prints;
const V=(s)=>{const m=s.match(/x: ([-\d.e]+), y: ([-\d.e]+)(?:, z: ([-\d.e]+))?(?:, w: ([-\d.e]+))?/);return m.slice(1).filter(v=>v!==undefined).map(Number)};
const rot=(q,v)=>{const [x,y,z,w]=q,[a,b,c]=v;const tx=2*(y*c-z*b),ty=2*(z*a-x*c),tz=2*(x*b-y*a);return[a+w*tx+y*tz-z*ty,b+w*ty+z*tx-x*tz,c+w*tz+x*ty-y*tx]};
const mul=(a,b)=>[a[3]*b[0]+a[0]*b[3]+a[1]*b[2]-a[2]*b[1],a[3]*b[1]-a[0]*b[2]+a[1]*b[3]+a[2]*b[0],a[3]*b[2]+a[0]*b[1]-a[1]*b[0]+a[2]*b[3],a[3]*b[3]-a[0]*b[0]-a[1]*b[1]-a[2]*b[2]];
const ax=(i,d)=>{const h=d*Math.PI/360,q=[0,0,0,Math.cos(h)];q[i]=Math.sin(h);return q};
const euler=e=>mul(ax(1,e[1]),mul(ax(0,e[0]),ax(2,e[2])));
const out={};
for(const [file,ward] of [["District_Archive",1],["District_Lantern",5],["District_Iron",6]].filter(w=>!process.argv[3]||w[1]==process.argv[3])){
 const t=fs.readFileSync(root+file+".unity","utf8").replace(/\r/g,"");
 const boxes=[];const bl=t.slice(t.indexOf("\n  blocks:"));
 for(const m of bl.matchAll(/  - at: (\{.*\})\n    size: (\{.*\})\n    angle: (\{.*\})\n    finish: (\d+)/g)){const a=V(m[3]);boxes.push({at:V(m[1]),size:V(m[2]),q:euler(a),flat:a.every(v=>v==0),finish:+m[4],wall:1})}
 // everything else standing
 const docs={};for(const d of t.split(/\n--- /).slice(1)){const h=d.match(/!u!(\d+) &(\d+)/);if(h)docs[h[2]]={k:+h[1],d}}
 const T={},goT={},mesh=new Set();
 for(const [id,{k,d}] of Object.entries(docs)){if(k==4||k==224){const g=d.match(/m_GameObject: \{fileID: (\d+)/),L=d.match(/m_LocalPosition: (\{.*\})/);if(!g||!L)continue;T[id]={r:V(d.match(/m_LocalRotation: (\{.*\})/)[1]),p:V(L[1]),s:V(d.match(/m_LocalScale: (\{.*\})/)[1]),f:d.match(/m_Father: \{fileID: (\d+)/)[1],ui:k==224};if(k==224){const a=V(d.match(/m_AnchoredPosition: (\{.*\})/)[1]);T[id].p=[a[0],a[1],T[id].p[2]];T[id].size=V(d.match(/m_SizeDelta: (\{.*\})/)[1])}goT[g[1]]=id}
  if(k==33)mesh.add(d.match(/m_GameObject: \{fileID: (\d+)/)[1])}
 const world=id=>{const c=T[id];if(!c)return{p:[0,0,0],r:[0,0,0,1],s:[1,1,1]};const f=world(c.f);const v=rot(f.r,c.p.map((x,i)=>x*f.s[i]));return{p:f.p.map((x,i)=>x+v[i]),r:mul(f.r,c.r),s:f.s.map((x,i)=>x*c.s[i])}};
 for(const g of mesh)if(goT[g]){const w=world(goT[g]);boxes.push({at:w.p,size:w.s.map(Math.abs),q:w.r})}
 let signs=0;for(const id in T)if(T[id].ui&&Math.abs(T[id].s[0]-.005)<1e-4){const w=world(id),z=T[id].size;boxes.push({at:w.p,size:[z[0]*.005,z[1]*.005,.1],q:w.r,sign:1});signs++}
 for(const b of boxes){b.i=[-b.q[0],-b.q[1],-b.q[2],b.q[3]];b.R=Math.hypot(...b.size)/2}
 const cut=(a,b,skip)=>boxes.some(o=>{if(o===skip)return false;const d=b.map((v,i)=>v-a[i]),L=Math.hypot(...d);const m=o.at.map((v,i)=>v-a[i]);const u=Math.max(0,Math.min(1,(m[0]*d[0]+m[1]*d[1]+m[2]*d[2])/L/L));if(Math.hypot(...m.map((v,i)=>v-d[i]*u))>o.R)return false;
  const p=rot(o.i,a.map((v,i)=>v-o.at[i])),e=rot(o.i,d);let n=0,f=1;for(let k=0;k<3;k++){const h=o.size[k]/2;if(Math.abs(e[k])<1e-9){if(Math.abs(p[k])>h)return false;continue}let s=(-h-p[k])/e[k],r=(h-p[k])/e[k];if(s>r)[s,r]=[r,s];n=Math.max(n,s);f=Math.min(f,r);if(n>f)return false}return true});
 const faces=[];
 for(const b of boxes)if(b.wall&&b.flat&&![4,10,13].includes(b.finish)&&!(Math.abs(b.size[0]-1.02)<.01&&Math.abs(b.size[1]-2.33)<.01)) // not on glass, lamps or Ministry banners
  {const [x,y,z]=b.at,[w,h,d]=b.size;if(Math.abs(x)>1.2)faces.push({b,yaw:x<0?1:-1,c:x+(x<0?w/2:-w/2),lo:z-d/2,hi:z+d/2,y0:y-h/2,y1:y+h/2,axis:0});faces.push({b,yaw:-1,c:z-d/2,lo:x-w/2,hi:x+w/2,y0:y-h/2,y1:y+h/2,axis:2});faces.push({b,yaw:1,c:z+d/2,lo:x-w/2,hi:x+w/2,y0:y-h/2,y1:y+h/2,axis:2})}
 const mine=prints.filter(p=>p.id.startsWith({1:"ar",5:"la",6:"ir"}[ward])).map(p=>({p,wh:p.size.match(/[\d.]+/g).map(Number)})).sort((a,b)=>b.wh[0]*b.wh[1]-a.wh[0]*a.wh[1]);
 const done=[];console.log("##",file,boxes.length,"boxes",signs,"signs");
 for(const {p,wh} of mine){let [w,h]=wh,small=0,best;again:for(;;){best=null;
  for(const f of faces){if(f.hi-f.lo<w+.04||f.y1-f.y0<h+.04)continue;
   for(let u=f.lo+w/2+.02;u<=f.hi-w/2-.019;u+=Math.max(.13,(f.hi-f.lo-w-.04)/9))for(let y=Math.max(f.y0+h/2+.02,.55+h/2);y<=Math.min(f.y1-h/2-.02,3.7-h/2);y+=.15){
    const at=f.axis==0?[f.c+f.yaw*.03,y,u]:[u,y,f.c+f.yaw*.03];if(Math.abs(at[0])>10.2||Math.abs(at[0])<2.2&&f.axis==2&&at[2]<7.9&&at[2]>-16||at[2]<-16.75||at[2]>8.2)continue;
    const n=f.axis==0?[f.yaw,0,0]:[0,0,f.yaw];
    if(done.some(o=>Math.hypot(...o.at.map((v,i)=>v-at[i]))<(small==2?.95:2.3)))continue;
    const dist=f.axis==0?Math.abs(at[0]):3+Math.abs(at[0])*.6;
    let score=-dist*.35-Math.abs(y-2)*.5-(done.length?1.2/Math.min(...done.map(o=>Math.hypot(...o.at.map((v,i)=>v-at[i])))):0)-(f.axis==2&&f.yaw>0?.9:0);
    if(best&&score<=best.score)continue;
    const eye=f.axis==0?[[Math.sign(at[0])*.6,1.63,at[2]-2.2],[0,1.63,at[2]-4]]:[[Math.sign(at[0])*1.3,1.63,at[2]+f.yaw*4.2],[Math.sign(at[0])*1.6,1.63,at[2]+f.yaw*6]];
    if(eye[0][2]>7||eye[0][2]<-15)continue;
    const pts=[[0,0],[-1,-1],[1,-1],[-1,1],[1,1],[0,1],[0,-1],[1,0],[-1,0]].map(([a,b])=>f.axis==0?[at[0],at[1]+b*h*.5,at[2]+a*w*.5]:[at[0]+a*w*.5,at[1]+b*h*.5,at[2]]);
    if(eye.some(e=>pts.some(q=>cut(e,q))))continue;
    // the backing must be there at every corner and nothing may stick out of it
    const near=boxes.filter(o=>o!==f.b&&Math.hypot(...o.at.map((v,i)=>v-at[i]))<o.R+1.2);let spoilt=false;
    for(let a=-4;a<=4&&!spoilt;a++)for(let b=-6;b<=6&&!spoilt;b++){const q=f.axis==0?[at[0],at[1]+b*h/12,at[2]+a*w/8]:[at[0]+a*w/8,at[1]+b*h/12,at[2]];spoilt=near.some(o=>cutBox(o,q,n,0)||cutBox(o,q.map((v,i)=>v+n[i]*.05),n,0))}
    if(spoilt)continue;
    best={score,at,yaw:f.axis==0?(f.yaw>0?-90:90):(f.yaw>0?180:0),w,h,finish:f.b.finish};}}
  function cutBox(o,q,n,l){const a=rot(o.i,q.map((v,i)=>v-o.at[i]));return a.every((v,k)=>Math.abs(v)<o.size[k]/2+.012)}
  if(!best&&small==1){small=2;continue again}
  if(!best&&!small){small=1;w=+(w*.72).toFixed(2);h=+(h*.72).toFixed(2);continue again}
  if(best){done.push(best);console.log(p.id,w+"x"+h,"at",best.at.map(v=>+v.toFixed(3)).join(" "),"yaw",best.yaw,"on",best.finish,best.score.toFixed(2));out[p.id]=[...best.at.map(v=>+v.toFixed(3)),best.yaw,w,h]}else console.log(p.id,w+"x"+h,"NO WALL");break}
 }}
fs.writeFileSync(process.argv[2],JSON.stringify(out));
