# Lanza API y frontend en dos ventanas separadas.

$raizProyecto = Split-Path -Parent $PSScriptRoot
$scriptApi      = Join-Path $PSScriptRoot "iniciar-api.ps1"
$scriptFrontend = Join-Path $PSScriptRoot "iniciar-frontend.ps1"

if (-not (Test-Path $scriptApi) -or -not (Test-Path $scriptFrontend)) {
    Write-Host "ERROR: No se encuentran los scripts base." -ForegroundColor Red
    Read-Host "Presiona Enter para salir"
    exit 1
}

Write-Host "Iniciando sistema Clínica Dental..." -ForegroundColor Green
Write-Host ""

# Lanzar la API en una ventana nueva
Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-ExecutionPolicy", "Bypass",
    "-File", "`"$scriptApi`""
)

Start-Sleep -Seconds 2

# Lanzar el frontend en otra ventana nueva
Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-ExecutionPolicy", "Bypass",
    "-File", "`"$scriptFrontend`""
)

Write-Host "Listo. Se abrieron dos ventanas:" -ForegroundColor Green
Write-Host "  - API:      https://192.168.1.180:7001/swagger" -ForegroundColor Yellow
Write-Host "  - Frontend: http://192.168.1.180:5500" -ForegroundColor Yellow
Write-Host ""
Write-Host "Espera unos segundos a que la API termine de arrancar." -ForegroundColor DarkGray
Write-Host ""

# Abrir el navegador automáticamente después de un pequeño delay
Start-Sleep -Seconds 6
Start-Process "https://192.168.1.180:7001/swagger"
Start-Process "http://192.168.1.180:5500"

Write-Host "Esta ventana se puede cerrar." -ForegroundColor DarkGray