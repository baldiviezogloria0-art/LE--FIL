-- Solo para la base de pruebas de LE-FIL.
-- Publicar primero frontend/public/images/catalogo/ con las 16 imágenes.
-- Reejecutable. No modifica productos ni existencias ya registrados.
BEGIN;
DO $$
DECLARE
    item record;
    talla_item record;
    ubicacion_id bigint;
    marca_id bigint;
    categoria_id bigint;
    color_id bigint;
    producto_id bigint;
    variante_id bigint;
    sku_base text;
    sku_actual text;
BEGIN
    PERFORM pg_advisory_xact_lock(160026);
    SELECT id_ubicacion INTO ubicacion_id FROM ubicacion
    WHERE nombre = 'Tienda principal' AND estado = 'ACTIVO';
    SELECT id_marca INTO marca_id FROM marca
    WHERE nombre = 'Marca propia LE FIL' AND estado = 'ACTIVO';
    IF ubicacion_id IS NULL OR marca_id IS NULL THEN
        RAISE EXCEPTION 'Faltan la ubicación o marca base activas';
    END IF;

    INSERT INTO categoria (nombre, descripcion, estado)
    VALUES ('Chaquetas', 'Chaquetas y prendas de abrigo', 'ACTIVO')
    ON CONFLICT (nombre) DO NOTHING;

    FOR item IN SELECT * FROM (VALUES
        ('01', 'Chompa Polo Midnight', 'Chompas', 'Azul Marino', '#1B365D', 185, 'chompa-polo-midnight', 12),
        ('02', 'Polo Tejido Ivory', 'Poleras', 'Blanco y negro', '#FFFFFF', 120, 'polo-tejido-ivory', 10),
        ('03', 'Jogger Urban Gris', 'Pantalones', 'Gris', '#808080', 155, 'jogger-urban-gris', 11),
        ('04', 'Short Navy Sport', 'Shorts', 'Azul Marino', '#1B365D', 90, 'short-navy-sport', 9),
        ('05', 'Jogger Street Black', 'Pantalones', 'Negro y crema', '#252525', 175, 'jogger-street-black', 13),
        ('06', 'Short Olive Comfort', 'Shorts', 'Verde oliva', '#78866B', 95, 'short-olive-comfort', 10),
        ('07', 'Polera Dual Sand', 'Poleras', 'Beige y negro', '#D8C3A5', 110, 'polera-dual-sand', 12),
        ('08', 'Cargo Linen', 'Pantalones', 'Beige', '#D8C3A5', 190, 'cargo-linen', 8),
        ('09', 'Jogger Navy Line', 'Pantalones', 'Azul Marino', '#1B365D', 165, 'jogger-navy-line', 14),
        ('10', 'Jogger Contrast', 'Pantalones', 'Negro y gris', '#252525', 170, 'jogger-contrast', 11),
        ('11', 'Short Graphite', 'Shorts', 'Negro', '#111111', 95, 'short-graphite', 9),
        ('12', 'Cargo Olive', 'Pantalones', 'Verde oliva', '#78866B', 185, 'cargo-olive', 12),
        ('13', 'Chaqueta Heritage', 'Chaquetas', 'Crema y mostaza', '#C5A15A', 260, 'chaqueta-heritage', 8),
        ('14', 'Short Colorblock', 'Shorts', 'Azul, rojo y blanco', '#1B365D', 105, 'short-colorblock', 10),
        ('15', 'Pantalón Tailored Sand', 'Pantalones', 'Beige', '#D8C3A5', 180, 'pantalon-tailored-sand', 11),
        ('16', 'Polera Sport Bordeaux', 'Poleras', 'Vino', '#722F37', 125, 'polera-sport-bordeaux', 12)
    ) AS datos(numero, nombre, categoria, color, hex, precio, archivo, stock)
    LOOP
        SELECT id_categoria INTO categoria_id FROM categoria
        WHERE nombre = item.categoria AND estado = 'ACTIVO';
        IF categoria_id IS NULL THEN
            RAISE EXCEPTION 'Falta categoría activa para %', item.nombre;
        END IF;
        INSERT INTO color (nombre, codigo_hex) VALUES (item.color, item.hex)
        ON CONFLICT (nombre) DO NOTHING;
        SELECT id_color INTO color_id FROM color WHERE nombre = item.color;

        sku_base := 'LFL16-' || item.numero || '-';
        SELECT v.id_producto INTO producto_id FROM variante_producto v
        WHERE v.sku = sku_base || 'M';
        IF producto_id IS NULL THEN
            IF EXISTS (SELECT 1 FROM producto WHERE nombre = item.nombre) THEN
                RAISE EXCEPTION 'Ya existe un producto llamado % sin el SKU esperado', item.nombre;
            END IF;
            INSERT INTO producto (id_categoria, id_marca, nombre, descripcion, publico_objetivo, estado)
            VALUES (categoria_id, marca_id, item.nombre,
                'Producto ficticio para probar el catálogo y el carrito. Imagen ilustrativa.',
                'UNISEX', 'ACTIVO')
            RETURNING id_producto INTO producto_id;
        ELSIF NOT EXISTS (SELECT 1 FROM producto WHERE id_producto = producto_id AND nombre = item.nombre) THEN
            RAISE EXCEPTION 'El SKU % pertenece a otro producto', sku_base || 'M';
        END IF;

        FOR talla_item IN SELECT codigo, id_talla FROM talla WHERE codigo IN ('S', 'M', 'L', 'XL')
        LOOP
            sku_actual := sku_base || talla_item.codigo;
            SELECT id_variante INTO variante_id FROM variante_producto WHERE sku = sku_actual;
            IF variante_id IS NULL THEN
                INSERT INTO variante_producto
                    (id_producto, id_talla, id_color, sku, procedencia, precio, costo, estado)
                VALUES (producto_id, talla_item.id_talla, color_id, sku_actual, 'BOLIVIA',
                    item.precio, round(item.precio * 0.6, 2), 'ACTIVO')
                RETURNING id_variante INTO variante_id;
            ELSIF NOT EXISTS (
                SELECT 1 FROM variante_producto WHERE id_variante = variante_id
                AND id_producto = producto_id AND id_talla = talla_item.id_talla AND id_color = color_id
            ) THEN
                RAISE EXCEPTION 'El SKU % tiene atributos distintos', sku_actual;
            END IF;
            INSERT INTO inventario (id_variante, id_ubicacion, stock, stock_minimo)
            VALUES (variante_id, ubicacion_id, item.stock, 2)
            ON CONFLICT (id_variante, id_ubicacion) DO NOTHING;
        END LOOP;
        IF (SELECT count(*) FROM talla WHERE codigo IN ('S', 'M', 'L', 'XL')) <> 4 THEN
            RAISE EXCEPTION 'Faltan tallas S, M, L o XL';
        END IF;
        INSERT INTO imagen_producto (id_producto, url_imagen, texto_alternativo, es_principal)
        SELECT producto_id, '/images/catalogo/' || item.archivo || '.jpg',
            'Imagen ilustrativa de ' || item.nombre, TRUE
        WHERE NOT EXISTS (
            SELECT 1 FROM imagen_producto WHERE id_producto = producto_id AND es_principal
        );
    END LOOP;
END $$;
COMMIT;

-- Comprobación de los 16 productos y sus variantes.
SELECT p.nombre, count(DISTINCT v.id_variante) AS variantes,
       coalesce(sum(i.stock), 0) AS stock_total,
       max(img.url_imagen) FILTER (WHERE img.es_principal) AS imagen
FROM producto p
JOIN variante_producto v ON v.id_producto = p.id_producto AND v.sku LIKE 'LFL16-%'
LEFT JOIN inventario i ON i.id_variante = v.id_variante
LEFT JOIN imagen_producto img ON img.id_producto = p.id_producto AND img.es_principal
GROUP BY p.id_producto, p.nombre ORDER BY p.nombre;
