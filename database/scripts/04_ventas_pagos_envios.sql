-- LE-FIL | PostgreSQL DDL (04): Reservas, Ventas, Cupones, Pagos y Envios
-- Tablas: reserva, detalle_reserva, venta, detalle_venta, cupon, venta_cupon, pago, envio

CREATE TABLE IF NOT EXISTS reserva (
    id_reserva BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cliente BIGINT NOT NULL REFERENCES cliente(id_cliente) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_reserva TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    fecha_vencimiento TIMESTAMPTZ NOT NULL,
    estado estado_reserva_enum NOT NULL DEFAULT 'PENDIENTE',
    observaciones VARCHAR(500),
    CONSTRAINT chk_reserva_fechas CHECK (fecha_vencimiento > fecha_reserva)
);

CREATE TABLE IF NOT EXISTS detalle_reserva (
    id_detalle_reserva BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_reserva BIGINT NOT NULL REFERENCES reserva(id_reserva) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_variante BIGINT NOT NULL REFERENCES variante_producto(id_variante) ON UPDATE RESTRICT ON DELETE RESTRICT,
    cantidad INTEGER NOT NULL,
    precio_unitario NUMERIC(10,2) NOT NULL,
    CONSTRAINT uq_detalle_reserva_variante UNIQUE (id_reserva, id_variante),
    CONSTRAINT chk_detalle_reserva_cantidad CHECK (cantidad > 0),
    CONSTRAINT chk_detalle_reserva_precio CHECK (precio_unitario >= 0)
);

CREATE TABLE IF NOT EXISTS venta (
    id_venta BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cliente BIGINT NOT NULL REFERENCES cliente(id_cliente) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_usuario BIGINT NOT NULL REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_venta TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    estado estado_venta_enum NOT NULL DEFAULT 'PENDIENTE'
);

CREATE TABLE IF NOT EXISTS detalle_venta (
    id_detalle_venta BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_venta BIGINT NOT NULL REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_variante BIGINT NOT NULL REFERENCES variante_producto(id_variante) ON UPDATE RESTRICT ON DELETE RESTRICT,
    cantidad INTEGER NOT NULL,
    precio_unitario NUMERIC(10,2) NOT NULL,
    descuento NUMERIC(10,2) NOT NULL DEFAULT 0,
    CONSTRAINT uq_detalle_venta_variante UNIQUE (id_venta, id_variante),
    CONSTRAINT chk_detalle_venta_cantidad CHECK (cantidad > 0),
    CONSTRAINT chk_detalle_venta_precio CHECK (precio_unitario >= 0),
    CONSTRAINT chk_detalle_venta_descuento CHECK (descuento >= 0 AND descuento <= cantidad * precio_unitario)
);

CREATE TABLE IF NOT EXISTS cupon (
    id_cupon BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo VARCHAR(50) NOT NULL UNIQUE,
    descripcion VARCHAR(255),
    tipo_descuento tipo_descuento_enum NOT NULL,
    valor NUMERIC(10,2) NOT NULL,
    fecha_inicio TIMESTAMPTZ NOT NULL,
    fecha_fin TIMESTAMPTZ NOT NULL,
    usos_maximos INTEGER NOT NULL,
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO',
    CONSTRAINT chk_cupon_valor CHECK (valor > 0 AND (tipo_descuento <> 'PORCENTAJE' OR valor <= 100)),
    CONSTRAINT chk_cupon_fechas CHECK (fecha_fin >= fecha_inicio),
    CONSTRAINT chk_cupon_usos CHECK (usos_maximos > 0)
);

CREATE TABLE IF NOT EXISTS venta_cupon (
    id_venta_cupon BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_venta BIGINT NOT NULL REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_cupon BIGINT NOT NULL REFERENCES cupon(id_cupon) ON UPDATE RESTRICT ON DELETE RESTRICT,
    descuento_aplicado NUMERIC(10,2) NOT NULL,
    CONSTRAINT uq_venta_cupon UNIQUE (id_venta, id_cupon),
    CONSTRAINT chk_venta_cupon_descuento CHECK (descuento_aplicado >= 0)
);

CREATE TABLE IF NOT EXISTS pago (
    id_pago BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_venta BIGINT NOT NULL REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_pago TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    monto NUMERIC(10,2) NOT NULL,
    metodo metodo_pago_enum NOT NULL,
    referencia VARCHAR(100),
    estado estado_pago_enum NOT NULL DEFAULT 'PENDIENTE',
    CONSTRAINT chk_pago_monto CHECK (monto > 0)
);

CREATE TABLE IF NOT EXISTS envio (
    id_envio BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_venta BIGINT NOT NULL UNIQUE REFERENCES venta(id_venta) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_direccion BIGINT NOT NULL REFERENCES direccion_cliente(id_direccion) ON UPDATE RESTRICT ON DELETE RESTRICT,
    empresa_transporte VARCHAR(100),
    codigo_seguimiento VARCHAR(100),
    fecha_envio TIMESTAMPTZ,
    fecha_entrega TIMESTAMPTZ,
    costo_envio NUMERIC(10,2) NOT NULL DEFAULT 0,
    estado estado_envio_enum NOT NULL DEFAULT 'PENDIENTE',
    CONSTRAINT chk_envio_costo CHECK (costo_envio >= 0),
    CONSTRAINT chk_envio_fechas CHECK (fecha_entrega IS NULL OR fecha_envio IS NULL OR fecha_entrega >= fecha_envio)
);
