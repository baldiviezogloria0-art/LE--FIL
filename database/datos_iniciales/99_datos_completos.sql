-- LE-FIL | Datos Iniciales y de Prueba Consolidados (PostgreSQL)
-- Separados completamente del esquema DDL (database/scripts).

-- LE-FIL | Datos iniciales (01): Roles, Permisos y Asignacion RBAC (PostgreSQL)

INSERT INTO rol (nombre, descripcion, estado) VALUES
    ('ADMINISTRADOR', 'Acceso completo al sistema', 'ACTIVO'),
    ('VENDEDOR', 'Gestiona productos, inventario, ventas y envios', 'ACTIVO'),
    ('CLIENTE', 'Usuario que consulta catalogo y realiza compras', 'ACTIVO')
ON CONFLICT (nombre) DO NOTHING;

INSERT INTO permiso (codigo, modulo, nombre, descripcion, estado) VALUES
    ('catalogo.ver', 'CATALOGO', 'Ver catalogo', 'Consultar productos, variantes y precios', 'ACTIVO'),
    ('catalogo.editar', 'CATALOGO', 'Editar catalogo', 'Crear y modificar categorias, marcas, productos y variantes', 'ACTIVO'),
    ('inventario.ver', 'INVENTARIO', 'Ver inventario', 'Consultar stock por ubicacion y kardex', 'ACTIVO'),
    ('inventario.ajustar', 'INVENTARIO', 'Ajustar inventario', 'Registrar entradas, salidas y ajustes manuales', 'ACTIVO'),
    ('ventas.crear', 'VENTAS', 'Crear ventas', 'Registrar ventas y reservas', 'ACTIVO'),
    ('ventas.ver', 'VENTAS', 'Ver ventas', 'Consultar historial y detalle de ventas', 'ACTIVO'),
    ('ventas.anular', 'VENTAS', 'Anular ventas', 'Anular ventas y revertir operaciones', 'ACTIVO'),
    ('compras.crear', 'COMPRAS', 'Crear compras', 'Registrar ordenes de compra a proveedores', 'ACTIVO'),
    ('compras.recibir', 'COMPRAS', 'Recibir compras', 'Confirmar recepcion de compra e ingreso a stock', 'ACTIVO'),
    ('envios.gestionar', 'ENVIOS', 'Gestionar envios', 'Actualizar estados y guias de despacho', 'ACTIVO'),
    ('usuarios.gestionar', 'SEGURIDAD', 'Gestionar usuarios', 'Administrar usuarios, roles y permisos', 'ACTIVO')
ON CONFLICT (codigo) DO NOTHING;

-- ADMINISTRADOR recibe todos los permisos
INSERT INTO rol_permiso (id_rol, id_permiso)
SELECT r.id_rol, p.id_permiso
FROM rol r
CROSS JOIN permiso p
WHERE r.nombre = 'ADMINISTRADOR'
ON CONFLICT (id_rol, id_permiso) DO NOTHING;

-- VENDEDOR recibe permisos operativos de catalogo, inventario, ventas, compras y envios
INSERT INTO rol_permiso (id_rol, id_permiso)
SELECT r.id_rol, p.id_permiso
FROM rol r
JOIN permiso p ON p.codigo IN (
    'catalogo.ver', 'catalogo.editar',
    'inventario.ver', 'inventario.ajustar',
    'ventas.crear', 'ventas.ver',
    'compras.crear', 'compras.recibir',
    'envios.gestionar'
)
WHERE r.nombre = 'VENDEDOR'
ON CONFLICT (id_rol, id_permiso) DO NOTHING;

-- CLIENTE recibe permisos de consulta y compra
INSERT INTO rol_permiso (id_rol, id_permiso)
SELECT r.id_rol, p.id_permiso
FROM rol r
JOIN permiso p ON p.codigo IN ('catalogo.ver', 'ventas.crear')
WHERE r.nombre = 'CLIENTE'
ON CONFLICT (id_rol, id_permiso) DO NOTHING;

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

