# RESUMEN_BACKEND.md

## 1. Contexto revisado

- Rama de trabajo creada para no tocar `main`: `feature/backend-julieth-tareas`.
- Rama actual al iniciar: `main` (actualizada con `origin/main`).
- Cambio local previo que no se eliminó: `backend/.env.example` (sin seguimiento).
- Backend revisado: controladores, `Program.cs`, `LeFilDbContext.cs`, modelos, DTOs, `appsettings.json` (no existía en el repo), scripts SQL y datos iniciales.
- Frontend: solo contiene `.gitkeep`; no hay rutas frontend que ajustar.

## 2. Funcionalidades que ya estaban desarrolladas

- Registro de cliente e inicio de sesión con JWT (`POST /api/auth/registro`, `POST /api/auth/login`).
- Hash de contraseñas con `PasswordHasher`.
- Catálogo público de productos activos (`GET /api/catalogo/productos`).
- Perfil del usuario autenticado (`GET/PUT /api/clientes/mi-perfil`).
- CRUD genérico para varias tablas administrativas (`/api/admin/...`).
- Registro de ventas y compras con actualización de stock/kardex.
- Ajuste manual de inventario.
- Configuración base de EF Core + Npgsql + enums PostgreSQL.
- Esquema PostgreSQL con 33 tablas y 2 vistas, más datos iniciales.

## 3. Funcionalidades agregadas/completadas

### Tarea 1: Autenticación y autorización
- Se agregó cierre de sesión real: `POST /api/auth/logout`.
- Se agregó revocación persistente de tokens en la tabla `sesion_revocada` (script incremental `database/scripts/11_sesiones_revocadas.sql` y modelo `SesionRevocada`).
- Los JWT ahora incluyen `jti` para poder invalidar la sesión al cerrar sesión.
- Se agregó validación de contraseña (mínimo 8 caracteres, al menos una letra y un número).
- Se mantiene verificación de correo duplicado y usuario inactivo.
- Se agregó middleware que rechaza tokens revocados o usuarios inactivos en rutas autenticadas.
- Se agregó autorización por permisos reales de PostgreSQL (`rol`, `permiso`, `rol_permiso`) con el atributo `RequierePermiso`.
- Las rutas administrativas/operativas ya no dependen solo del rol del token; se valida el permiso en base de datos (los cambios de rol/permiso/estado afectan sesiones existentes).
- Swagger configurado con esquema Bearer para probar rutas protegidas.

### Tarea 2: Usuarios y roles
- Se creó `UsuariosAdminController` con DTOs (no se expone `Usuario` ni `PasswordHash`).
- Funciones: listar, consultar por ID, crear usuario administrativo, actualizar datos, cambiar rol y cambiar estado (activar/desactivar).
- Validaciones: correo duplicado, rol existente/activo, contraseña válida, último administrador activo protegido.
- No se elimina usuario físicamente; se usa estado ACTIVO/INACTIVO.
- Roles/permisos siguen disponibles por `/api/admin/roles`, `/api/admin/permisos` y `/api/admin/roles-permisos` (protegidos por permiso `usuarios.gestionar`).

### Tarea 3: Clientes y direcciones
- Se creó `ClientesAdminController` específico (listar, consultar por ID, registrar, actualizar, listar direcciones por cliente).
- Se creó `MisDireccionesController` para que el cliente gestione solo sus propias direcciones (`/api/clientes/mis-direcciones`).
- Se creó `DireccionesAdminController` para administración.
- Validaciones: cliente/ciudad existentes, pertenencia de dirección al cliente autenticado, manejo de dirección principal, conflicto al eliminar dirección con envíos asociados.

### Tarea 4: Productos y categorías
- Se creó `CategoriasAdminController` con validación de nombre duplicado y manejo de estado.
- Se creó `ProductosAdminController` con validación de categoría/marca existentes y estado.
- Se agregó endpoint de cambio de estado de producto: `PUT /api/admin/productos/{id}/estado`.
- Se creó `VariantesAdminController` para validar precio/costo no negativos, SKU duplicado y relaciones.
- Catálogo público mantiene ruta existente y agrega: filtro por `idCategoria`, detalle por ID y ruta por categoría.
- El catálogo público muestra solo productos activos y variantes activas.

## 4. Errores corregidos

- El CRUD genérico no manejaba bien claves primarias compuestas/no simples: se reforzó la validación de clave primaria simple y se dejó mensaje claro para casos especiales. (En el esquema actual no se detectaron tablas con PK compuesta; `rol_permiso` usa PK simple `id_rol_permiso`).
- Rutas administrativas protegidas solo por rol en token: ahora usan permisos de BD y también se bloquean tokens revocados/usuarios inactivos.
- No existía logout real: antes no se invalidaba sesión.
- Faltaba Swagger con autorización Bearer.
- Faltaba controlador administrativo completo de usuarios (solo existía listado).
- Faltaban endpoints claros para direcciones del cliente y direcciones por cliente.
- Faltaban validaciones de negocio en productos/categorías/variantes (relaciones, precio/costo negativos, duplicados básicos).
- Se creó `appsettings.json` con valores de ejemplo/placeholders (sin secretos reales) porque el proyecto no lo traía versionado.

