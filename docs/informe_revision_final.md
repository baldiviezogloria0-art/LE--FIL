# Informe de revisión final – LE-FIL

**Fecha de revisión:** 20/12/2026  
**Rama de trabajo:** `fix/integracion-final-lefil` (creada desde `main`, commit base `ac045c6`)  
**Alcance:** Revisión técnica, corrección de seguridad, completado de reservas de clientes, carrito, perfil, panel administrativo, servicios informativos, documentación y pruebas automatizadas.

## 1. Diagnóstico inicial

Al auditar el repositorio `LE--FIL` antes de aplicar cambios se verificó:

- **Git:** `main` limpio y sincronizado con `origin/main` (`ac045c6`). No había cambios locales pendientes de otros integrantes.
- **Compilación y pruebas base:**
  - Backend: `dotnet restore`, `dotnet build` (0 errores, 0 advertencias), `dotnet test` (25/25 aprobadas).
  - Frontend: `npm ci`, `npm test` (14/14 aprobadas), `npm run build` OK.
- **Conectividad Supabase (solo lectura):**
  - `GET /api/health` respondió `{"estado":"disponible","servicio":"LE-FIL API","baseDatos":"disponible"}`.
  - `GET /api/catalogo/categorias` devolvió 7 categorías activas.
  - `GET /api/catalogo/productos` devolvió 6 productos activos.
- **Hallazgos críticos detectados:**
  1. No existían endpoints para que el cliente autenticado creara, consultara o cancelara sus propias reservas (`MisReservasController`).
  2. El script inicial `01_roles_y_permisos.sql` (y `99_datos_completos.sql`) asignaba el permiso `ventas.crear` al rol `CLIENTE`. Como `RequierePermisoAttribute` no excluía `CLIENTE`, un cliente podía llegar a acceder a endpoints operativos si ese permiso seguía activo en la base de datos.
  3. `Program.cs` no rechazaba el arranque cuando `Jwt:Key` contenía el placeholder `CAMBIAR_...` o tenía menos de 32 bytes.
  4. `CatalogoController` devolvía el stock bruto de `inventario` sin descontar las unidades comprometidas en reservas `PENDIENTE`/`CONFIRMADA`.
  5. `AjustesInventarioController` no validaba existencia de variante/ubicación, no usaba aislamiento `Serializable`, y permitía reducir el stock por debajo de las reservas activas.
  6. `AdminControllers.cs` protegía `/api/admin/favoritos` y `/api/admin/resenas` con `catalogo.ver` (permiso de solo lectura) en lugar de `catalogo.editar`.
  7. No existía `/api/auth/sesion` ni `/api/catalogo/ciudades` ni `/api/reportes/resumen` para soportar correctamente el perfil, las direcciones y el panel administrativo.
  8. En el frontend faltaban: edición del perfil, CRUD de direcciones, sección **Mis reservas**, botón **Reservar ahora** conectado al backend, flujo carrito → reserva, y vista del **Panel administrativo**.
  9. `docs/flujos_procesos.md` tenía tres enlaces rotos (`diagramas/...` en lugar de `diagrmas/...`).

## 2. Correcciones e implementaciones realizadas

### Backend (`backend/LEFil.Api/`)
- `Controllers/MisReservasController.cs` (nuevo):
  - `GET /api/clientes/mis-reservas` (solo del cliente autenticado vía JWT).
  - `GET /api/clientes/mis-reservas/{id}` (impide consultar reservas ajenas).
  - `POST /api/clientes/mis-reservas` (transacción `Serializable`, precios obtenidos desde BD, valida variantes/productos activos y stock libre descontando reservas activas).
  - `PUT /api/clientes/mis-reservas/{id}/cancelar` (solo permite cancelar reservas propias en estado `PENDIENTE` o `CONFIRMADA`).
