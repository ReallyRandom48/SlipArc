$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$compiler = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe"
if (!(Test-Path $compiler)) {
    $compiler = Get-ChildItem "$env:ProgramFiles\Microsoft Visual Studio" -Recurse -Filter csc.exe |
        Where-Object FullName -Match 'Roslyn' | Select-Object -First 1 -ExpandProperty FullName
}
if (!$compiler) { throw 'Install Visual Studio C# build tools.' }
& .\build.cmd
if ($LASTEXITCODE) { throw 'Development build failed' }
& .\test.cmd
if ($LASTEXITCODE) { throw 'Tests failed' }

$dest = Join-Path $PSScriptRoot 'Release\Windows'
New-Item -ItemType Directory -Force -Path $dest | Out-Null
$extras = Get-ChildItem -Force -LiteralPath $dest | Where-Object Name -NotIn 'SlipArc.exe','Readme.txt'
if ($extras) { throw "Unexpected release files. Review $dest before packaging." }
$exe = Join-Path $dest 'SlipArc.exe'
$resources = foreach ($name in 'Cannon','EMP-Disruptor','Homing-Burst','Homing-Missile','Mine','Plasma-Bolt','Rocket','Shield','Shockwave','Turbo-Boost') {
    "/resource:Assets\StreamingAssets\Weapons\$name.wav,$name.wav"
}
# Never embed a developer's soundtrack catalog or imported songs.
& $compiler /nologo /target:winexe /platform:x64 /optimize+ /deterministic /langversion:9 /define:SHIPPING /win32icon:Packaging\SlipArc.ico "/out:$exe" `
    "/r:$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\WPF\System.Speech.dll" /r:System.Numerics.dll /r:System.Numerics.Vectors.dll `
    /r:System.Runtime.Serialization.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /recurse:Assets\Scripts\*.cs `
    Windows\GL.cs Windows\Overlay.cs Windows\Player.cs Windows\Sound.cs Windows\ReleaseFiles.cs `
    /resource:Packaging\soundtrack.json,soundtrack.json @resources
if ($LASTEXITCODE) { throw 'Release build failed' }
& .\Packaging\Verify.ps1 -Exe $exe
Copy-Item Packaging\Readme.txt $dest
$zip = Join-Path $PSScriptRoot 'Release\SlipArc-Windows-x64.zip'
Compress-Archive -LiteralPath $exe,(Join-Path $dest 'Readme.txt') -DestinationPath $zip -Force
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    if (($archive.Entries.FullName | Sort-Object) -join ',' -ne 'Readme.txt,SlipArc.exe') { throw 'Unexpected archive contents' }
    foreach ($entry in $archive.Entries) {
        $stream = $entry.Open()
        try {
            if ((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash (Join-Path $dest $entry.Name)).Hash) { throw 'Archive hash mismatch' }
        } finally { $stream.Dispose() }
    }
} finally { $archive.Dispose() }
(Get-FileHash $zip).Hash + '  SlipArc-Windows-x64.zip' | Set-Content "$zip.sha256" -Encoding ascii
Write-Host "Verified $zip"
