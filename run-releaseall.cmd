@echo off
chcp 65001 >nul
cd /d "%~dp0"
pwsh -NoProfile -ExecutionPolicy Bypass -Command ^
  "$root='%~dp0'; $exe=Join-Path $root 'bin\Debug\net48\Pilot.exe'; if(-not (Test-Path $exe)){Write-Host 'need build' -ForegroundColor Red; pause; exit}; $p=Start-Process -FilePath $exe -ArgumentList '--releaseall' -Verb RunAs -PassThru -Wait; Write-Host ('ExitCode=' + $p.ExitCode); pause"
