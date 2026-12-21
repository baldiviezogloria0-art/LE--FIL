# Checklist de entrega final – LE-FIL

## Arquitectura y restricciones
- [x] Frontend mantiene Vue.js 3 y Vue Router.
- [x] Backend mantiene ASP.NET Core (.NET 10) y C#.
- [x] Base de datos PostgreSQL en Supabase preservada sin modificaciones directas.
- [x] Esquema intacto: 33 tablas base + `sesion_revocada` (34 total) + 2 vistas SQL.
- [x] No se agregaron nuevas tablas.
- [x] No se utilizó Vercel ni Render.
- [x] Carpeta `docs/diagrmas` conservada con su nombre actual.
- [x] Sin contraseñas, tokens JWT ni credenciales reales en archivos versionados.

## Funcionalidades clave
- [x] Catálogo real conectado a la API y diferenciado de referencias demostrativas.
- [x] Registro, inicio y cierre de sesión con revocación JWT.
- [x] Perfil del cliente con edición de datos personales.
- [x] CRUD de direcciones propias del cliente.
- [x] Endpoints específicos de reservas para clientes (`/api/clientes/mis-reservas`).
- [x] Identidad del cliente obtenida desde JWT validado; bloqueo de acceso a reservas ajenas.
- [x] Validación de existencias considerando reservas activas.
- [x] Botón **Reservar ahora** en detalle de producto y **Solicitar reserva** en carrito.
- [x] Sección **Mis reservas** en el perfil del cliente con detalle y cancelación.
- [x] Panel administrativo (`/admin`) protegido por rol/permisos en frontend y backend.
- [x] Confección y arreglos con validaciones, resumen y aviso de alcance informativo (sin persistencia ficticia).
- [x] `VITE_WHATSAPP_NUMBER` configurable; deshabilitado mientras no haya número oficial.
- [x] Validación de arranque contra clave JWT de ejemplo o corta en `Program.cs`.
- [x] Escritura genérica en `/api/admin/*` exige permiso propio; tablas operativas no admiten escritura genérica.
- [x] Reservas vencidas pasan a `VENCIDA` y liberan stock en catálogo, reservas, ventas, ajustes y reportes (sin tablas nuevas).
- [x] Formulario de ventas multi-producto y conversión íntegra de reserva desde el panel.
- [x] Secciones del panel verificadas por rol (ADMINISTRADOR, VENDEDOR, CLIENTE).
- [x] Finales de línea normalizados a LF; sin cambios masivos de formato.

## Pruebas y documentación
- [x] Backend compilado y probado: 48/48 pruebas xUnit (en el entorno de revisión mediante arnés offline; ver nota en el informe).
- [x] `npm test` (36/36) y `npm run build` superados en revisión inicial; revisión posterior de registro: 41/41, sin build Vite completo nuevo.
- [x] Conectividad de solo lectura con Supabase verificada (`/api/health` y catálogo).
- [x] Enlaces de `docs/flujos_procesos.md` corregidos hacia `diagrmas/*.png`.
- [x] Documentación actualizada (`README.md`, requisitos, casos de uso, criterios, técnica, seguimiento, guía Supabase y vistas Vue).
- [x] Documentos finales creados (`informe_revision_final.md`, `manual_usuario.md`, `manual_administrador.md`, `matriz_pruebas_finales.md`, `checklist_entrega_final.md`).

## Integración y pendientes para la presentación
- [x] PR #42 de `fix/integracion-final-lefil` integrado en `main` (`9dbf53a`).
- [ ] Confirmar/revocar `ventas.crear` del rol `CLIENTE` en `rol_permiso` de Supabase (con autorización del equipo).
- [ ] Ejecutar pruebas manuales E2E en navegador con datos ficticios y tomar capturas de pantalla para la presentación.
- [ ] Definir si se configurará `VITE_WHATSAPP_NUMBER` oficial.
- [ ] Ejecutar `dotnet restore && dotnet build && dotnet test` en una máquina con acceso a NuGet.
- [ ] Probar en navegador el formulario de ventas y la conversión de reservas con datos ficticios.
