-- Ejecutar manualmente en el entorno de pruebas de Supabase.
-- Requiere el esquema y los catálogos iniciales de LE-FIL.
-- Los archivos deben estar publicados en el frontend o en Supabase Storage.
-- Para Storage, sustituir base_url por la URL pública del bucket y subir los archivos.
BEGIN;
DO $$
DECLARE
    base_url text := '/images/catalogo';
    ubicacion_id bigint;
    marca_id bigint;
    categoria_id bigint;
    talla_id bigint;
    color_id bigint;
    producto_id bigint;
    variante_id bigint;
    item record;
BEGIN
    SELECT id_ubicacion INTO ubicacion_id FROM ubicacion WHERE nombre = 'Tienda principal' AND estado = 'ACTIVO';
    SELECT id_marca INTO marca_id FROM marca WHERE nombre = 'Marca propia LE FIL';
    IF ubicacion_id IS NULL OR marca_id IS NULL THEN
        RAISE EXCEPTION 'Faltan Tienda principal o Marca propia LE FIL en los catálogos base';
    END IF;

    INSERT INTO color (nombre, codigo_hex) VALUES ('Gris', '#808080') ON CONFLICT (nombre) DO NOTHING;

    FOR item IN SELECT * FROM (VALUES
        ('Prueba Polera Vino', 'Poleras', 'M', 'Vino', 'UNISEX', 'TEST-POL-VINO-M', 85.00, 12, 'polera-vino.jpg'),
        ('Prueba Short Gris', 'Shorts', 'L', 'Gris', 'UNISEX', 'TEST-SHO-GRIS-L', 95.00, 8, 'short-gris.jpg'),
        ('Prueba Pijama Cuadros', 'Pijamas', 'M', 'Gris', 'UNISEX', 'TEST-PIJ-CUAD-M', 145.00, 10, 'pijama-cuadros.jpg')
    ) AS datos(nombre, categoria, talla, color, publico, sku, precio, stock, archivo)
    LOOP
        SELECT id_categoria INTO categoria_id FROM categoria WHERE nombre = item.categoria AND estado = 'ACTIVO';
        SELECT id_talla INTO talla_id FROM talla WHERE codigo = item.talla;
        SELECT id_color INTO color_id FROM color WHERE nombre = item.color;
        IF categoria_id IS NULL OR talla_id IS NULL OR color_id IS NULL THEN
            RAISE EXCEPTION 'Faltan catálogos base para %', item.nombre;
        END IF;

        SELECT id_producto INTO producto_id FROM producto WHERE nombre = item.nombre ORDER BY id_producto LIMIT 1;
        IF producto_id IS NULL THEN
            INSERT INTO producto (id_categoria, id_marca, nombre, descripcion, publico_objetivo, estado)
            VALUES (categoria_id, marca_id, item.nombre, 'Registro ficticio para verificar catálogo y carrito. Imagen ilustrativa.', item.publico::publico_objetivo_enum, 'ACTIVO')
            RETURNING id_producto INTO producto_id;
        END IF;

        SELECT id_variante INTO variante_id FROM variante_producto WHERE sku = item.sku;
        IF variante_id IS NOT NULL AND NOT EXISTS (SELECT 1 FROM variante_producto WHERE id_variante = variante_id AND id_producto = producto_id) THEN
            RAISE EXCEPTION 'El SKU % ya pertenece a otro producto', item.sku;
        END IF;
        IF variante_id IS NULL THEN
            INSERT INTO variante_producto (id_producto, id_talla, id_color, sku, procedencia, precio, costo, estado)
            VALUES (producto_id, talla_id, color_id, item.sku, 'BOLIVIA', item.precio, 40, 'ACTIVO')
            RETURNING id_variante INTO variante_id;
        END IF;

        INSERT INTO inventario (id_variante, id_ubicacion, stock, stock_minimo)
        VALUES (variante_id, ubicacion_id, item.stock, 2)
        ON CONFLICT (id_variante, id_ubicacion) DO NOTHING;

        INSERT INTO imagen_producto (id_producto, url_imagen, texto_alternativo, es_principal)
        SELECT producto_id, base_url || '/' || item.archivo, 'Imagen ilustrativa de ' || item.nombre, TRUE
        WHERE NOT EXISTS (SELECT 1 FROM imagen_producto WHERE id_producto = producto_id AND es_principal);
    END LOOP;
END $$;

-- Sustituye únicamente las URL de ejemplo originales del esquema inicial.
-- Son ilustraciones generadas y se identifican como tales en la web.
-- Cambiar estas rutas por URL de Storage si se decide alojar allí los archivos.
UPDATE imagen_producto AS img
SET url_imagen = '/images/catalogo/' || reemplazo.archivo,
    texto_alternativo = 'Imagen ilustrativa de ' || reemplazo.nombre
FROM producto AS p, (VALUES
    ('Polera Basica Algodon', 'https://cdn.lefil.bo/img/polera-basica-1.jpg', 'polera-vino.jpg'),
    ('Buso Oversize LE-FIL', 'https://cdn.lefil.bo/img/buso-oversize-1.jpg', 'buzo-negro-ilustrativo.jpg'),
    ('Chompa Tejida Andina', 'https://cdn.lefil.bo/img/chompa-andina-1.jpg', 'chompa-gris-ilustrativa.jpg')
) AS reemplazo(nombre, anterior, archivo)
WHERE img.id_producto = p.id_producto AND p.nombre = reemplazo.nombre AND img.url_imagen = reemplazo.anterior;
COMMIT;
