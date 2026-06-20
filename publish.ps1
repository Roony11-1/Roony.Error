# publish.ps1
param(
    [string]$ApiKey = "",
    [string]$Version = ""
)

# Funcion para cargar variables del .env
function Load-EnvFile {
    $envFile = Join-Path $PSScriptRoot ".env"
    
    if (Test-Path $envFile) {
        Write-Host "Cargando configuracion desde .env..." -ForegroundColor DarkGray
        Get-Content $envFile | ForEach-Object {
            if ($_ -match '^\s*#|^\s*$') { return }
            
            if ($_ -match '^\s*([^=]+)\s*=\s*(.+)\s*$') {
                $key = $matches[1].Trim()
                $value = $matches[2].Trim()
                $value = $value -replace '^["'']|["'']$', ''
                
                if ([string]::IsNullOrEmpty([Environment]::GetEnvironmentVariable($key))) {
                    [Environment]::SetEnvironmentVariable($key, $value, "Process")
                    Write-Host "  $key = ****" -ForegroundColor DarkGray
                }
            }
        }
        Write-Host ""
    } else {
        Write-Host "No se encontro archivo .env" -ForegroundColor Yellow
        Write-Host "Copia .env.example a .env y configura tu API key" -ForegroundColor Yellow
        Write-Host ""
    }
}

# Cargar .env
Load-EnvFile

# Obtener API Key
if ([string]::IsNullOrEmpty($ApiKey)) {
    $ApiKey = [Environment]::GetEnvironmentVariable("NUGET_API_KEY")
}

if ([string]::IsNullOrEmpty($ApiKey)) {
    Write-Host "No se encontro API Key en .env ni en parametros" -ForegroundColor Yellow
    $secureKey = Read-Host "Ingresa tu NuGet API Key" -AsSecureString
    $ApiKey = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto(
        [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureKey)
    )
}

if ([string]::IsNullOrEmpty($ApiKey)) {
    Write-Host "ERROR: Se requiere API Key para publicar" -ForegroundColor Red
    exit 1
}

# Obtener version
if ([string]::IsNullOrEmpty($Version)) {
    $Version = [Environment]::GetEnvironmentVariable("PACKAGE_VERSION")
    if ([string]::IsNullOrEmpty($Version)) {
        $Version = "1.0.0"
    }
}

$NuGetSource = [Environment]::GetEnvironmentVariable("NUGET_SOURCE")
if ([string]::IsNullOrEmpty($NuGetSource)) {
    $NuGetSource = "https://api.nuget.org/v3/index.json"
}

Write-Host "=========================================" -ForegroundColor Magenta
Write-Host "  Roony.Error - Publisher" -ForegroundColor Magenta
Write-Host "=========================================" -ForegroundColor Magenta
Write-Host "  Version: $Version" -ForegroundColor Cyan
Write-Host "  Source:  $NuGetSource" -ForegroundColor Cyan
Write-Host "  API Key: ****" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Magenta
Write-Host ""

# Compilar
Write-Host "[1/4] Compilando solucion..." -ForegroundColor Yellow
dotnet clean -c Release | Out-Null
dotnet build -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Fallo la compilacion" -ForegroundColor Red
    exit 1
}
Write-Host "OK: Compilacion exitosa" -ForegroundColor Green

# Crear carpeta de paquetes
New-Item -ItemType Directory -Force -Path ./nupkgs | Out-Null

# Empacar los 3 proyectos
Write-Host ""
Write-Host "[2/4] Empacando paquetes..." -ForegroundColor Yellow

$projects = @(
    @{Path="src/Roony.Error.Core/Roony.Error.Core.csproj"; Name="Roony.Error.Core"},
    @{Path="src/Roony.Error.Rest/Roony.Error.Rest.csproj"; Name="Roony.Error.Rest"},
    @{Path="src/Roony.Error.AspNetCore/Roony.Error.AspNetCore.csproj"; Name="Roony.Error.AspNetCore"}
)

foreach ($project in $projects) {
    Write-Host "  -> $($project.Name) v$Version" -ForegroundColor Cyan
    dotnet pack $project.Path -c Release -p:Version=$Version -o ./nupkgs
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ERROR: Fallo el empaquetado de $($project.Name)" -ForegroundColor Red
        exit 1
    }
    Write-Host "  OK: $($project.Name)" -ForegroundColor Green
}

# Mostrar paquetes generados
Write-Host ""
Write-Host "[3/4] Paquetes generados:" -ForegroundColor Green
Get-ChildItem ./nupkgs/*.nupkg | ForEach-Object {
    $sizeKB = [math]::Round($_.Length / 1KB, 2)
    Write-Host "  $($_.Name) ($sizeKB KB)" -ForegroundColor White
}

# Confirmar antes de publicar
Write-Host ""
$confirm = Read-Host "Confirmar publicacion en NuGet.org? (s/n)"
if ($confirm -ne 's' -and $confirm -ne 'S') {
    Write-Host "Publicacion cancelada. Los paquetes estan en ./nupkgs/" -ForegroundColor Yellow
    exit 0
}

# Publicar cada paquete
Write-Host ""
Write-Host "[4/4] Publicando en NuGet.org..." -ForegroundColor Yellow

$packages = Get-ChildItem ./nupkgs/*.nupkg
$successCount = 0
$failCount = 0

foreach ($package in $packages) {
    Write-Host "  Subiendo $($package.Name)..." -ForegroundColor Cyan
    dotnet nuget push $package.FullName --api-key $ApiKey --source $NuGetSource --skip-duplicate
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  ERROR: Fallo la publicacion de $($package.Name)" -ForegroundColor Red
        $failCount++
    } else {
        Write-Host "  OK: $($package.Name) publicado" -ForegroundColor Green
        $successCount++
    }
}

# Resumen final
Write-Host ""
Write-Host "=========================================" -ForegroundColor Magenta
Write-Host "  RESUMEN" -ForegroundColor Magenta
Write-Host "=========================================" -ForegroundColor Magenta
Write-Host "  Publicados: $successCount" -ForegroundColor Green
if ($failCount -gt 0) {
    Write-Host "  Fallidos:   $failCount" -ForegroundColor Red
}
Write-Host "=========================================" -ForegroundColor Magenta

if ($successCount -gt 0) {
    Write-Host ""
    Write-Host "Paquetes disponibles en:" -ForegroundColor Cyan
    Write-Host "  https://www.nuget.org/packages/Roony.Error.Core"
    Write-Host "  https://www.nuget.org/packages/Roony.Error.Rest"
    Write-Host "  https://www.nuget.org/packages/Roony.Error.AspNetCore"
    Write-Host ""
}