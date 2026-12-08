-- LE-FIL | PostgreSQL Schema Completo Consolidado (3FN Pura - 33 Tablas + 2 Vistas + Indices)
-- Generado a partir de los scripts modulares 00 a 08.

-- LE-FIL | PostgreSQL DDL (00): Tipos ENUM
-- Ejecutar primero antes de crear las tablas.

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_registro_enum') THEN
        CREATE TYPE estado_registro_enum AS ENUM ('ACTIVO', 'INACTIVO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'publico_objetivo_enum') THEN
        CREATE TYPE publico_objetivo_enum AS ENUM ('MASCULINO', 'FEMENINO', 'UNISEX');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'pais_origen_enum') THEN
        CREATE TYPE pais_origen_enum AS ENUM ('BOLIVIA', 'PERU', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'procedencia_enum') THEN
        CREATE TYPE procedencia_enum AS ENUM ('BOLIVIA', 'PERU');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_ubicacion_enum') THEN
        CREATE TYPE tipo_ubicacion_enum AS ENUM ('TIENDA', 'ALMACEN', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_reserva_enum') THEN
        CREATE TYPE estado_reserva_enum AS ENUM ('PENDIENTE', 'CONFIRMADA', 'CANCELADA', 'VENCIDA', 'CONVERTIDA_VENTA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_venta_enum') THEN
        CREATE TYPE estado_venta_enum AS ENUM ('PENDIENTE', 'PAGADA', 'ANULADA', 'ENVIADA', 'ENTREGADA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'metodo_pago_enum') THEN
        CREATE TYPE metodo_pago_enum AS ENUM ('EFECTIVO', 'QR', 'TRANSFERENCIA', 'TARJETA', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_pago_enum') THEN
        CREATE TYPE estado_pago_enum AS ENUM ('PENDIENTE', 'CONFIRMADO', 'RECHAZADO', 'REEMBOLSADO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_movimiento_enum') THEN
        CREATE TYPE tipo_movimiento_enum AS ENUM ('ENTRADA', 'SALIDA', 'AJUSTE');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_compra_enum') THEN
        CREATE TYPE estado_compra_enum AS ENUM ('PENDIENTE', 'RECIBIDA', 'CANCELADA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_envio_enum') THEN
        CREATE TYPE estado_envio_enum AS ENUM ('PENDIENTE', 'PREPARANDO', 'EN_TRANSITO', 'ENTREGADO', 'DEVUELTO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_descuento_enum') THEN
        CREATE TYPE tipo_descuento_enum AS ENUM ('PORCENTAJE', 'MONTO_FIJO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_resena_enum') THEN
        CREATE TYPE estado_resena_enum AS ENUM ('PUBLICADA', 'OCULTA');
    END IF;
END $$;

-- LE-FIL | PostgreSQL DDL (01): Geografia y Ubicaciones
-- Tablas: departamento, ciudad, ubicacion

CREATE TABLE IF NOT EXISTS departamento (
    id_departamento BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(80) NOT NULL UNIQUE,
    codigo VARCHAR(10) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS ciudad (
    id_ciudad BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_departamento BIGINT NOT NULL REFERENCES departamento(id_departamento) ON UPDATE RESTRICT ON DELETE RESTRICT,
    nombre VARCHAR(80) NOT NULL,
    CONSTRAINT uq_ciudad_departamento_nombre UNIQUE (id_departamento, nombre)
);

CREATE TABLE IF NOT EXISTS ubicacion (
    id_ubicacion BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_ciudad BIGINT NOT NULL REFERENCES ciudad(id_ciudad) ON UPDATE RESTRICT ON DELETE RESTRICT,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    tipo tipo_ubicacion_enum NOT NULL DEFAULT 'TIENDA',
    direccion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

-- LE-FIL | PostgreSQL DDL (02): Seguridad, RBAC y Clientes
-- Tablas: rol, permiso, rol_permiso, usuario, cliente, direccion_cliente

CREATE TABLE IF NOT EXISTS rol (
    id_rol BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    descripcion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

CREATE TABLE IF NOT EXISTS permiso (
    id_permiso BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo VARCHAR(80) NOT NULL UNIQUE,
    modulo VARCHAR(50) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    descripcion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

CREATE TABLE IF NOT EXISTS rol_permiso (
    id_rol_permiso BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_rol BIGINT NOT NULL REFERENCES rol(id_rol) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_permiso BIGINT NOT NULL REFERENCES permiso(id_permiso) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_asignacion TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_rol_permiso UNIQUE (id_rol, id_permiso)
);

CREATE TABLE IF NOT EXISTS usuario (
    id_usuario BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_rol BIGINT NOT NULL REFERENCES rol(id_rol) ON UPDATE RESTRICT ON DELETE RESTRICT,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    telefono VARCHAR(30),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO',
    fecha_registro TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS cliente (
    id_cliente BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_usuario BIGINT NOT NULL UNIQUE REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    documento_identidad VARCHAR(30) UNIQUE,
    fecha_nacimiento DATE,
    observaciones VARCHAR(500)
);

CREATE TABLE IF NOT EXISTS direccion_cliente (
    id_direccion BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cliente BIGINT NOT NULL REFERENCES cliente(id_cliente) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_ciudad BIGINT NOT NULL REFERENCES ciudad(id_ciudad) ON UPDATE RESTRICT ON DELETE RESTRICT,
    alias VARCHAR(50),
    zona VARCHAR(100),
    direccion VARCHAR(255) NOT NULL,
    referencia VARCHAR(255),
    es_principal BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_direccion_cliente_principal
    ON direccion_cliente (id_cliente)
    WHERE es_principal = TRUE;

-- LE-FIL | PostgreSQL DDL (03): Catalogo de Productos y Proveedores
-- Tablas: categoria, marca, talla, color, proveedor, producto, variante_producto, imagen_producto

CREATE TABLE IF NOT EXISTS categoria (
    id_categoria BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(80) NOT NULL UNIQUE,
    descripcion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

CREATE TABLE IF NOT EXISTS marca (
    id_marca BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

CREATE TABLE IF NOT EXISTS talla (
    id_talla BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo VARCHAR(30) NOT NULL UNIQUE,
    descripcion VARCHAR(100),
    orden_visual SMALLINT NOT NULL DEFAULT 0,
    CONSTRAINT chk_talla_orden_visual CHECK (orden_visual >= 0)
);

CREATE TABLE IF NOT EXISTS color (
    id_color BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    codigo_hex CHAR(7),
    CONSTRAINT chk_color_hex CHECK (codigo_hex IS NULL OR codigo_hex ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE TABLE IF NOT EXISTS proveedor (
    id_proveedor BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    tipo_documento VARCHAR(30),
    numero_documento VARCHAR(40),
    telefono VARCHAR(30),
    correo VARCHAR(150),
    pais pais_origen_enum NOT NULL DEFAULT 'BOLIVIA',
    direccion VARCHAR(255),
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO'
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_proveedor_documento
    ON proveedor (tipo_documento, numero_documento)
    WHERE tipo_documento IS NOT NULL AND numero_documento IS NOT NULL;

CREATE TABLE IF NOT EXISTS producto (
    id_producto BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_categoria BIGINT NOT NULL REFERENCES categoria(id_categoria) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_marca BIGINT NOT NULL REFERENCES marca(id_marca) ON UPDATE RESTRICT ON DELETE RESTRICT,
    nombre VARCHAR(150) NOT NULL,
    descripcion TEXT,
    publico_objetivo publico_objetivo_enum NOT NULL,
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO',
    fecha_creacion TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS variante_producto (
    id_variante BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_producto BIGINT NOT NULL REFERENCES producto(id_producto) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_talla BIGINT NOT NULL REFERENCES talla(id_talla) ON UPDATE RESTRICT ON DELETE RESTRICT,
    id_color BIGINT NOT NULL REFERENCES color(id_color) ON UPDATE RESTRICT ON DELETE RESTRICT,
    sku VARCHAR(80) NOT NULL UNIQUE,
    procedencia procedencia_enum NOT NULL,
    precio NUMERIC(10,2) NOT NULL,
    costo NUMERIC(10,2) NOT NULL,
    estado estado_registro_enum NOT NULL DEFAULT 'ACTIVO',
    CONSTRAINT uq_variante_atributos UNIQUE (id_producto, id_talla, id_color, procedencia),
    CONSTRAINT chk_variante_precio CHECK (precio >= 0),
    CONSTRAINT chk_variante_costo CHECK (costo >= 0)
);

CREATE TABLE IF NOT EXISTS imagen_producto (
    id_imagen BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_producto BIGINT NOT NULL REFERENCES producto(id_producto) ON UPDATE RESTRICT ON DELETE RESTRICT,
    url_imagen VARCHAR(500) NOT NULL,
    texto_alternativo VARCHAR(150),
    es_principal BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_imagen_producto_principal
    ON imagen_producto (id_producto)
    WHERE es_principal = TRUE;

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

-- LE-FIL | PostgreSQL DDL (08): Indices de Claves Foraneas y Consultas Frecuentes
-- Garantiza que todas las FKs tengan indice B-Tree completo para JOINs y ON DELETE/UPDATE RESTRICT.

-- Modulo Geografia y Ubicaciones
CREATE INDEX IF NOT EXISTS idx_ubicacion_id_ciudad ON ubicacion (id_ciudad);

-- Modulo Seguridad, RBAC y Clientes
CREATE INDEX IF NOT EXISTS idx_rol_permiso_id_permiso ON rol_permiso (id_permiso);
CREATE INDEX IF NOT EXISTS idx_usuario_id_rol ON usuario (id_rol);
CREATE INDEX IF NOT EXISTS idx_direccion_cliente_id_cliente ON direccion_cliente (id_cliente);
CREATE INDEX IF NOT EXISTS idx_direccion_cliente_id_ciudad ON direccion_cliente (id_ciudad);

-- Modulo Catalogo
CREATE INDEX IF NOT EXISTS idx_producto_id_categoria ON producto (id_categoria);
CREATE INDEX IF NOT EXISTS idx_producto_id_marca ON producto (id_marca);
CREATE INDEX IF NOT EXISTS idx_producto_estado_publico ON producto (estado, publico_objetivo);
CREATE INDEX IF NOT EXISTS idx_variante_producto_id_talla ON variante_producto (id_talla);
CREATE INDEX IF NOT EXISTS idx_variante_producto_id_color ON variante_producto (id_color);
CREATE INDEX IF NOT EXISTS idx_imagen_producto_id_producto ON imagen_producto (id_producto);

-- Modulo Reservas, Ventas, Cupones, Pagos y Envios
CREATE INDEX IF NOT EXISTS idx_reserva_id_cliente ON reserva (id_cliente);
CREATE INDEX IF NOT EXISTS idx_detalle_reserva_id_variante ON detalle_reserva (id_variante);
CREATE INDEX IF NOT EXISTS idx_venta_id_cliente ON venta (id_cliente);
CREATE INDEX IF NOT EXISTS idx_venta_id_usuario ON venta (id_usuario);
CREATE INDEX IF NOT EXISTS idx_venta_fecha_estado ON venta (fecha_venta DESC, estado);
CREATE INDEX IF NOT EXISTS idx_detalle_venta_id_variante ON detalle_venta (id_variante);
CREATE INDEX IF NOT EXISTS idx_venta_cupon_id_cupon ON venta_cupon (id_cupon);
CREATE INDEX IF NOT EXISTS idx_pago_id_venta ON pago (id_venta);
CREATE INDEX IF NOT EXISTS idx_envio_id_direccion ON envio (id_direccion);

-- Modulo Compras
CREATE INDEX IF NOT EXISTS idx_compra_id_proveedor ON compra (id_proveedor);
CREATE INDEX IF NOT EXISTS idx_compra_id_usuario ON compra (id_usuario);
CREATE INDEX IF NOT EXISTS idx_compra_fecha_estado ON compra (fecha_compra DESC, estado);
CREATE INDEX IF NOT EXISTS idx_detalle_compra_id_variante ON detalle_compra (id_variante);

-- Modulo Inventario y Kardex
CREATE INDEX IF NOT EXISTS idx_inventario_id_ubicacion ON inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_variante ON movimiento_inventario (id_variante);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_ubicacion ON movimiento_inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_usuario ON movimiento_inventario (id_usuario);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_fecha ON movimiento_inventario (fecha_movimiento DESC);
CREATE INDEX IF NOT EXISTS idx_control_operacion_id_ubicacion ON control_operacion_inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_control_operacion_id_usuario ON control_operacion_inventario (id_usuario);
CREATE INDEX IF NOT EXISTS idx_kardex_inventario_id_venta ON kardex_inventario (id_venta);
CREATE INDEX IF NOT EXISTS idx_kardex_inventario_id_compra ON kardex_inventario (id_compra);

-- Modulo Interaccion Clientes
CREATE INDEX IF NOT EXISTS idx_favorito_id_producto ON favorito (id_producto);
CREATE INDEX IF NOT EXISTS idx_resena_id_producto ON resena (id_producto);

