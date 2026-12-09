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
