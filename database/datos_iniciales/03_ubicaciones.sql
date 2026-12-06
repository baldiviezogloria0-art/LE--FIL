-- LE FIL | Datos iniciales: ubicaciones
-- Ajustar ciudad/departamento si corresponde.
USE le_fil;
INSERT INTO ubicacion (nombre, tipo, ciudad, departamento, estado)
SELECT 'Tienda principal', 'TIENDA', 'Tarija', 'Tarija', 'ACTIVA'
WHERE NOT EXISTS (SELECT 1 FROM ubicacion WHERE nombre='Tienda principal');
INSERT INTO ubicacion (nombre, tipo, ciudad, departamento, estado)
SELECT 'Almacen principal', 'ALMACEN', 'Tarija', 'Tarija', 'ACTIVA'
WHERE NOT EXISTS (SELECT 1 FROM ubicacion WHERE nombre='Almacen principal');
