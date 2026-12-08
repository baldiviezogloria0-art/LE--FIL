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
