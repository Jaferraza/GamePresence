Add-Type -AssemblyName System.Drawing
$bitmap=New-Object Drawing.Bitmap 64,64
$g=[Drawing.Graphics]::FromImage($bitmap)
$g.SmoothingMode='AntiAlias'
$brush=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(101,101,246))
$g.FillEllipse($brush,0,0,63,63)
$pen=New-Object Drawing.Pen ([Drawing.Color]::White),4
$pen.LineJoin="Round"
$points=[Drawing.Point[]]@(
  [Drawing.Point]::new(11,32),[Drawing.Point]::new(21,32),
  [Drawing.Point]::new(27,17),[Drawing.Point]::new(36,47),
  [Drawing.Point]::new(42,32),[Drawing.Point]::new(53,32)
)
$g.DrawLines($pen,$points)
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
$pen.Dispose()
$g.Dispose()
$bitmap.Dispose()