-- LE-FIL | Datos iniciales (04): Proveedores (PostgreSQL)
-- REGISTROS DEMOSTRATIVOS: reemplazar por proveedores reales antes de produccion.

INSERT INTO proveedor (nombre, tipo_documento, numero_documento, telefono, correo, pais, direccion, estado) VALUES
    ('Textiles del Sur S.R.L.', 'NIT', '1020304050', '+591 46641122', 'ventas@textilesdelsur.bo', 'BOLIVIA', 'Parque Industrial Manzano 4, Tarija', 'ACTIVO'),
    ('Confecciones Andinas Lima', 'RUC', '20506070809', '+51 14223344', 'contacto@andinaslima.pe', 'PERU', 'Jr. Gamarra 850, La Victoria, Lima', 'ACTIVO')
ON CONFLICT (tipo_documento, numero_documento) WHERE tipo_documento IS NOT NULL AND numero_documento IS NOT NULL DO NOTHING;

-- LE-FIL | Datos de prueba (05): Usuarios, Clientes, Productos, Compras, Inventario, Ventas, Pagos, Envios y Resenas
-- Ejecutar dentro de transaccion despues de los catalogos iniciales (01 a 04).

BEGIN;

-- 1. Usuarios de prueba
INSERT INTO usuario (id_rol, nombres, apellidos, correo, password_hash, telefono, estado)
SELECT r.id_rol, u.nombres, u.apellidos, u.correo, u.password_hash, u.telefono, 'ACTIVO'
FROM (VALUES
    ('ADMINISTRADOR', 'Elena', 'Vargas', 'admin@lefil.bo', '$2a$11$demo_hash_admin_lefil', '70011001'),
    ('VENDEDOR', 'Mateo', 'Paredes', 'vendedor@lefil.bo', '$2a$11$demo_hash_vendedor_lefil', '70011002'),
    ('CLIENTE', 'Carlos', 'Mendez', 'carlos.mendez@correo.bo', '$2a$11$demo_hash_carlos_lefil', '71822001'),
    ('CLIENTE', 'Lucia', 'Rojas', 'lucia.rojas@correo.bo', '$2a$11$demo_hash_lucia_lefil', '71822002')
) AS u(rol_nombre, nombres, apellidos, correo, password_hash, telefono)
JOIN rol r ON r.nombre = u.rol_nombre
ON CONFLICT (correo) DO NOTHING;

-- 2. Clientes (1:1 con usuario)
INSERT INTO cliente (id_usuario, documento_identidad, fecha_nacimiento, observaciones)
SELECT u.id_usuario, c.doc, c.fnac::DATE, c.obs
FROM (VALUES
    ('carlos.mendez@correo.bo', '7123456-TJA', '1998-05-14', 'Cliente frecuente de tienda central'),
    ('lucia.rojas@correo.bo', '8234567-SCZ', '2000-11-22', 'Prefiere envios a domicilio')
) AS c(correo, doc, fnac, obs)
JOIN usuario u ON u.correo = c.correo
ON CONFLICT (id_usuario) DO NOTHING;

-- 3. Direcciones de clientes
INSERT INTO direccion_cliente (id_cliente, id_ciudad, alias, zona, direccion, referencia, es_principal)
SELECT cl.id_cliente, ci.id_ciudad, d.alias, d.zona, d.direccion, d.referencia, d.es_principal
FROM (VALUES
    ('carlos.mendez@correo.bo', 'Tarija', 'Casa', 'Las Panosas', 'Calle Ingavi #312', 'Porton cafe', TRUE),
    ('carlos.mendez@correo.bo', 'Yacuiba', 'Trabajo', 'Centro', 'Av. San Martin #180', 'Edificio Norte piso 2', FALSE),
    ('lucia.rojas@correo.bo', 'Santa Cruz de la Sierra', 'Departamento', 'Equipetrol', 'Calle Los Tucanes #45', 'Condominio Sol', TRUE)
) AS d(correo, ciudad_nombre, alias, zona, direccion, referencia, es_principal)
JOIN usuario u ON u.correo = d.correo
JOIN cliente cl ON cl.id_usuario = u.id_usuario
JOIN ciudad ci ON ci.nombre = d.ciudad_nombre
WHERE NOT EXISTS (
    SELECT 1 FROM direccion_cliente dc
    WHERE dc.id_cliente = cl.id_cliente AND dc.alias = d.alias
);

