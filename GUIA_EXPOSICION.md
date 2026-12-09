# SIGIR 1.0 — Guion para presentar el martes 8 de diciembre de 2026

**Duración sugerida:** 5–7 minutos + preguntas. Evitá declarar como implementadas las funcionalidades aún no verificadas. Si el proyecto compila y pasa las pruebas, podés hablar en presente; si no, hablá de prototipo y plan.

## Diapositiva 1 — Presentación (30 s)

«Buenas tardes, ingeniero. Mi proyecto se llama SIGIR, Sistema de Gestión de Inventario y Repuestos. Surge de una necesidad de Gutiérrez Group: administrar las entradas y salidas de repuestos, reducir errores y tener información útil para la gerencia».

## Diapositiva 2 — Diagnóstico (40 s)

«Cuando el inventario se controla con registros dispersos, podemos tener diferencias de stock, duplicidad y retrasos al buscar piezas. La tecnología debe responder al problema de negocio, no ser solo una compra de computadoras».

## Diapositiva 3 — Objetivo y alcance (40 s)

«El alcance de la primera versión contempla catálogo de productos, registro de entradas, registro de ventas y consulta de indicadores. Se excluye por ahora la facturación fiscal y el acceso multiusuario para concentrarnos en una base funcional».

## Diapositiva 4 — Arquitectura (50 s)

«La solución se organiza en MVC: modelos para representar los datos, vistas para interactuar y controladores para responder a las solicitudes. Entity Framework Core conecta la aplicación con SQLite, una base local apropiada para la etapa académica».

## Diapositiva 5 — Demostración (90–120 s)

«Registraré una cremallera para Ford Explorer con 10 unidades. Luego venderé 2, por lo que el stock quedará en 8. Por último, registraré una entrada de 3 y obtendré 11 unidades. El historial conservará las operaciones y el dashboard actualizará las cifras».

**Demostración en vivo:** abrir navegador, inventario, venta, entrada, movimientos, dashboard. Tener anotados los códigos y precios.

## Diapositiva 6 — Validación y valor (40 s)

«La validación más importante es impedir ventas mayores que las existencias y conservar trazabilidad de las operaciones. Esto aporta control y ayuda a la toma de decisiones».

## Diapositiva 7 — Gobierno de TI y próximos pasos (50 s)

«SIGIR inicia como ejercicio académico local, pero diseñamos una ruta para que en el futuro pueda usarse en la empresa: seguridad por usuarios y roles, respaldo automatizado, base de datos multiusuario, auditoría y servicio online. No estamos afirmando que esos componentes ya existan».

## Diapositiva 8 — Cierre (20 s)

«El aprendizaje central es que una solución tecnológica debe partir de una necesidad real, apoyarse en procesos claros y demostrar resultados medibles. Con SIGIR buscamos que la información sobre inventario y ventas sea más confiable».

## Preguntas que podría hacer el ingeniero

**¿Por qué MVC?** Por separación de responsabilidades, facilidad de mantenimiento y simplicidad para un proyecto individual.

**¿Por qué SQLite?** Es liviana y no requiere un servidor de base de datos; ideal para una primera demostración local. Para una implementación empresarial multiusuario se evaluará PostgreSQL o SQL Server.

**¿Cómo evitás vender más de lo disponible?** Validamos cantidad y se utiliza actualización condicional dentro de una transacción de base de datos junto con el registro del movimiento (solo si se verifica que compile y opere).

**¿El sistema ya está listo para la empresa?** No. Es un MVP académico sin autenticación, control de roles, alta disponibilidad ni políticas de respaldo empresarial. Nunca debe presentarse como producto listo para operar un negocio real.

**¿Dónde están los principios de la clase?** Gestión de TI: resolver problemas y medir resultados; control interno: registro de operaciones; gobierno: priorización por objetivos del negocio y plan de evolución tecnológica.

