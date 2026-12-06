-- LE FIL | Datos iniciales: marcas
-- Registro de ejemplo editable: reemplazar por marcas reales si corresponde.
USE le_fil;
INSERT INTO marca (nombre, descripcion, estado)
SELECT 'Marca propia LE FIL', 'Marca de ejemplo para organizar productos propios', 'ACTIVA'
WHERE NOT EXISTS (SELECT 1 FROM marca WHERE nombre='Marca propia LE FIL');
