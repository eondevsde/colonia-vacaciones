<#
    VERIFICAR .NET Y HOSTING BUNDLE — Colonia de Vacaciones
    ------------------------------------------------------
    Muestra qué versiones de .NET SDK, runtimes, Hosting Bundle e
    IIS AspNetCore Module hay instaladas en el servidor.

    Uso:
        powershell -ExecutionPolicy Bypass -File .\scripts\verificar-dotnet.ps1
#>

$ErrorActionPreference = "SilentlyContinue"

function Titulo($texto) {
    Write-Host ""
    Write-Host "=== $texto ===" -ForegroundColor Cyan
}

function Existe($ruta) {
    if (Test-Path $ruta) { return $true } else { return $false }
}

# 1) dotnet
Titulo "dotnet --info (SDK y runtimes)"
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if ($null -eq $dotnet) {
    Write-Host "NO se encontró 'dotnet' en el PATH." -ForegroundColor Red
} else {
    Write-Host "dotnet: $($dotnet.Source)" -ForegroundColor Green
    $version = (& dotnet --version) 2>$null
    Write-Host "Versión del SDK: $version"

    Titulo "SDKs (.NET)"
    & dotnet --list-sdks | Out-String | Write-Host

    Titulo "Runtimes .NET / ASP.NET Core / WindowsDesktop"
    & dotnet --list-runtimes | Where-Object { $_ -match "Microsoft\.(NETCore|AspNetCore|WindowsDesktop)\.App" } | Out-String | Write-Host
}

# 2) Programas instalados (Hosting Bundle y runtime)
Titulo "Programas .NET / ASP.NET Core instalados (registro)"
$claves = @(
    "HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\*",
    "HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*"
)
$encontrados = Get-ItemProperty $claves |
    Where-Object { $_.DisplayName -match "^(Microsoft )?(\.NET|ASP\.NET Core)" -and $_.DisplayName -notmatch "Intellisense|compatibilidad|Paquete acumulativo|Targeting|SDK localizada" } |
    Select-Object DisplayName, DisplayVersion, InstallDate |
    Sort-Object DisplayName -Unique

if ($encontrados) {
    $encontrados | Format-Table -AutoSize | Out-String | Write-Host
} else {
    Write-Host "No se encontraron entradas de programas .NET en el registro." -ForegroundColor Yellow
}

# 3) Módulo de IIS (ANCM)
Titulo "AspNetCore Module (IIS)"
$v2 = "C:\Program Files\IIS\Asp.Net Core Module\V2"
$modulos = @(
    (Join-Path $v2 "aspnetcorev2.dll"),
    (Join-Path $v2 "aspnetcorev2_inprocess.dll"),
    "C:\Windows\System32\inetsrv\aspnetcorev2.dll"
)
$encontrado = $false
foreach ($m in $modulos) {
    if (Existe $m) {
        $encontrado = $true
        $v = (Get-Item $m).VersionInfo
        Write-Host "$m -> $($v.FileVersion)" -ForegroundColor Green
    }
}
if (-not $encontrado) {
    Write-Host "NO está instalado el módulo ASP.NET Core para IIS (falta el Hosting Bundle)." -ForegroundColor Red
}
Write-Host "(El Hosting Bundle instala el módulo en: $v2)"

# 4) IIS y grupos de aplicaciones
Titulo "IIS"
if (Existe "C:\Windows\System32\inetsrv\w3wp.exe") {
    Write-Host "IIS instalado: SÍ" -ForegroundColor Green
} else {
    Write-Host "IIS no parece estar instalado." -ForegroundColor Yellow
}

try {
    Import-Module WebAdministration -ErrorAction Stop
    Write-Host "Sitios IIS:"
    Get-Website | Select-Object Name, State, PhysicalPath, @{n='Bindings';e={$_.Bindings.Collection.bindingInformation}} | Format-Table -AutoSize | Out-String | Write-Host
    Write-Host "App Pools:"
    Get-ChildItem IIS:\AppPools | Select-Object Name, State, managedRuntimeVersion | Format-Table -AutoSize | Out-String | Write-Host
} catch {
    Write-Host "No se pudo leer IIS (probablemente falta ejecutar como Administrador)." -ForegroundColor Yellow
}

# 5) Resumen
Titulo "RESUMEN"
$tieneNet8 = $false
$tieneHosting8 = $false
if ($dotnet) {
    $tieneNet8 = [bool](dotnet --list-runtimes | Select-String "Microsoft\.AspNetCore\.App 8\.")
}
$tieneHosting8 = [bool]($encontrados | Where-Object { $_.DisplayName -match "Hosting Bundle" -and $_.DisplayVersion -like "8.*" })

Write-Host ("Runtime ASP.NET Core 8 instalado: " + $(if ($tieneNet8) { "SÍ" } else { "NO" }))
Write-Host ("Hosting Bundle 8 instalado:       " + $(if ($tieneHosting8) { "SÍ" } else { "NO" }))

if ($tieneNet8 -and $tieneHosting8) {
    Write-Host "Puede usar publish-colonia.zip (framework-dependent) directamente." -ForegroundColor Green
} else {
    Write-Host "No hay .NET 8 completo: use publish-colonia-autocontenido.zip (recomendado) o instale el Hosting Bundle 8." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Fin del diagnóstico." -ForegroundColor Cyan



