@echo off
cd /d "%~dp0SIGIR.Web"
dotnet restore
if errorlevel 1 ( pause & exit /b 1 )
dotnet build --no-restore
echo.
echo Si muestra: Compilacion correcta / Build succeeded, la compilacion paso.
pause