-- 4. Productos
INSERT INTO producto (id_categoria, id_marca, nombre, descripcion, publico_objetivo, estado)
SELECT cat.id_categoria, m.id_marca, p.nombre, p.descripcion, p.publico::publico_objetivo_enum, 'ACTIVO'
FROM (VALUES
    ('Poleras', 'Marca propia LE FIL', 'Polera Basica Algodon', 'Polera 100% algodon peinado nacional', 'MASCULINO'),
    ('Busos', 'Marca propia LE FIL', 'Buso Oversize LE-FIL', 'Buso corte oversize con friza liviana', 'UNISEX'),
    ('Chompas', 'Andina Wear', 'Chompa Tejida Andina', 'Chompa de hilo suave para temporada fria', 'FEMENINO')
) AS p(cat_nombre, marca_nombre, nombre, descripcion, publico)
JOIN categoria cat ON cat.nombre = p.cat_nombre
JOIN marca m ON m.nombre = p.marca_nombre
WHERE NOT EXISTS (SELECT 1 FROM producto pr WHERE pr.nombre = p.nombre);

-- 5. Imagenes de productos
INSERT INTO imagen_producto (id_producto, url_imagen, texto_alternativo, es_principal)
SELECT pr.id_producto, img.url, img.alt, img.es_principal
FROM (VALUES
    ('Polera Basica Algodon', 'https://cdn.lefil.bo/img/polera-basica-1.jpg', 'Polera Basica Algodon frente', TRUE),
    ('Polera Basica Algodon', 'https://cdn.lefil.bo/img/polera-basica-2.jpg', 'Polera Basica Algodon detalle', FALSE),
    ('Buso Oversize LE-FIL', 'https://cdn.lefil.bo/img/buso-oversize-1.jpg', 'Buso Oversize LE-FIL frente', TRUE),
    ('Chompa Tejida Andina', 'https://cdn.lefil.bo/img/chompa-andina-1.jpg', 'Chompa Tejida Andina frente', TRUE)
) AS img(prod_nombre, url, alt, es_principal)
JOIN producto pr ON pr.nombre = img.prod_nombre
WHERE NOT EXISTS (
    SELECT 1 FROM imagen_producto ip WHERE ip.id_producto = pr.id_producto AND ip.url_imagen = img.url
);

-- 6. Variantes de producto (SKU)
INSERT INTO variante_producto (id_producto, id_talla, id_color, sku, procedencia, precio, costo, estado)
SELECT pr.id_producto, t.id_talla, c.id_color, v.sku, v.procedencia::procedencia_enum, v.precio, v.costo, 'ACTIVO'
FROM (VALUES
    ('Polera Basica Algodon', 'M', 'Negro', 'POL-NEG-M-BO', 'BOLIVIA', 85.00, 45.00),
    ('Polera Basica Algodon', 'L', 'Blanco', 'POL-BLA-L-BO', 'BOLIVIA', 85.00, 45.00),
    ('Buso Oversize LE-FIL', 'M', 'Beige', 'BUS-BEI-M-PE', 'PERU', 180.00, 105.00),
    ('Chompa Tejida Andina', 'S', 'Vino', 'CHO-VIN-S-PE', 'PERU', 220.00, 130.00)
) AS v(prod_nombre, talla_cod, color_nom, sku, procedencia, precio, costo)
JOIN producto pr ON pr.nombre = v.prod_nombre
JOIN talla t ON t.codigo = v.talla_cod
JOIN color c ON c.nombre = v.color_nom
ON CONFLICT (sku) DO NOTHING;

