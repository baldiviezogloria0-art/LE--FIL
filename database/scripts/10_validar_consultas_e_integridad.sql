-- LE-FIL | Validacion de Consultas de Negocio e Integridad Referencial (PostgreSQL)

-- ============================================================================
-- PARTE A: CONSULTAS FUNCIONALES DE NEGOCIO
-- ============================================================================

-- 1. RBAC: Usuarios, roles y cantidad de permisos asignados
SELECT
    u.id_usuario,
    u.nombres || ' ' || u.apellidos AS nombre_completo,
    u.correo,
    r.nombre AS rol,
    COUNT(rp.id_permiso) AS total_permisos
FROM usuario u
JOIN rol r ON r.id_rol = u.id_rol
LEFT JOIN rol_permiso rp ON rp.id_rol = r.id_rol
GROUP BY u.id_usuario, nombre_completo, u.correo, r.nombre
ORDER BY u.id_usuario;

-- 2. Catalogo completo: productos, variantes, tallas, colores y stock por ubicacion
SELECT
    p.nombre AS producto,
    c.nombre AS categoria,
    m.nombre AS marca,
    p.publico_objetivo,
    vp.sku,
    t.codigo AS talla,
    col.nombre AS color,
    vp.procedencia,
    vp.precio,
    ub.nombre AS ubicacion,
    ci.nombre AS ciudad,
    COALESCE(inv.stock, 0) AS stock_actual
FROM variante_producto vp
JOIN producto p ON p.id_producto = vp.id_producto
JOIN categoria c ON c.id_categoria = p.id_categoria
JOIN marca m ON m.id_marca = p.id_marca
JOIN talla t ON t.id_talla = vp.id_talla
JOIN color col ON col.id_color = vp.id_color
LEFT JOIN inventario inv ON inv.id_variante = vp.id_variante
LEFT JOIN ubicacion ub ON ub.id_ubicacion = inv.id_ubicacion
LEFT JOIN ciudad ci ON ci.id_ciudad = ub.id_ciudad
ORDER BY p.nombre, t.orden_visual, ub.nombre;

-- 3. Resumen de ventas con vista 3FN vw_venta_totales, pagos y envios
SELECT
    vt.id_venta,
    uc.nombres || ' ' || uc.apellidos AS cliente,
    uv.nombres || ' ' || uv.apellidos AS vendedor,
    vt.estado AS estado_venta,
    vt.subtotal_bruto,
    vt.descuento_detalle,
    vt.descuento_cupones,
    vt.total_neto,
    COALESCE(SUM(pg.monto) FILTER (WHERE pg.estado = 'CONFIRMADO'), 0) AS total_pagado,
    en.estado AS estado_envio,
    ci.nombre || ' (' || dep.codigo || ')' AS destino_envio
FROM vw_venta_totales vt
JOIN cliente cl ON cl.id_cliente = vt.id_cliente
JOIN usuario uc ON uc.id_usuario = cl.id_usuario
JOIN usuario uv ON uv.id_usuario = vt.id_usuario
LEFT JOIN pago pg ON pg.id_venta = vt.id_venta
LEFT JOIN envio en ON en.id_venta = vt.id_venta
LEFT JOIN direccion_cliente dc ON dc.id_direccion = en.id_direccion
LEFT JOIN ciudad ci ON ci.id_ciudad = dc.id_ciudad
LEFT JOIN departamento dep ON dep.id_departamento = ci.id_departamento
GROUP BY vt.id_venta, cliente, vendedor, vt.estado, vt.subtotal_bruto,
         vt.descuento_detalle, vt.descuento_cupones, vt.total_neto,
         en.estado, destino_envio
ORDER BY vt.id_venta;

-- 4. Resumen de compras con vista 3FN vw_compra_totales
SELECT
    ct.id_compra,
    pr.nombre AS proveedor,
    pr.pais,
    ct.numero_comprobante,
    ct.estado,
    ct.cantidad_items,
    ct.total_compra