- `Dtos/ReservaClienteDtos.cs` (nuevo): DTOs de solicitud y respuesta para reservas del cliente.
- `Program.cs`: validación estricta de `ConnectionStrings:LeFil`, `Jwt:Key` (≥32 bytes, sin placeholders `CAMBIAR_`), `Jwt:Issuer` y `Jwt:Audience`; serialización JSON de enums como texto (`JsonStringEnumConverter`).
- `Servicios/SeguridadService.cs`: métodos `ObtenerPermisosPorRolAsync` y `EsRolPersonalAutorizadoAsync`.
- `Servicios/RequierePermisoAttribute.cs`: bloquea explícitamente el rol `CLIENTE` (HTTP 403) en rutas administrativas y operativas aunque una BD previa contenga un permiso indebido.
- `Controllers/AuthController.cs`: manejo de `DbUpdateException` en registro y nuevo endpoint `GET /api/auth/sesion`.
- `Controllers/CatalogoAndProfileControllers.cs`: el catálogo público ahora devuelve `stock` (disponible descontando reservas activas), `stockTotal` y `stockReservado`; se añadió `GET /api/catalogo/ciudades`.
- `Controllers/AjustesInventarioController.cs`: valida variante/ubicación activa, usa transacción `Serializable` e impide dejar stock negativo o por debajo de reservas activas.
- `Controllers/BusinessControllers.cs`: redondeo de descuento de cupón a 2 decimales, validación de ubicación activa y transacción `Serializable` en compras.
- `Controllers/InventarioConsultasController.cs`: nuevo `GET /api/reportes/resumen` para los indicadores del panel administrativo.
- `Controllers/AdminControllers.cs`: `favoritos` y `resenas` ahora requieren `catalogo.editar`.

### Base de datos (`database/`)
- No se agregaron ni eliminaron tablas. Se conservan las **33 tablas base**, la **1 tabla incremental (`sesion_revocada`)** y las **2 vistas SQL (`vw_venta_totales`, `vw_compra_totales`)**.
- Se actualizó únicamente la definición en `database/datos_iniciales/01_roles_y_permisos.sql` y `99_datos_completos.sql` para que el rol `CLIENTE` no reciba `ventas.crear`. **No se modificó la base de datos compartida en Supabase**; esa revocación debe ejecutarla manualmente el responsable de BD tras aprobación del equipo.

### Frontend (`frontend/`)
- Nuevos servicios: `services/reservas.js`, `services/perfil.js`, `services/admin.js`, `services/serviciosTaller.js`.
- `services/auth.js`: consulta de sesión real (`/api/auth/sesion`), `isStaff` y `hasPermission`.
- `services/api.js`: manejo mejorado de errores HTTP (ValidationProblemDetails, `detail`, `title`, 401/403/404) y compatibilidad con `node --test`.
- `services/carrito.js`: sincronización de precios/stock con catálogo (`sincronizarItemConCatalogo`) y agrupación de variantes sin duplicados (`construirDetallesReserva`).
- `views/DetalleProducto.vue`: muestra existencias libres descontando reservas activas y conecta **Reservar ahora** con `POST /api/clientes/mis-reservas`.
- `views/CarritoView.vue`: verificación de precios/stock actualizados y flujo **Solicitar reserva** hacia `POST /api/clientes/mis-reservas`.
- `views/PerfilView.vue`: pestañas **Mis datos** (edición real), **Mis direcciones** (CRUD completo con ciudades de la API) y **Mis reservas** (listado, detalle y cancelación).
- `views/AdminPanelView.vue` (nuevo): panel administrativo con diseño LE-FIL y módulos controlados por permisos (Resumen, Usuarios, Clientes, Productos, Categorías, Variantes, Reservas, Ventas, Pagos, Inventario, Movimientos y Reportes).
- `views/ConfeccionView.vue` y `views/ArreglosView.vue`: validaciones reforzadas, aviso explícito de alcance informativo/demostrativo, copia/descarga de resumen y WhatsApp controlado por `VITE_WHATSAPP_NUMBER`.
- `router/index.js` y `components/MenuPrincipal.vue`: ruta protegida `/admin` y acceso directo a **Mis reservas** y **Administración** según rol.
- `components/ProductoCard.vue`: elimina el botón engañoso de favorito sin respaldo y muestra *Reservar* únicamente para productos reales.
- `.env.example`: documenta `VITE_WHATSAPP_NUMBER`.

### 2.1 Revisión técnica final (correcciones de esta iteración)

**Git y finales de línea.** La copia de trabajo tenía 143 archivos con CRLF mientras el repositorio versiona LF. Se verificó que, ignorando finales de línea, no existía ninguna diferencia de contenido; se restauró el formato del repositorio y `git status` quedó limpio. No se incluyó ningún cambio masivo de formato.

