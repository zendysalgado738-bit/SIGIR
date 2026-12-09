@echo off
setlocal
cd /d "%~dp0SIGIR.Web"
echo ======================================
echo SIGIR 1.1 - DEMO CON CONTROL DE ROLES
echo ======================================
echo Ingresar claves de practica: minimo 8 caracteres.
echo IMPORTANTE: estas claves son temporales; no uses claves personales.
set /p "SIGIR_ADMIN_PASSWORD=Clave temporal del administrador: "
set /p "SIGIR_VENDEDOR_PASSWORD=Clave temporal del vendedor: "
if "%SIGIR_ADMIN_PASSWORD%"=="" (echo Falta clave admin.& pause & exit /b 1)
if "%SIGIR_VENDEDOR_PASSWORD%"=="" (echo Falta clave vendedor.& pause & exit /b 1)
echo Abri http://localhost:5200/Cuenta/Ingresar
dotnet run --urls http://localhost:5200
pause
