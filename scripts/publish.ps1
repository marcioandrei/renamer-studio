param(
    [ValidateSet("Lightweight", "SelfContained", "Both")]
    [string]$Mode = "Lightweight"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root "src\RenamerStudio.App\RenamerStudio.App.csproj"
$distRoot = Join-Path $root "dist"

Write-Host "=== Renamer-Studio v2.0 - Publicacao ($Mode) ===" -ForegroundColor Cyan

if ($Mode -eq "Lightweight" -or $Mode -eq "Both") {
    $outLight = Join-Path $distRoot "win-x64-lightweight"
    Write-Host "Gerando executavel leve (requer .NET 9 Desktop Runtime)..." -ForegroundColor Yellow
    dotnet publish $proj -c Release -r win-x64 --self-contained false `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:DebugType=none `
        -p:DebugSymbols=false `
        -o $outLight
    Write-Host "Concluido em: $outLight\RenamerStudio.exe" -ForegroundColor Green
}

if ($Mode -eq "SelfContained" -or $Mode -eq "Both") {
    $outSelf = Join-Path $distRoot "win-x64-standalone"
    Write-Host "Gerando executavel independente (nao requer .NET 9 instalado)..." -ForegroundColor Yellow
    dotnet publish $proj -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -p:EnableCompressionInSingleFile=true `
        -p:DebugType=none `
        -p:DebugSymbols=false `
        -o $outSelf
    Write-Host "Concluido em: $outSelf\RenamerStudio.exe" -ForegroundColor Green
}
