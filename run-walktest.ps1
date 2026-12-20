# run-walktest.ps1 — 走位测试（项目自带的正确输入通路，自动 UAC 提权）
#
# 为什么跑这个：
#   --movescan / --coordscan 用的是裸 KeyPipe(LocalService_InputChannel_<vmPid>)，
#   而游戏里真正搬砖用的是 RoleRunning.Down/Up → SimulatedKeyMouse → HookKeyMouse
#   （VMInput_PrepareShm + 注入 VMInputHook64.dll 到 vmware-vmx）。
#   两条完全不同的路。walktest 走的是后者，并且自带「按键前后坐标对比」。
#
# 它会打印：
#   vmPid=                      vncPort=          ← hook 需要 VNC 端口
#   hookCanUse= hookReady= hookErr=  键鼠连接=    ← 输入链路到底通不通
#   游戏状态= 地图= 方框提示= 聊天=              ← 是否有对话框/UI 在挡
#   [轮1] Up    前=(x,y) 后=(x,y) Δ=(dx,dy)      ← 坐标到底能不能读
#
# 用法：
#   pwsh -File run-walktest.ps1                 # 四方向各按 400ms，走 2 轮
#   pwsh -File run-walktest.ps1 -Press Right -Ms 1200   # 只长按一个方向
#
# 注意：跑之前先关掉正在搬砖的 Pilot 主程序 —— DMA 同一时间只允许一个进程连接。

param(
    [string]$Press = '',
    [int]$Ms = 1200,
    [int]$VmPid = 0,
    [switch]$Vnc
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $root 'bin\Debug\net48\Pilot.exe'

if (-not (Test-Path $exe)) {
    Write-Host "找不到 $exe，先 dotnet build Pilot.csproj -c Debug" -ForegroundColor Red
    Read-Host '回车退出'
    exit 1
}

$running = Get-Process Pilot -ErrorAction SilentlyContinue
if ($running) {
    Write-Host "检测到 Pilot 正在运行 (PID $($running.Id -join ','))，DMA 会被抢占。" -ForegroundColor Yellow
    $ans = Read-Host '要先关掉它吗？(Y/n)'
    if ($ans -ne 'n') {
        $running | Stop-Process -Force
        Start-Sleep -Milliseconds 800
    }
}

$argList = @('--walktest')
if ($VmPid -gt 0) { $argList += @('--pid', $VmPid) }
if ($Vnc) { $argList += @('--vnc') }
if ($Press) { $argList += @('--press', $Press, '--ms', $Ms) }

Write-Host "启动: Pilot.exe $($argList -join ' ')" -ForegroundColor Cyan
Write-Host "角色要能走动（别站在墙边、别有对话框）。跟着窗口输出看结果。" -ForegroundColor Yellow

$p = Start-Process -FilePath $exe -ArgumentList $argList -Verb RunAs -PassThru -Wait
Write-Host "ExitCode=$($p.ExitCode)"

Read-Host '回车退出'
