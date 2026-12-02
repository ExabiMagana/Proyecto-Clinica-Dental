# Arranca la clínica en la red local. Solo se expone el puerto 5501.
$ErrorActionPreference = "Stop"

$raiz = Split-Path -Parent $PSScriptRoot
$api = Join-Path $raiz "ClinicaDentalAPI/ClinicaDentalAPI"
$frontend = Join-Path $raiz "clinica-dental"
$puertoFrontend = 5501
$puertoApi = 5001
$urlApi = "http://127.0.0.1:$puertoApi"
$proxy = '/api/{**all}=' + $urlApi

$ayuda = dotnet serve --help
if ($LASTEXITCODE -ne 0 -or ($ayuda -join " ") -notmatch "--reverse-proxy") {
    throw "Instala dotnet-serve 1.10.194 con los comandos del README antes de continuar."
}

$ocupados = [System.Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners().Port
if ($puertoFrontend -in $ocupados -or $puertoApi -in $ocupados) {
    throw "Los puertos $puertoFrontend y $puertoApi deben estar libres."
}

$trabajoApi = Start-Job -ArgumentList $api, $urlApi -ScriptBlock {
    param($directorio, $url)
    Set-Location -LiteralPath $directorio
    $env:ASPNETCORE_ENVIRONMENT = "Development"
    $env:DOTNET_ENVIRONMENT = "Development"
    dotnet run --no-launch-profile --urls $url
}

try {
    Write-Host "Esperando a que inicie la API…"
    $lista = $false
    $limite = (Get-Date).AddSeconds(90)
    while ((Get-Date) -lt $limite -and $trabajoApi.State -in @("NotStarted", "Running")) {
        try {
            $respuesta = Invoke-WebRequest "$urlApi/api/health" -UseBasicParsing -TimeoutSec 2
            $lista = $respuesta.StatusCode -eq 200
            if ($lista) { break }
        } catch {
            Start-Sleep -Seconds 1
        }
    }
    if (-not $lista) {
        throw "La API no arrancó. Revisa la configuración y la salida de la API que aparece abajo."
    }

    $direcciones = [System.Net.NetworkInformation.NetworkInterface]::GetAllNetworkInterfaces() |
        Where-Object { $_.OperationalStatus -eq "Up" -and $_.NetworkInterfaceType -in @("Wireless80211", "Ethernet", "GigabitEthernet") } |
        ForEach-Object { $_.GetIPProperties().UnicastAddresses } |
        Where-Object { $_.Address.AddressFamily -eq "InterNetwork" -and $_.Address.IPAddressToString -notlike "169.254.*" } |
        ForEach-Object { $_.Address.IPAddressToString } |
        Sort-Object -Unique

    Write-Host ""
    Write-Host "Desde un dispositivo conectado a la misma red, abre:" -ForegroundColor Green
    foreach ($direccion in $direcciones) {
        Write-Host "  http://${direccion}:$puertoFrontend" -ForegroundColor Cyan
    }
    if (-not $direcciones) {
        Write-Host "  Usa ipconfig para encontrar la IPv4 de tu PC y añade el puerto $puertoFrontend."
    }
    Write-Host "En este equipo: http://localhost:$puertoFrontend"
    Write-Host "Usa una base de pruebas. Presiona Ctrl+C para detener los servicios."
    Write-Host ""

    dotnet serve --directory $frontend --address any --port $puertoFrontend --default-extensions --headers "Cache-Control: no-store" --reverse-proxy $proxy
    if ($LASTEXITCODE -ne 0) {
        throw "El servidor del frontend terminó con código $LASTEXITCODE."
    }
} finally {
    Stop-Job -Job $trabajoApi
    Receive-Job -Job $trabajoApi
    Remove-Job -Job $trabajoApi
}
