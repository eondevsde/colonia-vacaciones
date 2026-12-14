<#
    PUBLICAR — Colonia de Vacaciones 2027
    -------------------------------------
    Genera la versión de producción (conexiones al SQL de producción) y los ZIP.

    Uso:
        powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1
        powershell -ExecutionPolicy Bypass -File .\scripts\publicar.ps1 -Autocontenido

    -Autocontenido  genera además el paquete que incluye el runtime .NET 8
                    (para servidores que solo tienen .NET 10).

    Resultado:
        .\publish\                         (framework-dependent)
        .\publish-colonia.zip
        .\publish-autocontenido\           (solo con -Autocontenido)
        .\publish-colonia-autocontenido.zip
#>
param(
    [switch]$Autocontenido
)

$ErrorActionPreference = "Stop"
$raiz     = Split-Path $PSScriptRoot -Parent
$proyecto = Join-Path $raiz "src\ColoniaVacaciones.Web"

Add-Type -AssemblyName System.IO.Compression.FileSystem

function Publicar-Paquete {
    param(
        [string]$Salida,
        [string]$Zip,
        [string[]]$Extra
    )

    Write-Host "== Publicando en $Salida ==" -ForegroundColor Cyan
    if (Test-Path $Salida) { Remove-Item $Salida -Recurse -Force }

    $args = @("publish", $proyecto, "-c", "Release", "-o", $Salida) + $Extra
    & dotnet @args | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "Falló dotnet publish" }

    # La conexión de producción queda en appsettings.json y appsettings.Production.json
    $prod = Join-Path $Salida "appsettings.Production.json"
    if (Test-Path $prod) {
        Copy-Item $prod (Join-Path $Salida "appsettings.json") -Force
        Write-Host "appsettings.json = conexiones de producción." -ForegroundColor Green
    }

    # web.config: variables de entorno
    $webConfig = Join-Path $Salida "web.config"
    if (Test-Path $webConfig) {
        $c = Get-Content $webConfig -Raw
        if ($c -notmatch 'environmentVariables') {
            $c = $c.Replace('hostingModel="inprocess" />',
                'hostingModel="inprocess"><environmentVariables><environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" /><environmentVariable name="ASPNETCORE_FORWARDEDHEADERS_ENABLED" value="true" /></environmentVariables></aspNetCore>')
        } else {
            if ($c -notmatch 'ASPNETCORE_ENVIRONMENT') {
                $c = $c.Replace('<environmentVariables>', '<environmentVariables><environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />')
            }
            if ($c -notmatch 'ASPNETCORE_FORWARDEDHEADERS_ENABLED') {
                $c = $c.Replace('<environmentVariables>', '<environmentVariables><environmentVariable name="ASPNETCORE_FORWARDEDHEADERS_ENABLED" value="true" />')
            }
        }
        Set-Content $webConfig $c -Encoding UTF8
        Write-Host "web.config listo (Production + forwarded headers)." -ForegroundColor Green
    }

    # Scripts SQL y guía
    $scriptsDest = Join-Path $Salida "_scripts"
    New-Item -ItemType Directory -Force -Path $scriptsDest | Out-Null
    foreach ($archivo in @("db-migraciones.sql", "evento-2027.sql", "blanquear-inscripciones.sql", "README-PUBLICACION.md", "CERTIFICADOS-win-acme.md")) {
        $origen = Join-Path $PSScriptRoot $archivo
        if (Test-Path $origen) { Copy-Item $origen $scriptsDest -Force }
    }

    # ZIP (reemplaza el anterior)
    Write-Host "== Generando $Zip ==" -ForegroundColor Cyan
    if (Test-Path $Zip) { Remove-Item $Zip -Force }
    [System.IO.Compression.ZipFile]::CreateFromDirectory($Salida, $Zip, [System.IO.Compression.CompressionLevel]::Optimal, $false)
    Write-Host "Listo: $Zip" -ForegroundColor Green
}

Publicar-Paquete -Salida (Join-Path $raiz "publish") -Zip (Join-Path $raiz "publish-colonia.zip") -Extra @()

if ($Autocontenido) {
    Publicar-Paquete -Salida (Join-Path $raiz "publish-autocontenido") -Zip (Join-Path $raiz "publish-colonia-autocontenido.zip") -Extra @("-r", "win-x64", "--self-contained", "true")
}

Write-Host ""
Write-Host "Paquetes listos en la raíz del proyecto." -ForegroundColor Cyan


