# Clínica Dental

## Tecnologías

HTML, CSS, JavaScript, Bootstrap 5, ASP.NET Core Web API (.NET 8), Entity Framework Core, SQL Server, JWT y Swagger.

## Ejecutar en Windows

Instala el SDK de .NET 8 y SQL Server Express LocalDB. Desde la raíz del proyecto, abre PowerShell y ejecuta estos comandos. Si ya tienes las herramientas globales instaladas, omite sus comandos de instalación.

```powershell
dotnet tool install --global dotnet-ef --version 8.0.10
dotnet tool install --global dotnet-serve --version 1.10.194
dotnet dev-certs https --trust
```

### Configurar las claves

En la primera terminal, entra a la carpeta de la API y crea la configuración local si todavía falta.

```powershell
cd .\ClinicaDentalAPI\ClinicaDentalAPI
if (-not (Test-Path .\appsettings.Development.json)) {
    Copy-Item .\appsettings.Development.example.json .\appsettings.Development.json
}

$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
[Convert]::ToBase64String($bytes)
```

Edita `appsettings.Development.json` en tu equipo:

- **`Jwt.Key`**. Pega la clave Base64 generada. Genera una distinta para cada entorno.
- **`ConnectionStrings.DefaultConnection`**. Usa la cadena de LocalDB de la plantilla o la de tu propia base SQL Server de pruebas. En JSON, la barra de una instancia como `(localdb)\\MSSQLLocalDB` se escribe doble.
- **`UsuariosIniciales`**. Copia esta sección de la plantilla si falta. Reemplaza `CAMBIAR` por una contraseña distinta para cada cuenta que quieras crear. Los nombres de usuario son `admin`, `asistente` y `odontologo`. Esta configuración se aplica al crear las cuentas por primera vez.

Para producción, usa `appsettings.Production.example.json` como referencia y configura `Jwt__Key` y `ConnectionStrings__DefaultConnection` en el gestor de secretos del servidor. Versiona las plantillas `.example.json` y conserva los archivos con valores reales en cada entorno.

### Arrancar el sistema

En la misma terminal, aplica las migraciones a tu base local y arranca la API.

```powershell
dotnet ef database update -- --environment Development
dotnet run --launch-profile https
```

En otra terminal, desde la raíz del proyecto, arranca el frontend.

```powershell
cd .\clinica-dental
dotnet serve -p 5500 --default-extensions
```

Abre [Clínica Dental](http://localhost:5500) o [Swagger](https://localhost:7001/swagger).

### Probar desde otro dispositivo en la misma red

Con la base local de pruebas configurada, ejecuta desde la raíz del proyecto:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\iniciar-red-local.ps1
```

Conecta el dispositivo a la misma red y abre la dirección que imprime el script. En este modo, el puerto `5501` sirve el frontend y redirige las solicitudes a la API local. Si el firewall bloquea el acceso, permite TCP `5501` en el perfil privado. Usa datos ficticios, porque este modo funciona por HTTP. Pulsa **Ctrl+C** para detenerlo.
