# Endpoints de operaciones para integración del frontend

Todas las rutas requieren JWT Bearer y autorización mediante los permisos existentes del proyecto. Las listas tienen un máximo de 200 registros en reservas y 500 en consultas e informes. Las fechas se envían en ISO 8601 con zona horaria, por ejemplo `2026-12-13T10:00:00-04:00`.

## Reservas de prendas

`POST /api/reservas` registra una reserva. Las fechas requeridas son `fechaReserva` y `fechaVencimiento`; el vencimiento debe ser posterior. El precio de cada línea se toma del precio actual de la variante y se guarda como histórico en `detalle_reserva`.

```json
{
  "idCliente": 12,
  "fechaReserva": "2026-12-13T10:00:00-04:00",
  "fechaVencimiento": "2026-12-20T10:00:00-04:00",
  "estado": "PENDIENTE",
  "observaciones": "",
  "detalles": [{ "idVariante": 7, "cantidad": 1 }]
}
```

- `GET /api/reservas?estado=PENDIENTE&desde=...&hasta=...` lista reservas y líneas.
- `GET /api/reservas/{id}` obtiene una reserva y sus líneas.
- `PUT /api/reservas/{id}` reemplaza los campos y todas las líneas de la reserva.
- `POST`/`PUT` responden `409 Conflict` si la cantidad supera stock disponible después de restar las reservas `PENDIENTE` y `CONFIRMADA`.
- Al reservar se consulta el stock total de la variante en todas las ubicaciones. El esquema no tiene `id_ubicacion` en `reserva`, así que la reserva no asigna prendas a una ubicación concreta.
- Para convertir la reserva en venta, enviar `idReserva` junto con las líneas completas de esa reserva a `POST /api/ventas`. La venta debe coincidir con cliente, variantes y cantidades. La operación convierte el estado a `CONVERTIDA_VENTA` dentro de la misma transacción.

## Ventas y pagos

- `POST /api/ventas` sigue registrando detalle, total, pago confirmado y salida de stock. Opcionalmente acepta `idReserva` para conversión según el contrato anterior.
- `GET /api/ventas` lista las ventas recientes existentes.
- `GET /api/pagos/{id}` consulta un pago.
- `PUT /api/pagos/{id}` actualiza método, estado y referencia, sin alterar monto ni fecha.

```json
{
  "metodo": "QR",
  "estado": "CONFIRMADO",
  "referencia": "operacion-123"
}
```

Los valores válidos de `metodo` y `estado` son los enums existentes (`EFECTIVO`, `QR`, `TRANSFERENCIA`, `TARJETA`, `OTRO`; `PENDIENTE`, `CONFIRMADO`, `RECHAZADO`, `REEMBOLSADO`). No se incorporan transiciones adicionales de estado.

## Inventario

- `GET /api/inventarios?idVariante=7&idUbicacion=2` consulta stock por variante y ubicación, con SKU, prenda, talla, color y stock mínimo.
- `POST /api/inventarios/ajustes` es el endpoint existente para entradas, salidas y ajustes manuales. Valida cantidad positiva y evita saldos negativos.
- `GET /api/inventarios/movimientos?idVariante=7&idUbicacion=2&tipo=SALIDA&desde=...&hasta=...` consulta movimientos y sus saldos anterior/posterior cuando existe registro de kardex.
- `POST /api/compras` registra compras recibidas y genera entradas de inventario; `POST /api/ventas` genera salidas. No crear otro endpoint que vuelva a registrar esos mismos movimientos.

## Informes

- `GET /api/reportes/ventas?desde=...&hasta=...&estado=PAGADA` retorna importes calculados a partir de detalles, cupones y pagos.
- `GET /api/reportes/pagos?desde=...&hasta=...&estado=CONFIRMADO` retorna pagos.
- `GET /api/reportes/reservas?desde=...&hasta=...&estado=PENDIENTE` retorna reservas con cantidad de líneas y unidades.
- `GET /api/reportes/compras?desde=...&hasta=...&estado=RECIBIDA` retorna compras y total calculado desde sus detalles.
- `GET /api/reportes/inventario/movimientos?desde=...&hasta=...&tipo=ENTRADA` retorna movimientos del período.

Los filtros son opcionales. Al enviar `desde` y `hasta`, `desde` debe ser menor o igual que `hasta`.

## Alcance no cubierto por el esquema actual

El modelo documenta prendas y variantes, pero no contiene tablas para materiales de costura, órdenes de confección/arreglos ni medidas asociadas a una orden. Esas partes de las tareas no se implementan aquí para no simularlas con variantes de prendas ni modificar la base de datos.

La reserva no tiene una columna que almacene el `id_venta` que la convirtió; el endpoint actual cambia a `CONVERTIDA_VENTA` dentro de la transacción de venta, pero el esquema no permite consultar qué venta originó esa conversión. La persona responsable de base de datos tendría que confirmar si basta el estado o si más adelante se requiere una relación explícita.
