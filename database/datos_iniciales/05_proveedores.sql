-- LE FIL | Datos iniciales: proveedores
-- REGISTROS DEMOSTRATIVOS: no representan empresas reales.
-- Reemplazar por proveedores reales antes de usar el sistema.
USE le_fil;
INSERT INTO proveedor (nombre, pais, estado)
SELECT 'Proveedor nacional de ejemplo', 'BOLIVIA', 'ACTIVO'
WHERE NOT EXISTS (SELECT 1 FROM proveedor WHERE nombre='Proveedor nacional de ejemplo');
INSERT INTO proveedor (nombre, pais, estado)
SELECT 'Proveedor importador de ejemplo', 'PERU', 'ACTIVO'
WHERE NOT EXISTS (SELECT 1 FROM proveedor WHERE nombre='Proveedor importador de ejemplo');
