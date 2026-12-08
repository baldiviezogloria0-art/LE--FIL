# Informe Técnico de la Base de Datos — LE-FIL

**Motor objetivo:** PostgreSQL 18  
**Nivel de normalización:** 3ra Forma Normal (3FN pura)  
**Estructura resultante:** 33 tablas normalizadas + 2 vistas SQL de totales  
**Diagrama oficial (DrawDB):** [database/diagramas/diagrama-db.dbml](../database/diagramas/diagrama-db.dbml)

---

## 1. Propósito de la Base de Datos

**LE-FIL** es una plataforma web para la comercialización de prendas de vestir e indumentaria (e-commerce + punto de venta físico) con soporte multi-sucursal y control estricto de inventario.

La base de datos centraliza:
- La **seguridad y control de accesos** basado en roles y permisos (RBAC).
- La **gestión de clientes** y sus múltiples direcciones de entrega.
- El **catálogo de prendas** estructurado por categoría, marca, público objetivo y variantes vendibles (talla, color, procedencia, SKU, precio y costo).
- El **control de stock por ubicación** (tienda/almacén) con trazabilidad completa en movimientos y kardex.
- El **ciclo comercial**: reservas temporales, ventas, aplicación de cupones, pagos múltiples y despachos/envíos.
- El **abastecimiento** mediante compras a proveedores nacionales o extranjeros.
- La **interacción del cliente**: lista de favoritos y reseñas calificadas.

---

## 2. Auditoría del Modelo Inicial (27 tablas) y Mejoras para 3FN Pura

El modelo inicial exportado de DrawDB contenía **27 tablas** en sintaxis MySQL/MariaDB (`AUTO_INCREMENT`, `DATETIME`, `TINYINT`, `ENUM` inline). Aunque cumplía **1FN** (atributos atómicos y clave primaria en cada tabla) y **2FN** (claves primarias simples sin dependencias parciales), presentaba **problemas de 3FN e integridad** que impedían llevarlo directamente a producción en PostgreSQL:

| Hallazgo detectado (27 tablas) | Problema en 3FN / Integridad | Solución aplicada (33 tablas + 2 vistas) |
| :--- | :--- | :--- |
| `ciudad` y `departamento` repetidos como texto en `direccion_cliente` y `ubicacion` | **Dependencia transitiva** (`ciudad → departamento`) y duplicidad/errores de escritura. | Se crean las tablas **`departamento`** y **`ciudad`**. Ambas tablas ahora solo guardan `id_ciudad`. |
| `publico_objetivo` duplicado en `categoria` y `producto` | **Dependencia transitiva / redundancia**: obligaba a duplicar categorías (ej. *Busos* hombre y *Busos* mujer) y permitía contradicciones. | Se elimina `publico_objetivo` de **`categoria`** (`UNIQUE(nombre)`) y queda únicamente en **`producto`**. |
| `talla` y `color` en texto libre en `variante_producto` | Riesgo de variantes incoherentes (`"Negro"` vs `"negro"`, `"M"` vs `"m"`). | Se crean las tablas catálogo **`talla`** y **`color`**, referenciadas por FK desde `variante_producto`. |
| `venta.subtotal`, `venta.descuento`, `venta.total` y `compra.total` almacenados | **Atributos derivados/calculados**: violan 3FN pura y pueden desincronizarse frente a sus detalles. | Se eliminan de las tablas base y se exponen en tiempo real mediante las vistas **`vw_venta_totales`** y **`vw_compra_totales`**. |
| `control_operacion_inventario` y `kardex_inventario` con `id_referencia` polimórfica | Sin `FOREIGN KEY` real verificable por el motor SQL. | Se reemplaza por columnas opcionales `id_venta` e `id_compra` con **FK real** y restricción `CHECK` de **arco exclusivo**. |
| Sin gestión granular de permisos | Solo existían `rol` y `usuario`, insuficiente para autorizar endpoints de API .NET. | Se agregan **`permiso`** y **`rol_permiso`** (relación N:M con `rol`). |
| `envio.fecha_envio` y `fecha_entrega` como `NOT NULL` | Impedía registrar envíos recién creados en estado `PENDIENTE`. | Pasan a permitir `NULL` con `CHECK (fecha_entrega >= fecha_envio)`. |
| `es_principal` como `TINYINT` sin unicidad | Permitía marcar múltiples direcciones o imágenes principales a la vez. | Pasa a `BOOLEAN` + **índice único parcial** (`WHERE es_principal = TRUE`). |
| Detalles sin unicidad por variante | Permitía repetir el mismo SKU en dos líneas de la misma venta/reserva/compra. | Se agrega `UNIQUE` por `(id_documento, id_variante)` en los 3 detalles. |

