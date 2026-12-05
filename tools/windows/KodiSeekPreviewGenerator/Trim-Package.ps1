param(
    [Parameter(Mandatory)]
    [string] $DataDirectory
)

$ErrorActionPreference = 'Stop'
$data = (Get-Item -LiteralPath $DataDirectory).FullName
if (-not (Test-Path -LiteralPath (Join-Path $data 'KodiSeekPreviewGenerator.App.exe') -PathType Leaf)) {
    throw 'The target is not a published generator package.'
}

$keptCultures = 'pt-PT', 'en-US'
foreach ($directory in Get-ChildItem -LiteralPath $data -Directory) {
    if ($directory.Name -notmatch '^[a-z]{2,3}(?:-[a-z0-9]{2,8})+$' -or
        $directory.Name -in $keptCultures -or ($directory.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        continue
    }

    $files = @(Get-ChildItem -LiteralPath $directory.FullName -Force)
    if ($files.Count -gt 0 -and @($files | Where-Object { $_.PSIsContainer -or $_.Extension -ne '.mui' }).Count -eq 0) {
        foreach ($file in $files) {
            Remove-Item -LiteralPath $file.FullName
        }
        Remove-Item -LiteralPath $directory.FullName
    }
}

Get-ChildItem -LiteralPath $data -Filter 'KodiSeekPreviewGenerator.*.pdb' -File | ForEach-Object {
    Remove-Item -LiteralPath $_.FullName
}
