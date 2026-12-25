# Packs the game as Setup\Otaku Jet Set.msix. Build Otaku Jet Set CSharp in Release first.
#
#   powershell -ExecutionPolicy Bypass -File Build-Msix.ps1
#
# The package has to be signed before Windows installs it, and -Publisher has to be
# the subject of the signing certificate, for example -Publisher "CN=Golden Belt Otaku".
# Without -Publisher the one in Package\AppxManifest.xml is used.
param(
    [string]$Publisher,
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$build = Join-Path $root "Otaku Jet Set CSharp\bin\$Configuration"
$work = Join-Path $root 'Package\bin'
$stage = Join-Path $work 'Layout'
$output = Join-Path $root 'Setup\Otaku Jet Set.msix'

# The newest Windows SDK that has the packaging tools.
$kits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin'
$tools = Get-ChildItem $kits -Directory -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -match '^\d+(\.\d+){3}$' -and (Test-Path (Join-Path $_.FullName 'x64\makeappx.exe')) } |
    Sort-Object { [version]$_.Name } -Descending |
    Select-Object -First 1
if (-not $tools) { throw "The Windows SDK was not found in $kits." }
$makeappx = Join-Path $tools.FullName 'x64\makeappx.exe'
$makepri = Join-Path $tools.FullName 'x64\makepri.exe'

function Invoke-Tool([string]$tool, [string[]]$arguments) {
    $text = & $tool @arguments 2>&1 | Out-String
    if ($LASTEXITCODE -ne 0) { throw "$(Split-Path $tool -Leaf) failed:`n$text" }
}

foreach ($file in 'Otaku Jet Set.exe', 'Otaku Jet Set.exe.config') {
    if (-not (Test-Path (Join-Path $build $file))) { throw "$file is not in $build. Build the game in $Configuration first." }
}

# The folder that becomes the package: the program, the manifest and the logos.
if (Test-Path $work) { Remove-Item $work -Recurse -Force }
New-Item -ItemType Directory -Force $stage, (Split-Path $output) | Out-Null
Copy-Item (Join-Path $build 'Otaku Jet Set.exe'), (Join-Path $build 'Otaku Jet Set.exe.config') $stage
Copy-Item (Join-Path $root 'Package\Assets') $stage -Recurse

$manifest = [xml](Get-Content (Join-Path $root 'Package\AppxManifest.xml') -Raw -Encoding UTF8)
if ($Publisher) { $manifest.Package.Identity.Publisher = $Publisher }
$manifest.Save((Join-Path $stage 'AppxManifest.xml'))

# resources.pri tells Windows which size of each logo to use.
$priConfig = Join-Path $work 'priconfig.xml'
Invoke-Tool $makepri @('createconfig', '/cf', $priConfig, '/dq', 'en-US', '/o')
# One index for every size; a single package cannot carry the split ones.
$config = [xml](Get-Content $priConfig -Raw)
$config.SelectNodes('//packaging') | ForEach-Object { [void]$_.ParentNode.RemoveChild($_) }
$config.Save($priConfig)
Invoke-Tool $makepri @('new', '/pr', $stage, '/cf', $priConfig, '/of', (Join-Path $stage 'resources.pri'), '/o')

Invoke-Tool $makeappx @('pack', '/d', $stage, '/p', $output, '/o')

Write-Host "Packed $output"
Write-Host "Version $($manifest.Package.Identity.Version), publisher $($manifest.Package.Identity.Publisher)"
