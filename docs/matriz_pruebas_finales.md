# Matriz de pruebas finales – LE-FIL

**Leyenda de estados:** `Aprobado` (ejecutado con evidencia real), `Fallido`, `Pendiente` (no ejecutado aún en entorno integrado/UI), `Bloqueado`.

| ID | Módulo | Caso de prueba | Tipo | Resultado | Evidencia / Observación |
|---|---|---|---|---|---|
| PF-01 | Compilación | Backend `dotnet restore` y `dotnet build` | Automatizada | **Aprobado** | 0 errores, 0 advertencias (.NET 10). |
| PF-02 | Compilación | Frontend `npm ci` y `npm run build` | Automatizada | **Aprobado** | Build de producción Vite exitoso (71 módulos). |
| PF-03 | Salud / BD | `GET /api/health` con Supabase compartido | Integración (solo lectura) | **Aprobado** | `estado: "disponible"`, `baseDatos: "disponible"`. |
| PF-04 | Catálogo | `GET /api/catalogo/categorias` y `productos` | Integración (solo lectura) | **Aprobado** | 7 categorías y 6 productos reales devueltos desde Supabase. |
| PF-05 | Auth | Registro asigna rol `CLIENTE` y rechaza correo duplicado | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.Registro_CreaClienteConRolClienteYRechazaCorreoDuplicado`. |
| PF-06 | Auth | Rechazo de contraseña insegura | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.Registro_RechazaContrasenaInsegura`. |
| PF-07 | Auth | Login rechaza clave incorrecta y usuario inactivo | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.Login_RechazaCredencialesIncorrectasYUsuarioInactivo`. |
| PF-08 | Seguridad | `RequierePermiso` bloquea rol `CLIENTE` incluso con permiso en BD | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.RequierePermiso_RechazaClienteAunqueTengaPermisoEnTabla`. |
| PF-09 | Reservas cliente | Crear reserva propia con precio de servidor y cancelar | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.MisReservas_CreaConPrecioDeServidorYPermiteCancelar`. |
| PF-10 | Reservas cliente | Impedir consulta/cancelación de reserva ajena | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.MisReservas_ImpideConsultarOCancelarReservaAjena`. |
| PF-11 | Reservas cliente | Rechazar stock insuficiente y variantes duplicadas | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.MisReservas_RechazaStockInsuficienteYVariantesDuplicadas`. |
| PF-12 | Reservas operativas | Rechazar reserva sobre stock apartado y aceptar disponible | Unitaria (xUnit) | **Aprobado** | `OperacionesBackendTests` (2 pruebas aprobadas). |
| PF-13 | Ventas | Rechazar venta sobre stock reservado y convertir reserva | Unitaria (xUnit) | **Aprobado** | `OperacionesBackendTests` (2 pruebas aprobadas). |
| PF-14 | Pagos | Actualizar método, estado y referencia de pago | Unitaria (xUnit) | **Aprobado** | `OperacionesBackendTests.ActualizarPago_CambiaMetodoEstadoYReferencia`. |
| PF-15 | Inventario | Rechazar salida negativa y salida bajo stock reservado | Unitaria (xUnit) | **Aprobado** | `AuthAndReservasClienteTests.AjusteInventario_RechazaSalidaNegativaOReducirPorDebajoDeReservas`. |
| PF-16 | Catálogo admin | Servicios de categorías y productos (CRUD y validaciones) | Unitaria (xUnit) | **Aprobado** | `CategoriaServiceTests` (8) y `ProductoServiceTests` (12). |
| PF-17 | Carrito frontend | Agregar, acumular, límites de stock, corrupción storage, sincronización y payload sin duplicados | Unitaria (`node --test`) | **Aprobado** | `tests/carrito.test.js` (9 pruebas aprobadas). |
| PF-18 | Frontend helpers | Normalización de enums, imágenes locales, permisos y validaciones de confección/arreglos | Unitaria (`node --test`) | **Aprobado** | `catalogo.test.js` (3), `coleccionDemo.test.js` (1), `imagenesCatalogo.test.js` (2), `auth.test.js` (1), `serviciosTaller.test.js` (3). |
| PF-19 | Documentación | Verificación de enlaces relativos en `README.md` y `docs/*.md` | Script automatizado | **Aprobado** | 0 enlaces rotos (corregidos los 3 de `diagrmas/*.png`). |
| PF-20 | E2E UI + Supabase | Registro, login, logout/revocación, reserva real, cancelación y panel admin en navegador con datos ficticios | Integral E2E | **Pendiente** | No se ejecutaron escrituras en la BD compartida ni capturas UI sin autorización. |
| PF-21 | BD Supabase | Confirmar revocación de `ventas.crear` al rol `CLIENTE` en `rol_permiso` | Verificación SQL | **Pendiente** | Requiere ejecución autorizada por el responsable de BD (Ryan). |
| PF-22 | WhatsApp | Envío real por WhatsApp desde Confección y Arreglos | Manual | **Bloqueado** | Pendiente de definir `VITE_WHATSAPP_NUMBER` oficial del taller. |
| PF-23 | Permisos CRUD | Escritura genérica bloqueada en tablas operativas (reservas, pagos, inventarios) incluso con `ventas.ver` o `inventario.ver` | Unitaria (xUnit) | **Aprobado** | `AutorizacionYVigenciaTests.CrudGenerico_UsuarioConSoloLectura_NoPuedeCrearEnTablaOperativa`, `CrudGenerico_VendedorTampocoPuedeEscribirTablasOperativas`, `CrudGenerico_BorrarYEditarTablaOperativaSeBloquea` (HTTP 405, sin cambios en BD). |
| PF-24 | Permisos CRUD | Escritura en tablas administrativas exige su permiso propio | Unitaria (xUnit) | **Aprobado** | `CrudGenerico_EscrituraRequiereSuPermisoPropio` (403 sin `catalogo.editar`, 201 con él). |
| PF-25 | Roles | Filtro `RequierePermiso` por rol: cliente, consultor, vendedor y administrador | Unitaria (xUnit) | **Aprobado** | `CrudGenerico_LecturaSinPermisoEsRechazadaPorElFiltro`, `OperacionesDeVenta_SoloPermitidasAPersonalConPermisoCrear`, `RolAdministrador_PuedeEscribirCatalogoYUsuariosSegunSuPermiso`. |
| PF-26 | Vencimiento | Reserva vencida libera stock para nueva reserva, ajuste y catálogo | Unitaria (xUnit) | **Aprobado** | `ReservaVencida_LiberaStockParaNuevaReserva`, `ReservaVencida_NoCuentaComoStockComprometidoAunSinBarrido`, `ReservaVencida_NoBloqueaUnAjusteDeSalida`. |
| PF-27 | Vencimiento | Venta desde reserva vencida rechazada; reserva vencida no reactivable; convertida no modificable; activa con fecha pasada no creada | Unitaria (xUnit) | **Aprobado** | `VentaDesdeReservaVencida_EsRechazada`, `ReservaVencida_NoSePuedeReactivarDesdeAdministracion`, `ReservaConvertida_NoSePuedeModificarDesdeAdministracion`, `ReservaActivaConVencimientoPasado_NoSeCrea`. |
| PF-28 | Vencimiento | Barrido `POST /api/reservas/vencer` marca solo las activas vencidas y es idempotente | Unitaria (xUnit) | **Aprobado** | `EndpointVencer_MarcaSoloLasReservasVencidas`. |
| PF-29 | Ventas panel | Formulario multi-producto, carga de reserva, conversión íntegra y validaciones | Unitaria (`node --test`) | **Aprobado** | `tests/ventasAdmin.test.js` (12 pruebas). |
| PF-30 | Roles panel | Secciones visibles por rol: ADMINISTRADOR, VENDEDOR, CLIENTE, consultor y sin sesión | Unitaria (`node --test`) | **Aprobado** | `tests/permisosAdmin.test.js` (5 pruebas). |
| PF-31 | Compilación | Backend `dotnet build` y `dotnet test` en el entorno de revisión | Automatizada | **Aprobado (arnés)** | 48/48 pruebas con arnés offline: NuGet no accesible. Repetir con `dotnet test` en máquina con acceso a NuGet. |
| PF-32 | Compilación | Frontend `npm test` (36/36) y `npm run build` | Automatizada | **Aprobado** | Vite compila sin errores tras los cambios del panel. |
| PF-33 | Panel ventas | Registrar venta multi-producto y convertir reserva desde el navegador | E2E manual | **Pendiente** | Requiere datos ficticios en un entorno autorizado. |
| PF-34 | Registro/API | Mensajes de errores, sesión y petición anónima | Automatizada frontend | **Aprobado** | 41/41 pruebas totales (5 nuevas); 17 componentes Vue compilados individualmente. Ver [corrección de registro](correccion_registro.md). |
| PF-35 | Catálogo | Traducción EF Core de cálculo de stock comprometido | Revisión de código | **Corregido en main** | PR #42, commit `9dbf53a`: consulta de stock usa conjunto de detalles comprometidos y fecha UTC fuera de la expresión. Repetir GET con Supabase y adjuntar respuesta. |

**Corte:** 20/12/2026. Los resultados PF-01 a PF-33 corresponden a la revisión histórica; PF-31 se realizó con arnés offline y el backend posterior al registro requiere una nueva ejecución con NuGet. La coordinadora reportó el funcionamiento final; no se adjuntaron evidencias E2E de todos los módulos. No declarar aprobados los casos pendientes sin evidencia.
