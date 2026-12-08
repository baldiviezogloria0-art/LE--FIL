-- LE-FIL | Datos iniciales (04): Proveedores (PostgreSQL)
-- REGISTROS DEMOSTRATIVOS: reemplazar por proveedores reales antes de produccion.

INSERT INTO proveedor (nombre, tipo_documento, numero_documento, telefono, correo, pais, direccion, estado) VALUES
    ('Textiles del Sur S.R.L.', 'NIT', '1020304050', '+591 46641122', 'ventas@textilesdelsur.bo', 'BOLIVIA', 'Parque Industrial Manzano 4, Tarija', 'ACTIVO'),
    ('Confecciones Andinas Lima', 'RUC', '20506070809', '+51 14223344', 'contacto@andinaslima.pe', 'PERU', 'Jr. Gamarra 850, La Victoria, Lima', 'ACTIVO')
ON CONFLICT (tipo_documento, numero_documento) WHERE tipo_documento IS NOT NULL AND numero_documento IS NOT NULL DO NOTHING;
