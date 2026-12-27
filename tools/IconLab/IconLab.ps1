# IconLab - draws the Department of Order icon in code (original Ministry seal),
# writes PNGs at Windows sizes and a contact sheet for visual review.
# No external images, fonts, packages or AI art. Run from the repository root:
#   powershell -ExecutionPolicy Bypass -File tools/IconLab/IconLab.ps1
param([string]$OutDir = "docs/reviews/D62-icon")
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
if (-not (Test-Path (Join-Path $root "Assets/DepartmentOfOrder"))) { throw "Run IconLab from the repository root" }
$out = Join-Path $root $OutDir
New-Item -ItemType Directory -Force -Path $out | Out-Null

function Color([string]$hex) { return [System.Drawing.ColorTranslator]::FromHtml("#$hex") }
$Ink   = Color '0d0f12'
$Red   = Color 'c4291c'
$Cream = Color 'f6ecd4'
$Gold  = Color 'e8ac57'

function New-RoundedPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = [Math]::Min($r * 2, [Math]::Min($w, $h))
    if ($d -le 0.01) { $p.AddRectangle([System.Drawing.RectangleF]::new($x, $y, $w, $h)); return $p }
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

function New-IconBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap $size, $size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.Clear([System.Drawing.Color]::Transparent)

    # Dark ink tile with a red stamp field: gives a hard edge on both light and dark taskbars.
    $outer = New-RoundedPath 0 0 $size $size (0.16 * $size)
    $g.FillPath((New-Object System.Drawing.SolidBrush $Ink), $outer)
    $inset = [Math]::Max(0.8, 0.055 * $size)
    $inner = New-RoundedPath $inset $inset ($size - 2 * $inset) ($size - 2 * $inset) (0.115 * $size)
    $g.FillPath((New-Object System.Drawing.SolidBrush $Red), $inner)

    # Ministry seal: two cream concentric squares and a solid centre block.
    $S = [float]$size
    function FillSq([float]$a, [float]$b, [System.Drawing.Color]$c) {
        $brush = New-Object System.Drawing.SolidBrush $c
        $g.FillRectangle($brush, [float]($a * $S), [float]($a * $S), [float](($b - $a) * $S), [float](($b - $a) * $S))
        $brush.Dispose()
    }
    FillSq 0.18 0.82 $Cream
    FillSq 0.30 0.70 $Red
    FillSq 0.38 0.62 $Cream
    # A single cream cut mark under the centre block, like the notch of a stamped receipt.
    if ($size -ge 32) {
        $brush = New-Object System.Drawing.SolidBrush $Cream
        $barW = [float](0.16 * $size); $barH = [float]([Math]::Max(0.035 * $size, 1.2))
        $g.FillRectangle($brush, [float](($size - $barW) / 2), [float](0.845 * $size), $barW, $barH)
        $brush.Dispose()
    }

    $g.Dispose()
    $bmp.SetResolution(96, 96)
    return $bmp
}

function Draw-SheetLabel($g, [string]$text, [float]$x, [float]$y, [float]$size, [System.Drawing.Color]$color) {
    $font = New-Object System.Drawing.Font "Segoe UI", $size, ([System.Drawing.FontStyle]::Regular), ([System.Drawing.GraphicsUnit]::Pixel)
    $brush = New-Object System.Drawing.SolidBrush $color
    $g.DrawString($text, $font, $brush, $x, $y)
    $font.Dispose(); $brush.Dispose()
}

function Draw-IconInSheet($g, [System.Drawing.Image]$img, [int]$size, [int]$x, [int]$y) {
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $g.DrawImage($img, $x, $y, $size, $size)
}

$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$icons = @{}
foreach ($s in $sizes) {
    $bmp = New-IconBitmap $s
    $icons[$s] = $bmp
    $path = Join-Path $out ("icon-{0}.png" -f $s)
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
}

