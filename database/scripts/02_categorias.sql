-- LE FIL | Datos iniciales: categorias
-- Ejecutar despues de crear la tabla categoria.
USE le_fil;
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Poleras', 'MASCULINO', 'Poleras para hombre'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Poleras' AND publico_objetivo='MASCULINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Shorts', 'MASCULINO', 'Shorts para hombre'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Shorts' AND publico_objetivo='MASCULINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Pantalones', 'MASCULINO', 'Pantalones para hombre'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Pantalones' AND publico_objetivo='MASCULINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Conjuntos', 'MASCULINO', 'Conjuntos masculinos'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Conjuntos' AND publico_objetivo='MASCULINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Busos', 'MASCULINO', 'Busos masculinos'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Busos' AND publico_objetivo='MASCULINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Chompas', 'FEMENINO', 'Chompas para mujer'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Chompas' AND publico_objetivo='FEMENINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Busos', 'FEMENINO', 'Busos femeninos'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Busos' AND publico_objetivo='FEMENINO');
INSERT INTO categoria (nombre, publico_objetivo, descripcion)
SELECT 'Pijamas', 'FEMENINO', 'Pijamas para mujer'
WHERE NOT EXISTS (SELECT 1 FROM categoria WHERE nombre='Pijamas' AND publico_objetivo='FEMENINO');