---

## 3. Explicación Detallada por Módulo: Tablas y Relaciones

### Módulo A — Seguridad, RBAC y Clientes (6 tablas)

Este módulo controla quién entra al sistema, qué acciones puede hacer y dónde recibe sus pedidos.

1. **`rol`**: Agrupa perfiles de acceso (`ADMINISTRADOR`, `VENDEDOR`, `CLIENTE`).
   - *Relación:* **1:N** con `usuario` (un rol tiene muchos usuarios) y **N:M** con `permiso` a través de `rol_permiso`.
2. **`permiso`**: Define capacidades atómicas de la aplicación mediante `codigo` (ej. `productos.crear`, `ventas.anular`, `inventario.ajustar`) y `modulo`.
   - *Relación:* **N:M** con `rol` mediante `rol_permiso`.
3. **`rol_permiso`**: Tabla puente que asigna permisos específicos a cada rol.
   - *Relación:* **N:1** con `rol` y **N:1** con `permiso`. La restricción `UNIQUE(id_rol, id_permiso)` evita asignar el mismo permiso dos veces al mismo rol.
4. **`usuario`**: Almacena credenciales (`correo` único, `password_hash`), datos personales (`nombres`, `apellidos`, `telefono`) y estado (`ACTIVO`/`INACTIVO`).
   - *Relación:* **N:1** con `rol`; **1:1 opcional** con `cliente` (un administrador o vendedor puede no ser cliente, pero todo cliente tiene una cuenta de usuario); **1:N** como operador responsable en `venta`, `compra`, `movimiento_inventario` y `control_operacion_inventario`.
5. **`cliente`**: Extiende a `usuario` con información comercial del comprador (`documento_identidad` único, `fecha_nacimiento`, `observaciones`).
   - *Relación:* **1:1** con `usuario` (`id_usuario` es `UNIQUE`); **1:N** con `direccion_cliente`, `reserva`, `venta`, `favorito` y `resena`.
6. **`direccion_cliente`**: Direcciones guardadas por el cliente para envíos (`alias`, `zona`, `direccion`, `referencia`, `es_principal`).
   - *Relación:* **N:1** con `cliente` y **N:1** con `ciudad`. Puede ser referenciada por muchos registros de `envio` (**1:N**).

---

### Módulo B — Geografía y Ubicaciones Físicas (3 tablas)

Separa la jerarquía geográfica para evitar texto repetido e inconsistencias.

7. **`departamento`**: Catálogo de departamentos (ej. *Tarija*, *La Paz*, *Santa Cruz*) con `nombre` y `codigo` únicos.
   - *Relación:* **1:N** con `ciudad`.
8. **`ciudad`**: Ciudades o municipios pertenecientes a un departamento (`UNIQUE(id_departamento, nombre)`).
   - *Relación:* **N:1** con `departamento`; **1:N** hacia `direccion_cliente` y `ubicacion`.
9. **`ubicacion`**: Puntos físicos donde se almacena o vende mercadería (`tipo`: `TIENDA`, `ALMACEN`, `OTRO`).
   - *Relación:* **N:1** con `ciudad`; **1:N** con `inventario`, `movimiento_inventario` y `control_operacion_inventario`.

---

### Módulo C — Catálogo de Productos y Proveedores (8 tablas)

En tiendas de ropa, **el producto general no tiene stock ni SKU propio**: lo que se compra, se almacena y se vende es cada **variante** (combinación única de prenda + talla + color + procedencia).

10. **`categoria`**: Tipos generales de prendas (*Poleras*, *Busos*, *Pantalones*, *Chompas*, etc.).
    - *Relación:* **1:N** con `producto`.
11. **`marca`**: Marca comercial de la prenda (ej. *Marca propia LE FIL*).
    - *Relación:* **1:N** con `producto`.
12. **`talla`**: Catálogo ordenado de tallas (`codigo` como `XS`, `S`, `M`, `L`, `XL` y `orden_visual` para ordenarlas correctamente en React).
    - *Relación:* **1:N** con `variante_producto`.
