// The whole edit, in beats of the title tune. 108 beats a minute, so a beat is 16.67 frames at 30 a second.
// clip: footage. `hit` puts second `src` of the footage on beat `on`. zoom: [beat, size, x, y] camera marks, x and y in the 1920x1080 picture.
const wide=[1,960,540];
// thumps: the stamp's own sound under a drawn word, [beat, loudness].
module.exports={bpm:108,fps:30,beats:88,thumps:[[0.5,.5],[5.3,.5],[8.6,.7],[16.3,.9],[20.5,.45],[21.5,.45],[22.5,.45],[25,.6],[68,.8],[69,.8],[70,.8],[71,.9],[76.2,.7],[77.5,.7],[80.4,1]],scenes:[
  {from:0,to:5,draw:'flood',say:'THE READING ROOM|IS FLOODING.',tiles:[1,4,8,19]},
  {from:5,to:8.5,draw:'flood',say:'YOU COULD FIX|THE ROOF.',tiles:[4,10]},
  {from:8.5,to:10,draw:'or'},
  {from:10,to:12.75,clip:'case-glass',on:11.5,src:3.2,zoom:[[10,1.35,720,640],[11.4,1.5,700,610],[11.9,1.15,860,520],[12.75,1.15,860,520]]},
  // Once the wheel has settled the page can be read again, so every punchline jumps there.
  {from:12.75,to:16,clip:'case-glass',on:12.75,src:5.6,zoom:[[12.75,1.22,850,500],[16,1.15,840,500]]},
  {from:16,to:20,draw:'title',wipe:1},
  {from:20,to:24.5,draw:'offices',wipe:1},
  {from:24.5,to:29,draw:'director'},
  {from:29,to:33.5,clip:'case-stair',on:32.25,src:3.2,wipe:1,zoom:[[29,1.1,880,540],[32.1,1.25,820,600],[32.6,1.12,860,520],[33.5,1.12,860,520]],cap:['THE STAIRS STOP|ONE FLOOR SHORT.',29.4,31.9,860,390,[4,11,20]]},
  {from:33.5,to:36.5,clip:'case-stair',on:33.5,src:5.6,zoom:[[33.5,1.22,850,500],[36.5,1.15,840,500]]},
  {from:36.5,to:40.5,clip:'case-loaf',on:39.25,src:3.2,zoom:[[36.5,1.1,880,540],[39.1,1.25,820,600],[39.6,1.12,860,520],[40.5,1.12,860,520]],cap:["THE FOUNDER|LOOKS THIN.",36.7,38.9,860,390,[4,11,17]]},
  {from:40.5,to:43.5,clip:'case-loaf',on:40.5,src:5.6,zoom:[[40.5,1.22,850,500],[43.5,1.15,840,500]]},
  {from:43.5,to:48,clip:'walk-5-7',on:43.5,src:1.6,wipe:1,zoom:[[43.5,1.02,960,540],[48,1.12,960,500]],cap:['THEN WALK HOME|PAST IT.',44,47.8,960,820,[5,10]]},
  {from:48,to:54,clip:'job-tube',on:48,src:3.4,wipe:1,cap:['SORT THE POST.',48.3,51.5,1400,600,[0,9]]},
  {from:54,to:59,clip:'job-air',on:54,src:4.3,cap:['CUT THE WORDS.',54.3,57,560,690,[0,8]]},
  {from:59,to:64,clip:'job-window',on:59,src:2,cap:['REFUSE THE PUBLIC.',59.3,62.5,960,975,[0,11]]},
  {from:64,to:66,clip:'wheel',on:64,src:.62,zoom:[[64,1.25,1200,440],[66,1.32,1230,430]]},
  {from:66,to:68,clip:'wheel',on:66,src:4.6,zoom:[[66,1.12,900,540],[68,1.04,940,540]],cap:['MIND THE NUMBERS.',66.1,67.9,1330,960,[0,9]]},
  {from:68,to:69,clip:'case-course',on:68,src:5.7,tilt:-2,zoom:[[68,1.3,850,490],[69,1.15,845,500]]},
  {from:69,to:70,clip:'case-salt',on:69,src:5.7,tilt:2,zoom:[[69,1.3,850,490],[70,1.15,845,500]]},
  {from:70,to:71,clip:'case-lift',on:70,src:5.7,tilt:-2,zoom:[[70,1.3,850,490],[71,1.15,845,500]]},
  {from:71,to:72.5,clip:'case-seal10',on:71,src:5.7,tilt:2,zoom:[[71,1.3,850,490],[72.5,1.15,845,500]]},
  {from:72.5,to:76,clip:'honours',on:72.5,src:6,wipe:1,cap:['36 PETTY HONOURS.',72.9,75.9,960,900,[0,3,9]]},
  {from:76,to:80,draw:'ends'},
  {from:80,to:88,draw:'card'}
]};
