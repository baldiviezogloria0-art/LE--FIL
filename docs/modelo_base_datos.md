# Modelo de Base de Datos LE-FIL (PostgreSQL — 3FN Pura)

## 1. Contexto y Auditoría del Modelo Original

El diseño inicial exportado desde DrawDB ([diagrama LE--FIL_2026-12-06T03_34_37.345Z.sql](../database/diagramas/diagrama%20LE--FIL_2026-12-06T03_34_37.345Z.sql)) contaba con **27 tablas** en sintaxis **MySQL/MariaDB** (`AUTO_INCREMENT`, `DATETIME`, `TINYINT`, comillas invertidas y `ENUM` inline).

### Evaluación de Formas Normales sobre las 27 tablas originales

- **1FN (Primera Forma Normal):** Cumplida. Todas las tablas contaban con clave primaria simple y atributos atómicos.
- **2FN (Segunda Forma Normal):** Cumplida. Al utilizar llaves primarias subrogadas simples (`id_*`), no existían dependencias parciales.
- **3FN (Tercera Forma Normal):** **No cumplida estrictamente** debido a las siguientes anomalías detectadas:
  1. **Dependencia transitiva geográfica (`ciudad → departamento`):** `direccion_cliente` y `ubicacion` almacenaban `departamento` y `ciudad` en texto libre, permitiendo inconsistencias ortográficas y combinaciones inválidas.
  2. **Redundancia / dependencia transitiva de `publico_objetivo`:** `categoria` ya incluía `publico_objetivo` en `uq_categoria_nombre_publico`, y `producto` volvía a duplicar `publico_objetivo`.
  3. **Campos derivados almacenados:** `venta` (`subtotal`, `descuento`, `total`) y `compra` (`total`) almacenaban cálculos derivables de `detalle_venta`, `venta_cupon` y `detalle_compra`.
  4. **Atributos repetitivos en texto libre:** `variante_producto` guardaba `talla` y `color` como cadenas sin catálogo normalizado.
  5. **Referencias polimórficas sin integridad referencial:** `control_operacion_inventario.id_referencia` y `kardex_inventario.referencia_id` no tenían `FOREIGN KEY` real hacia `venta` o `compra`.
  6. **Control de permisos faltante:** El módulo de seguridad solo tenía `rol` y `usuario`, sin granularidad de `permiso` y `rol_permiso` (RBAC).
  7. **Reglas de nulabilidad y restricciones:** `envio.fecha_envio` y `envio.fecha_entrega` eran `NOT NULL` (impidiendo registrar envíos en estado `PENDIENTE`), y faltaban restricciones `CHECK` y unicidad en líneas de detalle.

---

## 2. Rediseño a 3FN 100% Pura para PostgreSQL

El modelo normalizado queda conformado por **33 tablas** y **2 vistas SQL** (`vw_venta_totales` y `vw_compra_totales`).

### Resumen de Cambios Aplicados

| Área | Cambio Realizado | Justificación (3FN / Integridad) |
| :--- | :--- | :--- |
| **RBAC (+2 tablas)** | Se agregan `permiso` y `rol_permiso`. Se agrega `estado` a `rol`. | Control de acceso por permisos granulares para API .NET y React. |
| **Geografía (+2 tablas)** | Se agregan `departamento` y `ciudad`. `direccion_cliente` y `ubicacion` referencian `id_ciudad`. | Elimina la dependencia transitiva `ciudad → departamento`. |
| **Catálogo (+2 tablas)** | Se agregan `talla` y `color`, referenciados desde `variante_producto`. Se quita `publico_objetivo` de `categoria` (permanece solo en `producto`). | Elimina duplicación de categorías por género y texto inconsistente de tallas/colores. |
| **Totales en Vistas (+2 vistas)** | Se eliminan `venta.subtotal`, `venta.descuento`, `venta.total` y `compra.total`. Se crean `vw_venta_totales` y `vw_compra_totales`. | Cumple 3FN 100% pura eliminando atributos derivados almacenados. |
| **Arcos exclusivos FK** | `control_operacion_inventario` y `kardex_inventario` reemplazan `tipo/id_referencia` por `id_venta` e `id_compra` opcionales con `CHECK`. | Garantiza integridad referencial nativa mediante `FOREIGN KEY` en PostgreSQL. |
| **Integridad operativa** | `envio.fecha_envio` y `fecha_entrega` nullable; `es_principal` como `BOOLEAN` con índice único parcial; `UNIQUE` en detalles; `CHECK` en montos, cantidades y calificaciones (`1..5`). | Evita estados inválidos, duplicados de SKU por documento y datos negativos. |
| **Tipos PostgreSQL** | `BIGINT GENERATED ALWAYS AS IDENTITY`, `TIMESTAMPTZ`, `NUMERIC(10,2)`, `BOOLEAN`, tipos `ENUM` propios e índices en todas las FKs. | Estándar moderno para PostgreSQL 18. |

