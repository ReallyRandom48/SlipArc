param([Parameter(Mandatory)][string]$Exe)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms
$assembly = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($Exe))
if ($assembly.GetType('Checks') -or $assembly.GetType('ExportSounds')) { throw 'Development entry points found' }
if ($assembly.GetManifestResourceNames().Count -ne 11) { throw 'Unexpected resource count' }
$root = Join-Path ([IO.Path]::GetTempPath()) ('SlipArc-check-' + [guid]::NewGuid())
$seed = $assembly.GetType('ReleaseFiles').GetMethod('Install')
$player = $null
try {
    $seed.Invoke($null,@($root.psobject.BaseObject))
    $bank = Join-Path $root 'Weapons'
    if ((Get-ChildItem $bank -Filter '*.wav').Count -ne 10) { throw 'Audio extraction failed' }
    foreach ($file in Get-ChildItem $bank -Filter '*.wav') {
        if ((Get-FileHash $file.FullName).Hash -ne (Get-FileHash (Join-Path 'Assets\StreamingAssets\Weapons' $file.Name)).Hash) { throw 'Audio hash mismatch' }
    }
    $custom = Join-Path $root 'StreamingAssets\Music\soundtrack.json'
    [IO.File]::WriteAllText($custom,'{"tracks":[]} ')
    $seed.Invoke($null,@($root.psobject.BaseObject))
    if ([IO.File]::ReadAllText($custom) -ne '{"tracks":[]} ') { throw 'Player edits overwritten' }
    $assembly.GetType('Slip.Disk').GetField('root').SetValue($null,$root.psobject.BaseObject)
    $game = [Activator]::CreateInstance($assembly.GetType('Slip.Game'))
    $type = $assembly.GetType('Player')
    $player = [Activator]::CreateInstance($type,$true)
    $player.ClientSize = [Drawing.Size]::new(1152,648)
    $flags = [Reflection.BindingFlags]'Instance, NonPublic'
    $gl = $assembly.GetType('GL')
    $dc = $gl.GetMethod('Init').Invoke($null,@($player.Handle))
    $type.GetField('dc',$flags).SetValue($player,$dc.psobject.BaseObject)
    $type.GetField('game',$flags).SetValue($player,$game.psobject.BaseObject)
    $render = $type.GetMethod('Render',$flags)
    $game.Frame(.016)
    $render.Invoke($player,$null)
    $game.Setup($false)
    $game.cam.cockpit = $true
    $game.Frame(.016)
    $render.Invoke($player,$null)
    if ($gl.GetMethod('glGetError').Invoke($null,$null) -ne 0) { throw 'Release render failed' }
    Write-Host 'Verified release resources, existing player data, menu and cockpit rendering'
} finally {
    if ($player) { $player.Dispose() }
    if ((Test-Path -LiteralPath $root) -and ([IO.Path]::GetDirectoryName($root) -eq [IO.Path]::GetTempPath().TrimEnd('\')) -and ([IO.Path]::GetFileName($root) -match '^SlipArc-check-[a-f0-9-]{36}$')) {
        Remove-Item -LiteralPath $root -Recurse -Force
    }
}
