@echo off
setlocal
rem Lanza el ejecutable de Windows ya compilado.
rem Uso: scripts\run.cmd [Debug|Release]
cd /d "%~dp0.."

set CONFIG=%1
if "%CONFIG%"=="" set CONFIG=Debug

set EXE=Bin\Windows\%CONFIG%\Stride_FPS_Prototype.Windows.exe
if not exist "%EXE%" (
  echo [run] No existe "%EXE%". Ejecuta primero scripts\build.cmd.
  endlocal & exit /b 1
)

echo [run] Iniciando "%EXE%"
start "" "%EXE%"
endlocal & exit /b 0