-- 7. Compras a proveedores (1 RECIBIDA y 1 PENDIENTE)
INSERT INTO compra (id_proveedor, id_usuario, fecha_compra, numero_comprobante, estado)
SELECT p.id_proveedor, u.id_usuario, cmp.fecha::TIMESTAMPTZ, cmp.comp, cmp.estado::estado_compra_enum
FROM (VALUES
    ('Textiles del Sur S.R.L.', 'admin@lefil.bo', '2026-12-01 10:00:00-04', 'FAC-001-2026', 'RECIBIDA'),
    ('Confecciones Andinas Lima', 'admin@lefil.bo', '2026-12-05 15:30:00-04', 'FAC-002-2026', 'PENDIENTE')
) AS cmp(prov_nombre, usr_correo, fecha, comp, estado)
JOIN proveedor p ON p.nombre = cmp.prov_nombre
JOIN usuario u ON u.correo = cmp.usr_correo
WHERE NOT EXISTS (SELECT 1 FROM compra c WHERE c.numero_comprobante = cmp.comp);

INSERT INTO detalle_compra (id_compra, id_variante, cantidad, costo_unitario)
SELECT c.id_compra, vp.id_variante, dc.cantidad, dc.costo
FROM (VALUES
    ('FAC-001-2026', 'POL-NEG-M-BO', 50, 45.00),
    ('FAC-001-2026', 'POL-BLA-L-BO', 30, 45.00),
    ('FAC-002-2026', 'BUS-BEI-M-PE', 20, 105.00),
    ('FAC-002-2026', 'CHO-VIN-S-PE', 15, 130.00)
) AS dc(comp, sku, cantidad, costo)
JOIN compra c ON c.numero_comprobante = dc.comp
JOIN variante_producto vp ON vp.sku = dc.sku
ON CONFLICT (id_compra, id_variante) DO NOTHING;

-- 8. Inventario inicial por ubicacion + control de operacion + movimientos + kardex
INSERT INTO inventario (id_variante, id_ubicacion, stock, stock_minimo)
SELECT vp.id_variante, ub.id_ubicacion, inv.stock, inv.stock_minimo
FROM (VALUES
    ('POL-NEG-M-BO', 'Almacen principal', 50, 10),
    ('POL-BLA-L-BO', 'Almacen principal', 30, 10),
    ('POL-NEG-M-BO', 'Tienda principal', 13, 5),
    ('BUS-BEI-M-PE', 'Tienda principal', 9, 3),
    ('CHO-VIN-S-PE', 'Tienda principal', 8, 2)
) AS inv(sku, ub_nombre, stock, stock_minimo)
JOIN variante_producto vp ON vp.sku = inv.sku
JOIN ubicacion ub ON ub.nombre = inv.ub_nombre
ON CONFLICT (id_variante, id_ubicacion) DO NOTHING;

-- Control idempotente para la compra RECIBIDA FAC-001-2026
INSERT INTO control_operacion_inventario (id_compra, id_ubicacion, id_usuario)
SELECT c.id_compra, ub.id_ubicacion, u.id_usuario
FROM compra c
JOIN ubicacion ub ON ub.nombre = 'Almacen principal'
JOIN usuario u ON u.correo = 'admin@lefil.bo'
WHERE c.numero_comprobante = 'FAC-001-2026'
  AND NOT EXISTS (SELECT 1 FROM control_operacion_inventario coi WHERE coi.id_compra = c.id_compra);

