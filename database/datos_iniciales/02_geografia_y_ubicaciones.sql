-- LE-FIL | Datos iniciales (02): Departamentos, Ciudades y Ubicaciones (PostgreSQL)

INSERT INTO departamento (nombre, codigo) VALUES
    ('Tarija', 'TJA'),
    ('Santa Cruz', 'SCZ'),
    ('La Paz', 'LPZ'),
    ('Cochabamba', 'CBB')
ON CONFLICT (codigo) DO NOTHING;

INSERT INTO ciudad (id_departamento, nombre)
SELECT d.id_departamento, c.nombre
FROM (VALUES
    ('TJA', 'Tarija'),
    ('TJA', 'Yacuiba'),
    ('SCZ', 'Santa Cruz de la Sierra'),
    ('LPZ', 'La Paz'),
    ('CBB', 'Cochabamba')
) AS c(depto_codigo, nombre)
JOIN departamento d ON d.codigo = c.depto_codigo
ON CONFLICT (id_departamento, nombre) DO NOTHING;

INSERT INTO ubicacion (id_ciudad, nombre, tipo, direccion, estado)
SELECT c.id_ciudad, u.nombre, u.tipo::tipo_ubicacion_enum, u.direccion, 'ACTIVO'
FROM (VALUES
    ('Tarija', 'Tienda principal', 'TIENDA', 'Calle Sucre #420, Zona Central'),
    ('Tarija', 'Almacen principal', 'ALMACEN', 'Av. Circunvalacion #1050, Parque Industrial')
) AS u(ciudad_nombre, nombre, tipo, direccion)
JOIN ciudad c ON c.nombre = u.ciudad_nombre
ON CONFLICT (nombre) DO NOTHING;
