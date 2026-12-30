# Сборка SWIFIG. Нужен .NET 10 SDK.
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
foreach ($v in @(@("true","publish-full"), @("false","publish-lite"))) {
    dotnet publish SWIFIG.csproj -c Release -r win-x64 --self-contained $v[0] -o $v[1] -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none
    if ($LASTEXITCODE -ne 0) { throw "Сборка не удалась" }
}
