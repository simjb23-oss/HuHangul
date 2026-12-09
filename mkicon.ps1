Add-Type -AssemblyName System.Drawing
$b=New-Object Drawing.Bitmap 256,256; $g=[Drawing.Graphics]::FromImage($b); $g.SmoothingMode='AntiAlias'; $g.TextRenderingHint='AntiAlias'
$br=New-Object Drawing.Drawing2D.LinearGradientBrush((New-Object Drawing.Point 0,0),(New-Object Drawing.Point 256,256),[Drawing.Color]::FromArgb(38,99,235),[Drawing.Color]::FromArgb(20,60,160))
$p=New-Object Drawing.Drawing2D.GraphicsPath; $r=48; $p.AddArc(0,0,$r*2,$r*2,180,90);$p.AddArc(256-$r*2,0,$r*2,$r*2,270,90);$p.AddArc(256-$r*2,256-$r*2,$r*2,$r*2,0,90);$p.AddArc(0,256-$r*2,$r*2,$r*2,90,90);$p.CloseFigure()
$g.FillPath($br,$p)
$f=New-Object Drawing.Font('Malgun Gothic',140,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel)
$sf=New-Object Drawing.StringFormat; $sf.Alignment='Center'; $sf.LineAlignment='Center'
$g.DrawString([string][char]0xD55C,$f,[Drawing.Brushes]::White,(New-Object Drawing.RectangleF 0,8,256,256),$sf)
$ms=New-Object IO.MemoryStream; $b.Save($ms,[Drawing.Imaging.ImageFormat]::Png); $png=$ms.ToArray()
$o=New-Object IO.MemoryStream; $w=New-Object IO.BinaryWriter $o
$w.Write([uint16]0);$w.Write([uint16]1);$w.Write([uint16]1);$w.Write([byte]0);$w.Write([byte]0);$w.Write([byte]0);$w.Write([byte]0);$w.Write([uint16]1);$w.Write([uint16]32);$w.Write([uint32]$png.Length);$w.Write([uint32]22);$w.Write($png)
[IO.File]::WriteAllBytes("$PSScriptRoot\icon\huhangul.ico",$o.ToArray())
