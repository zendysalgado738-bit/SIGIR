# Pruebas de aceptación de roles — SIGIR 1.1

1. Detener la versión 1.0. Respaldar todo el proyecto, especialmente `sigir.db`.
2. Usar las claves temporales de prueba configuradas al ejecutar `INICIAR_SIGIR_CON_ROLES_WINDOWS.bat`. Nunca utilizar contraseñas empresariales.
3. Sin iniciar sesión: acceder a `/Productos` debe redirigir a `/Cuenta/Ingresar`.
4. Como `admin`: abrir Dashboard, registrar repuesto, editar, hacer entrada, hacer venta y consultar movimientos.
5. Salir; ingresar como `vendedor`: puede abrir inventario y vender; NO puede crear, editar, entrar mercancía, ver dashboard ni historial.
6. Probar manualmente URLs `/Productos/Crear`, `/Productos/Editar/1`, `/Home/Index`, `/Movimientos/Index`, `/Movimientos/Registrar?tipo=Entrada`: debe negarlas.
7. Intentar alterar el POST de un vendedor para enviar `Tipo=Entrada`: la autorización en el servidor debe rechazarla.
8. Repetir la prueba de sobreventa sin modificar existencias tras rechazarla.
9. Detener y reiniciar. Comprobar persistencia.

**Limitaciones:** identidades de demostración en memoria, sin registro de usuarios ni recuperación de contraseñas, sin auditoría por actor ni autenticación multifactor. No subir a Internet ni usar con datos reales. La autenticación por cookies utiliza HTTP solo en `localhost` para la demo. Produciría una cookie segura solo bajo HTTPS en un despliegue profesional.
