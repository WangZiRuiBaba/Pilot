# run-movescan.ps1 — 角色坐标"静止 vs 移动"双段扫描（自动 UAC 提权）
#
# 用途：--coordscan 已证明 role 有效、但 0x170 指针是垃圾、0xEF4/0xEF8 是毫秒计时器。
#       本脚本先采静止基线、再按住方向键采移动段，把「计时器/计数器」和「真坐标」分开；
#       同时解引用 role 内的候选指针，看块 +0x20/+0x24（GetObjectCoordinate 那套 (X,Y)）。
# 结果：bin\Debug\net48\movescan.txt，同时打到本窗口。
#
# 用法（双击 .cmd 包装即可，脚本自己会请求提权）：
#   pwsh -File run-movescan.ps1                    # 按住右键 2 秒（需角色在空地上）
#   pwsh -File run-movescan.ps1 -Manual            # 5 秒倒计时后你自己按住方向键走
#   pwsh -File run-movescan.ps1 -Vk 40             # 换方向（40=下）
#   pwsh -File run-movescan.ps1 -Vk 38 -Len 0x8000 # 换方向上 + 扩大扫描窗口
#
# 注意：跑之前先关掉正在搬砖的 Pilot 主程序 —— DMA 同一时间只允许一个进程连接。

param(
    [int]$Vk = 39,
    [int]$Len = 0x5000,
    [switch]$Manual,
    [int]$VmPid = 0
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $root 'bin\Debug\net48\Pilot.exe'
$outFile = Join-Path $root 'bin\Debug\net48\movescan.txt'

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

$argList = @('--movescan', '--len', "0x$($Len.ToString('X'))", '--vk', $Vk)
if ($VmPid -gt 0) { $argList += @("--pid", $VmPid) }
if ($Manual) { $argList += '--manual' }

Write-Host "启动: Pilot.exe $($argList -join ' ')" -ForegroundColor Cyan
if ($Manual) {
    Write-Host "注意：倒计时 5 秒结束后，请立刻切到游戏按住方向键走，别松手。" -ForegroundColor Yellow
} else {
    Write-Host "注意：脚本会自动按住方向键约 2 秒，角色要能走动（别站在墙边）。" -ForegroundColor Yellow
}

# exe 的 manifest 是 requireAdministrator，-Verb RunAs 会弹 UAC
$p = Start-Process -FilePath $exe -ArgumentList $argList -Verb RunAs -PassThru -Wait
Write-Host "ExitCode=$($p.ExitCode)"

if (Test-Path $outFile) {
    Write-Host "`n===== movescan.txt =====" -ForegroundColor Green
    Get-Content $outFile -Encoding UTF8
} else {
    Write-Host "没有生成 $outFile —— 可能 UAC 被拒，或程序内 EnsureElevated 失败。" -ForegroundColor Red
}

Read-Host '回车退出'
