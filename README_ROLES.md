# SIGIR 1.1 — Actualización académica con roles

- Extraer en una carpeta **nueva**. No reemplazar el proyecto funcional original.
- Copiar **solamente** el archivo `sigir.db` de la carpeta de trabajo SIGIR.Web original al SIGIR.Web de esta copia, **con ambos servidores detenidos**. Si preferís no copiarlo, se generará una BD vacía para pruebas.
- Ejecutar `dotnet build` desde `SIGIR.Web` y luego `INICIAR_SIGIR_CON_ROLES_WINDOWS.bat` desde la carpeta principal.
- Elegir contraseñas TEMPORALES distintas, >=8 caracteres, no reutilizar contraseñas personales o de empresa. Se ingresan de forma visible en CMD: hacelo en privado.
- Abrir http://localhost:5200/Cuenta/Ingresar . Usuarios fijos: `admin` (rol Administrador) y `vendedor` (rol Vendedor).
- El servidor se inicia por HTTP en localhost; jamás desplegar así en Internet.
- Verificar `PRUEBAS_ROLES.md` y tomar capturas de resultados.
- Si algún error aparece, mantener la versión 1.0 original sin alteraciones y usar esa para la demostración.

## Alcance y limitaciones
Esta actualización utiliza cookies de ASP.NET Core con autorización por roles en controladores. Las cuentas se definen temporalmente en memoria y sus claves no se incluyen en código ni archivos. No es un sistema de identidades de producción. Debe sustituirse por ASP.NET Core Identity y agregar gestión de usuarios, restablecimiento de contraseñas, HTTPS, auditoría, MFA y políticas de bloqueo antes de uso empresarial.

## Aviso
Este código no fue compilado en este entorno porque no hay SDK .NET. Validar en Windows antes de afirmar en el informe que está implementado/funcionando.
