# Lays pictures out in a labelled grid. Each line of -List: picture path, caption, and optionally the part to keep as x y w h from 0 to 1.
param([Parameter(Mandatory)][string]$List,[Parameter(Mandatory)][string]$Out,[string]$Title='',[int]$Columns=7,[int]$Width=240,[int]$Height=0,[int]$Text=15,[long]$Quality=88)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$rows=@(Get-Content -LiteralPath $List -Encoding UTF8 | Where-Object { $_.Trim() } | ForEach-Object { ,($_ -split "`t") })
function Part($image,$row){ if($row.Count -gt 2 -and $row[2]){ $n=$row[2] -split ' ' | ForEach-Object { [double]::Parse($_,[Globalization.CultureInfo]::InvariantCulture) }
    New-Object Drawing.RectangleF ([single]($n[0]*$image.Width)),([single]($n[1]*$image.Height)),([single]($n[2]*$image.Width)),([single]($n[3]*$image.Height)) } else { New-Object Drawing.RectangleF 0,0,$image.Width,$image.Height } }
$first=[Drawing.Image]::FromFile((Resolve-Path -LiteralPath $rows[0][0])); $r=Part $first $rows[0]
$tall=if($Height){$Height}else{[int]($Width*$r.Height/$r.Width)}; $first.Dispose()
$gap=8; $band=[int]($Text*1.9); $top=if($Title){[int]($Text*3)}else{$gap}
$lines=[math]::Ceiling($rows.Count/$Columns)
$sheet=New-Object Drawing.Bitmap ($Columns*($Width+$gap)+$gap),($top+$lines*($tall+$band+$gap))
$g=[Drawing.Graphics]::FromImage($sheet); $g.Clear([Drawing.Color]::FromArgb(24,26,29)); $g.InterpolationMode='HighQualityBicubic'; $g.TextRenderingHint='AntiAliasGridFit'
$font=New-Object Drawing.Font 'Segoe UI',$Text,([Drawing.FontStyle]::Bold),([Drawing.GraphicsUnit]::Pixel); $big=New-Object Drawing.Font 'Segoe UI',([int]($Text*1.5)),([Drawing.FontStyle]::Bold),([Drawing.GraphicsUnit]::Pixel)
$cream=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(238,226,200)); $none=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(40,43,48))
$fit=New-Object Drawing.StringFormat; $fit.Trimming='EllipsisCharacter'; $fit.FormatFlags='NoWrap'
if($Title){ $g.DrawString($Title,$big,$cream,$gap,[int]($Text*.6)) }
for($i=0;$i -lt $rows.Count;$i++){
    $x=$gap+($i%$Columns)*($Width+$gap); $y=$top+[math]::Floor($i/$Columns)*($tall+$band+$gap)
    if($rows[$i][0] -eq '-'){ continue }
    $picture=[Drawing.Image]::FromFile((Resolve-Path -LiteralPath $rows[$i][0])); $r=Part $picture $rows[$i]
    $k=[math]::Min($Width/$r.Width,$tall/$r.Height); $w=$r.Width*$k; $h=$r.Height*$k
    $g.FillRectangle($none,$x,$y,$Width,$tall)
    $g.DrawImage($picture,(New-Object Drawing.RectangleF ([single]($x+($Width-$w)/2)),([single]($y+($tall-$h)/2)),([single]$w),([single]$h)),$r,[Drawing.GraphicsUnit]::Pixel); $picture.Dispose()
    $g.DrawString($rows[$i][1],$font,$cream,(New-Object Drawing.RectangleF $x,($y+$tall+3),$Width,$band),$fit)
}
$to=[IO.Path]::GetFullPath((Join-Path (Get-Location) $Out)); [void][IO.Directory]::CreateDirectory((Split-Path $to))
if($to -match '\.jpg$'){ $codec=[Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object MimeType -eq 'image/jpeg'; $p=New-Object Drawing.Imaging.EncoderParameters 1; $p.Param[0]=New-Object Drawing.Imaging.EncoderParameter ([Drawing.Imaging.Encoder]::Quality),$Quality; $sheet.Save($to,$codec,$p) } else { $sheet.Save($to) }
$g.Dispose(); "$Out $($rows.Count) pictures, $($sheet.Width) x $($sheet.Height)"; $sheet.Dispose()
