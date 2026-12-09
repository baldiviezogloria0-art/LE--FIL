-- LE-FIL | PostgreSQL DDL incremental (11): Revocacion de sesiones JWT
-- Se usa para invalidar tokens al cerrar sesion y para rechazar tokens revocados.
-- Ejecutar despues de 99_schema_completo.sql (o despues de 02_seguridad_y_clientes.sql).

CREATE TABLE IF NOT EXISTS sesion_revocada (
    id_sesion_revocada BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    jti VARCHAR(100) NOT NULL UNIQUE,
    id_usuario BIGINT NOT NULL REFERENCES usuario(id_usuario) ON UPDATE RESTRICT ON DELETE RESTRICT,
    fecha_revocacion TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    fecha_expiracion TIMESTAMPTZ NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_sesion_revocada_jti ON sesion_revocada (jti);
CREATE INDEX IF NOT EXISTS ix_sesion_revocada_id_usuario ON sesion_revocada (id_usuario);
