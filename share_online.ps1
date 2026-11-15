# share_online.ps1 - AgriRent Live Sharing Script
$ErrorActionPreference = "Continue"

Write-Host "`n[1/3] Checking MySQL Service..." -ForegroundColor Cyan
$mysqlService = Get-Service -Name "MySQL*", "wampmysqld*" -ErrorAction SilentlyContinue | Where-Object { $_.Status -eq 'Running' }
if ($mysqlService) {
    Write-Host "       MySQL service is running ($($mysqlService.Name))." -ForegroundColor Green
} else {
    Write-Host "       Note: Ensure your MySQL database server is running." -ForegroundColor Yellow
}

Write-Host "`n[2/3] Starting AgriRent Web Application..." -ForegroundColor Cyan
$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Start dotnet run in a separate background window
$dotnetJob = Start-Process -FilePath "dotnet" -ArgumentList "run --launch-profile http" -WorkingDirectory $projectDir -PassThru -WindowStyle Minimized

Write-Host "       Waiting for web application to initialize on http://localhost:5148..." -ForegroundColor Gray
$attempts = 0
$serverReady = $false
while ($attempts -lt 15) {
    Start-Sleep -Seconds 2
    try {
        $res = Invoke-WebRequest -Uri "http://localhost:5148" -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
        if ($res.StatusCode -eq 200) {
            $serverReady = $true
            break
        }
    } catch {
        # Waiting for startup
    }
    $attempts++
}

if ($serverReady) {
    Write-Host "       Web application is running successfully!" -ForegroundColor Green
} else {
    Write-Host "       Application is still booting, connecting tunnel..." -ForegroundColor Yellow
}

Write-Host "`n[3/3] Generating Public HTTPS Link via Cloudflare..." -ForegroundColor Cyan
$cloudflaredPath = "C:\Program Files (x86)\cloudflared\cloudflared.exe"

if (-not (Test-Path $cloudflaredPath)) {
    $cloudflaredPath = (Get-Command cloudflared -ErrorAction SilentlyContinue).Source
}

if (-not (Test-Path $cloudflaredPath)) {
    Write-Host "`nError: cloudflared.exe not found. Running with localtunnel instead..." -ForegroundColor Yellow
    npx localtunnel --port 5148
    exit
}

Write-Host "`n===================================================================" -ForegroundColor Green
Write-Host "           LIVE PUBLIC LINK READY FOR EVALUATOR / EXAMINER       " -ForegroundColor Green
Write-Host "===================================================================" -ForegroundColor Green
Write-Host "Look for the URL ending with '.trycloudflare.com' below:`n" -ForegroundColor White

Write-Host "Demo Credentials for Evaluation:" -ForegroundColor Yellow
Write-Host "  * Admin Role:        Email: admin@agrirent.com      | Password: Admin@123" -ForegroundColor White
Write-Host "  * Farmer Role:       Email: farmer1@example.com    | Password: Farmer@123" -ForegroundColor White
Write-Host "  * Equipment Owner:   Email: owner1@example.com     | Password: Owner@123" -ForegroundColor White
Write-Host "  * Government CHC:    Email: org1@example.com       | Password: Org@123" -ForegroundColor White
Write-Host "`n(Press Ctrl+C at any time in this window to stop sharing the site)`n" -ForegroundColor Gray

try {
    # Run cloudflared directly in foreground so user sees the live public link
    & $cloudflaredPath tunnel --url http://localhost:5148
}
finally {
    Write-Host "`nStopping background web application..." -ForegroundColor Yellow
    if ($dotnetJob -and -not $dotnetJob.HasExited) {
        Stop-Process -Id $dotnetJob.Id -Force -ErrorAction SilentlyContinue
    }
    Get-Process -Name "AgricultureEquipmentRental" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Write-Host "Sharing stopped cleanly.`n" -ForegroundColor Green
}
