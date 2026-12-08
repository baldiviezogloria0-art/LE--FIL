-- LE-FIL | PostgreSQL DDL (08): Indices de Claves Foraneas y Consultas Frecuentes
-- Garantiza que todas las FKs tengan indice B-Tree completo para JOINs y ON DELETE/UPDATE RESTRICT.

-- Modulo Geografia y Ubicaciones
CREATE INDEX IF NOT EXISTS idx_ubicacion_id_ciudad ON ubicacion (id_ciudad);

-- Modulo Seguridad, RBAC y Clientes
CREATE INDEX IF NOT EXISTS idx_rol_permiso_id_permiso ON rol_permiso (id_permiso);
CREATE INDEX IF NOT EXISTS idx_usuario_id_rol ON usuario (id_rol);
CREATE INDEX IF NOT EXISTS idx_direccion_cliente_id_cliente ON direccion_cliente (id_cliente);
CREATE INDEX IF NOT EXISTS idx_direccion_cliente_id_ciudad ON direccion_cliente (id_ciudad);

-- Modulo Catalogo
CREATE INDEX IF NOT EXISTS idx_producto_id_categoria ON producto (id_categoria);
CREATE INDEX IF NOT EXISTS idx_producto_id_marca ON producto (id_marca);
CREATE INDEX IF NOT EXISTS idx_producto_estado_publico ON producto (estado, publico_objetivo);
CREATE INDEX IF NOT EXISTS idx_variante_producto_id_talla ON variante_producto (id_talla);
CREATE INDEX IF NOT EXISTS idx_variante_producto_id_color ON variante_producto (id_color);
CREATE INDEX IF NOT EXISTS idx_imagen_producto_id_producto ON imagen_producto (id_producto);

-- Modulo Reservas, Ventas, Cupones, Pagos y Envios
CREATE INDEX IF NOT EXISTS idx_reserva_id_cliente ON reserva (id_cliente);
CREATE INDEX IF NOT EXISTS idx_detalle_reserva_id_variante ON detalle_reserva (id_variante);
CREATE INDEX IF NOT EXISTS idx_venta_id_cliente ON venta (id_cliente);
CREATE INDEX IF NOT EXISTS idx_venta_id_usuario ON venta (id_usuario);
CREATE INDEX IF NOT EXISTS idx_venta_fecha_estado ON venta (fecha_venta DESC, estado);
CREATE INDEX IF NOT EXISTS idx_detalle_venta_id_variante ON detalle_venta (id_variante);
CREATE INDEX IF NOT EXISTS idx_venta_cupon_id_cupon ON venta_cupon (id_cupon);
CREATE INDEX IF NOT EXISTS idx_pago_id_venta ON pago (id_venta);
CREATE INDEX IF NOT EXISTS idx_envio_id_direccion ON envio (id_direccion);

-- Modulo Compras
CREATE INDEX IF NOT EXISTS idx_compra_id_proveedor ON compra (id_proveedor);
CREATE INDEX IF NOT EXISTS idx_compra_id_usuario ON compra (id_usuario);
CREATE INDEX IF NOT EXISTS idx_compra_fecha_estado ON compra (fecha_compra DESC, estado);
CREATE INDEX IF NOT EXISTS idx_detalle_compra_id_variante ON detalle_compra (id_variante);

-- Modulo Inventario y Kardex
CREATE INDEX IF NOT EXISTS idx_inventario_id_ubicacion ON inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_variante ON movimiento_inventario (id_variante);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_ubicacion ON movimiento_inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_id_usuario ON movimiento_inventario (id_usuario);
CREATE INDEX IF NOT EXISTS idx_movimiento_inventario_fecha ON movimiento_inventario (fecha_movimiento DESC);
CREATE INDEX IF NOT EXISTS idx_control_operacion_id_ubicacion ON control_operacion_inventario (id_ubicacion);
CREATE INDEX IF NOT EXISTS idx_control_operacion_id_usuario ON control_operacion_inventario (id_usuario);
CREATE INDEX IF NOT EXISTS idx_kardex_inventario_id_venta ON kardex_inventario (id_venta);
CREATE INDEX IF NOT EXISTS idx_kardex_inventario_id_compra ON kardex_inventario (id_compra);

-- Modulo Interaccion Clientes
CREATE INDEX IF NOT EXISTS idx_favorito_id_producto ON favorito (id_producto);
CREATE INDEX IF NOT EXISTS idx_resena_id_producto ON resena (id_producto);
