# Arranca la API en modo desarrollo.

$ErrorActionPreference = "Stop"

# Ruta raíz donde buscar el proyecto
$raizProyecto = "C:\Proyectos\ClinicaDental"

if (-not (Test-Path $raizProyecto)) {
    Write-Host "ERROR: No se encuentra la carpeta $raizProyecto" -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "Buscando el proyecto .csproj..." -ForegroundColor DarkGray
$csproj = Get-ChildItem -Path $raizProyecto -Recurse -Filter "ClinicaDentalAPI.csproj" `
    -File -ErrorAction SilentlyContinue | Select-Object -First 1

if (-not $csproj) {
    Write-Host "ERROR: No se encontró 'ClinicaDentalAPI.csproj' dentro de $raizProyecto" -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

$rutaApi = $csproj.DirectoryName

Write-Host "Iniciando ClinicaDentalAPI..." -ForegroundColor Cyan
Write-Host "Proyecto: $($csproj.FullName)" -ForegroundColor DarkGray
Write-Host ""
Write-Host "Swagger:    https://localhost:7001/swagger" -ForegroundColor Yellow
Write-Host "Health:     https://localhost:7001/api/health" -ForegroundColor Yellow
Write-Host ""
Write-Host "Presiona Ctrl+C para detener la API." -ForegroundColor DarkGray
Write-Host ""

Set-Location $rutaApi
dotnet run --project $csproj.FullName --launch-profile https