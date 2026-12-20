@echo off
chcp 65001 >nul
cd /d "%~dp0"
pwsh -NoProfile -ExecutionPolicy Bypass -File "%~dp0run-movescan.ps1" %*
echo.
echo === ExitCode=%ERRORLEVEL% ===
pause
