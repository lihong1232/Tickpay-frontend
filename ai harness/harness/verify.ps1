# 用法: .\harness\verify.ps1 [-Target all|api|front-end]
param([ValidateSet('all', 'api', 'front-end')][string]$Target = 'all')

$root = Split-Path -Parent $PSScriptRoot
$failed = @()

function Invoke-Step($name, $dir, [scriptblock]$cmd) {
    Write-Host "==> $name" -ForegroundColor Cyan
    Push-Location $dir
    try {
        & $cmd
        if ($LASTEXITCODE -ne 0) { $script:failed += $name }
    }
    finally { Pop-Location }
}

if ($Target -in 'all', 'api') {
    Invoke-Step 'api: dotnet build' "$root\api" { dotnet build TickpayApi.sln --nologo -v q }
    if (Get-ChildItem "$root\api" -Recurse -Filter *Tests.csproj -ErrorAction SilentlyContinue) {
        Invoke-Step 'api: dotnet test' "$root\api" { dotnet test TickpayApi.sln --nologo --no-build -v q }
    }
}

if ($Target -in 'all', 'front-end') {
    $fe = "$root\front-end"
    if (Test-Path "$fe\package.json") {
        $scripts = (Get-Content "$fe\package.json" -Raw | ConvertFrom-Json).scripts
        if ($scripts.typecheck) { Invoke-Step 'front-end: typecheck' $fe { npm run typecheck --silent } }
        else { Invoke-Step 'front-end: tsc' $fe { npx tsc -b --noEmit } }
        if ($scripts.lint) { Invoke-Step 'front-end: lint' $fe { npm run lint --silent } }
        if ($scripts.test) { Invoke-Step 'front-end: test' $fe { npm test --silent -- --run } }
        if ($scripts.build) { Invoke-Step 'front-end: build' $fe { npm run build --silent } }
    }
    else { Write-Host 'front-end 尚未初始化，跳过' -ForegroundColor Yellow }
}

if ($failed.Count) {
    Write-Host "`n失败步骤: $($failed -join ', ')" -ForegroundColor Red
    exit 1
}
Write-Host "`n全部通过" -ForegroundColor Green
