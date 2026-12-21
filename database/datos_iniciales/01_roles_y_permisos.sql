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

-- CLIENTE recibe unicamente permiso de consulta de catalogo.
-- Las reservas propias del cliente usan /api/clientes/mis-reservas (identidad obtenida desde el JWT).
-- Nota de seguridad: si una base de datos existente otorgo 'ventas.crear' al rol CLIENTE,
-- el equipo responsable de BD debe revocarlo con autorizacion expresa.
INSERT INTO rol_permiso (id_rol, id_permiso)
SELECT r.id_rol, p.id_permiso
FROM rol r
JOIN permiso p ON p.codigo IN ('catalogo.ver')
WHERE r.nombre = 'CLIENTE'
ON CONFLICT (id_rol, id_permiso) DO NOTHING;
