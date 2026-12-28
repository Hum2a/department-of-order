# D54 | Two-dimensional cut-paper studies. No geometry, prefab, textures, AI generation or external assets.
# Run from repo root with the installed PowerShell/System.Drawing.
param([string]$Output='docs/media')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$Output=(Resolve-Path $Output).Path
$paper='#EFE6CE';$ink='#172026';$red='#A32E25';$muted='#625F55'
function InkBrush([string]$c){[Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($c))}
function ColorOf([string]$c){if($script:black){'#000000'}else{$c}}
function DrawPoly([string]$c,[float[]]$coords){
 $points=[Drawing.PointF[]]::new($coords.Length/2)
 for($i=0;$i -lt $points.Length;$i++){$points[$i]=[Drawing.PointF]::new($coords[$i*2],$coords[$i*2+1])}
 $brush=InkBrush (ColorOf $c);try{$g.FillPolygon($brush,$points)}finally{$brush.Dispose()}
}
function DrawOval([string]$c,[float]$x,[float]$y,[float]$w,[float]$h){$brush=InkBrush (ColorOf $c);try{$g.FillEllipse($brush,$x,$y,$w,$h)}finally{$brush.Dispose()}}
function DrawRect([string]$c,[float]$x,[float]$y,[float]$w,[float]$h){$brush=InkBrush $c;try{$g.FillRectangle($brush,$x,$y,$w,$h)}finally{$brush.Dispose()}}
function DrawLine([string]$c,[float]$x,[float]$y,[float]$x2,[float]$y2,[float]$w=2){
 $p=[Drawing.Pen]::new([Drawing.ColorTranslator]::FromHtml((ColorOf $c)),$w);$p.StartCap=$p.EndCap=[Drawing.Drawing2D.LineCap]::Round
 try{$g.DrawLine($p,$x,$y,$x2,$y2)}finally{$p.Dispose()}
}
function DrawLabel([string]$s,[float]$x,[float]$y,[float]$size=20,[string]$c=$ink,[bool]$bold=$false){
 $font=[Drawing.Font]::new('Arial',$size,$(if($bold){[Drawing.FontStyle]::Bold}else{[Drawing.FontStyle]::Regular}),[Drawing.GraphicsUnit]::Pixel);$brush=InkBrush $c
 try{$g.DrawString($s,$font,$brush,$x,$y)}finally{$font.Dispose();$brush.Dispose()}
}
function Canvas([int]$w,[int]$h){
 $script:img=[Drawing.Bitmap]::new($w,$h);$script:g=[Drawing.Graphics]::FromImage($img)
 $g.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
 $g.TextRenderingHint=[Drawing.Text.TextRenderingHint]::AntiAliasGridFit
 $g.Clear([Drawing.ColorTranslator]::FromHtml($paper))
}
function Save([string]$name){$img.Save((Join-Path $Output $name),[Drawing.Imaging.ImageFormat]::Png);$g.Dispose();$img.Dispose()}
function Header($title,$subtitle){
 DrawRect $ink 0 0 1800 109;DrawLabel $title 48 20 47 $paper $true;DrawLabel $subtitle 50 76 20 $paper
 DrawRect $red 1605 20 150 68;DrawLabel 'D54' 1633 31 42 $paper $true
}
function Person([string]$type,[string]$option,[int]$v,[float]$x,[float]$y,[float]$scale,[bool]$sil){
 # All bodies drawn in flat 100 x 160 coordinates, baseline y=158; every size/prop is intentional.
 $state=$g.Save();$g.TranslateTransform($x,$y);$g.ScaleTransform($scale,$scale)
 $script:black=$sil
 $coat=@('#576E74','#746E58','#596A59','#6A6B70')[$v]
 $dark=@('#35474B','#464336','#354039','#413D45')[$v]
 $light=@('#849397','#938970','#798778','#8D898B')[$v]
 $skin=@('#C49A75','#9C7051','#D3B28A','#B78D6C')[$v]
 $shoe='#2C3537';$card='#D9CDA7';$bag='#827255'
 # Four posture/proportion swaps per type; heads and shoulder heights modest, no hero shape.
 $dx=@(0,4,-3,2)[$v];$wide=@(0,8,-5,2)[$v];$height=@(0,7,-6,2)[$v]
 $isPort=$type -eq 'Porter';$isCond=$type -eq 'Conductor';$isRead=$type -eq 'Reader'
 $armTop=44+$height
 # Legs set close to pavement, one knee turned out modestly; no match to Quen's raised heel.
 DrawPoly $dark @(33,98,63,98,63,112,33,112)
 DrawPoly $dark @(33,105,47,105,47,143,42,154,30,154,34,145)
 DrawPoly $dark @(49,105,63,105,65,142,65,153,52,153,51,143)
 DrawPoly $shoe @(30,150,43,150,45,157,23,157,24,154)
 DrawPoly $shoe @(52,150,65,150,70,157,50,157)
 # Coat shapes deliberately quieter than the exceptional main cast.
 if($isPort){
  if($option -eq 'B'){DrawPoly $coat @(28,42,66,42,77,103,22,108,17,84)}
  elseif($option -eq 'C'){DrawPoly $coat @(35,42,61,41,69,83,64,118,32,118,24,83)}
  else{DrawPoly $coat @((29-$wide),44,(62+$wide),43,68,68,69,103,62,116,32,115,27,87)}
 }elseif($isCond){
  if($option -eq 'A'){DrawPoly $coat @(31,42,62,43,56,68,67,135,31,136,25,86)}
  elseif($option -eq 'C'){DrawPoly $coat @(27,44,70,44,68,101,52,120,48,102,28,120,25,89)}
  else{DrawPoly $coat @((31-$wide),43,(65+$wide),45,65,79,67,101,32,103,26,80)}
 }else{
  if($option -eq 'B'){DrawPoly $coat @(27,39,66,38,79,106,63,123,28,119,18,98)}
  elseif($option -eq 'C'){DrawPoly $coat @(38,39,62,39,64,70,72,119,28,119,22,86)}
  else{DrawPoly $coat @((30-$wide),45,(66+$wide),45,70,91,63,113,32,113,26,78)}
 }
 if(!$sil){
  DrawPoly $dark @(42,43,54,44,51,65,43,59)
  DrawLine $light 31 108 62 108 1.5
  DrawLine $dark 49 65 49 103 1.4
  foreach($j in 72,83,94){DrawOval $dark 50 $j 2.5 2.5}
  DrawPoly $light @(33,78,43,78,43,88,34,89)
 }
 # Forward-sheltered head with different cap or hair; modest rather than grotesque.
 DrawPoly $skin @((40+$dx),(35+$height),(54+$dx),(35+$height),54,47,40,47)
 DrawOval $skin (35+$dx) (16+$height) 25 29
 DrawPoly $skin @((52+$dx),(26+$height),(63+$dx),(31+$height),(60+$dx),(35+$height),(54+$dx),(35+$height))
 if(!$sil){
  DrawOval $dark (53+$dx) (27+$height) 2.5 1.8
  DrawLine $dark (50+$dx) (39+$height) (57+$dx) (39+$height) 1
 }
 switch($v){
  0 {DrawPoly $dark @((32+$dx),(25+$height),(33+$dx),(16+$height),(42+$dx),(11+$height),(57+$dx),(14+$height),(61+$dx),(23+$height),(66+$dx),(25+$height))}
  1 {DrawOval $dark (33+$dx) (12+$height) 30 15;DrawPoly $dark @((30+$dx),(24+$height),(65+$dx),(24+$height),(65+$dx),(27+$height),(31+$dx),(28+$height))}
  2 {DrawPoly $dark @((36+$dx),(20+$height),(38+$dx),(12+$height),(50+$dx),(9+$height),(60+$dx),(15+$height),(64+$dx),(23+$height))}
  3 {DrawPoly $dark @((30+$dx),(25+$height),(35+$dx),(13+$height),(48+$dx),(8+$height),(59+$dx),(13+$height),(63+$dx),(24+$height),(69+$dx),(26+$height))}
 }
 # Unassuming free arm with one intentional everyday action; arms join under the shoulder.
 if($isPort){
  DrawPoly $coat @(29,48,22,51,17,80,18,91,28,93,36,67,38,49)
  DrawOval $skin 19 87 10 12
  DrawPoly $coat @(62,47,70,51,79,71,72,79,59,68,54,54)
  DrawOval $skin 70 70 10 11
  if($option -eq 'A'){
   # Low folded canopy: the pole is kept short by the canopy-height rule.
   DrawPoly $dark @(8,15,23,6,39,4,58,7,78,21,85,40,66,37,48,37,29,41,9,38)
   if(!$sil){DrawLine $light 23 15 29 39 1;DrawLine $light 49 6 48 37 1;DrawLine $light 66 17 66 37 1}
   DrawLine $shoe 74 38 74 82 3
   if(!$sil){DrawPoly $card @(68,43,80,44,80,53,69,53);DrawLine $red 70 47 77 48 1}
   switch($v){
    0 {DrawPoly $bag @(10,93,32,92,36,116,11,119,6,104);DrawLine $dark 13 93 17 83 2;DrawLine $dark 26 92 25 84 2}
    1 {DrawLine $bag 61 48 31 102 6;DrawPoly $bag @(4,85,41,84,43,110,4,113);if(!$sil){DrawLine $dark 5 95 42 94 1.4}}
    2 {DrawPoly $bag @(13,90,31,92,33,122,10,120,7,97);DrawLine $dark 15 92 19 87 2;if(!$sil){DrawPoly $card @(12,100,24,100,24,109,12,110)}}
    3 {DrawPoly $bag @(5,99,35,97,39,116,9,117);DrawLine $dark 15 98 15 91 2;DrawLine $dark 25 98 25 91 2;if(!$sil){DrawLine $dark 6 109 37 107 1.7}}
   }
  }elseif($option -eq 'B'){
   DrawPoly $bag @(8,58,29,55,36,84,29,103,8,105)
   DrawPoly $bag @(70,72,95,70,99,107,72,108)
   if(!$sil){DrawLine $card 81 72 81 105 3;DrawLine $card 71 90 96 88 3}
  }else{
   DrawLine $dark 78 80 92 110 3;DrawLine $dark 92 110 69 139 3
   DrawPoly $bag @(72,113,98,114,91,144,66,142);DrawOval $shoe 63 140 10 10;DrawOval $shoe 85 141 9 9
  }
 }elseif($isCond){
  DrawPoly $coat @(29,47,23,51,18,73,24,83,41,67,40,55);DrawOval $skin 36 62 11 10
  if($option -eq 'C'){
   DrawPoly $coat @(61,46,70,52,85,82,77,87,65,69,54,55)
   DrawPoly $card @(78,53,98,49,100,94,79,96);DrawOval $skin 76 78 10 9
  }else{
   DrawPoly $coat @(63,48,71,52,74,74,60,84,53,77,64,67,56,53)
   DrawOval $skin 53 76 10 9
   DrawPoly $card @(39,62,56,60,62,79,45,81)
   if(!$sil){DrawLine $red 43 66 53 65 1.5;DrawLine $dark 44 72 55 71 1;DrawLine $dark 46 76 55 75 1}
  }
  if($option -eq 'A'){DrawPoly $bag @(12,85,30,84,33,106,13,108)}
  else{
   DrawLine $bag 62 47 30 99 $(if($v -eq 3){5}else{3})
   switch($v){
    0{DrawPoly $bag @(20,85,42,85,44,107,20,109)}
    1{DrawPoly $bag @(12,88,42,85,43,105,12,108)}
    2{DrawPoly $bag @(23,91,37,91,38,103,23,103)}
    3{DrawPoly $bag @(18,85,35,85,43,103,40,113,18,112)}
   }
   if(!$sil){DrawLine $dark 21 96 39 95 1;DrawOval $card 30 95 5 4}
  }
 }else{
  DrawPoly $coat @(31,49,24,54,21,75,31,83,43,67,41,56)
  DrawPoly $coat @(65,49,73,55,74,72,64,82,54,72,57,55)
  if(!($option -eq 'A' -and $v -eq 0)){DrawOval $skin 37 64 10 11;DrawOval $skin 57 68 10 11}
  if($option -eq 'A'){
   if($v -eq 0){
    # Form 12 held up to cover a yawn; one bent elbow breaks the outer shape.
    DrawPoly $coat @(28,48,23,53,21,65,29,70,43,53,48,48,43,43,33,53)
    DrawOval $skin 42 46 9 9
    DrawPoly $card @(40,39,59,41,66,65,44,65);DrawOval $skin 39 49 8 9;DrawOval $skin 59 60 9 10
   }else{DrawPoly $card @(29,60,47,64,70,58,72,86,49,91,31,86)}
   if(!$sil){DrawLine $dark 48 65 49 88 1.1;if($v -eq 0){DrawLine $red 45 45 57 46 1.5}else{DrawLine $red 37 67 45 69 1.5};DrawLine $dark 52 69 61 66 1.4;DrawLine $dark 36 76 46 77 1;DrawLine $dark 52 76 61 73 1}
  }elseif($option -eq 'B'){
   DrawPoly $dark @(31,39,45,45,66,38,71,52,60,69,36,62)
   DrawPoly $card @(14,60,32,57,37,95,18,96)
  }else{
   DrawPoly $card @(58,65,78,59,78,99,60,105)
   if(!$sil){DrawLine $dark 63 72 74 68 1.2}
  }
  if($v%2 -eq 1){DrawLine $bag 30 51 62 102 3;DrawPoly $bag @(57,94,76,96,73,116,57,114)}
 }
 # Swapped details in coloured twelve-person drawing. They preserve the outer family shape.
 if(!$sil){
  switch($v){
   1{DrawPoly $light @(27,44,65,44,62,52,31,54)}
   2{DrawPoly $card @(26,92,38,94,37,102,25,101);DrawLine $red 28 96 35 97 1}
   3{DrawPoly $light @(42,44,50,46,56,57,48,61,37,49);DrawLine $dark 31 110 64 110 1.2}
  }
 }
 $script:black=$false;$g.Restore($state)
}
$script:black=$false
Canvas 1800 1290
Header 'THE PEOPLE WHO WAIT' 'COSTUME OFFICE  /  SILHOUETTE TRIALS  /  ORIGINAL TWO-DIMENSIONAL CUTS'
DrawLabel '01   THE CAST SETS THE CEILING' 48 129 29 $ink $true
DrawLabel 'Existing nine: reference silhouettes, previous source studies. Crowd thumbnails below use the same 60px height.' 50 167 20 $muted
$old=[Drawing.Image]::FromFile((Resolve-Path 'docs/media/d54-ensemble-nine-cuts.png'));try{$g.DrawImageUnscaled($old,50,200)}finally{$old.Dispose()}
DrawRect $ink 50 362 1700 2
$rows=@(
 @{type='Porter';pick='A';labels=@('A   LOW CANOPY','B   PARCEL WALL','C   HANDCART');desc=@('A modest shelter, bag low.','Too broad beside Sable.','Wheels read as a hero prop.');why='Choose A: a low, horizontal umbrella; the body beneath stays ordinary.'},
 @{type='Conductor';pick='B';labels=@('A   RAIN COLUMN','B   PERMIT CHECK','C   SPLIT COAT');desc=@('Too close to an office uniform.','A small folded permit, flat bag.','Tail competes with Quen.');why='Choose B: compact beltline and small card, no dramatic coat tails.'},
 @{type='Reader';pick='A';labels=@('A   HALF-OPEN FORM','B   HIGH WRAP','C   TUCKED PAPER');desc=@('Open form held against coat.','Fold competes with Veil.','Stooped profile competes with Malk.');why='Choose A: quiet rectangular opening at chest, never a giant newspaper.'}
)
for($j=0;$j -lt 3;$j++){
 $r=$rows[$j];$by=379+$j*292
 DrawLabel $r.type.ToUpper() 52 ($by+22) 32 $ink $true
 DrawLabel $r.why 52 ($by+222) 22 $muted
 for($i=0;$i -lt 3;$i++){
  $opt=@('A','B','C')[$i];$bx=335+$i*470
  if($opt -eq $r.pick){DrawRect $red ($bx-8) ($by+14) 435 6}
  Person $r.type $opt 0 ($bx+7) ($by+29) 1.05 $true
  Person $r.type $opt 0 ($bx+157) ($by+99) $(if($r.type -eq 'Porter' -and $opt -eq 'A'){60/153}else{60/146}) $true
  DrawLabel $r.labels[$i] ($bx+217) ($by+50) 22 $ink $true
  DrawLabel $r.desc[$i] ($bx+217) ($by+82) 17 $muted
  if($opt -eq $r.pick){DrawLabel 'SELECT' ($bx+217) ($by+124) 18 $red $true}
 }
 DrawRect $ink 50 ($by+280) 1700 1
}
Save 'd54-crowd-cuts.png'
Canvas 1800 1490
Header 'TWELVE PEOPLE, THREE CUTS' 'WARD VARIATIONS  /  NO MODEL OR PREFAB WORK  /  PALETTE FROM THE STREET'
DrawLabel 'Repeat the families, not the individuals.' 50 129 31 $ink $true
DrawLabel 'Four swaps per selected cut. Modest stride, muted clothes, quiet hands. Every joke is about a Ministry rule.' 50 168 20 $muted
$jobs=@(
 @{type='Porter';opt='A';title=@('P1  FLAT CAP / SMALL TOTE','P2  ROUND CAP / CROSSBODY','P3  KNIT CAP / TAGGED SACK','P4  SOFT BRIM / BRIEFCASE');rule=@('Rain cover must be below the sign.','The umbrella tag must face the road.','The sack label expires at noon.','Shelter permitted only while walking.');notes=@('Shorter coat; straight shoulders','Wide coat; crossbody bag; collar','Narrow torso; labelled sack','Soft cap; scarf; briefcase')},
 @{type='Conductor';opt='B';title=@('C1  FLAT CAP / SATCHEL','C2  ROUND CAP / SHORT COAT','C3  KNIT CAP / PERMIT POCKET','C4  SOFT BRIM / SCARF');rule=@('Checks a valid permit again.','The stamp must be on the left.','Permit expires at each platform.','One queue needs two permits.');notes=@('Slim satchel; standard body','Broad collar; shorter body','Narrow frame; folded pocket','Tilted brim; gathered neck')},
 @{type='Reader';opt='A';title=@('R1  FLAT CAP / OPEN FORM','R2  ROUND CAP / BOOK BAG','R3  KNIT CAP / LABEL PATCH','R4  SOFT BRIM / NECK WRAP');rule=@('A yawn requires Form 12.','Each page must be read at a stop.','Read the correction before the news.','An unread form cannot be folded.');notes=@('Small cap; mid coat; open form','Round cap; shoulder bag','Narrow coat; pocket label','Soft brim; scarf; bag')})
for($j=0;$j -lt 3;$j++){
 $r=$jobs[$j];$by=214+406*$j
 DrawRect $ink 52 $by 1696 2
 DrawLabel ($r.type.ToUpper()+'     /     FOUR VARIATIONS') 53 ($by+11) 23 $ink $true
 for($i=0;$i -lt 4;$i++){
  $bx=58+$i*426
  # Flat illustrations at consistent near-game scale, with subtle height differences.
  $scale=@(1.44,1.31,1.54,1.40)[$i]
  Person $r.type $r.opt $i ($bx+110) ($by+47+(1.54-$scale)*157) $scale $false
  DrawLabel $r.title[$i] ($bx+4) ($by+305) 17 $ink $true
  DrawLabel $r.notes[$i] ($bx+4) ($by+331) 16 $muted
  DrawLabel $r.rule[$i] ($bx+4) ($by+355) 17 $red
 }
}
Save 'd54-crowd-twelve.png'