## 5. Archivos modificados

- `backend/LEFil.Api/Program.cs`
- `backend/LEFil.Api/Controllers/AuthController.cs`
- `backend/LEFil.Api/Controllers/AdminControllers.cs`
- `backend/LEFil.Api/Controllers/CrudController.cs`
- `backend/LEFil.Api/Controllers/CatalogoAndProfileControllers.cs`
- `backend/LEFil.Api/Controllers/BusinessControllers.cs`
- `backend/LEFil.Api/Controllers/AjustesInventarioController.cs`
- `backend/LEFil.Api/Data/LeFilDbContext.cs`
- `backend/LEFil.Api/Dtos/Requests.cs`
- `backend/LEFil.Api/README.md` (pendiente de ajuste menor si se requiere; ver nota)

## 6. Archivos nuevos creados

- `backend/LEFil.Api/Servicios/SeguridadService.cs`
- `backend/LEFil.Api/Servicios/RequierePermisoAttribute.cs`
- `backend/LEFil.Api/Controllers/UsuariosAdminController.cs`
- `backend/LEFil.Api/Controllers/ClientesAdminController.cs`
- `backend/LEFil.Api/Controllers/DireccionesController.cs`
- `backend/LEFil.Api/Controllers/CatalogoAdminControllers.cs`
- `backend/LEFil.Api/Models/SesionRevocada.cs`
- `database/scripts/11_sesiones_revocadas.sql`
- `backend/LEFil.Api/appsettings.json` (plantilla local con placeholders, sin secretos reales)
- `docs/RESUMEN_BACKEND.md`

## 7. Rutas nuevas/agregadas

### Auth
- `POST /api/auth/logout` (nueva)

### Usuarios admin
- `GET /api/admin/usuarios`
- `GET /api/admin/usuarios/{id}`
- `POST /api/admin/usuarios`
- `PUT /api/admin/usuarios/{id}`
- `PUT /api/admin/usuarios/{id}/rol`
- `PUT /api/admin/usuarios/{id}/estado`

### Clientes/direcciones
- `GET /api/admin/clientes`
- `GET /api/admin/clientes/{id}`
- `POST /api/admin/clientes`
- `PUT /api/admin/clientes/{id}`
- `GET /api/admin/clientes/{id}/direcciones`
- `GET /api/clientes/mis-direcciones`
- `POST /api/clientes/mis-direcciones`
- `PUT /api/clientes/mis-direcciones/{id}`
- `DELETE /api/clientes/mis-direcciones/{id}`
- `GET /api/admin/direcciones` (mantenida, ahora con controlador específico)
- `GET /api/admin/direcciones/{id}`
- `POST /api/admin/direcciones`
- `PUT /api/admin/direcciones/{id}`
- `DELETE /api/admin/direcciones/{id}`

### Productos/categorías/catálogo
- `GET /api/catalogo/productos/{id}`
- `GET /api/catalogo/productos/categorias/{idCategoria}`
- `GET /api/catalogo/productos?idCategoria=...` (filtro)
- `PUT /api/admin/productos/{id}/estado`
- CRUD específico de `/api/admin/categorias` (misma ruta base, implementación específica)
- CRUD específico de `/api/admin/productos` (misma ruta base, implementación específica)
- CRUD específico de `/api/admin/variantes` (misma ruta base, implementación específica)

## 8. Cómo funciona inicio y cierre de sesión

1. **Registro** (`POST /api/auth/registro`): valida datos/contraseña, verifica correo duplicado, crea usuario con rol `CLIENTE`, crea registro en `cliente` y devuelve JWT.
2. **Login** (`POST /api/auth/login`): busca usuario por correo, verifica que esté ACTIVO, valida contraseña con hash, verifica rol activo y devuelve JWT.
3. **Logout** (`POST /api/auth/logout`): requiere token Bearer; lee el `jti` y la expiración del token y guarda un registro en `sesion_revocada`. Desde ese momento el token queda inválido.

## 9. Cómo funciona JWT

- Se genera en `SeguridadService.GenerarToken`.
- Claims incluidos: `NameIdentifier` (id usuario), `Name` (correo), `Role` (rol actual al emitir), `Jti` (identificador único del token).
- Configuración en `appsettings.json`: `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpirationHours`.
- Swagger permite probar con `Authorize` usando: `Bearer {token}`.
- Validación en cada request autenticada:
  - JWT válido (firma, issuer, audience, expiración).
  - Middleware verifica que el `jti` no esté revocado y que el usuario siga ACTIVO.
  - `RequierePermiso` verifica permisos reales en PostgreSQL para el rol actual del usuario.

## 10. Cómo se administran roles y permisos

- Tablas usadas: `rol`, `permiso`, `rol_permiso`, `usuario`.
- Los permisos se consultan en BD por el rol actual del usuario (`SeguridadService.TienePermisoAsync`).
- El rol `ADMINISTRADOR` mantiene acceso total (según regla de servicio), y además la BD tiene permisos asignados.
- Endpoints de administración:
  - `/api/admin/roles`
  - `/api/admin/permisos`
  - `/api/admin/roles-permisos`