-- Movimientos + Kardex de la compra FAC-001-2026 (si no existen)
WITH mov_compra AS (
    INSERT INTO movimiento_inventario (id_variante, id_ubicacion, id_usuario, tipo, cantidad, motivo, fecha_movimiento)
    SELECT vp.id_variante, ub.id_ubicacion, u.id_usuario, 'ENTRADA', dc.cantidad, 'Ingreso compra FAC-001-2026', '2026-12-01 10:15:00-04'
    FROM compra c
    JOIN detalle_compra dc ON dc.id_compra = c.id_compra
    JOIN variante_producto vp ON vp.id_variante = dc.id_variante
    JOIN ubicacion ub ON ub.nombre = 'Almacen principal'
    JOIN usuario u ON u.correo = 'admin@lefil.bo'
    WHERE c.numero_comprobante = 'FAC-001-2026'
      AND NOT EXISTS (
          SELECT 1 FROM movimiento_inventario mi WHERE mi.motivo = 'Ingreso compra FAC-001-2026' AND mi.id_variante = vp.id_variante
      )
    RETURNING id_movimiento, cantidad
)
INSERT INTO kardex_inventario (id_movimiento, id_compra, stock_anterior, stock_posterior)
SELECT mc.id_movimiento, c.id_compra, 0, mc.cantidad
FROM mov_compra mc
JOIN compra c ON c.numero_comprobante = 'FAC-001-2026';

-- 9. Cupones promocionales
INSERT INTO cupon (codigo, descripcion, tipo_descuento, valor, fecha_inicio, fecha_fin, usos_maximos, estado) VALUES
    ('BIENVENIDA10', 'Descuento del 10% en primera compra', 'PORCENTAJE', 10.00, '2026-12-01 00:00:00-04', '2027-01-31 23:59:59-04', 100, 'ACTIVO'),
    ('LEFIL20', 'Descuento fijo de 20 Bs', 'MONTO_FIJO', 20.00, '2026-12-01 00:00:00-04', '2026-12-31 23:59:59-04', 50, 'ACTIVO')
ON CONFLICT (codigo) DO NOTHING;

-- 10. Reserva de prueba (Lucia)
INSERT INTO reserva (id_cliente, fecha_reserva, fecha_vencimiento, estado, observaciones)
SELECT cl.id_cliente, '2026-12-06 09:00:00-04', '2026-12-09 09:00:00-04', 'CONFIRMADA', 'Reserva de prueba por 72 horas'
FROM usuario u
JOIN cliente cl ON cl.id_usuario = u.id_usuario
WHERE u.correo = 'lucia.rojas@correo.bo'
  AND NOT EXISTS (SELECT 1 FROM reserva r WHERE r.id_cliente = cl.id_cliente AND r.observaciones = 'Reserva de prueba por 72 horas');

INSERT INTO detalle_reserva (id_reserva, id_variante, cantidad, precio_unitario)
SELECT r.id_reserva, vp.id_variante, 1, vp.precio
FROM reserva r
JOIN cliente cl ON cl.id_cliente = r.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN variante_producto vp ON vp.sku = 'CHO-VIN-S-PE'
WHERE u.correo = 'lucia.rojas@correo.bo'
  AND r.observaciones = 'Reserva de prueba por 72 horas'
ON CONFLICT (id_reserva, id_variante) DO NOTHING;

-- 11. Ventas de prueba (1 PAGADA con cupon, pago QR, envio y kardex; 1 PENDIENTE con fechas envio NULL)
INSERT INTO venta (id_cliente, id_usuario, fecha_venta, estado)
SELECT cl.id_cliente, vend.id_usuario, '2026-12-06 14:30:00-04', 'PAGADA'
FROM usuario u_cli
JOIN cliente cl ON cl.id_usuario = u_cli.id_usuario
JOIN usuario vend ON vend.correo = 'vendedor@lefil.bo'
WHERE u_cli.correo = 'carlos.mendez@correo.bo'
  AND NOT EXISTS (
      SELECT 1 FROM venta v WHERE v.id_cliente = cl.id_cliente AND v.fecha_venta = '2026-12-06 14:30:00-04'
  );

