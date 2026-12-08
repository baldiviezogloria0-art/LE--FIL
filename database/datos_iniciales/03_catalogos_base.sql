-- LE-FIL | Datos iniciales (03): Catalogos Base (Categorias, Marcas, Tallas y Colores)

INSERT INTO categoria (nombre, descripcion, estado) VALUES
    ('Poleras', 'Poleras casuales y deportivas', 'ACTIVO'),
    ('Shorts', 'Shorts de tela y deportivos', 'ACTIVO'),
    ('Pantalones', 'Pantalones casuales y joggers', 'ACTIVO'),
    ('Conjuntos', 'Conjuntos completos de dos piezas', 'ACTIVO'),
    ('Busos', 'Busos y sudaderas con o sin capucha', 'ACTIVO'),
    ('Chompas', 'Chompas tejidas y abrigos', 'ACTIVO'),
    ('Pijamas', 'Pijamas de descanso', 'ACTIVO')
ON CONFLICT (nombre) DO NOTHING;

INSERT INTO marca (nombre, descripcion, estado) VALUES
    ('Marca propia LE FIL', 'Linea confeccionada y disenos propios de LE FIL', 'ACTIVO'),
    ('Andina Wear', 'Prendas importadas de linea andina', 'ACTIVO')
ON CONFLICT (nombre) DO NOTHING;

INSERT INTO talla (codigo, descripcion, orden_visual) VALUES
    ('XS', 'Extra Pequena', 1),
    ('S', 'Pequena', 2),
    ('M', 'Mediana', 3),
    ('L', 'Grande', 4),
    ('XL', 'Extra Grande', 5)
ON CONFLICT (codigo) DO NOTHING;

INSERT INTO color (nombre, codigo_hex) VALUES
    ('Negro', '#111111'),
    ('Blanco', '#FFFFFF'),
    ('Beige', '#D8C3A5'),
    ('Azul Marino', '#1B365D'),
    ('Vino', '#722F37')
ON CONFLICT (nombre) DO NOTHING;
