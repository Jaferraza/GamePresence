Add-Type -AssemblyName System.Drawing
$bitmap=New-Object Drawing.Bitmap 64,64
$g=[Drawing.Graphics]::FromImage($bitmap)
$brush=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(39,43,73))
$g.FillRectangle($brush,4,0,56,64)
$g.FillRectangle($brush,0,4,64,56)
$brush.Color=[Drawing.Color]::FromArgb(255,202,148)
$g.FillEllipse($brush,9,7,38,38)
$brush.Color=[Drawing.Color]::FromArgb(119,113,216)
$g.FillPolygon($brush,[Drawing.Point[]]@(
    [Drawing.Point]::new(4,42),[Drawing.Point]::new(21,25),
    [Drawing.Point]::new(37,41),[Drawing.Point]::new(52,26),
    [Drawing.Point]::new(60,36),[Drawing.Point]::new(60,52),
    [Drawing.Point]::new(4,52)))
$brush.Color=[Drawing.Color]::FromArgb(25,28,53)
$g.FillPolygon($brush,[Drawing.Point[]]@(
    [Drawing.Point]::new(4,36),[Drawing.Point]::new(28,49),
    [Drawing.Point]::new(46,31),[Drawing.Point]::new(60,44),
    [Drawing.Point]::new(60,60),[Drawing.Point]::new(4,60)))
$stream=[IO.MemoryStream]::new()
$bitmap.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
$out=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\..\work\Presence.ico"))
$out.Write([byte[]](0,0,1,0,1,0,64,64,0,0,1,0,32,0))
$out.Write([int]$stream.Length)
$out.Write([int]22)
$out.Write($stream.ToArray())
$out.Dispose()
$stream.Dispose()
$brush.Dispose()
$g.Dispose()
$bitmap.Dispose()