INSERT INTO venta (id_cliente, id_usuario, fecha_venta, estado)
SELECT cl.id_cliente, vend.id_usuario, '2026-12-07 16:00:00-04', 'PENDIENTE'
FROM usuario u_cli
JOIN cliente cl ON cl.id_usuario = u_cli.id_usuario
JOIN usuario vend ON vend.correo = 'vendedor@lefil.bo'
WHERE u_cli.correo = 'lucia.rojas@correo.bo'
  AND NOT EXISTS (
      SELECT 1 FROM venta v WHERE v.id_cliente = cl.id_cliente AND v.fecha_venta = '2026-12-07 16:00:00-04'
  );

-- Detalle venta #1 (Carlos: 2 poleras x 85 = 170, 1 buso x 180 = 180 -> bruto 350, desc linea 10 -> 340)
INSERT INTO detalle_venta (id_venta, id_variante, cantidad, precio_unitario, descuento)
SELECT v.id_venta, vp.id_variante, dv.cantidad, vp.precio, dv.descuento
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN (VALUES
    ('POL-NEG-M-BO', 2, 10.00),
    ('BUS-BEI-M-PE', 1, 0.00)
) AS dv(sku, cantidad, descuento) ON TRUE
JOIN variante_producto vp ON vp.sku = dv.sku
WHERE u.correo = 'carlos.mendez@correo.bo'
  AND v.fecha_venta = '2026-12-06 14:30:00-04'
ON CONFLICT (id_venta, id_variante) DO NOTHING;

-- Detalle venta #2 (Lucia: 1 chompa x 220)
INSERT INTO detalle_venta (id_venta, id_variante, cantidad, precio_unitario, descuento)
SELECT v.id_venta, vp.id_variante, 1, vp.precio, 0.00
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN variante_producto vp ON vp.sku = 'CHO-VIN-S-PE'
WHERE u.correo = 'lucia.rojas@correo.bo'
  AND v.fecha_venta = '2026-12-07 16:00:00-04'
ON CONFLICT (id_venta, id_variante) DO NOTHING;

-- Cupon aplicado en venta #1 (10% sobre 340 = 34.00 -> neto = 306.00)
INSERT INTO venta_cupon (id_venta, id_cupon, descuento_aplicado)
SELECT v.id_venta, c.id_cupon, 34.00
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN cupon c ON c.codigo = 'BIENVENIDA10'
WHERE u.correo = 'carlos.mendez@correo.bo'
  AND v.fecha_venta = '2026-12-06 14:30:00-04'
ON CONFLICT (id_venta, id_cupon) DO NOTHING;

-- Pago confirmado en venta #1
INSERT INTO pago (id_venta, fecha_pago, monto, metodo, referencia, estado)
SELECT v.id_venta, '2026-12-06 14:32:00-04', 306.00, 'QR', 'QR-SIMPLE-998811', 'CONFIRMADO'
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
WHERE u.correo = 'carlos.mendez@correo.bo'
  AND v.fecha_venta = '2026-12-06 14:30:00-04'
  AND NOT EXISTS (SELECT 1 FROM pago p WHERE p.id_venta = v.id_venta AND p.referencia = 'QR-SIMPLE-998811');

-- Envios: #1 EN_TRANSITO, #2 PENDIENTE (con fechas NULL)
INSERT INTO envio (id_venta, id_direccion, empresa_transporte, codigo_seguimiento, fecha_envio, fecha_entrega, costo_envio, estado)
SELECT v.id_venta, dc.id_direccion, 'Trans Tarija Express', 'TRJ-2026-0001', '2026-12-06 17:00:00-04', NULL, 15.00, 'EN_TRANSITO'
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN direccion_cliente dc ON dc.id_cliente = cl.id_cliente AND dc.es_principal = TRUE
WHERE u.correo = 'carlos.mendez@correo.bo'
  AND v.fecha_venta = '2026-12-06 14:30:00-04'
ON CONFLICT (id_venta) DO NOTHING;

