@echo off
setlocal
title Vortex ERP Launcher

if exist "%~dp0VortexLauncher.exe" (
    if "%~1"=="" (
        start "" "%~dp0VortexLauncher.exe"
    ) else (
        "%~dp0VortexLauncher.exe" %*
    )
    exit /b %ERRORLEVEL%
)

if exist "%~dp0tools\VortexLauncher\dist\VortexLauncher.exe" (
    if "%~1"=="" (
        start "" "%~dp0tools\VortexLauncher\dist\VortexLauncher.exe"
    ) else (
        "%~dp0tools\VortexLauncher\dist\VortexLauncher.exe" %*
    )
    exit /b %ERRORLEVEL%
)

where powershell >nul 2>nul
if errorlevel 1 (
    echo [ERROR] No se encontro VortexLauncher.exe ni Windows PowerShell.
    pause
    exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -STA -WindowStyle Hidden -File "%~dp0scripts\launcher\VortexLauncher.ps1" %*
if errorlevel 1 (
    echo [AVISO] Ejecutando diagnostico en consola...
    powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\launcher\LauncherCore.ps1" -SelfTest
    pause
)
endlocal