FROM vw_compra_totales ct
JOIN proveedor pr ON pr.id_proveedor = ct.id_proveedor
ORDER BY ct.id_compra;

-- 5. Trazabilidad de Kardex de inventario
SELECT
    k.id_kardex,
    mi.fecha_movimiento,
    mi.tipo,
    vp.sku,
    ub.nombre AS ubicacion,
    k.stock_anterior,
    mi.cantidad,
    k.stock_posterior,
    CASE
        WHEN k.id_venta IS NOT NULL THEN 'VENTA #' || k.id_venta
        WHEN k.id_compra IS NOT NULL THEN 'COMPRA #' || k.id_compra
        ELSE 'MANUAL'
    END AS origen
FROM kardex_inventario k
JOIN movimiento_inventario mi ON mi.id_movimiento = k.id_movimiento
JOIN variante_producto vp ON vp.id_variante = mi.id_variante
JOIN ubicacion ub ON ub.id_ubicacion = mi.id_ubicacion
ORDER BY k.id_kardex;

-- ============================================================================
-- PARTE B: PRUEBAS NEGATIVAS DE INTEGRIDAD DE DATOS (DEBEN SER RECHAZADAS)
-- ============================================================================

DO $$
DECLARE
    v_id_cliente BIGINT;
    v_id_ciudad BIGINT;
    v_id_producto BIGINT;
    v_id_venta BIGINT;
    v_id_compra BIGINT;
    v_id_variante BIGINT;
    v_id_ubicacion BIGINT;
    v_id_usuario BIGINT;
    v_id_direccion BIGINT;