---

## 3. Diagrama Entidad-Relación (33 Tablas)

```mermaid
erDiagram
    rol ||--o{ rol_permiso : "asigna"
    permiso ||--o{ rol_permiso : "pertenece"
    rol ||--o{ usuario : "tiene"
    usuario ||--o| cliente : "es"
    departamento ||--o{ ciudad : "contiene"
    ciudad ||--o{ direccion_cliente : "ubica"
    ciudad ||--o{ ubicacion : "ubica"
    cliente ||--o{ direccion_cliente : "registra"
    categoria ||--o{ producto : "clasifica"
    marca ||--o{ producto : "pertenece"
    producto ||--o{ imagen_producto : "muestra"
    producto ||--o{ variante_producto : "tiene"
    talla ||--o{ variante_producto : "define"
    color ||--o{ variante_producto : "define"
    variante_producto ||--o{ inventario : "stock_en"
    ubicacion ||--o{ inventario : "almacena"
    cliente ||--o{ reserva : "realiza"
    reserva ||--o{ detalle_reserva : "contiene"
    variante_producto ||--o{ detalle_reserva : "reservada"
    cliente ||--o{ venta : "compra"
    usuario ||--o{ venta : "atiende"
    venta ||--o{ detalle_venta : "detalla"
    variante_producto ||--o{ detalle_venta : "vendida"
    venta ||--o{ pago : "recibe"
    venta ||--o{ venta_cupon : "aplica"
    cupon ||--o{ venta_cupon : "usado_en"
    venta ||--o| envio : "despacha"
    direccion_cliente ||--o{ envio : "destino"
    proveedor ||--o{ compra : "provee"
    usuario ||--o{ compra : "registra"
    compra ||--o{ detalle_compra : "detalla"
    variante_producto ||--o{ detalle_compra : "comprada"
    variante_producto ||--o{ movimiento_inventario : "mueve"
    ubicacion ||--o{ movimiento_inventario : "en"
    usuario ||--o{ movimiento_inventario : "registra"
    movimiento_inventario ||--o| kardex_inventario : "audita"
    venta ||--o| control_operacion_inventario : "controla"
    compra ||--o| control_operacion_inventario : "controla"
    venta ||--o{ kardex_inventario : "origina"
    compra ||--o{ kardex_inventario : "origina"
    cliente ||--o{ favorito : "marca"
    producto ||--o{ favorito : "favorito"
    cliente ||--o{ resena : "escribe"
    producto ||--o{ resena : "evaluado"
```

---

## 4. Diccionario de Datos (33 Tablas y 2 Vistas)

### Módulo 1: Seguridad, RBAC y Clientes (6 tablas)