- Gestión de usuario/rol: `/api/admin/usuarios/{id}/rol` y `/api/admin/usuarios/{id}/estado`.

## 11. Cómo se conectan los modelos con PostgreSQL

- EF Core usa `Npgsql.EntityFrameworkCore.PostgreSQL`.
- `LeFilDbContext` convierte nombres C# PascalCase a snake_case (ej. `IdProducto` -> `id_producto`, `SesionRevocada` -> `sesion_revocada`).
- Enums de C# se mapean a enums PostgreSQL con `MapEnum` en `Program.cs`.
- La conexión se lee de `ConnectionStrings:LeFil`.
- La API no crea/elimina tablas al iniciar; se usan scripts SQL del proyecto.

## 12. Cómo probar endpoints desde Swagger

1. Configurar `appsettings.json` o User Secrets con la conexión PostgreSQL real y una clave JWT segura (mínimo 32 caracteres).
2. Ejecutar el script SQL incremental `database/scripts/11_sesiones_revocadas.sql` en la BD de desarrollo (además del esquema/datos base si la BD está vacía).
3. En `backend/LEFil.Api` ejecutar:
   - `dotnet restore`
   - `dotnet build`
   - `dotnet run`
4. Abrir Swagger en la URL local mostrada por la terminal (`/swagger`).
5. Hacer login en `POST /api/auth/login` y copiar el `token`.
6. Pulsar **Authorize** e ingresar: `Bearer {token}`.
7. Probar endpoints protegidos (usuarios, clientes, productos, etc.).
8. Probar logout con `POST /api/auth/logout` y luego reutilizar el mismo token (debe responder 401).

## 13. Pruebas ejecutadas y resultados

### Ejecutadas (real)
- `dotnet restore` (implícito al compilar): OK.
- `dotnet build` en `backend/LEFil.Api`: **OK** (compila). 
  - Advertencia NU1903 por vulnerabilidad conocida en dependencia transitiva `Microsoft.OpenApi` 2.3.0 (no modificada; viene del paquete Swashbuckle actual del proyecto).

### No ejecutadas (bloqueo de entorno)
- `dotnet run` y pruebas HTTP/Swagger contra BD: **NO ejecutadas**.
- **Motivo exacto:** PostgreSQL está escuchando en `localhost:5432`, pero no hay credenciales disponibles en el entorno para conectarse (no hay `appsettings.Development.json` ni User Secrets configurados con contraseña real; la conexión en `appsettings.json` es placeholder). Intento de conexión con `psql -U postgres` falló por autenticación (`Peer authentication failed`) y no hay acceso `sudo`.
- También se requiere una base de datos de desarrollo/pruebas con el esquema y datos iniciales cargados (incluyendo el script incremental `11_sesiones_revocadas.sql`). No se creó ni modificó ninguna BD porque no hay acceso autenticado y para evitar tocar datos reales.

### Pruebas funcionales recomendadas (pendientes de ejecutar en BD de desarrollo)
- Auth: registro, login correcto, login contraseña incorrecta, login usuario inactivo, ruta protegida sin token, ruta admin como cliente, logout, reutilizar token tras logout.
- Usuarios: crear, listar, consultar por ID, modificar, cambiar rol, activar/desactivar, correo duplicado, verificar efecto de cambios de rol/permiso.
- Clientes: registrar, consultar, modificar, registrar dirección, actualizar dirección, consultar direcciones, acceso a datos de otro cliente sin autorización.
- Productos: crear categoría, crear producto, consultar, actualizar, cambiar estado, catálogo, filtrar por categoría, datos inválidos.

## 14. Configuraciones manuales necesarias

- Configurar conexión PostgreSQL real en `appsettings.json` local o (recomendado) en .NET User Secrets / variables de entorno. No usar contraseñas reales en archivos versionados.
- Configurar `Jwt:Key` con una clave larga y segura (User Secrets recomendado).
- Ejecutar en BD de desarrollo:
  1. `database/scripts/99_schema_completo.sql` (si la BD está vacía)
  2. `database/datos_iniciales/99_datos_completos.sql`
  3. `database/scripts/11_sesiones_revocadas.sql` (incremental para logout/revocación)
- Rotar cualquier secreto que haya estado expuesto previamente en archivos versionados (si existiera). No se encontraron secretos reales versionados en `appsettings.json` porque ese archivo no estaba en git; sí existe configuración de ejemplo en el repo y debe mantenerse sin credenciales reales.

## 15. Notas de seguridad / pendientes

- `backend/.env.example` estaba sin seguimiento antes de esta intervención (se dejó intacto).
- `backend/LEFil.Api/bin` y `backend/LEFil.Api/obj` están ignorados por `.gitignore`, pero hay archivos de `obj` rastreados en git desde commits previos; conviene limpiarlos del índice con `git rm -r --cached backend/LEFil.Api/obj backend/LEFil.Api/bin` (sin borrar archivos locales) en una revisión manual.
- No se realizaron pruebas contra BD real por falta de credenciales/acceso.
- No se modificó `main` ni se hizo push.
