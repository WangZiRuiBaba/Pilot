@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo === Pilot 角色坐标体检 ===
pwsh -NoProfile -ExecutionPolicy Bypass -File "%~dp0run-coordscan.ps1" %*