13. **`color`**: Catálogo de colores (`nombre` único y `codigo_hex` formato `#RRGGBB` para mostrar muestras de color en la web).
    - *Relación:* **1:N** con `variante_producto`.
14. **`producto`**: Ficha principal de la prenda (`nombre`, `descripcion`, `publico_objetivo`: `MASCULINO` | `FEMENINO` | `UNISEX`).
    - *Relación:* **N:1** con `categoria` y `marca`; **1:N** con `variante_producto`, `imagen_producto`, `favorito` y `resena`.
15. **`variante_producto`**: Unidad vendible concreta (`sku` único, `procedencia`: `BOLIVIA` | `PERU`, `precio` de venta, `costo` de compra).
    - *Relación:* **N:1** con `producto`, `talla` y `color`. Tiene `UNIQUE(id_producto, id_talla, id_color, procedencia)`. Se conecta **1:N** con `inventario`, `movimiento_inventario`, `detalle_reserva`, `detalle_venta` y `detalle_compra`.
16. **`imagen_producto`**: Fotos del producto (`url_imagen`, `texto_alternativo`, `es_principal`).
    - *Relación:* **N:1** con `producto`. Solo una imagen puede tener `es_principal = TRUE` por producto.
17. **`proveedor`**: Empresas o personas que abastecen mercadería (`pais`: `BOLIVIA` | `PERU` | `OTRO`).
    - *Relación:* **1:N** con `compra`.

---

### Módulo D — Inventario y Trazabilidad / Kardex (4 tablas)

Controla existencias reales, auditoría de cada cambio de stock y prevención de duplicados.

18. **`inventario`**: Stock vigente (`stock`, `stock_minimo`) de cada variante en cada ubicación.
    - *Relación:* **N:1** con `variante_producto` y **N:1** con `ubicacion`. La clave única `(id_variante, id_ubicacion)` garantiza una sola fila de stock por variante y sucursal.
19. **`movimiento_inventario`**: Cada operación física que altera stock (`ENTRADA`, `SALIDA`, `AJUSTE`, `cantidad > 0`, `motivo`).
    - *Relación:* **N:1** con `variante_producto`, `ubicacion` y `usuario`. **1:1** con `kardex_inventario`.
20. **`control_operacion_inventario`**: Seguro de idempotencia; registra si una `venta` o una `compra` ya impactó inventario en una ubicación para no procesarla dos veces.
    - *Relación:* **Arco exclusivo 1:1 opcional** con `venta` (`id_venta` único) o `compra` (`id_compra` único), garantizado con `CHECK ((id_venta IS NOT NULL)::int + (id_compra IS NOT NULL)::int = 1)`. Además es **N:1** con `ubicacion` y `usuario`.
21. **`kardex_inventario`**: Bitácora histórica inmutable asociada 1:1 a cada movimiento, registrando `stock_anterior` y `stock_posterior`.
    - *Relación:* **1:1** con `movimiento_inventario` (`id_movimiento` único); **N:1 opcional** con `venta` o `compra` (máximo una no nula; si ambas son `NULL` corresponde a un movimiento manual).

---

### Módulo E — Reservas, Ventas, Cupones, Pagos y Envíos (8 tablas)

22. **`reserva`**: Apartado temporal de prendas con `fecha_vencimiento > fecha_reserva` y estado (`PENDIENTE`, `CONFIRMADA`, `CANCELADA`, `VENCIDA`, `CONVERTIDA_VENTA`).
    - *Relación:* **N:1** con `cliente`; **1:N** con `detalle_reserva`.
23. **`detalle_reserva`**: Variantes apartadas en una reserva (`cantidad > 0`, `precio_unitario`).
    - *Relación:* **N:1** con `reserva` y `variante_producto`.
24. **`venta`**: Cabecera de la transacción comercial (`fecha_venta`, `estado`: `PENDIENTE`, `PAGADA`, `ANULADA`, `ENVIADA`, `ENTREGADA`). No guarda totales calculados porque los expone **`vw_venta_totales`**.
    - *Relación:* **N:1** con `cliente` y `usuario` (vendedor/sistema); **1:N** con `detalle_venta`, `venta_cupon`, `pago` y `kardex_inventario`; **1:1 opcional** con `envio` y `control_operacion_inventario`.
