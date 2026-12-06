-- LE FIL | Datos iniciales: roles
-- Ejecutar despues de crear la tabla rol.
USE le_fil;
INSERT INTO rol (nombre, descripcion)
SELECT 'ADMINISTRADOR', 'Acceso completo al sistema'
WHERE NOT EXISTS (SELECT 1 FROM rol WHERE nombre = 'ADMINISTRADOR');
INSERT INTO rol (nombre, descripcion)
SELECT 'VENDEDOR', 'Gestiona productos, inventario y ventas'
WHERE NOT EXISTS (SELECT 1 FROM rol WHERE nombre = 'VENDEDOR');
INSERT INTO rol (nombre, descripcion)
SELECT 'CLIENTE', 'Usuario que consulta y compra productos'
WHERE NOT EXISTS (SELECT 1 FROM rol WHERE nombre = 'CLIENTE');
