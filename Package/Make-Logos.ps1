# Draws the package logos in Package\Assets, in the colours of Otaku Jet Set.jpg.
# Run it again only to change the logos; the PNG files are kept in the repository.
Add-Type -AssemblyName System.Drawing

$assets = Join-Path $PSScriptRoot 'Assets'
New-Item -ItemType Directory -Force $assets | Out-Null

$yellow = [System.Drawing.Color]::FromArgb(255, 216, 0)
$family = 'Calibri'

function Save-Logo([string]$name, [int]$width, [int]$height, [string[]]$lines) {
    $bitmap = New-Object System.Drawing.Bitmap $width, $height
    $g = [System.Drawing.Graphics]::FromImage($bitmap)
    $g.SmoothingMode = 'AntiAlias'
    $g.TextRenderingHint = 'AntiAlias'
    $g.Clear($yellow)

    # The largest text that leaves a margin of one tenth on every side.
    $boxWidth = $width * 0.8
    $boxHeight = $height * 0.8
    $format = New-Object System.Drawing.StringFormat ([System.Drawing.StringFormat]::GenericTypographic)
    $format.Alignment = 'Center'
    $size = [double]$height
    while ($size -gt 2) {
        $font = New-Object System.Drawing.Font $family, $size, ([System.Drawing.FontStyle]::Regular), ([System.Drawing.GraphicsUnit]::Pixel)
        $lineHeight = $font.GetHeight($g) * 0.9
        $widest = ($lines | ForEach-Object { $g.MeasureString($_, $font, 10000, $format).Width } | Measure-Object -Maximum).Maximum
        if ($widest -le $boxWidth -and $lineHeight * $lines.Count -le $boxHeight) { break }
        $font.Dispose()
        $size -= 0.5
    }

    $top = ($height - $lineHeight * $lines.Count) / 2
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $g.DrawString($lines[$i], $font, [System.Drawing.Brushes]::Black, $width / 2, $top + $i * $lineHeight, $format)
    }
    $font.Dispose(); $g.Dispose()
    $bitmap.Save((Join-Path $assets $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
}

$initials = @('OJS')
$words = @('Otaku', 'Jet Set')

# The tile in the Start menu.
Save-Logo 'Square150x150Logo.scale-100.png' 150 150 $words
Save-Logo 'Square150x150Logo.scale-200.png' 300 300 $words
# The icon in the app list, the taskbar and Alt+Tab.
Save-Logo 'Square44x44Logo.scale-100.png' 44 44 $initials
Save-Logo 'Square44x44Logo.scale-200.png' 88 88 $initials
foreach ($size in 16, 24, 32, 48, 256) {
    $lines = if ($size -ge 256) { $words } else { $initials }
    Save-Logo "Square44x44Logo.targetsize-$size.png" $size $size $lines
    Save-Logo "Square44x44Logo.targetsize-${size}_altform-unplated.png" $size $size $lines
}
# The logo in the installer window.
Save-Logo 'StoreLogo.scale-100.png' 50 50 $initials
Save-Logo 'StoreLogo.scale-200.png' 100 100 $initials
