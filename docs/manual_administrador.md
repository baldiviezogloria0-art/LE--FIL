# Manual del administrador – LE-FIL

Este manual está dirigido a usuarios con rol `ADMINISTRADOR` o personal autorizado (`VENDEDOR`) según los permisos asignados en PostgreSQL.

## 1. Acceso al panel

1. Inicia sesión con una cuenta de personal autorizado desde **Iniciar sesión**.
2. En el menú superior aparecerá el enlace **Administración** (`/admin`).
3. Las cuentas con rol `CLIENTE` son redirigidas automáticamente a su perfil y también bloqueadas por el backend (HTTP 403).
4. Cada pestaña se muestra únicamente si la cuenta posee el permiso correspondiente.

## 2. Módulos disponibles

| Módulo | Permiso requerido | Funciones principales |
|---|---|---|
| Resumen | `ventas.ver` | Indicadores de usuarios, clientes, productos, variantes, reservas activas, ventas, pagos confirmados y stock bajo. |
| Usuarios | `usuarios.gestionar` | Listar, crear usuarios, cambiar rol y activar/desactivar (protege al último administrador activo). |
| Clientes | `usuarios.gestionar` | Listar y registrar clientes. |
| Categorías | `catalogo.editar` | Crear, editar y eliminar categorías (valida duplicados y referencias). |
| Productos | `catalogo.editar` | Crear, editar, activar/desactivar y eliminar productos. |
| Variantes | `catalogo.editar` | Crear, editar y eliminar variantes por producto, talla, color y SKU. |
| Reservas | `ventas.ver` / `ventas.crear` | Consultar reservas y actualizar estado (valida existencias si compromete stock). Las vencidas pasan a `VENCIDA` y liberan su stock. Las convertidas no se modifican. |
| Ventas | `ventas.ver` / `ventas.crear` | Consultar ventas y registrar ventas de uno o varios productos, con cupón opcional, o convertir una reserva completa. |
| Pagos | `ventas.ver` / `ventas.crear` | Consultar pagos y actualizar método, estado y referencia. |
| Inventario | `inventario.ver` / `inventario.ajustar` | Consultar stock por ubicación y registrar entradas, salidas o ajustes (no permite saldos negativos ni bajar de reservas activas). |
| Movimientos | `inventario.ver` | Consultar historial de movimientos y saldos del kardex. |
| Reportes | Según reporte | Consultar reportes de ventas, pagos, reservas, compras y movimientos filtrando por fechas y estado/tipo. |

## 3. Flujo operativo recomendado

1. **Verificar reservas:** revisar reservas en estado `PENDIENTE` y confirmarlas o cancelarlas según atención al cliente.
2. **Convertir una reserva en venta:** en la pestaña **Reservas** pulsa **Convertir en venta** (solo disponible para reservas activas y vigentes). Se abre el formulario de **Ventas** con el cliente y todas las variantes y cantidades de la reserva. Elige ubicación y método de pago y registra la venta. La conversión es íntegra: no se pueden quitar ni cambiar líneas. El sistema cambia la reserva a `CONVERTIDA_VENTA`, registra el pago y descuenta stock en una sola transacción.
   Para una venta libre, deja **Venta libre (sin reserva)** seleccionado y agrega uno o más productos con su cantidad.
3. **Ajustar stock:** usar siempre la pestaña **Inventario** para registrar movimientos trazables en kardex.
4. **Confirmar pagos:** actualizar método, referencia y estado en la pestaña **Pagos**.

## 4. Vencimiento de reservas

- Cada reserva tiene una fecha de vencimiento (por defecto 3 días para clientes; máximo 30).
- Una reserva activa vencida pasa a `VENCIDA` y libera su stock de forma automática en la siguiente operación sobre reservas, ventas, inventario o reportes.
- Una reserva `VENCIDA` no puede reactivarse: si el cliente aún quiere las prendas, debe crearse una nueva reserva.
- Una reserva `CONVERTIDA_VENTA` no puede modificarse ni cancelarse desde reservas.

## 5. Recomendaciones de seguridad

- La API no permite escribir directamente en reservas, ventas, pagos, inventario ni compras. Esos cambios se hacen desde sus pantallas porque validan stock y registran kardex.
- Un usuario con solo permiso de consulta (`ventas.ver` o `inventario.ver`) puede revisar registros, pero no crearlos ni modificarlos.

- No compartir cuentas administrativas ni tokens JWT.
- Cerrar sesión al finalizar la jornada para revocar el token en `sesion_revocada`.
- No modificar el esquema SQL ni ejecutar scripts consolidados sobre Supabase sin coordinación del equipo.
- Verificar que el rol `CLIENTE` no tenga asignado `ventas.crear` ni permisos administrativos en `rol_permiso`.
