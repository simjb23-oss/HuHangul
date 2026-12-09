# 빌드: powershell -File build.ps1  — HuHangul.exe (소스는 UTF-8)
$fw = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /codepage:65001 /target:winexe /optimize+ "/win32icon:$PSScriptRoot\icon\huhangul.ico" "/r:$fw\System.Windows.Forms.dll" "/r:$fw\System.Management.dll" "/out:$PSScriptRoot\HuHangul.exe" "$PSScriptRoot\src\HuHangul.cs"
