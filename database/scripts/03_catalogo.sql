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
