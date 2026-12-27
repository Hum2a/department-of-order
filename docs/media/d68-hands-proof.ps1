# D68 source projection contact sheet. Run after VEYR_D68_PROOF=1 dotnet run --project Validation/Verify.csproj.
# Draws only the authored quads from the runtime hand planner; not an engine screenshot.
param([string]$Source="Builds/D68/hands-proof.json",[string]$Output="Builds/D68/d68-hands-proof.png")
Add-Type -AssemblyName System.Drawing
$rows=Get-Content -LiteralPath $Source -Raw | ConvertFrom-Json
$groups=$rows | Group-Object action
$img=[Drawing.Bitmap]::new(1260,1600)
$g=[Drawing.Graphics]::FromImage($img);$g.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear([Drawing.Color]::FromArgb(255,15,24,29))
$font=[Drawing.Font]::new("Arial",11,[Drawing.FontStyle]::Bold)
$small=[Drawing.Font]::new("Arial",9);$white=[Drawing.Brushes]::Wheat
$g.DrawString("DEPARTMENT OF ORDER  /  D68 PLAYER EYE  •  SOFTWARE SOURCE PROJECTION",([Drawing.Font]::new("Arial",16,[Drawing.FontStyle]::Bold)),$white,18,10)
function Tile($row,[float]$x,[float]$y,[float]$w,[float]$h,[bool]$world){
  $g.FillRectangle([Drawing.Brushes]::DarkSlateGray,$x,$y,$w,$h)
  # A 1280x720 reference screen for page proof; a cropped, magnified right viewport for other tiles.
  $left=if($world){900}else{0};$top=if($world){310}else{0}
  $vw=if($world){380}else{1280};$vh=if($world){332}else{720}
  $sx=$sy=[math]::Min($w/$vw,$h/$vh);$x+=($w-$vw*$sx)/2;$y+=($h-$vh*$sy)/2
  foreach($face in $row.faces){
    $c=[uint32]$face.colour
    $colour=[Drawing.Color]::FromArgb([int]($c -band 255),[int](($c -shr 24) -band 255),[int](($c -shr 16) -band 255),[int](($c -shr 8) -band 255))
    $brush=[Drawing.SolidBrush]::new($colour)
    $points=[Drawing.PointF[]]::new(4)
    for($i=0;$i -lt 4;$i++){$points[$i]=[Drawing.PointF]::new($x+($face.points[$i*2]-$left)*$sx,$y+($face.points[$i*2+1]-$top)*$sy)}
    $g.FillPolygon($brush,$points);$brush.Dispose()
  }
  if(!$world){
    # protected page and prompt bounds; draw over art exactly as overlay pages do.
    $paper=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(255,30,36,40))
    $g.FillRectangle($paper,$x+107*$sx,$y+20*$sy,1066*$sx,668*$sy)
    $paper.Dispose()
    $g.DrawString("PAPER / TEXT SAFE REGION",$small,$white,$x+144*$sx,$y+45*$sy)
  }
}
$g.DrawString("WORLD VIEW: approach / contact / release  (right margin enlarged; clerk cuff)",$font,$white,18,46)
$index=0
foreach($group in $groups){
  $set=@($group.Group | Where-Object { $_.rank -eq 0 -and !$_.ink -and !$_.page })
  if($set.Count -eq 0){continue}
  $x=16+($index%2)*622;$y=80+[math]::Floor($index/2)*283
  $g.DrawString($group.Name.ToUpperInvariant(),$font,$white,$x,$y)
  for($i=0;$i -lt [math]::Min(3,$set.Count);$i++){
    Tile $set[$i] ($x+$i*202) ($y+25) 196 230 $true
  }
  $index++
}
$g.DrawString("RANK / frayed inked Clerk, pressed Commissioner, decorated Director",$font,$white,18,1218)
$set=@($rows | Where-Object {$_.action -eq "Stamp" -and $_.time -eq 0.49})
for($i=0;$i -lt $set.Count;$i++){Tile $set[$i] (16+$i*196) 1245 188 164 $true}
$g.DrawString("FULL FRAME  /  screen-space page margin",$font,$white,620,1218)
$set=@($rows | Where-Object {$_.page})
for($i=0;$i -lt $set.Count;$i++){
  Tile $set[$i] (620+($i%2)*312) (1245+[math]::Floor($i/2)*170) 300 164 $false
}
$g.Dispose()
$img.Save((Join-Path (Get-Location) $Output),[Drawing.Imaging.ImageFormat]::Png)
$img.Dispose()
# A second view at native 720p over two existing, explicitly historical capture backgrounds.
$sheet=[Drawing.Bitmap]::new(1280,1440)
$cg=[Drawing.Graphics]::FromImage($sheet);$cg.SmoothingMode=[Drawing.Drawing2D.SmoothingMode]::AntiAlias
function Composite($row,[string]$jpg,[int]$y,[string]$label){
  $bg=[Drawing.Image]::FromFile((Join-Path (Get-Location) $jpg))
  $cg.DrawImage($bg,0,$y,1280,720);$bg.Dispose()
  foreach($face in $row.faces){
    $c=[uint32]$face.colour
    $brush=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb([int]($c -band 255),[int](($c -shr 24) -band 255),[int](($c -shr 16) -band 255),[int](($c -shr 8) -band 255)))
    $points=[Drawing.PointF[]]::new(4)
    for($i=0;$i -lt 4;$i++){$points[$i]=[Drawing.PointF]::new($face.points[$i*2],$y+$face.points[$i*2+1])}
    $cg.FillPolygon($brush,$points);$brush.Dispose()
  }
  $cg.FillRectangle([Drawing.Brushes]::Black,0,$y+1,735,29)
  $cg.DrawString("D68 SOURCE STUDY / old background, not in-game capture / "+$label,$font,$white,12,$y+7)
}
$door=$rows | Where-Object {$_.action -eq "Door" -and $_.time -eq .45 -and !$_.page} | Select-Object -First 1
$stamp=$rows | Where-Object {$_.action -eq "Stamp" -and $_.page} | Select-Object -First 1
Composite $door "docs/media/ministry-exterior.jpg" 0 "door"
Composite $stamp "docs/media/desk-decision.jpg" 720 "stamp"
$cg.Dispose()
$screen=[IO.Path]::Combine([IO.Path]::GetDirectoryName($Output),"d68-hands-720p.png")
$sheet.Save((Join-Path (Get-Location) $screen),[Drawing.Imaging.ImageFormat]::Png)
$sheet.Dispose();$font.Dispose();$small.Dispose()

