# check-packages.ps1
param([int]$TimeoutMinutes = 15)

Write-Host "Verificando publicacion de Roony.Error..." -ForegroundColor Yellow
Write-Host "Esperando hasta $TimeoutMinutes minutos...`n" -ForegroundColor Yellow

$packages = @(
    "Roony.Error.Core",
    "Roony.Error.Rest", 
    "Roony.Error.AspNetCore"
)

$startTime = Get-Date
$allPublished = $false

while (-not $allPublished -and ((Get-Date) - $startTime).TotalMinutes -lt $TimeoutMinutes) {
    $allPublished = $true
    
    foreach ($package in $packages) {
        $url = "https://api.nuget.org/v3/registration5-semver1/$package/index.json"
        
        try {
            $response = Invoke-WebRequest -Uri $url -Method Head -TimeoutSec 5
            if ($response.StatusCode -eq 200) {
                Write-Host "[OK] $package - Disponible" -ForegroundColor Green
            } else {
                Write-Host "[..] $package - Esperando..." -ForegroundColor Yellow
                $allPublished = $false
            }
        } catch {
            Write-Host "[..] $package - No disponible aun" -ForegroundColor Yellow
            $allPublished = $false
        }
    }
    
    if (-not $allPublished) {
        Write-Host ""
        Start-Sleep -Seconds 30
    }
}

Write-Host ""
if ($allPublished) {
    Write-Host "Todos los paquetes estan publicados!" -ForegroundColor Green
} else {
    Write-Host "Timeout: Algunos paquetes aun no estan disponibles" -ForegroundColor Red
    Write-Host "Revisa mas tarde en nuget.org" -ForegroundColor Yellow
}