1. **`rol`**: Roles del sistema (`ADMINISTRADOR`, `VENDEDOR`, `CLIENTE`).
   - `id_rol` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(50)`, NOT NULL, UNIQUE), `descripcion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`, DEFAULT `'ACTIVO'`).
2. **`permiso`**: Permisos atómicos por módulo (ej. `productos.crear`, `ventas.anular`).
   - `id_permiso` (`BIGINT IDENTITY`, PK), `codigo` (`VARCHAR(80)`, NOT NULL, UNIQUE), `modulo` (`VARCHAR(50)`, NOT NULL), `nombre` (`VARCHAR(100)`, NOT NULL), `descripcion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`, DEFAULT `'ACTIVO'`).
3. **`rol_permiso`**: Tabla puente N:M entre `rol` y `permiso`.
   - `id_rol_permiso` (`BIGINT IDENTITY`, PK), `id_rol` (FK → `rol`), `id_permiso` (FK → `permiso`), `fecha_asignacion` (`TIMESTAMPTZ`), `UNIQUE(id_rol, id_permiso)`.
4. **`usuario`**: Cuentas de acceso al sistema.
   - `id_usuario` (`BIGINT IDENTITY`, PK), `id_rol` (FK → `rol`), `nombres` (`VARCHAR(100)`), `apellidos` (`VARCHAR(100)`), `correo` (`VARCHAR(150)`, UNIQUE), `password_hash` (`VARCHAR(255)`), `telefono` (`VARCHAR(30)`), `estado` (`estado_registro_enum`), `fecha_registro` (`TIMESTAMPTZ`).
5. **`cliente`**: Perfil extendido 1:1 de usuarios compradores.
   - `id_cliente` (`BIGINT IDENTITY`, PK), `id_usuario` (UNIQUE FK → `usuario`), `documento_identidad` (`VARCHAR(30)`, UNIQUE), `fecha_nacimiento` (`DATE`), `observaciones` (`VARCHAR(500)`).
6. **`direccion_cliente`**: Direcciones de entrega asociadas a un cliente y a una ciudad.
   - `id_direccion` (`BIGINT IDENTITY`, PK), `id_cliente` (FK → `cliente`), `id_ciudad` (FK → `ciudad`), `alias` (`VARCHAR(50)`), `zona` (`VARCHAR(100)`), `direccion` (`VARCHAR(255)`), `referencia` (`VARCHAR(255)`), `es_principal` (`BOOLEAN`, DEFAULT `FALSE`). Índice único parcial: máximo 1 principal por cliente.

### Módulo 2: Geografía y Ubicaciones (3 tablas)

7. **`departamento`**: Catálogo de departamentos (ej. Tarija, Santa Cruz, La Paz).
   - `id_departamento` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(80)`, UNIQUE), `codigo` (`VARCHAR(10)`, UNIQUE).
8. **`ciudad`**: Catálogo de ciudades dependientes de un departamento.
   - `id_ciudad` (`BIGINT IDENTITY`, PK), `id_departamento` (FK → `departamento`), `nombre` (`VARCHAR(80)`), `UNIQUE(id_departamento, nombre)`.
9. **`ubicacion`**: Puntos físicos de tienda o almacén.
   - `id_ubicacion` (`BIGINT IDENTITY`, PK), `id_ciudad` (FK → `ciudad`), `nombre` (`VARCHAR(100)`, UNIQUE), `tipo` (`tipo_ubicacion_enum`), `direccion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`).

### Módulo 3: Catálogo de Productos y Proveedores (8 tablas)

10. **`categoria`**: Tipos de prenda sin duplicación por público (`Poleras`, `Busos`, `Pantalones`, etc.).
    - `id_categoria` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(80)`, UNIQUE), `descripcion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`).
11. **`marca`**: Marcas comerciales o marca propia.
    - `id_marca` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(100)`, UNIQUE), `descripcion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`).
12. **`talla`**: Catálogo ordenado de tallas (`XS`, `S`, `M`, `L`, `XL`, etc.).
    - `id_talla` (`BIGINT IDENTITY`, PK), `codigo` (`VARCHAR(30)`, UNIQUE), `descripcion` (`VARCHAR(100)`), `orden_visual` (`SMALLINT`, `CHECK >= 0`).
