$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$project = Join-Path $root "GreenFarm\GreenFarm.csproj"
$config = Join-Path $root "GreenFarm\appsettings.local.json"
$example = Join-Path $root "GreenFarm\appsettings.example.json"
$publishDir = Join-Path $root "publish\win-x64"

Write-Host "=== GreenFarm: Windows EXE build ===" -ForegroundColor Green

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw ".NET 8 SDK not found. Install it from https://dotnet.microsoft.com/download/dotnet/8.0"
}
$version = dotnet --version
Write-Host "Found .NET SDK: $version"

if (-not (Test-Path $config)) {
    Copy-Item $example $config
    Write-Warning "Created appsettings.local.json from the example. Check the SQL Server connection string before running the EXE."
}

if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publishDir | Out-Null

dotnet restore $project
if ($LASTEXITCODE -ne 0) { throw "NuGet package restore failed." }

dotnet publish $project -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

if (Test-Path $config) {
    Copy-Item $config (Join-Path $publishDir "appsettings.local.json") -Force
}

Write-Host ""
Write-Host "Build completed. EXE location:" -ForegroundColor Green
Write-Host (Join-Path $publishDir "GreenFarm.exe") -ForegroundColor Cyan
Write-Host "SQL Server must still be installed and accessible."
