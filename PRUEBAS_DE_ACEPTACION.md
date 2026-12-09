# Casos de prueba SIGIR 1.0

Estos son **casos para ejecutar en Visual Studio**, no evidencia de pruebas ASP.NET ya realizadas. Tildar solamente después de observar el resultado en Windows.

- [ ] **T01 — Inicio:** la solución compila con `dotnet build` y la web abre sin excepciones.
- [ ] **T02 — Alta:** registrar CRE-EXP-001 con 10 unidades, precio L 20,000; verificar listado.
- [ ] **T03 — Unicidad:** crear otro producto con CRE-EXP-001; verificar rechazo.
- [ ] **T04 — Búsqueda:** buscar `Explorer` y localizar CRE-EXP-001.
- [ ] **T05 — Venta válida:** vender 2, precio L 20,000; stock termina en 8 y venta suma L 40,000.
- [ ] **T06 — Venta inválida:** intentar vender 99 cuando stock es 8; rechazar y no modificar.
- [ ] **T07 — Entrada:** ingresar 3, stock 11.
- [ ] **T08 — Historial:** aparecen apertura + venta + entrada, con producto, cantidad, fecha y tipo.
- [ ] **T09 — Edición:** cambiar descripción/precio del producto; el stock permanece 11.
- [ ] **T10 — Persistencia:** cerrar y reabrir la aplicación; stock sigue en 11.
- [ ] **T11 — Dashboard:** mostrar referencias, stock, ventas, ingreso potencial y más vendidos.
- [ ] **T12 — Campo inválido:** no aceptar precio de venta 0 ni cantidad negativa.

## Prueba de respaldo offline (separada de MVC)

- [x] Archivo HTML construido y JS analizado sintácticamente con Node.js.
- [ ] Abre en Chrome/Edge del equipo del estudiante.
- [ ] Registro, venta y entrada comprobados en navegador del estudiante.
- [ ] Confirmar stock 10 → 8 → 11.
- [ ] Confirmar búsqueda, modificación de precio y CSV.

