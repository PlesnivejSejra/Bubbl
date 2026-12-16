# Run with Windows PowerShell 5.1 after Sestavit.cmd.
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$cs = Get-Content lang/cs.json -Raw -Encoding UTF8 | ConvertFrom-Json
$en = Get-Content lang/en.json -Raw -Encoding UTF8 | ConvertFrom-Json
$keys = @($cs.PSObject.Properties.Name | Sort-Object)
$englishKeys = @($en.PSObject.Properties.Name | Sort-Object)
if (Compare-Object $keys $englishKeys) { throw 'Translation key mismatch' }
$code = Get-Content Bubbl.cs -Raw -Encoding UTF8
$used = @([regex]::Matches($code, 'L\.T\("([^"]+)"\)') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique)
if (Compare-Object $keys $used) { throw 'Translation keys do not match call sites' }
foreach ($key in $keys) {
    if ([string]::IsNullOrWhiteSpace($cs.$key) -or [string]::IsNullOrWhiteSpace($en.$key)) { throw "Empty translation: $key" }
}
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path Bubbl.exe).Path)
foreach ($lang in @('cs','en')) {
    $stream = $assembly.GetManifestResourceStream("Bubbl.lang.$lang.json")
    if ($null -eq $stream) { throw "Missing embedded resource: $lang" }
    $reader = New-Object System.IO.StreamReader($stream, [Text.Encoding]::UTF8)
    try { $embedded = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    $expected = if ($lang -eq 'cs') { $cs } else { $en }
    if (Compare-Object @($embedded.PSObject.Properties.Name | Sort-Object) $keys) { throw "Embedded key mismatch: $lang" }
    foreach ($key in $keys) {
        if ($embedded.$key -cne $expected.$key) { throw "Embedded translation mismatch: $lang/$key" }
    }
}
$type = $assembly.GetType('Bubbl.L', $true)
$flags = [Reflection.BindingFlags]'Static,NonPublic'
$resolve = $type.GetMethod('Resolve', $flags)
$thread = [Threading.Thread]::CurrentThread
$old = $thread.CurrentUICulture
try {
    foreach ($case in @(@('cs-CZ','cs'),@('en-US','en'),@('de-DE','en'))) {
        $thread.CurrentUICulture = [Globalization.CultureInfo]::GetCultureInfo($case[0])
        if ($resolve.Invoke($null,@('auto')) -ne $case[1]) { throw "Auto detection failed: $($case[0])" }
        foreach ($lang in @('cs','en')) {
            if ($resolve.Invoke($null,@($lang)) -ne $lang) { throw "Explicit language failed: $lang" }
        }
    }
} finally { $thread.CurrentUICulture = $old }
Write-Host "Localization checks passed ($($keys.Count) keys, embedded resources, automatic/explicit selection)."
