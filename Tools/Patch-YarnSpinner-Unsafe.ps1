param(
    [string]$ProjectRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
)

$ErrorActionPreference = 'Stop'

$packageRoot = Join-Path $ProjectRoot 'Library/PackageCache'
$packages = Get-ChildItem $packageRoot -Directory -Filter 'dev.yarnspinner.unity@*' -ErrorAction SilentlyContinue
if (-not $packages) {
    throw "YarnSpinner package not found under $packageRoot. Open the project in Unity once, then run this script with Unity closed."
}

$cache = Join-Path $env:TEMP 'fdoh-yarnspinner-unsafe'
$zip = Join-Path $cache 'unsafe.zip'
$expanded = Join-Path $cache 'pkg'
$dll = Join-Path $expanded 'lib/netstandard2.0/System.Runtime.CompilerServices.Unsafe.dll'

if (-not (Test-Path $dll)) {
    New-Item -ItemType Directory -Force $cache | Out-Null
    Invoke-WebRequest -Uri 'https://www.nuget.org/api/v2/package/System.Runtime.CompilerServices.Unsafe/4.5.3' -OutFile $zip
    Expand-Archive -Path $zip -DestinationPath $expanded -Force
}

$assembly = [System.Reflection.AssemblyName]::GetAssemblyName($dll)
if ($assembly.Version -ne [Version]'4.0.4.1') {
    throw "Expected System.Runtime.CompilerServices.Unsafe 4.0.4.1, got $($assembly.Version)."
}

foreach ($package in $packages) {
    $runtime = Join-Path $package.FullName 'Runtime/DLLs/System.Runtime.CompilerServices.Unsafe.dll'
    $runtimeMeta = "$runtime.meta"
    $editor = Join-Path $package.FullName 'Editor/Analysis/DLLs/System.Runtime.CompilerServices.Unsafe.dll'

    if (Test-Path $runtime) {
        Copy-Item $dll $runtime -Force
        Write-Host "Patched $runtime"
    }

    if (Test-Path $editor) {
        Copy-Item $dll $editor -Force
        Write-Host "Patched $editor"
    }

    if (Test-Path $runtimeMeta) {
        $content = Get-Content $runtimeMeta -Raw
        $content = $content -replace "(?m)^\s*defineConstraints:\r?\n\s*- '!UNITY_6000_0_OR_NEWER'\r?\n", ''
        Set-Content $runtimeMeta $content -NoNewline
        Write-Host "Removed Unity 6 define constraint from $runtimeMeta"
    }
}

Write-Host 'YarnSpinner Unsafe patch applied. Reopen Unity and build.'
