-- LE-FIL | PostgreSQL DDL (06): Inventario y Trazabilidad (Kardex)
-- Tablas: inventario, movimiento_inventario, control_operacion_inventario, kardex_inventario

CREATE TABLE IF NOT EXISTS inventario (
    id_inventario BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_variante BIGINT NOT NULL REFERENCES variante_producto(id_variante) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_ubicacion BIGINT NOT NULL REFERENCES ubicacion(id_ubicacion) ON UPDATE RESTRICT ON DELETE RESTRICT,
    stock INTEGER NOT NULL DEFAULT 0,
    stock_minimo INTEGER NOT NULL DEFAULT 0,
    fecha_actualizacion TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_inventario_variante_ubicacion UNIQUE (id_variante, id_ubicacion),
    CONSTRAINT chk_inventario_stock CHECK (stock >= 0),
    CONSTRAINT chk_inventario_stock_minimo CHECK (stock_minimo >= 0)
);

CREATE TABLE IF NOT EXISTS movimiento_inventario (
    id_movimiento BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_variante BIGINT NOT NULL REFERENCES variante_producto(id_variante) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_ubicacion BIGINT NOT NULL REFERENCES ubicacion(id_ubicacion) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_usuario BIGINT NOT NULL REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    tipo tipo_movimiento_enum NOT NULL,
    cantidad INTEGER NOT NULL,
    motivo VARCHAR(255),
    fecha_movimiento TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT chk_movimiento_cantidad CHECK (cantidad > 0)
);

CREATE TABLE IF NOT EXISTS control_operacion_inventario (
    id_control BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_venta BIGINT UNIQUE REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_compra BIGINT UNIQUE REFERENCES compra(id_compra) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_ubicacion BIGINT NOT NULL REFERENCES ubicacion(id_ubicacion) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_usuario BIGINT NOT NULL REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_procesamiento TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT chk_control_operacion_arco_exclusivo CHECK (
        ((id_venta IS NOT NULL)::INTEGER + (id_compra IS NOT NULL)::INTEGER) = 1
    )
);

CREATE TABLE IF NOT EXISTS kardex_inventario (
    id_kardex BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_movimiento BIGINT NOT NULL UNIQUE REFERENCES movimiento_inventario(id_movimiento) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_venta BIGINT REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_compra BIGINT REFERENCES compra(id_compra) ON UPDATE RESTRICT ON DELETE RESTRICT,
    stock_anterior INTEGER NOT NULL,
    stock_posterior INTEGER NOT NULL,
    fecha_registro TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT chk_kardex_stock_anterior CHECK (stock_anterior >= 0),
    CONSTRAINT chk_kardex_stock_posterior CHECK (stock_posterior >= 0),
    CONSTRAINT chk_kardex_origen_arco CHECK (
        ((id_venta IS NOT NULL)::INTEGER + (id_compra IS NOT NULL)::INTEGER) <= 1
    )
);
