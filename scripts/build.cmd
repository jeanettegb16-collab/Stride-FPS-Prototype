@echo off
setlocal
rem Compila la solucion completa desde la raiz del repositorio.
rem Uso: scripts\build.cmd [Debug|Release]
cd /d "%~dp0.."

set CONFIG=%1
if "%CONFIG%"=="" set CONFIG=Debug

echo [build] Configuracion: %CONFIG%
dotnet build "Stride_FPS_Prototype.slnx" -c %CONFIG%
set RC=%ERRORLEVEL%

if not "%RC%"=="0" (
  echo [build] FALLO con codigo %RC%. Ver errores CS0103 y CS0117 documentados en README.md.
) else (
  echo [build] OK. Salida en Bin\Windows\%CONFIG%\
)
endlocal & exit /b %RC%