# Contact sheet: actual sizes on light and dark taskbars, then enlarged inspections.
$W = 900; $H = 720
$sheet = New-Object System.Drawing.Bitmap $W, $H
$g = [System.Drawing.Graphics]::FromImage($sheet)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.Clear((Color 'd8d5cf'))
$g.FillRectangle((New-Object System.Drawing.SolidBrush (Color 'f2f0ea')), 0, 0, $W, 44)
Draw-SheetLabel $g "D62 icon review - Department of Order (drawn in code, Ministry seal)" 16 12 16 $Ink
Draw-SheetLabel $g "Light taskbar (actual pixels: 16, 32, 48)" 16 52 14 $Ink
$g.FillRectangle((New-Object System.Drawing.SolidBrush (Color 'e9e7e1')), 16, 74, 420, 74)
$lx = 34
foreach ($s in 16, 32, 48) { Draw-IconInSheet $g $icons[$s] $s $lx (74 + 37 - [int]($s / 2)); Draw-SheetLabel $g ("{0}px" -f $s) $lx (156) 11 $Ink; $lx += $s + 46 }
Draw-SheetLabel $g "Dark taskbar (actual pixels: 16, 32, 48)" 470 52 14 $Ink
$g.FillRectangle((New-Object System.Drawing.SolidBrush (Color '1c1c1c')), 470, 74, 414, 74)
$lx = 488
foreach ($s in 16, 32, 48) { Draw-IconInSheet $g $icons[$s] $s $lx (74 + 37 - [int]($s / 2)); Draw-SheetLabel $g ("{0}px" -f $s) $lx (156) 11 $Ink; $lx += $s + 46 }

Draw-SheetLabel $g "Enlarged for inspection (nearest-neighbour 4x-8x, so pixels stay honest)" 16 190 14 $Ink
# Enlarged 16 (8x = 128), 32 (4x = 128), 48 (2x = 96)
$g.FillRectangle((New-Object System.Drawing.SolidBrush (Color 'f7f6f2')), 16, 214, 420, 170)
Draw-IconInSheet $g $icons[16] 128 34 230; Draw-SheetLabel $g "16px x8" 34 362 12 $Ink
Draw-IconInSheet $g $icons[32] 128 180 230; Draw-SheetLabel $g "32px x4" 180 362 12 $Ink
Draw-IconInSheet $g $icons[48] 96 330 246; Draw-SheetLabel $g "48px x2" 330 362 12 $Ink
$g.FillRectangle((New-Object System.Drawing.SolidBrush (Color '1c1c1c')), 470, 214, 414, 170)
Draw-IconInSheet $g $icons[16] 128 488 230; Draw-SheetLabel $g "16px x8 on dark" 488 362 12 (Color 'f2f0ea')
Draw-IconInSheet $g $icons[32] 128 634 230; Draw-SheetLabel $g "32px x4 on dark" 634 362 12 (Color 'f2f0ea')
Draw-IconInSheet $g $icons[48] 96 782 246; Draw-SheetLabel $g "48px x2" 782 362 12 (Color 'f2f0ea')

Draw-SheetLabel $g "256px master (shown at 256)" 16 410 14 $Ink
Draw-IconInSheet $g $icons[256] 256 16 438
Draw-SheetLabel $g "Palette: ink #0d0f12, stamp red #c4291c, cream #f6ecd4. Original shapes only." 296 448 13 $Ink
Draw-SheetLabel $g "No downloaded art, fonts, packages or AI-generated images." 296 472 13 $Ink
Draw-SheetLabel $g "Sizes written: 16, 20, 24, 32, 40, 48, 64, 128, 256." 296 496 13 $Ink
Draw-SheetLabel $g "The mark is the Ministry seal: concentric squares over a red field." 296 520 13 $Ink
$g.Dispose()
$sheet.Save((Join-Path $out 'contact-sheet.png'), [System.Drawing.Imaging.ImageFormat]::Png)
foreach ($b in $icons.Values) { $b.Dispose() }
$sheet.Dispose()

# Multi-resolution Windows ICO: PNG-compressed entries for every size above.
$icoPath = Join-Path $out 'department-of-order.ico'
$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter $fs
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
$payloads = @{}
foreach ($s in $sizes) {
    $bytes = [System.IO.File]::ReadAllBytes((Join-Path $out ("icon-{0}.png" -f $s)))
    $payloads[$s] = $bytes
    $dim = if ($s -eq 256) { [byte]0 } else { [byte]$s }
    $bw.Write($dim); $bw.Write($dim); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$bytes.Length); $bw.Write([uint32]$offset)
    $offset += $bytes.Length
}
foreach ($s in $sizes) { $bw.Write($payloads[$s]) }
$bw.Flush(); $bw.Dispose(); $fs.Dispose()
Get-ChildItem $out -Filter *.png | Select-Object Name, Length | Format-Table -AutoSize
Get-Item $icoPath | Select-Object Name, Length | Format-Table -AutoSize