BEGIN
    SELECT id_cliente INTO v_id_cliente FROM cliente LIMIT 1;
    SELECT id_ciudad INTO v_id_ciudad FROM ciudad LIMIT 1;
    SELECT id_producto INTO v_id_producto FROM producto LIMIT 1;
    SELECT id_venta INTO v_id_venta FROM venta ORDER BY id_venta ASC LIMIT 1;
    SELECT id_compra INTO v_id_compra FROM compra ORDER BY id_compra DESC LIMIT 1;
    SELECT id_variante INTO v_id_variante FROM detalle_venta WHERE id_venta = v_id_venta LIMIT 1;
    SELECT id_ubicacion INTO v_id_ubicacion FROM ubicacion LIMIT 1;
    SELECT id_usuario INTO v_id_usuario FROM usuario LIMIT 1;
    SELECT id_direccion INTO v_id_direccion FROM direccion_cliente WHERE id_cliente = v_id_cliente LIMIT 1;

    -- Test 1: FK inexistente en usuario.id_rol
    BEGIN
        INSERT INTO usuario (id_rol, nombres, apellidos, correo, password_hash)
        VALUES (999999, 'Test', 'FK', 'fail.fk@lefil.bo', 'hash');
        RAISE EXCEPTION 'FALLO Test 1: Se permitio insertar usuario con id_rol inexistente';
    EXCEPTION WHEN foreign_key_violation THEN
        RAISE NOTICE 'OK Test 1: FK usuario.id_rol rechazo rol inexistente.';
    END;

    -- Test 2: CHECK calificacion fuera de rango (1..5)
    BEGIN
        INSERT INTO resena (id_cliente, id_producto, calificacion, comentario)
        VALUES (v_id_cliente, v_id_producto, 6, 'Fuera de rango');
        RAISE EXCEPTION 'FALLO Test 2: Se permitio calificacion > 5';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'OK Test 2: CHECK resena.calificacion rechazo valor 6.';
    END;

    -- Test 3: CHECK cronologico en envio (fecha_entrega < fecha_envio) usando venta sin envio
    BEGIN
        INSERT INTO venta (id_cliente, id_usuario, estado)
        VALUES (v_id_cliente, v_id_usuario, 'PENDIENTE')
        RETURNING id_venta INTO v_id_venta;

        INSERT INTO envio (id_venta, id_direccion, fecha_envio, fecha_entrega)
        VALUES (v_id_venta, v_id_direccion, '2026-12-08 10:00:00-04', '2026-12-07 10:00:00-04');
        RAISE EXCEPTION 'FALLO Test 3: Se permitio fecha_entrega anterior a fecha_envio';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'OK Test 3: CHECK envio rechazo fecha_entrega < fecha_envio.';
    END;

    -- Recuperar la primera venta para los siguientes tests
    SELECT id_venta INTO v_id_venta FROM venta ORDER BY id_venta ASC LIMIT 1;

    -- Test 4a: Arco exclusivo en control_operacion_inventario (ambos NULL)
    BEGIN
        INSERT INTO control_operacion_inventario (id_venta, id_compra, id_ubicacion, id_usuario)
        VALUES (NULL, NULL, v_id_ubicacion, v_id_usuario);
        RAISE EXCEPTION 'FALLO Test 4a: Se permitio control_operacion sin venta ni compra';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'OK Test 4a: Arco exclusivo rechazo ambos NULL.';
    END;

    -- Test 4b: Arco exclusivo en control_operacion_inventario (ambos NO NULL usando venta y compra sin control previo)
    BEGIN
        INSERT INTO control_operacion_inventario (id_venta, id_compra, id_ubicacion, id_usuario)
        VALUES (
            (SELECT v.id_venta FROM venta v WHERE NOT EXISTS (SELECT 1 FROM control_operacion_inventario c WHERE c.id_venta = v.id_venta) LIMIT 1),
            v_id_compra,
            v_id_ubicacion,
            v_id_usuario
        );
        RAISE EXCEPTION 'FALLO Test 4b: Se permitio control_operacion con venta y compra simultaneas';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'OK Test 4b: Arco exclusivo rechazo ambos NO NULL.';
    END;

    -- Test 5: Indice unico parcial (segunda direccion principal para el mismo cliente)
    BEGIN
        INSERT INTO direccion_cliente (id_cliente, id_ciudad, alias, direccion, es_principal)
        VALUES (v_id_cliente, v_id_ciudad, 'Duplicada', 'Calle Falsa 123', TRUE);
        RAISE EXCEPTION 'FALLO Test 5: Se permitieron dos direcciones principales para el mismo cliente';
    EXCEPTION WHEN unique_violation THEN
        RAISE NOTICE 'OK Test 5: Indice unico parcial rechazo segunda direccion principal.';
    END;

    -- Test 6: Unicidad de variante dentro de detalle_venta
    BEGIN
        INSERT INTO detalle_venta (id_venta, id_variante, cantidad, precio_unitario)
        VALUES (v_id_venta, v_id_variante, 1, 50.00);
        RAISE EXCEPTION 'FALLO Test 6: Se permitio repetir variante en la misma venta';
    EXCEPTION WHEN unique_violation THEN
        RAISE NOTICE 'OK Test 6: UNIQUE(id_venta, id_variante) rechazo linea duplicada.';
    END;

    -- Test 7: Integridad referencial ON DELETE RESTRICT en departamento
    BEGIN
        DELETE FROM departamento WHERE codigo = 'TJA';
        RAISE EXCEPTION 'FALLO Test 7: Se permitio eliminar departamento con ciudades asociadas';
    EXCEPTION WHEN restrict_violation OR foreign_key_violation THEN
        RAISE NOTICE 'OK Test 7: ON DELETE RESTRICT impidio borrar departamento con ciudades.';
    END;

    -- Test 8: CHECK cupon porcentaje > 100
    BEGIN
        INSERT INTO cupon (codigo, tipo_descuento, valor, fecha_inicio, fecha_fin, usos_maximos)
        VALUES ('INVALIDO150', 'PORCENTAJE', 150.00, NOW(), NOW() + INTERVAL '1 day', 10);
        RAISE EXCEPTION 'FALLO Test 8: Se permitio cupon porcentaje > 100';
    EXCEPTION WHEN check_violation THEN
        RAISE NOTICE 'OK Test 8: CHECK cupon rechazo porcentaje mayor a 100.';
    END;
END $$;
