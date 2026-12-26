# Original Author: Qiye-Theideamaker
# Original Repository: https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig
# License: Personal Non-Commercial Use Only with Attribution & Share-Alike (see LICENSE)
param(
    [Parameter(Mandatory=$true)][string]$StockUpdaterExe,
    [string]$OutDir = ".\out"
)
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw ".NET Framework 4.x csc.exe not found" }
& $csc /nologo /optimize+ /out:PatchBuilderV7.exe $(Join-Path $PSScriptRoot 'PatchBuilderV7.cs') /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
New-Item -ItemType Directory -Force -Path "$OutDir" | Out-Null
.\PatchBuilderV7.exe "$StockUpdaterExe" "$OutDir"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