13. **`color`**: Catálogo de colores con código hexadecimal opcional.
    - `id_color` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(50)`, UNIQUE), `codigo_hex` (`CHAR(7)`, `CHECK` formato `#RRGGBB`).
14. **`producto`**: Producto base del catálogo.
    - `id_producto` (`BIGINT IDENTITY`, PK), `id_categoria` (FK → `categoria`), `id_marca` (FK → `marca`), `nombre` (`VARCHAR(150)`), `descripcion` (`TEXT`), `publico_objetivo` (`publico_objetivo_enum`), `estado` (`estado_registro_enum`), `fecha_creacion` (`TIMESTAMPTZ`).
15. **`variante_producto`**: Unidad vendible (SKU) por talla, color y procedencia.
    - `id_variante` (`BIGINT IDENTITY`, PK), `id_producto` (FK → `producto`), `id_talla` (FK → `talla`), `id_color` (FK → `color`), `sku` (`VARCHAR(80)`, UNIQUE), `procedencia` (`procedencia_enum`), `precio` (`NUMERIC(10,2)`, `CHECK >= 0`), `costo` (`NUMERIC(10,2)`, `CHECK >= 0`), `estado` (`estado_registro_enum`), `UNIQUE(id_producto, id_talla, id_color, procedencia)`.
16. **`imagen_producto`**: Galería de imágenes del producto.
    - `id_imagen` (`BIGINT IDENTITY`, PK), `id_producto` (FK → `producto`), `url_imagen` (`VARCHAR(500)`), `texto_alternativo` (`VARCHAR(150)`), `es_principal` (`BOOLEAN`, DEFAULT `FALSE`). Índice único parcial: máximo 1 imagen principal por producto.
17. **`proveedor`**: Proveedores nacionales o extranjeros.
    - `id_proveedor` (`BIGINT IDENTITY`, PK), `nombre` (`VARCHAR(150)`), `tipo_documento` (`VARCHAR(30)`), `numero_documento` (`VARCHAR(40)`), `telefono` (`VARCHAR(30)`), `correo` (`VARCHAR(150)`), `pais` (`pais_origen_enum`), `direccion` (`VARCHAR(255)`), `estado` (`estado_registro_enum`). Índice único parcial sobre `(tipo_documento, numero_documento)` cuando ambos no son nulos.

### Módulo 4: Inventario y Trazabilidad (4 tablas)

18. **`inventario`**: Stock actual por variante y ubicación.
    - `id_inventario` (`BIGINT IDENTITY`, PK), `id_variante` (FK → `variante_producto`), `id_ubicacion` (FK → `ubicacion`), `stock` (`INTEGER`, `CHECK >= 0`), `stock_minimo` (`INTEGER`, `CHECK >= 0`), `fecha_actualizacion` (`TIMESTAMPTZ`), `UNIQUE(id_variante, id_ubicacion)`.
19. **`movimiento_inventario`**: Registro de entradas, salidas y ajustes manuales.
    - `id_movimiento` (`BIGINT IDENTITY`, PK), `id_variante` (FK → `variante_producto`), `id_ubicacion` (FK → `ubicacion`), `id_usuario` (FK → `usuario`), `tipo` (`tipo_movimiento_enum`), `cantidad` (`INTEGER`, `CHECK > 0`), `motivo` (`VARCHAR(255)`), `fecha_movimiento` (`TIMESTAMPTZ`).
20. **`control_operacion_inventario`**: Idempotencia para evitar procesar dos veces el stock de una venta o compra.
    - `id_control` (`BIGINT IDENTITY`, PK), `id_venta` (FK → `venta`, NULL), `id_compra` (FK → `compra`, NULL), `id_ubicacion` (FK → `ubicacion`), `id_usuario` (FK → `usuario`), `fecha_procesamiento` (`TIMESTAMPTZ`). `CHECK` arco exclusivo: exactamente uno entre `id_venta` e `id_compra` debe ser no nulo. Índices únicos parciales por `id_venta` e `id_compra`.
