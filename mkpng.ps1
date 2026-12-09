Add-Type -AssemblyName System.Drawing
$src=[Drawing.Image]::FromStream((New-Object IO.MemoryStream(,[IO.File]::ReadAllBytes("$PSScriptRoot\icon\huhangul.ico")[22..99999])))
foreach($n in 128,192,256,512){$b=New-Object Drawing.Bitmap $n,$n;$g=[Drawing.Graphics]::FromImage($b);$g.InterpolationMode='HighQualityBicubic';$g.DrawImage($src,0,0,$n,$n);$b.Save("$PSScriptRoot\site\icons\icon-$n.png",[Drawing.Imaging.ImageFormat]::Png)}
Copy-Item "$PSScriptRoot\icon\huhangul.ico" "$PSScriptRoot\site\favicon.ico" -Force
