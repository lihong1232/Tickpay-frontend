# 前后端联调：同时启动后端(dotnet)与前端(vite)，Ctrl+C 一并停止。
# 用法: .\harness\dev.ps1 [-ApiPort 5123] [-FrontPort 5173] [-NoBrowser]
param(
    [int]$ApiPort = 5123,
    [int]$FrontPort = 5173,
    [switch]$NoBrowser
)

$root = Split-Path -Parent $PSScriptRoot
$apiProj = "$root\api\Tickpay.API\Tickpay.API.csproj"
$fe = "$root\front-end"
$apiUrl = "http://localhost:$ApiPort"

if (-not (Test-Path "$fe\node_modules")) {
    Write-Host '==> npm install' -ForegroundColor Cyan
    Push-Location $fe; npm install; Pop-Location
}

# 前端通过 /api 代理访问后端（见 front-end/vite.config.ts），无需后端配置 CORS
$env:VITE_API_BASE_URL = '/api'
$env:API_PROXY_TARGET = $apiUrl
$env:ASPNETCORE_ENVIRONMENT = 'Development'

Write-Host "==> 启动后端 $apiUrl (swagger: $apiUrl/swagger)" -ForegroundColor Cyan
$apiProc = Start-Process dotnet -PassThru -NoNewWindow -ArgumentList @(
    'run', '--project', "`"$apiProj`"", '--no-launch-profile', '--urls', $apiUrl
)

Push-Location $fe
try {
    Write-Host "==> 启动前端 http://localhost:$FrontPort" -ForegroundColor Cyan
    $viteArgs = @('--port', $FrontPort, '--strictPort')
    if (-not $NoBrowser) { $viteArgs += '--open' }
    npm run dev -- @viteArgs
}
finally {
    Pop-Location
    if (-not $apiProc.HasExited) {
        Stop-Process -Id $apiProc.Id -Force
        Write-Host '后端已停止' -ForegroundColor Yellow
    }
}
