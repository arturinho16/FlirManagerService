$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
Write-Host 'Compilando FLIR Service Manager (Windows x64)...' -ForegroundColor Cyan
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'No se encontró el SDK .NET 10. Instálalo desde https://dotnet.microsoft.com/download/dotnet/10.0'
}

dotnet publish .\src\FLIRServiceManager\FLIRServiceManager.csproj `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:PublishTrimmed=false `
    -p:DebugType=embedded `
    -o .\publish\win-x64

if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación. Revisa los errores mostrados.' }
Write-Host "EXE: $PSScriptRoot\publish\win-x64\FLIR-Service-Manager.exe" -ForegroundColor Green
