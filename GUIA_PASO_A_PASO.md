# SIGIR — Guía de trabajo y aprendizaje

## 1. Preparación de Windows

- SDK **.NET 10** con ASP.NET Core; editor Visual Studio 2026, workload ASP.NET y desarrollo web.
- Conexión a Internet para restaurar `Microsoft.EntityFrameworkCore.Sqlite` la primera vez.
- Extraer `SIGIR_Entrega_Martes.zip` en una carpeta normal, por ejemplo `Documentos\SIGIR`.
- Primero ejecutar `COMPROBAR_CODIGO_WINDOWS.bat`, después `INICIAR_SIGIR_WINDOWS.bat`.

## 2. Entender la arquitectura

- **Models/Producto.cs**: datos y reglas de validación de cada pieza.
- **Models/Movimiento.cs**: historial de entradas y ventas con fecha, cantidad y valor unitario.
- **Data/SigirDbContext.cs**: relación de entidades y conexión a SQLite mediante Entity Framework Core.
- **Controllers/ProductosController.cs**: recibe acciones del usuario para buscar, registrar y editar piezas.
- **Controllers/MovimientosController.cs**: valida ventas, actualiza existencias y registra la operación en una transacción.
- **Controllers/HomeController.cs**: prepara indicadores y métricas para gerencia.
- **Views/**: formularios y tablas que el usuario ve en el navegador.
- **wwwroot/css/site.css**: presentación visual negra, blanca y dorada.

Este modelo **MVC** separa datos, lógica web y vistas. No es una arquitectura de microservicios. Se eligió por la simplicidad de un proyecto académico individual.

## 3. Primer producto real de prueba (no usar datos de clientes)

Abrir `Inventario → Registrar repuesto` y escribir:

| Campo | Valor |
|---|---|
| Código | CRE-EXP-001 |
| Nombre | Cremallera electrónica |
| Categoría | Cremalleras |
| Marca | Ford |
| Modelo | Explorer |
| Año desde/hasta | 2011 / 2015 |
| Cantidad inicial | 10 |
| Costo | 12000 |
| Precio venta | 20000 |

Al guardar, debe haber **10 unidades** y un movimiento de apertura por 10.

## 4. Prueba de venta

`Movimientos → + Venta` → seleccionar CRE-EXP-001 → cantidad 2 → precio 20000 → Guardar.

- Debe descontar 2 y mantener **8 unidades**.
- El historial debe mostrar una **Venta** de 2 unidades.
- El dashboard debe incluir **L 40,000** en ventas registradas.
- Si intentás vender 99, debe rechazarse sin afectar existencias.

## 5. Prueba de entrada

`Movimientos → + Entrada` → seleccionar CRE-EXP-001 → cantidad 3 → costo 12000 → Guardar.

- Debe actualizar a **11 unidades**.
- El historial debe conservar la apertura, la venta y la nueva entrada.

## 6. Persistencia

Cerrá la pestaña del navegador y volvé a abrir la misma aplicación. El stock debe seguir en **11** porque se guardó en SQLite. Si abrís otra copia del proyecto con distinta ruta de trabajo, se podría crear otra base de datos: usá siempre el archivo de inicio incluido para la demo.

## 7. Preparación de la demostración

- Creá y probá todos los datos antes de grabar.
- Probá pantalla completa (`F11`) y zoom del navegador 90% si hace falta.
- Tené `DEMO_RESPALDO/SIGIR_Demo_Offline.html` a mano como contingencia, aclarando que es una demo distinta.
- Tomá capturas de las tablas, el formulario, el historial y el dashboard de la **aplicación MVC real** una vez ejecutada.
- Cargá la presentación incluida y ensayá el recorrido de prueba.

## 8. Errores frecuentes

- `dotnet no se reconoce`: falta SDK .NET 10.
- `NU1301`: error de conexión NuGet.
- `NETSDK1045`: SDK antiguo para net10.0.
- `SQLite Error 1: no such column`: hay un `sigir.db` con estructura de una versión anterior. **Hacé copia antes de crear una base nueva; no borrés datos sin revisar.**
- Error por puerto 5200 ocupado: cerrá otra aplicación que esté escuchando en 5200 o ejecutá `dotnet run --urls http://localhost:5201` y abrí el 5201.

