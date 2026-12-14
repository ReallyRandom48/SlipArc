# Draw the split-wing mark at each Windows icon size.
Add-Type -AssemblyName System.Drawing
$images = @()
foreach ($size in 16,32,48,64,128,256) {
    $bitmap = [Drawing.Bitmap]::new($size,$size)
    $g = [Drawing.Graphics]::FromImage($bitmap)
    $g.SmoothingMode = 'AntiAlias'
    $g.ScaleTransform($size/256.0,$size/256.0)
    function Draw-Wing([string]$color,[int[]]$points) {
        $brush = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml($color))
        $vertices = for ($j=0;$j -lt $points.Length;$j+=2) {
            [Drawing.Point]::new($points[$j],$points[$j+1])
        }
        $g.FillPolygon($brush,[Drawing.Point[]]$vertices)
        $brush.Dispose()
    }
    Draw-Wing '#081626' @(40,4,216,4,252,40,252,216,216,252,40,252,4,216,4,40)
    Draw-Wing '#4AFAD3' @(25,186,219,39,130,155,81,151)
    Draw-Wing '#F3FBFF' @(219,39,181,208,143,163)
    Draw-Wing '#FF8353' @(47,223,101,169,126,172,90,223)
    $stream = [IO.MemoryStream]::new()
    $bitmap.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
    $images += ,$stream.ToArray()
    $stream.Dispose()
    $g.Dispose()
    $bitmap.Dispose()
}
$writer = [IO.BinaryWriter]::new([IO.File]::Create((Join-Path $PSScriptRoot 'SlipArc.ico')))
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$images.Count)
    $offset = 6 + 16 * $images.Count
    $i = 0
    foreach ($size in 16,32,48,64,128,256) {
        $writer.Write([byte]($size % 256))
        $writer.Write([byte]($size % 256))
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([int]$images[$i].Length)
        $writer.Write([int]$offset)
        $offset += $images[$i++].Length
    }
    foreach ($bytes in $images) { $writer.Write([byte[]]$bytes) }
} finally { $writer.Dispose() }