25. **`detalle_venta`**: Líneas de prendas vendidas (`cantidad > 0`, `precio_unitario` al momento de la venta, `descuento` por línea).
    - *Relación:* **N:1** con `venta` y `variante_producto`, con `UNIQUE(id_venta, id_variante)`.
26. **`cupon`**: Códigos promocionales (`PORCENTAJE` o `MONTO_FIJO`, vigencia `fecha_fin >= fecha_inicio`, `usos_maximos > 0`).
    - *Relación:* **1:N** con `venta_cupon`.
27. **`venta_cupon`**: Registra qué cupón se aplicó a qué venta y el `descuento_aplicado` exacto en dinero.
    - *Relación:* **N:1** con `venta` y `cupon`, con `UNIQUE(id_venta, id_cupon)`.
28. **`pago`**: Transacciones monetarias hacia una venta (`monto > 0`, `metodo`: `EFECTIVO`, `QR`, `TRANSFERENCIA`, `TARJETA`, `OTRO`, `estado`). Permite pagos en cuotas o métodos combinados.
    - *Relación:* **N:1** con `venta`.
29. **`envio`**: Información de despacho a domicilio para una venta (`empresa_transporte`, `codigo_seguimiento`, `fecha_envio`, `fecha_entrega`, `costo_envio`, `estado`).
    - *Relación:* **1:1** con `venta` (`id_venta` único) y **N:1** con `direccion_cliente`.

---

### Módulo F — Compras a Proveedores (2 tablas)

30. **`compra`**: Orden o ingreso de mercadería desde un proveedor (`numero_comprobante`, `estado`: `PENDIENTE`, `RECIBIDA`, `CANCELADA`). Sus totales se consultan mediante **`vw_compra_totales`**.
    - *Relación:* **N:1** con `proveedor` y `usuario`; **1:N** con `detalle_compra` y `kardex_inventario`; **1:1 opcional** con `control_operacion_inventario`.
31. **`detalle_compra`**: Variantes compradas con su `cantidad` y `costo_unitario` histórico.
    - *Relación:* **N:1** con `compra` y `variante_producto`, con `UNIQUE(id_compra, id_variante)`.

---

### Módulo G — Interacción de Clientes (2 tablas)

32. **`favorito`**: Relación N:M entre cliente y producto para su lista de deseos.
    - *Relación:* **N:1** con `cliente` y `producto`, con `UNIQUE(id_cliente, id_producto)`.
33. **`resena`**: Opinión y calificación (`1` a `5`) de un cliente sobre un producto (`PUBLICADA` / `OCULTA`).
    - *Relación:* **N:1** con `cliente` y `producto`, con `UNIQUE(id_cliente, id_producto)`.

---

## 4. Cómo Interactúan los Flujos Principales del Negocio

### Flujo 1: Abastecimiento (Compra → Stock → Kardex)
1. Un usuario autorizado registra una `compra` con su `detalle_compra` en estado `PENDIENTE`.
2. Al recibir la mercadería en una `ubicacion` (ej. *Almacén principal*), la compra pasa a `RECIBIDA`.
3. Se inserta un registro en `control_operacion_inventario` apuntando a `id_compra` (evita reprocesar la misma compra).
4. Se incrementa `inventario.stock` para cada `(id_variante, id_ubicacion)`, se crea un `movimiento_inventario` de tipo `ENTRADA` y su respaldo en `kardex_inventario` (`stock_anterior` → `stock_posterior`, ligado a `id_compra`).

### Flujo 2: Venta e-Commerce o en Tienda (Carrito → Pago → Descuento de Stock → Envío)
1. El cliente elige prendas (`producto`) y selecciona talla/color (`variante_producto`) con stock positivo en `inventario`.
2. Al confirmar el pedido, la API crea `venta`, sus líneas en `detalle_venta`, y opcionalmente aplica un cupón en `venta_cupon`.
3. El total a pagar se obtiene consultando `vw_venta_totales`. Se registra el `pago` (ej. QR o efectivo).
4. Al confirmarse el pago (`PAGADA`), se registra en `control_operacion_inventario` (`id_venta`), se descuenta `inventario.stock` y se inserta la `SALIDA` en `movimiento_inventario` + `kardex_inventario`.
5. Si el cliente eligió entrega a domicilio, se crea el registro en `envio` hacia su `direccion_cliente` en estado `PENDIENTE` (con `fecha_envio` y `fecha_entrega` inicialmente `NULL`).
