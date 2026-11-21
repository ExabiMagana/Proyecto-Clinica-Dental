# Sirve el frontend en http://localhost:5500

$ErrorActionPreference = "Stop"

$raizProyecto = Split-Path -Parent $PSScriptRoot
$rutaFrontend = Join-Path $raizProyecto "clinica-dental"

if (-not (Test-Path $rutaFrontend)) {
    Write-Host "ERROR: No se encontró la carpeta del frontend en $rutaFrontend" -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "Sirviendo el frontend..." -ForegroundColor Cyan
Write-Host "Ruta: $rutaFrontend" -ForegroundColor DarkGray
Write-Host ""
Write-Host "Abre:       http://localhost:5500" -ForegroundColor Yellow
Write-Host ""
Write-Host "Presiona Ctrl+C para detener el servidor." -ForegroundColor DarkGray
Write-Host ""

Set-Location $rutaFrontend
dotnet serve -p 5500 --default-extensions