INSERT INTO envio (id_venta, id_direccion, empresa_transporte, codigo_seguimiento, fecha_envio, fecha_entrega, costo_envio, estado)
SELECT v.id_venta, dc.id_direccion, NULL, NULL, NULL, NULL, 25.00, 'PENDIENTE'
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN direccion_cliente dc ON dc.id_cliente = cl.id_cliente AND dc.es_principal = TRUE
WHERE u.correo = 'lucia.rojas@correo.bo'
  AND v.fecha_venta = '2026-12-07 16:00:00-04'
ON CONFLICT (id_venta) DO NOTHING;

-- Control de operacion + movimiento + kardex para venta #1 (Tienda principal)
INSERT INTO control_operacion_inventario (id_venta, id_ubicacion, id_usuario)
SELECT v.id_venta, ub.id_ubicacion, v.id_usuario
FROM venta v
JOIN cliente cl ON cl.id_cliente = v.id_cliente
JOIN usuario u ON u.id_usuario = cl.id_usuario
JOIN ubicacion ub ON ub.nombre = 'Tienda principal'
WHERE u.correo = 'carlos.mendez@correo.bo'
  AND v.fecha_venta = '2026-12-06 14:30:00-04'
  AND NOT EXISTS (SELECT 1 FROM control_operacion_inventario coi WHERE coi.id_venta = v.id_venta);

WITH mov_venta AS (
    INSERT INTO movimiento_inventario (id_variante, id_ubicacion, id_usuario, tipo, cantidad, motivo, fecha_movimiento)
    SELECT dv.id_variante, ub.id_ubicacion, v.id_usuario, 'SALIDA', dv.cantidad, 'Salida por venta #1 (2026-12-06)', '2026-12-06 14:31:00-04'
    FROM venta v
    JOIN cliente cl ON cl.id_cliente = v.id_cliente
    JOIN usuario u ON u.id_usuario = cl.id_usuario
    JOIN detalle_venta dv ON dv.id_venta = v.id_venta
    JOIN ubicacion ub ON ub.nombre = 'Tienda principal'
    WHERE u.correo = 'carlos.mendez@correo.bo'
      AND v.fecha_venta = '2026-12-06 14:30:00-04'
      AND NOT EXISTS (
          SELECT 1 FROM movimiento_inventario mi WHERE mi.motivo = 'Salida por venta #1 (2026-12-06)' AND mi.id_variante = dv.id_variante
      )
    RETURNING id_movimiento, id_variante, cantidad
)
INSERT INTO kardex_inventario (id_movimiento, id_venta, stock_anterior, stock_posterior)
SELECT
    mv.id_movimiento,
    v.id_venta,
    inv.stock + mv.cantidad,
    inv.stock
FROM mov_venta mv
JOIN venta v ON v.fecha_venta = '2026-12-06 14:30:00-04'
JOIN ubicacion ub ON ub.nombre = 'Tienda principal'
JOIN inventario inv ON inv.id_variante = mv.id_variante AND inv.id_ubicacion = ub.id_ubicacion;

-- 12. Favoritos y Resenas
INSERT INTO favorito (id_cliente, id_producto)
SELECT cl.id_cliente, pr.id_producto
FROM usuario u
JOIN cliente cl ON cl.id_usuario = u.id_usuario
JOIN producto pr ON pr.nombre = 'Buso Oversize LE-FIL'
WHERE u.correo = 'carlos.mendez@correo.bo'
ON CONFLICT (id_cliente, id_producto) DO NOTHING;

INSERT INTO resena (id_cliente, id_producto, calificacion, comentario, estado)
SELECT cl.id_cliente, pr.id_producto, 5, 'Excelente tela y muy comoda para uso diario.', 'PUBLICADA'
FROM usuario u
JOIN cliente cl ON cl.id_usuario = u.id_usuario
JOIN producto pr ON pr.nombre = 'Polera Basica Algodon'
WHERE u.correo = 'carlos.mendez@correo.bo'
ON CONFLICT (id_cliente, id_producto) DO NOTHING;

COMMIT;