21. **`kardex_inventario`**: Bitácora histórica 1:1 por movimiento con saldo previo y posterior.
    - `id_kardex` (`BIGINT IDENTITY`, PK), `id_movimiento` (UNIQUE FK → `movimiento_inventario`), `id_venta` (FK → `venta`, NULL), `id_compra` (FK → `compra`, NULL), `stock_anterior` (`INTEGER`, `CHECK >= 0`), `stock_posterior` (`INTEGER`, `CHECK >= 0`), `fecha_registro` (`TIMESTAMPTZ`). `CHECK`: como máximo uno entre `id_venta` e `id_compra` es no nulo (ambos nulos = movimiento manual).

### Módulo 5: Reservas, Ventas, Cupones, Pagos y Envíos (8 tablas)

22. **`reserva`**: Apartado temporal de prendas.
    - `id_reserva` (`BIGINT IDENTITY`, PK), `id_cliente` (FK → `cliente`), `fecha_reserva` (`TIMESTAMPTZ`), `fecha_vencimiento` (`TIMESTAMPTZ`), `estado` (`estado_reserva_enum`), `observaciones` (`VARCHAR(500)`), `CHECK (fecha_vencimiento > fecha_reserva)`.
23. **`detalle_reserva`**: Líneas de variantes reservadas.
    - `id_detalle_reserva` (`BIGINT IDENTITY`, PK), `id_reserva` (FK → `reserva`), `id_variante` (FK → `variante_producto`), `cantidad` (`INTEGER`, `CHECK > 0`), `precio_unitario` (`NUMERIC(10,2)`, `CHECK >= 0`), `UNIQUE(id_reserva, id_variante)`.
24. **`venta`**: Cabecera de venta (sin totales almacenados).
    - `id_venta` (`BIGINT IDENTITY`, PK), `id_cliente` (FK → `cliente`), `id_usuario` (FK → `usuario`), `fecha_venta` (`TIMESTAMPTZ`), `estado` (`estado_venta_enum`).
25. **`detalle_venta`**: Líneas vendidas con precio y descuento de línea históricos.
    - `id_detalle_venta` (`BIGINT IDENTITY`, PK), `id_venta` (FK → `venta`), `id_variante` (FK → `variante_producto`), `cantidad` (`INTEGER`, `CHECK > 0`), `precio_unitario` (`NUMERIC(10,2)`, `CHECK >= 0`), `descuento` (`NUMERIC(10,2)`, `CHECK >= 0`), `UNIQUE(id_venta, id_variante)`.
26. **`cupon`**: Cupones promocionales.
    - `id_cupon` (`BIGINT IDENTITY`, PK), `codigo` (`VARCHAR(50)`, UNIQUE), `descripcion` (`VARCHAR(255)`), `tipo_descuento` (`tipo_descuento_enum`), `valor` (`NUMERIC(10,2)`, `CHECK > 0`), `fecha_inicio` (`TIMESTAMPTZ`), `fecha_fin` (`TIMESTAMPTZ`), `usos_maximos` (`INTEGER`, `CHECK > 0`), `estado` (`estado_registro_enum`), `CHECK (fecha_fin >= fecha_inicio)`.
27. **`venta_cupon`**: Cupones aplicados a una venta.
    - `id_venta_cupon` (`BIGINT IDENTITY`, PK), `id_venta` (FK → `venta`), `id_cupon` (FK → `cupon`), `descuento_aplicado` (`NUMERIC(10,2)`, `CHECK >= 0`), `UNIQUE(id_venta, id_cupon)`.
28. **`pago`**: Pagos recibidos por una venta (soporta pagos parciales o mixtos).
    - `id_pago` (`BIGINT IDENTITY`, PK), `id_venta` (FK → `venta`), `fecha_pago` (`TIMESTAMPTZ`), `monto` (`NUMERIC(10,2)`, `CHECK > 0`), `metodo` (`metodo_pago_enum`), `referencia` (`VARCHAR(100)`), `estado` (`estado_pago_enum`).
