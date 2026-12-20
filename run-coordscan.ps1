# run-coordscan.ps1 — 角色坐标链体检（自动 UAC 提权）
#
# 用途：坐标读成 (0,0) 时，一次跑完 A 锚点 / B 已知偏移 / C 移动差分 / D 结论。
# 结果：bin\Debug\net48\coordscan.txt，同时打到本窗口。
#
# 用法（普通 PowerShell 或双击 .cmd 包装都行，脚本自己会请求提权）：
#   pwsh -File run-coordscan.ps1                  # 完整跑（会按键，需要在副本里）
#   pwsh -File run-coordscan.ps1 -NoInput         # 只体检不按键（城镇里也能跑）
#   pwsh -File run-coordscan.ps1 -Vk 38 -Hold 800 # 指定方向键与按住时长
#
# 注意：跑之前先关掉正在搬砖的 Pilot 主程序 —— DMA 同一时间只允许一个进程连接。

param(
    [switch]$NoInput,
    [int]$Vk = 39,
    [int]$Hold = 600,
    [int]$Press = 2,
    [int]$Len = 0x5000
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $root 'bin\Debug\net48\Pilot.exe'
$outFile = Join-Path $root 'bin\Debug\net48\coordscan.txt'

if (-not (Test-Path $exe)) {
    Write-Host "找不到 $exe，先 dotnet build Pilot.csproj -c Debug" -ForegroundColor Red
    Read-Host '回车退出'
    exit 1
}

# Pilot 主程序在跑会抢占 DMA
$running = Get-Process Pilot -ErrorAction SilentlyContinue
if ($running) {
    Write-Host "检测到 Pilot 正在运行 (PID $($running.Id -join ','))，DMA 会被抢占。" -ForegroundColor Yellow
    $ans = Read-Host '要先关掉它吗？(Y/n)'
    if ($ans -ne 'n') {
        $running | Stop-Process -Force
        Start-Sleep -Milliseconds 800
    }
}

Remove-Item $outFile -ErrorAction SilentlyContinue

$argList = @('--coordscan', '--len', "0x$($Len.ToString('X'))", '--vk', $Vk, '--hold', $Hold, '--press', $Press)
if ($NoInput) { $argList += '--noinput' }

Write-Host "启动: Pilot.exe $($argList -join ' ')" -ForegroundColor Cyan
# exe 的 manifest 是 requireAdministrator，-Verb RunAs 会弹 UAC
$p = Start-Process -FilePath $exe -ArgumentList $argList -Verb RunAs -PassThru -Wait
Write-Host "ExitCode=$($p.ExitCode)"

if (Test-Path $outFile) {
    Write-Host "`n===== coordscan.txt =====" -ForegroundColor Green
    Get-Content $outFile -Encoding UTF8
} else {
    Write-Host "没有生成 $outFile —— 可能 UAC 被拒，或程序内 EnsureElevated 失败。" -ForegroundColor Red
}

Read-Host '回车退出'