**Permisos de escritura en rutas CRUD genéricas.** `CrudController` exponía POST, PUT y DELETE a cualquier usuario que pasara el permiso de lectura de la clase. Así, `ventas.ver` permitía crear o borrar reservas, detalles de venta, pagos y cupones de venta, e `inventario.ver` permitía modificar inventarios, movimientos y kardex, todo sin las validaciones ni las transacciones de los controladores operativos. Correcciones:
- Cada controlador administrativo declara su permiso de escritura (`usuarios.gestionar`, `catalogo.editar` o `envios.gestionar`). Sin permiso declarado, la escritura queda bloqueada.
- Las tablas operativas (reservas, detalles de reserva, detalles de venta, ventas-cupones, pagos, detalles de compra, inventarios, movimientos, controles y kardex) solo admiten lectura por esta ruta; responden HTTP 405 y remiten a su módulo operativo.
- Las escrituras sin permiso propio responden HTTP 403. La lectura sigue dependiendo del permiso de la clase.

**Control de vencimiento de reservas (sin tablas nuevas).** Ninguna reserva pasaba a `VENCIDA` y el stock comprometido ignoraba `FechaVencimiento`. Correcciones:
- Nuevo servicio `Servicios/ReservaVigencia.cs`. Una reserva compromete stock solo si está en `PENDIENTE` o `CONFIRMADA` y su fecha de vencimiento no ha pasado.
- `MarcarVencidasAsync` pasa a `VENCIDA` las reservas activas vencidas. Es idempotente y se ejecuta dentro de la transacción de cada operación que depende de stock (reservas, ventas, ajustes y reservas de clientes), así como al consultar reservas y reportes. También existe `POST /api/reservas/vencer` (permiso `ventas.crear`).
- El stock disponible del catálogo público, las validaciones de reserva, venta y ajuste, y el indicador de reservas activas usan el mismo criterio de vigencia; por eso el stock se libera aunque el barrido aún no haya corrido.
- Una reserva `VENCIDA` no puede reactivarse desde administración; una reserva `CONVERTIDA_VENTA` no puede modificarse; una reserva activa no puede crearse con fecha de vencimiento pasada, y el estado `CONVERTIDA_VENTA` no puede asignarse manualmente.
- Una venta que referencia una reserva vencida o inactiva se rechaza sin descontar stock.

**Formulario de ventas multi-producto y conversión de reservas.** El formulario del panel admite varias variantes con sus cantidades y muestra un total referencial. Al seleccionar una reserva activa se cargan automáticamente su cliente y todas sus variantes y cantidades, que no pueden editarse. Desde la pestaña **Reservas** puede usarse **Convertir en venta**, que abre el formulario ya cargado. La lógica está en `services/ventasAdmin.js` (sin dependencias de Vue) y replica las reglas del backend.

**Secciones por rol.** La lista de secciones del panel se movió a `services/permisosAdmin.js` para poder probarla. ADMINISTRADOR ve todo; VENDEDOR ve operación, inventario y reportes, pero no usuarios ni clientes; CLIENTE no ve ninguna sección.

**Pruebas nuevas.** Backend: `AutorizacionYVigenciaTests.cs` (15 pruebas). Frontend: `tests/ventasAdmin.test.js` (12) y `tests/permisosAdmin.test.js` (5). Cuatro de las cinco pruebas de escritura genérica fallan con el código anterior, lo que confirma que detectan el problema original.

## 3. Resultados de pruebas automatizadas

| Suite | Comando | Resultado |
|---|---|---|
| Backend (.NET 10 / xUnit) | `dotnet restore && dotnet build && dotnet test` | **Aprobado** – 48/48 pruebas superadas (33 previas + 15 nuevas). Ver nota de entorno |
| Frontend (Node test runner) | `npm test` | **Aprobado** – 36/36 pruebas superadas (19 previas + 17 nuevas) |
| Frontend build (Vite) | `npm run build` | **Aprobado** – compilación de producción sin errores |
| Enlaces Markdown en `docs/` | Script PowerShell de verificación | **Aprobado** – 0 enlaces rotos tras corregir `flujos_procesos.md` |

