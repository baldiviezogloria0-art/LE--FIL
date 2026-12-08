-- LE-FIL | PostgreSQL DDL (07): Interaccion de Clientes y Vistas de Totales (3FN Pura)
-- Tablas: favorito, resena
-- Vistas: vw_venta_totales, vw_compra_totales

CREATE TABLE IF NOT EXISTS favorito (
    id_favorito BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cliente BIGINT NOT NULL REFERENCES cliente(id_cliente) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_producto BIGINT NOT NULL REFERENCES producto(id_producto) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_agregado TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_favorito_cliente_producto UNIQUE (id_cliente, id_producto)
);

CREATE TABLE IF NOT EXISTS resena (
    id_resena BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cliente BIGINT NOT NULL REFERENCES cliente(id_cliente) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_producto BIGINT NOT NULL REFERENCES producto(id_producto) ON UPDATE RESTRICT ON DELETE RESTRICT,
    calificacion SMALLINT NOT NULL,
    comentario VARCHAR(1000),
    fecha_resena TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    estado estado_resena_enum NOT NULL DEFAULT 'PUBLICADA',
    CONSTRAINT uq_resena_cliente_producto UNIQUE (id_cliente, id_producto),
    CONSTRAINT chk_resena_calificacion CHECK (calificacion BETWEEN 1 AND 5)
);

CREATE OR REPLACE VIEW vw_venta_totales AS
WITH det AS (
    SELECT
        id_venta,
        COALESCE(SUM(cantidad * precio_unitario), 0)::NUMERIC(12,2) AS subtotal_bruto,
        COALESCE(SUM(descuento), 0)::NUMERIC(12,2) AS descuento_detalle
    FROM detalle_venta
    GROUP BY id_venta
),
cup AS (
    SELECT
        id_venta,
        COALESCE(SUM(descuento_aplicado), 0)::NUMERIC(12,2) AS descuento_cupones
    FROM venta_cupon
    GROUP BY id_venta
)
SELECT
    v.id_venta,
    v.id_cliente,
    v.id_usuario,
    v.fecha_venta,
    v.estado,
    COALESCE(det.subtotal_bruto, 0)::NUMERIC(12,2) AS subtotal_bruto,
    COALESCE(det.descuento_detalle, 0)::NUMERIC(12,2) AS descuento_detalle,
    COALESCE(cup.descuento_cupones, 0)::NUMERIC(12,2) AS descuento_cupones,
    (COALESCE(det.descuento_detalle, 0) + COALESCE(cup.descuento_cupones, 0))::NUMERIC(12,2) AS descuento_total,
    GREATEST(
        COALESCE(det.subtotal_bruto, 0) - COALESCE(det.descuento_detalle, 0) - COALESCE(cup.descuento_cupones, 0),
        0
    )::NUMERIC(12,2) AS total_neto
FROM venta v
LEFT JOIN det ON det.id_venta = v.id_venta
LEFT JOIN cup ON cup.id_venta = v.id_venta;

CREATE OR REPLACE VIEW vw_compra_totales AS
SELECT
    c.id_compra,
    c.id_proveedor,
    c.id_usuario,
    c.fecha_compra,
    c.numero_comprobante,
    c.estado,
    COALESCE(SUM(dc.cantidad), 0)::INTEGER AS cantidad_items,
    COALESCE(SUM(dc.cantidad * dc.costo_unitario), 0)::NUMERIC(12,2) AS total_compra
FROM compra c
LEFT JOIN detalle_compra dc ON dc.id_compra = c.id_compra
GROUP BY c.id_compra, c.id_proveedor, c.id_usuario, c.fecha_compra, c.numero_comprobante, c.estado;
