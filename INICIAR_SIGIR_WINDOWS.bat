@echo off
chcp 65001 > nul
cd /d "%~dp0SIGIR.Web"
echo ===============================================
echo    SIGIR 1.0 - GUTIERREZ GROUP - DEMO LOCAL
echo ===============================================
where dotnet > nul 2>&1
if errorlevel 1 (
 echo ERROR: No se encuentra dotnet. Instala el SDK .NET 10.
 pause
 exit /b 1
)
echo.
echo Comprobando SDK...
dotnet --version
echo.
echo Restaurando dependencias (requiere internet la primera vez)...
dotnet restore
if errorlevel 1 ( echo ERROR restaurando paquetes. & pause & exit /b 1 )
echo.
echo Iniciando SIGIR... En tu navegador abre: http://localhost:5200
dotnet run --no-restore --urls http://localhost:5200
pause