**Nota de entorno.** En la sesión de revisión no había acceso a NuGet, así que `dotnet restore` no pudo descargar paquetes. El backend se compiló desde el código fuente y las pruebas xUnit se ejecutaron con un arnés que reutiliza las DLL del build previo, sin cambiar el código de pruebas. Antes de presentar debe ejecutarse `dotnet restore && dotnet build && dotnet test` en una máquina con acceso a NuGet.

## 4. Estado de las 30 tareas principales (LF-01 a LF-30)

| Rango | Integrante | Tareas | Estado técnico actual |
|---|---|---|---|
| LF-01 a LF-05 | Gloria | Requisitos, casos de uso, flujos, criterios y seguimiento | Documentos actualizados, enlaces corregidos y documentos finales creados. |
| LF-06 a LF-10 | Alex | Identidad visual, inicio, catálogo, detalle y responsive | Integrados en Vue.js preservando la paleta y tipografía LE-FIL. |
| LF-11 a LF-15 | Ángel | Estructura Vue, navegación, auth, perfil/direcciones y reservas | Completados y compilados; falta evidencia visual manual con usuarios ficticios en Supabase. |
| LF-16 a LF-20 | Julieth | API, auth/JWT, usuarios/roles, clientes/direcciones y catálogo | Completados y reforzados (clave JWT segura, `/api/auth/sesion`, bloqueo de `CLIENTE` en rutas admin). |
| LF-21 a LF-25 | Neysa | Reservas, ventas/pagos, inventario, ajustes y reportes | Completados y reforzados (`MisReservasController`, protección de stock reservado, `/api/reportes/resumen`). |
| LF-26 a LF-30 | Ryan | Modelo, scripts, claves, datos iniciales y consultas | Verificados: 33 tablas base + `sesion_revocada` + 2 vistas + 14 enums. Pendiente revocar `ventas.crear` al rol `CLIENTE` en Supabase si está presente. |

## 5. Limitaciones, riesgos y recomendaciones

1. **Permiso `ventas.crear` en Supabase compartido:** el código ya bloquea a `CLIENTE` en `RequierePermisoAttribute`, pero se recomienda que Ryan confirme y revoque ese permiso en la tabla `rol_permiso` de Supabase previa autorización del equipo.
2. **Pruebas integrales con escritura en Supabase:** no se ejecutaron registros/reservas/ventas reales para no alterar datos compartidos sin autorización. Deben ejecutarse con datos ficticios antes de la presentación.
3. **Confección y arreglos:** se mantienen informativos/demostrativos porque el esquema aprobado no incluye tablas de órdenes a medida, medidas ni materiales.
4. **Número de WhatsApp:** `VITE_WHATSAPP_NUMBER` permanece vacío, por lo que el enlace directo a WhatsApp está deshabilitado hasta definir un número oficial.
5. **Credenciales locales:** en el equipo local `dotnet user-secrets` ya estaba configurado; nunca debe subirse esa información a GitHub. Si la contraseña de Supabase es débil, se recomienda rotarla fuera del repositorio.
6. **Pruebas unitarias con EF Core InMemory:** no validan bloqueos de concurrencia reales de PostgreSQL ni restricciones `CHECK`/`FK`; deben complementarse con pruebas manuales sobre Supabase.
7. **Dependencia `Microsoft.OpenApi`:** el proyecto usa `Microsoft.OpenApi` 2.7.5 explícitamente, por lo que la compilación actual no muestra la advertencia `NU1903` reportada en documentación histórica.
8. **Vencimiento de reservas:** el barrido se ejecuta al operar sobre reservas, ventas, ajustes y reportes, y mediante `POST /api/reservas/vencer`. No hay un proceso programado; una reserva vencida sin operaciones posteriores conserva el estado `PENDIENTE` o `CONFIRMADA` en la base de datos, aunque ya no compromete stock.
9. **Verificación visual:** el formulario de ventas y la conversión de reservas compilan y tienen pruebas de lógica, pero no se probaron en navegador con datos reales.


## Actualización de cierre – 20/12/2026

La integración funcional se incorporó a `main` mediante el [PR #42](https://github.com/baldiviezogloria0-art/LE--FIL/pull/42), commit `9dbf53a`. Los resultados históricos se conservan y se distinguen de la aceptación manual pendiente de evidencias. Véase [matriz de pruebas finales](matriz_pruebas_finales.md).
