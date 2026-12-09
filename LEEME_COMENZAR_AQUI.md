# SIGIR 1.0 — ENTREGA ACADÉMICA (Gutiérrez Group)

**Estado al 6 de diciembre de 2026:** código fuente preparado y revisado estáticamente; **pendiente compilar/ejecutar en una computadora con .NET 10**. Se incluye una **demo offline independiente** para tener una segunda forma de mostrar el flujo. **No son la misma aplicación ni comparten datos.**

## Tres carpetas/archivos que te interesan

- `SIGIR.Web/`: aplicación web real en **C#, ASP.NET Core MVC y Entity Framework Core con SQLite**. Es el código del proyecto académico.
- `INICIAR_SIGIR_WINDOWS.bat`: inicia el proyecto ASP.NET en Windows una vez instalado el .NET 10 SDK.
- `DEMO_RESPALDO/SIGIR_Demo_Offline.html`: demostración separada que abre en Chrome o Edge sin Visual Studio ni Internet. Guarda los datos de prueba en el almacenamiento local del navegador.

También están: `COMPROBAR_CODIGO_WINDOWS.bat`, `GUIA_PASO_A_PASO.md`, `GUIA_EXPOSICION.md`, `PRUEBAS_DE_ACEPTACION.md` y `PRESENTACION_SIGIR.pptx`.

## Opción A — Levantar la aplicación ASP.NET Core MVC

1. Instalá **Visual Studio 2026** con el componente **Desarrollo de ASP.NET y web**, y verificá el **SDK de .NET 10**.
2. Descargá y descomprimí el ZIP completo; dejá todos los archivos en una carpeta. No ejecutes desde dentro del ZIP.
3. Hacé doble clic en `COMPROBAR_CODIGO_WINDOWS.bat`. Este comando restaura paquetes NuGet y trata de compilar. **Requiere internet la primera vez.**
4. Si dice **Build succeeded / Compilación correcta**, hacé doble clic en `INICIAR_SIGIR_WINDOWS.bat`.
5. Abrí **http://localhost:5200** en tu navegador. No cerrés la ventana de comandos mientras lo usás.
6. Podés también abrir `SIGIR.Web/SIGIR.Web.csproj` desde Visual Studio y ejecutar con **Ctrl+F5**. Si Visual Studio usa otro puerto, confiá en la dirección que aparezca en la ventana de salida.

### Si `dotnet` no se reconoce

Instalá el SDK (no solo el runtime) desde https://dotnet.microsoft.com/download/dotnet/10.0 y cerrá/reabrí la consola. Ejecutá `dotnet --list-sdks`.

### Si NuGet falla

Comprobá internet, acceso a `https://api.nuget.org/v3/index.json` y la versión del SDK. Ejecutá `dotnet restore` en la carpeta `SIGIR.Web` y guardá el error completo. **No desinstalés otros proyectos.**

### Dónde están los datos

La app ASP.NET genera `sigir.db` en su **directorio de trabajo**, normalmente dentro de `SIGIR.Web` cuando se inicia con el BAT. Antes de mover o reemplazar el proyecto, hacé una copia del archivo de base de datos si contiene datos que querés conservar. No borres `sigir.db` sin copia. La demo offline usa otro almacenamiento local en el navegador.

## Opción B — Demo offline de respaldo (sin instalación)

1. Abrí `DEMO_RESPALDO/SIGIR_Demo_Offline.html` con **Chrome o Edge**.
2. Pulsá **Cargar datos de ejemplo**.
3. Verificá el código `CRE-EXP-001` con **10 unidades**.
4. Entrá a **Registrar venta**, seleccioná `CRE-EXP-001`, cantidad **2**, precio **20000**. Guardá y consultá stock **8**.
5. Entrá a **Nueva entrada**, seleccioná el mismo producto y agregá **3** unidades. El stock debe quedar **11**.
6. Revisá **Movimientos**, **Panel gerencial** y **Exportar inventario CSV**.

La demo offline está indicada como **respaldo** porque no es ASP.NET, no tiene servidor, no ofrece cuentas de usuario y los datos quedan en el navegador. Es suficiente para **mostrar el concepto** y el flujo visual si el proyecto principal no abre, pero **no se debe presentar como aplicación MVC compilada**.

## Qué incluye el MVP

- Catálogo de repuestos: código único, descripción, categoría, marca, modelo, compatibilidad, costo y precio.
- Alta, búsqueda y edición de datos de catálogo.
- Stock inicial y su movimiento de apertura.
- Entrada de repuestos: aumenta existencias, registra precio y nota.
- Venta de repuestos: valida existencias, reduce stock, registra precio y nota.
- Historial de movimientos con fecha y producto.
- Dashboard: referencias, unidades, ventas registradas, ingreso potencial, stock bajo y top de productos vendidos.
- La operación de stock en el proyecto MVC utiliza actualización condicional y transacción de base de datos.

## Qué NO incluye / limitaciones

- Autenticación de usuarios, roles, trazabilidad individual por vendedor y permisos.
- Facturación fiscal, impuestos, pagos, cuentas por cobrar o inventario contable formal.
- Portal de Internet o sincronización entre sucursales.
- Garantías, etiquetas y escaneo de código de barras.
- Políticas completas de seguridad, respaldo automático probado, migraciones o infraestructura empresarial.

**NO usar el prototipo para operar Gutiérrez Group ni publicarlo en Internet.** Es una entrega académica local. El sistema empresarial online será una fase posterior, con controles adicionales y base de datos de producción.

## Orden para la exposición

1. Presentar el problema del control manual y los objetivos.
2. Mostrar el diagrama MVC, EF Core y SQLite en PowerPoint.
3. Demostrar `10 → 8 → 11` con una cremallera Explorer.
4. Mostrar el historial y las cifras del dashboard.
5. Explicar las limitaciones reales y la ruta hacia SIGIR Enterprise.

