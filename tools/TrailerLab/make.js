// node tools/TrailerLab/make.js <ffmpeg.exe> <footage folder> <title music .wav> <output folder> [stills:beat,beat]
const fs=require('fs'),path=require('path'),os=require('os'),http=require('http'),{execFileSync,spawn}=require('child_process'),{once}=require('events');
const {letters,length,person,portraits}=require('../StoreLab/paper.js'),plan=require('./plan.js');
const [ff,footage,music,out,extra='']=process.argv.slice(2);if(!out)throw Error('See README.md');
const FPS=plan.fps,beat=60/plan.bpm,at=b=>Math.round(b*beat*FPS),frames=at(plan.beats),RATE=48000;
const work=path.join(out,'work');fs.mkdirSync(work,{recursive:true});
const run=(...a)=>execFileSync(ff,['-v','error','-y',...a],{maxBuffer:1<<30});

// Words, cut into single letters so each can land by itself.
const words={},word=(text,tiles=[],o={})=>{
  const key=text+tiles+JSON.stringify(o);if(words[key])return key;let i=0;
  const lines=text.split('|').map(t=>{const mine=tiles.filter(k=>k>=i&&k<i+t.length).map(k=>k-i);i+=t.length;
    return {w:length(t)*100/14,l:letters(t,0,0,100,{tiles:mine,...o}).match(/<g .*?<\/g>/gs)||[]};});
  words[key]={lines};return key;};
const scenes=plan.scenes.map(s=>({...s,f0:at(s.from),f1:at(s.to),sayKey:s.say&&word(s.say,s.tiles),
  capKey:s.cap&&word(s.cap[0],s.cap[5]),cap:s.cap&&{a:at(s.cap[1]),b:at(s.cap[2]),x:s.cap[3],y:s.cap[4]},
  zoom:s.zoom&&s.zoom.map(z=>[at(z[0]),...z.slice(1)]),clipFrom:s.clip&&Math.round(s.src*FPS)-(at(s.on)-at(s.from))}));
for(const s of scenes)if(s.clip){
  if(s.clipFrom<0)throw Error(s.clip+' starts before its footage by '+-s.clipFrom+' frames');
  const dir=path.join(work,s.clip+'-'+s.clipFrom);s.dir=path.basename(dir);
  if(!fs.existsSync(dir)){fs.mkdirSync(dir);run('-i',path.join(footage,s.clip+'.mp4'),'-vf',`trim=start_frame=${s.clipFrom}:end_frame=${s.clipFrom+s.f1-s.f0},setpts=PTS-STARTPTS`,'-q:v','2','-start_number','0',path.join(dir,'%d.jpg'));}
  if(fs.readdirSync(dir).length<s.f1-s.f0)throw Error(s.clip+' runs out of footage');
}
const faces={};for(const [id,mood] of [['vale','Smug'],['malk','Suspicious'],['voss','Alarmed'],['quen','Delighted'],['sable','Delighted'],['sable','Sulking'],['malk','Alarmed'],['ilk','Suspicious'],['veil','Smug']])faces[id+mood]=person(id,mood,0,0,1);
const extraWords={dry:word('DRY',[],{ink:'#c4291c'}),or:word('OR...',[1]),dep:word('DEPARTMENT',[1,4,8]),order:word('OF ORDER',[3,6]),clerk:word("YOU'RE THE NEW CLERK.",[0,11,15]),offices:word('THREE OFFICES|WANT A FAVOUR.',[0,6,13,22]),director:word('THE DIRECTOR|WANTS A BISCUIT.',[4,12,20]),
  four:word('FOUR WAYS',[0,5]),end:word('TO END A CAREER.',[3,9]),sticks:word('EVERY DECREE STICKS.',[0,6,13])};
const data={W:1920,H:1080,FPS,beat:beat*FPS,frames,scenes,words,faces,x:extraWords};

