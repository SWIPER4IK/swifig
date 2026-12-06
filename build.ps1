# Сборка SWIFIG: полная версия (со встроенным .NET 10) и лёгкая (нужен .NET 10 Desktop Runtime)
# Запуск: powershell -ExecutionPolicy Bypass -File build.ps1
# Для сборки нужен .NET 10 SDK.
param([string]$Out = (Join-Path $PSScriptRoot 'dist'))
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$full = Join-Path $PSScriptRoot 'publish-full'
$lite = Join-Path $PSScriptRoot 'publish-lite'
foreach ($d in $full, $lite) { if (Test-Path $d) { Remove-Item $d -Recurse -Force } }

dotnet publish -c Release -r win-x64 --self-contained true -o $full -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none
if ($LASTEXITCODE -ne 0) { throw 'Сборка полной версии не удалась.' }

dotnet publish -c Release -r win-x64 --self-contained false -o $lite -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none
if ($LASTEXITCODE -ne 0) { throw 'Сборка лёгкой версии не удалась.' }

$ver = [regex]::Match((Get-Content (Join-Path $PSScriptRoot 'SWIFIG.csproj') -Raw), '<Version>([^<]+)</Version>').Groups[1].Value
New-Item -ItemType Directory -Force -Path $Out | Out-Null
Copy-Item (Join-Path $full 'SWIFIG.exe') (Join-Path $Out "SWIFIG-$ver.exe") -Force
Copy-Item (Join-Path $lite 'SWIFIG.exe') (Join-Path $Out "SWIFIG-$ver-lite.exe") -Force
Write-Host "Готово: $Out"

