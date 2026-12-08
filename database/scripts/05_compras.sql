-- LE-FIL | PostgreSQL DDL (05): Compras a Proveedores
-- Tablas: compra, detalle_compra

CREATE TABLE IF NOT EXISTS compra (
    id_compra BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_proveedor BIGINT NOT NULL REFERENCES proveedor(id_proveedor) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_usuario BIGINT NOT NULL REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_compra TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    numero_comprobante VARCHAR(80),
    estado estado_compra_enum NOT NULL DEFAULT 'PENDIENTE'
);

CREATE TABLE IF NOT EXISTS detalle_compra (
    id_detalle_compra BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_compra BIGINT NOT NULL REFERENCES compra(id_compra) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_variante BIGINT NOT NULL REFERENCES variante_producto(id_variante) ON UPDATE RESTRICT ON DELETE RESTRICT,
    cantidad INTEGER NOT NULL,
    costo_unitario NUMERIC(10,2) NOT NULL,
    CONSTRAINT uq_detalle_compra_variante UNIQUE (id_compra, id_variante),
    CONSTRAINT chk_detalle_compra_cantidad CHECK (cantidad > 0),
    CONSTRAINT chk_detalle_compra_costo CHECK (costo_unitario >= 0)
);
