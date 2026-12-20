# Run with Windows PowerShell 5.1 after Sestavit.cmd.
# Use an isolated temporary directory; never touch the user's real preferences.
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path Bubbl.exe).Path)
$type = $assembly.GetType('Bubbl.Store', $true)
$flags = [Reflection.BindingFlags]'Static,NonPublic'
$read = $type.GetMethod('ReadStartMinimized', $flags)
$save = $type.GetMethod('SaveStartMinimized', $flags)
$dir = Join-Path ([IO.Path]::GetTempPath()) ('Bubbl-startup-test-' + [Guid]::NewGuid().ToString('N'))
$path = Join-Path $dir 'start-minimized.txt'
try {
    if ($read.Invoke($null, @($path))) { throw 'Missing preference must default to false' }
    $save.Invoke($null, @($path, $true))
    if (-not $read.Invoke($null, @($path))) { throw 'Enabled preference was not saved' }
    $save.Invoke($null, @($path, $false))
    if ($read.Invoke($null, @($path))) { throw 'Disabled preference was not saved' }
    $save.Invoke($null, @($path, $true))
    if (-not $read.Invoke($null, @($path))) { throw 'Re-enabled preference was not saved' }
    if (Test-Path ($path + '.tmp')) { throw 'Temporary file was not cleaned up' }
    [IO.File]::WriteAllText($path, 'invalid preference')
    if ($read.Invoke($null, @($path))) { throw 'Invalid preference must default to false' }
} finally {
    if (Test-Path $dir) { Remove-Item $dir -Recurse -Force }
}
Write-Host 'Startup preference checks passed (default, enable, disable, re-enable, invalid value).'