29. **`envio`**: Despacho logístico 1:1 asociado a una venta y dirección del cliente.
    - `id_envio` (`BIGINT IDENTITY`, PK), `id_venta` (UNIQUE FK → `venta`), `id_direccion` (FK → `direccion_cliente`), `empresa_transporte` (`VARCHAR(100)`), `codigo_seguimiento` (`VARCHAR(100)`), `fecha_envio` (`TIMESTAMPTZ`, NULL), `fecha_entrega` (`TIMESTAMPTZ`, NULL), `costo_envio` (`NUMERIC(10,2)`, `CHECK >= 0`), `estado` (`estado_envio_enum`), `CHECK (fecha_entrega IS NULL OR fecha_envio IS NULL OR fecha_entrega >= fecha_envio)`.

### Módulo 6: Compras a Proveedores (2 tablas)

30. **`compra`**: Cabecera de abastecimiento (sin total almacenado).
    - `id_compra` (`BIGINT IDENTITY`, PK), `id_proveedor` (FK → `proveedor`), `id_usuario` (FK → `usuario`), `fecha_compra` (`TIMESTAMPTZ`), `numero_comprobante` (`VARCHAR(80)`), `estado` (`estado_compra_enum`).
31. **`detalle_compra`**: Líneas compradas por variante y costo unitario histórico.
    - `id_detalle_compra` (`BIGINT IDENTITY`, PK), `id_compra` (FK → `compra`), `id_variante` (FK → `variante_producto`), `cantidad` (`INTEGER`, `CHECK > 0`), `costo_unitario` (`NUMERIC(10,2)`, `CHECK >= 0`), `UNIQUE(id_compra, id_variante)`.

### Módulo 7: Interacción de Clientes (2 tablas)

32. **`favorito`**: Lista de deseos por cliente y producto.
    - `id_favorito` (`BIGINT IDENTITY`, PK), `id_cliente` (FK → `cliente`), `id_producto` (FK → `producto`), `fecha_agregado` (`TIMESTAMPTZ`), `UNIQUE(id_cliente, id_producto)`.
33. **`resena`**: Valoración y comentario del cliente sobre un producto.
    - `id_resena` (`BIGINT IDENTITY`, PK), `id_cliente` (FK → `cliente`), `id_producto` (FK → `producto`), `calificacion` (`SMALLINT`, `CHECK (calificacion BETWEEN 1 AND 5)`), `comentario` (`VARCHAR(1000)`), `fecha_resena` (`TIMESTAMPTZ`), `estado` (`estado_resena_enum`), `UNIQUE(id_cliente, id_producto)`.

### Vistas SQL de Totales (3FN Pura)

1. **`vw_venta_totales`**: Calcula en tiempo real por cada `id_venta`: `subtotal_bruto`, `descuento_detalle`, `descuento_cupones`, `descuento_total` y `total_neto` (`GREATEST(subtotal_bruto - descuento_detalle - descuento_cupones, 0)`).
2. **`vw_compra_totales`**: Calcula en tiempo real por cada `id_compra`: `cantidad_items` y `total_compra` (`SUM(cantidad * costo_unitario)`).

---

## 5. Flujo de Integración (React + API ASP.NET Core)

1. **Autenticación y RBAC:** El usuario inicia sesión contra `POST /api/auth/login`; .NET valida `usuario` + `rol` + `rol_permiso` + `permiso` y emite un JWT con sus permisos.
2. **Catálogo en React:** Consume `GET /api/productos` uniendo `producto`, `categoria`, `marca`, `imagen_producto`, `variante_producto`, `talla`, `color` e `inventario`.
3. **Checkout transaccional:** React envía `id_variante`, `cantidad`, `id_ubicacion`, `id_direccion`, `codigo_cupon` y `metodo_pago`. La API .NET ejecuta en transacción SQL el bloqueo de `inventario`, inserción de `venta`, `detalle_venta`, `venta_cupon`, `pago`, `envio`, y actualización de `control_operacion_inventario`, `movimiento_inventario` y `kardex_inventario`.