async function main(){
  const types={'.html':'text/html','.jpg':'image/jpeg'};
  const server=http.createServer((q,r)=>{const u=decodeURIComponent(q.url);
    if(u==='/data'){r.end(JSON.stringify(data));return;}
    const f=u==='/'?path.join(__dirname,'stage.html'):path.join(work,path.normalize(u).replace(/^([\\/.])+/,''));
    fs.readFile(f,(e,b)=>{if(e){r.statusCode=404;r.end();}else{r.setHeader('content-type',types[path.extname(f)]||'');r.end(b);}});}).listen(0,'127.0.0.1');
  await once(server,'listening');
  const home=fs.mkdtempSync(path.join(os.tmpdir(),'trailer-'));
  const chrome=spawn('C:/Program Files/Google/Chrome/Application/chrome.exe',['--headless=new','--remote-debugging-port=0','--user-data-dir='+home,'--no-first-run','--disable-background-networking','--hide-scrollbars','--force-color-profile=srgb','about:blank'],{stdio:['ignore','ignore','pipe']});
  let said='';const url=await new Promise((ok,no)=>{chrome.stderr.on('data',d=>{said+=d;const m=said.match(/ws:\/\/\S+/);if(m)ok(m[0]);});chrome.on('exit',()=>no(Error('Chrome closed: '+said)));});
  const port=url.match(/:(\d+)\//)[1],page=(await (await fetch(`http://127.0.0.1:${port}/json`)).json()).find(p=>p.type==='page');
  const ws=new WebSocket(page.webSocketDebuggerUrl);await new Promise(ok=>ws.onopen=ok);
  let id=0;const wait=new Map();ws.onmessage=e=>{const m=JSON.parse(e.data);if(m.id){wait.get(m.id)(m);wait.delete(m.id);}};
  const send=(method,params={})=>new Promise((ok,no)=>{const n=++id;wait.set(n,m=>m.error?no(Error(method+' '+m.error.message)):ok(m.result));ws.send(JSON.stringify({id:n,method,params}));});
  const ask=async s=>{const r=await send('Runtime.evaluate',{expression:s,awaitPromise:true,returnByValue:true});if(r.exceptionDetails)throw Error(JSON.stringify(r.exceptionDetails.exception?.description||r.exceptionDetails));return r.result.value;};
  try{
    await send('Emulation.setDeviceMetricsOverride',{width:1920,height:1080,deviceScaleFactor:1,mobile:false});
    await send('Page.navigate',{url:`http://127.0.0.1:${server.address().port}/`});
    for(let i=0;;i++){if(await ask('typeof frame==="function"'))break;if(i>50)throw Error('The stage did not load');await new Promise(r=>setTimeout(r,100));}
    await ask('ready');
    const shot=async(n,q=98)=>{await ask(`frame(${n})`);return Buffer.from((await send('Page.captureScreenshot',{format:'jpeg',quality:q})).data,'base64');};
    if(extra.startsWith('stills:')){
      const list=extra.slice(7).split(',').map(b=>at(+b));for(const [i,n] of list.entries())fs.writeFileSync(path.join(work,`still-${String(i).padStart(3,'0')}.jpg`),await shot(n,90));
      const wide=Math.min(4,list.length);run('-start_number','0','-i',path.join(work,'still-%03d.jpg'),'-frames:v','1','-vf',`trim=end_frame=${list.length},scale=640:-1,tile=${wide}x${Math.ceil(list.length/wide)}`,path.join(out,'stills.jpg'));
      console.log(list.length,'stills');return;
    }
    sound();
    const enc=spawn(ff,['-v','error','-y','-f','image2pipe','-framerate',FPS,'-c:v','mjpeg','-i','-','-i',path.join(work,'mix.wav'),'-map','0:v','-map','1:a','-vf','scale=in_range=full:out_range=tv:out_color_matrix=bt709,format=yuv420p','-colorspace','bt709','-color_primaries','bt709','-color_trc','bt709','-c:v','libx264','-preset','slow','-b:v','20M','-maxrate','30M','-bufsize','40M','-c:a','aac','-b:a','256k','-movflags','+faststart',path.join(out,'trailer.mp4')],{stdio:['pipe','inherit','inherit']});
    const done=once(enc,'close'),began=Date.now();
    for(let n=0;n<frames;n++){if(!enc.stdin.write(await shot(n)))await once(enc.stdin,'drain');if(n%200===0)console.log(n,'of',frames,Math.round((Date.now()-began)/1000)+'s');}
    enc.stdin.end();if((await done)[0])throw Error('The encode failed');console.log(frames,'frames',(frames/FPS).toFixed(2)+'s');
  }finally{ws.close();chrome.removeAllListeners('exit');chrome.kill();server.close();await new Promise(r=>setTimeout(r,800));try{fs.rmSync(home,{recursive:true,force:true});}catch{}}
}

// The title tune underneath, the game's own noises on top, and its stamp for every drawn thump.
function sound(){
  const N=Math.round(frames/FPS*RATE),mix=new Float32Array(N*2);
  const read=(f,from=0,len=999)=>{const b=run('-ss',String(from),'-t',String(len),'-i',f,'-ar',String(RATE),'-ac','2','-f','f32le','-');return new Float32Array(b.buffer.slice(b.byteOffset,b.byteOffset+b.length));};
  const lay=(x,t,g,fade=.01)=>{const o=Math.round(t*RATE)*2,F=fade*RATE,L=x.length/2;for(let i=0;i<L&&o+i*2+1<mix.length;i++){const e=Math.min(1,(i+1)/F,(L-i)/F)*g;mix[o+i*2]+=x[i*2]*e;mix[o+i*2+1]+=x[i*2+1]*e;}};
  const tune=read(music,0,frames/FPS),last=frames/FPS;
  for(let i=0;i<N;i++){const t=i/RATE,g=.62*Math.min(1,(last-t)/2.6);mix[i*2]+=(tune[i*2]||0)*g;mix[i*2+1]+=(tune[i*2+1]||0)*g;}
  for(const s of scenes)if(s.clip)lay(read(path.join(footage,s.clip+'.wav'),s.clipFrom/FPS,(s.f1-s.f0)/FPS),s.f0/FPS,s.clip.startsWith('walk')?.8:.95,.02);
  // The stamp from the first case, measured from just before it lands.
  const thump=read(path.join(footage,'case-glass.wav'),3.17,.42);
  for(const [b,g] of plan.thumps||[])lay(thump,b*beat-.03,g,.004);
  const raw=path.join(work,'mix.f32');fs.writeFileSync(raw,Buffer.from(mix.buffer));
  const as=['-f','f32le','-ar',String(RATE),'-ac','2','-i',raw],aim='loudnorm=I=-14:TP=-1.5:LRA=11';
  const {spawnSync}=require('child_process'),m=JSON.parse(spawnSync(ff,['-hide_banner',...as,'-af',aim+':print_format=json','-f','null','-']).stderr.toString().match(/\{[^{}]*"input_i"[^{}]*\}/)[0]);
  run(...as,'-af',`${aim}:measured_I=${m.input_i}:measured_TP=${m.input_tp}:measured_LRA=${m.input_lra}:measured_thresh=${m.input_thresh}:offset=${m.target_offset}`,'-ar',String(RATE),'-c:a','pcm_s24le',path.join(work,'mix.wav'));
}
main().catch(e=>{console.error(e);process.exit(1);});
