# Backend LE-FIL (version para PostgreSQL)

Este backend está hecho para el esquema nuevo de PostgreSQL de LE-FIL. Las clases de `Models` representan las 33 tablas. No tienen `[Column]`: `Data/LeFilDbContext.cs` transforma nombres como `IdProducto` en `id_producto`.

## Antes de abrir la API

1. En PostgreSQL, prepara una base llamada `le_fil`. Ejecuta primero `database/scripts/99_schema_completo.sql` y después `database/datos_iniciales/99_datos_completos.sql`.
2. Abre una terminal dentro de `backend/LEFil.Api`.
3. En `appsettings.json`, cambia la contraseña de PostgreSQL y la clave JWT de ejemplo por valores tuyos. Son solo para ejecutar en tu computadora; no compartas claves reales.
4. Ejecuta:

```powershell
dotnet restore
dotnet run
```

5. Abre la dirección local que muestra la terminal y agrega `/swagger` para ver y probar las rutas.

La API no crea ni borra las tablas al iniciar. Primero se ejecutan los scripts SQL del proyecto para dejar la base preparada.

## Rutas principales

- `POST /api/auth/registro` crea una cuenta de cliente. El rol `CLIENTE` debe existir en los datos iniciales.
- `POST /api/auth/login` inicia sesión y entrega un token.
- `GET /api/catalogo/productos` muestra productos activos con sus imágenes y variantes.
- `GET` y `PUT /api/clientes/mi-perfil` muestran y actualizan el perfil de la persona conectada.
- `POST /api/ventas` registra una venta, cobra el total, descuenta stock y guarda el movimiento del inventario.
- `POST /api/compras` registra una compra recibida y suma el stock.
- `GET /api/ventas` y `GET /api/compras` muestran registros recientes. La venta puede usar un cupón activo con `CodigoCupon`.
- `GET`, `POST`, `PUT` y `DELETE` en `api/admin/...` permiten administrar las otras tablas. Necesitan un usuario con rol `ADMINISTRADOR`.
- `POST /api/inventarios/ajustes` registra entradas, salidas y ajustes manuales del stock.
- `GET /api/health` indica si la API está encendida.

Para probar rutas protegidas en Swagger, inicia sesión, copia el token y pégalo en **Authorize** usando `Bearer` seguido de un espacio y el token.

Los cupones se aplican al registrar una venta. Esta versión no manda correos.

Los contratos añadidos para reservas, pagos, consultas de inventario e informes están documentados en [docs/backend_operaciones.md](../../docs/backend_operaciones.md).



