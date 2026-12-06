CREATE TABLE IF NOT EXISTS `rol` (
	`id_rol` INTEGER AUTO_INCREMENT,
	`nombre` VARCHAR(50) NOT NULL UNIQUE,
	`descripcion` VARCHAR(255),
	PRIMARY KEY(`id_rol`)
);


CREATE TABLE IF NOT EXISTS `usuario` (
	`id_usuario` INTEGER AUTO_INCREMENT,
	`id_rol` INTEGER NOT NULL,
	`nombres` VARCHAR(100) NOT NULL,
	`apellidos` VARCHAR(100) NOT NULL,
	`correo` VARCHAR(150) NOT NULL UNIQUE,
	`password_hash` VARCHAR(255) NOT NULL,
	`telefono` VARCHAR(30),
	`estado` ENUM('ACTIVO', 'INACTIVO') NOT NULL DEFAULT 'ACTIVO',
	`fecha_registro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_usuario`)
);


CREATE TABLE IF NOT EXISTS `cliente` (
	`id_cliente` INTEGER AUTO_INCREMENT,
	`id_usuario` INTEGER NOT NULL UNIQUE,
	`documento_identidad` VARCHAR(30) UNIQUE,
	`fecha_nacimiento` DATE,
	`observaciones` VARCHAR(500),
	PRIMARY KEY(`id_cliente`)
);


CREATE TABLE IF NOT EXISTS `direccion_cliente` (
	`id_direccion` INTEGER AUTO_INCREMENT,
	`id_cliente` INTEGER NOT NULL,
	`alias` VARCHAR(50),
	`departamento` VARCHAR(80) NOT NULL,
	`ciudad` VARCHAR(80) NOT NULL,
	`zona` VARCHAR(100),
	`direccion` VARCHAR(255) NOT NULL,
	`referencia` VARCHAR(255),
	`es_principal` TINYINT NOT NULL DEFAULT 0,
	PRIMARY KEY(`id_direccion`)
);


CREATE TABLE IF NOT EXISTS `categoria` (
	`id_categoria` INTEGER AUTO_INCREMENT,
	`nombre` VARCHAR(80) NOT NULL,
	`publico_objetivo` ENUM('MASCULINO', 'FEMENINO', 'UNISEX') NOT NULL,
	`descripcion` VARCHAR(255),
	`estado` ENUM('ACTIVA', 'INACTIVA') NOT NULL DEFAULT 'ACTIVA',
	PRIMARY KEY(`id_categoria`),
	CONSTRAINT `uq_categoria_nombre_publico` UNIQUE (`nombre`, `publico_objetivo`)
);


CREATE TABLE IF NOT EXISTS `marca` (
	`id_marca` INTEGER AUTO_INCREMENT,
	`nombre` VARCHAR(100) NOT NULL UNIQUE,
	`descripcion` VARCHAR(255),
	`estado` ENUM('ACTIVA', 'INACTIVA') NOT NULL DEFAULT 'ACTIVA',
	PRIMARY KEY(`id_marca`)
);


CREATE TABLE IF NOT EXISTS `proveedor` (
	`id_proveedor` INTEGER AUTO_INCREMENT,
	`nombre` VARCHAR(150) NOT NULL,
	`tipo_documento` VARCHAR(30),
	`numero_documento` VARCHAR(40),
	`telefono` VARCHAR(30),
	`correo` VARCHAR(150),
	`pais` ENUM('BOLIVIA', 'PERU', 'OTRO') NOT NULL DEFAULT 'BOLIVIA',
	`direccion` VARCHAR(255),
	`estado` ENUM('ACTIVO', 'INACTIVO') NOT NULL DEFAULT 'ACTIVO',
	PRIMARY KEY(`id_proveedor`)
);


CREATE TABLE IF NOT EXISTS `producto` (
	`id_producto` INTEGER AUTO_INCREMENT,
	`id_categoria` INTEGER NOT NULL,
	`id_marca` INTEGER NOT NULL,
	`nombre` VARCHAR(150) NOT NULL,
	`descripcion` TEXT,
	`publico_objetivo` ENUM('MASCULINO', 'FEMENINO', 'UNISEX') NOT NULL,
	`estado` ENUM('ACTIVO', 'INACTIVO') NOT NULL DEFAULT 'ACTIVO',
	`fecha_creacion` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_producto`)
);


CREATE TABLE IF NOT EXISTS `variante_producto` (
	`id_variante` INTEGER AUTO_INCREMENT,
	`id_producto` INTEGER NOT NULL,
	`sku` VARCHAR(80) NOT NULL UNIQUE,
	`talla` VARCHAR(30) NOT NULL,
	`color` VARCHAR(50) NOT NULL,
	`procedencia` ENUM('BOLIVIA', 'PERU') NOT NULL,
	`precio` DECIMAL(10,2) NOT NULL,
	`costo` DECIMAL(10,2) NOT NULL,
	`estado` ENUM('ACTIVA', 'INACTIVA') NOT NULL DEFAULT 'ACTIVA',
	PRIMARY KEY(`id_variante`)
);


CREATE TABLE IF NOT EXISTS `imagen_producto` (
	`id_imagen` INTEGER AUTO_INCREMENT,
	`id_producto` INTEGER NOT NULL,
	`url_imagen` VARCHAR(500) NOT NULL,
	`texto_alternativo` VARCHAR(150),
	`es_principal` TINYINT NOT NULL DEFAULT 0,
	PRIMARY KEY(`id_imagen`)
);


CREATE TABLE IF NOT EXISTS `ubicacion` (
	`id_ubicacion` INTEGER AUTO_INCREMENT,
	`nombre` VARCHAR(100) NOT NULL,
	`tipo` ENUM('TIENDA', 'ALMACEN', 'OTRO') NOT NULL DEFAULT 'TIENDA',
	`direccion` VARCHAR(255),
	`ciudad` VARCHAR(80),
	`departamento` VARCHAR(80),
	`estado` ENUM('ACTIVA', 'INACTIVA') NOT NULL DEFAULT 'ACTIVA',
	PRIMARY KEY(`id_ubicacion`)
);


CREATE TABLE IF NOT EXISTS `inventario` (
	`id_inventario` INTEGER AUTO_INCREMENT,
	`id_variante` INTEGER NOT NULL,
	`id_ubicacion` INTEGER NOT NULL,
	`stock` INTEGER NOT NULL DEFAULT 0,
	`stock_minimo` INTEGER NOT NULL DEFAULT 0,
	`fecha_actualizacion` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_inventario`),
	CONSTRAINT `uq_inventario_variante_ubicacion` UNIQUE (`id_variante`, `id_ubicacion`)
);


CREATE TABLE IF NOT EXISTS `reserva` (
	`id_reserva` INTEGER AUTO_INCREMENT,
	`id_cliente` INTEGER NOT NULL,
	`fecha_reserva` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`fecha_vencimiento` DATETIME NOT NULL,
	`estado` ENUM('PENDIENTE', 'CONFIRMADA', 'CANCELADA', 'VENCIDA', 'CONVERTIDA_VENTA') NOT NULL DEFAULT 'PENDIENTE',
	`observaciones` VARCHAR(500),
	PRIMARY KEY(`id_reserva`)
);


CREATE TABLE IF NOT EXISTS `detalle_reserva` (
	`id_detalle_reserva` INTEGER AUTO_INCREMENT,
	`id_reserva` INTEGER NOT NULL,
	`id_variante` INTEGER NOT NULL,
	`cantidad` INTEGER NOT NULL,
	`precio_unitario` DECIMAL(10,2) NOT NULL,
	PRIMARY KEY(`id_detalle_reserva`)
);


CREATE TABLE IF NOT EXISTS `venta` (
	`id_venta` INTEGER AUTO_INCREMENT,
	`id_cliente` INTEGER NOT NULL,
	`id_usuario` INTEGER NOT NULL,
	`fecha_venta` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`subtotal` DECIMAL(10,2) NOT NULL DEFAULT 0,
	`descuento` DECIMAL(10,2) NOT NULL DEFAULT 0,
	`total` DECIMAL(10,2) NOT NULL DEFAULT 0,
	`estado` ENUM('PENDIENTE', 'PAGADA', 'ANULADA', 'ENVIADA', 'ENTREGADA') NOT NULL DEFAULT 'PENDIENTE',
	PRIMARY KEY(`id_venta`)
);


CREATE TABLE IF NOT EXISTS `detalle_venta` (
	`id_detalle_venta` INTEGER AUTO_INCREMENT,
	`id_venta` INTEGER NOT NULL,
	`id_variante` INTEGER NOT NULL,
	`cantidad` INTEGER NOT NULL,
	`precio_unitario` DECIMAL(10,2) NOT NULL,
	`descuento` DECIMAL(10,2) NOT NULL DEFAULT 0,
	PRIMARY KEY(`id_detalle_venta`)
);


CREATE TABLE IF NOT EXISTS `pago` (
	`id_pago` INTEGER AUTO_INCREMENT,
	`id_venta` INTEGER NOT NULL,
	`fecha_pago` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`monto` DECIMAL(10,2) NOT NULL,
	`metodo` ENUM('EFECTIVO', 'QR', 'TRANSFERENCIA', 'TARJETA', 'OTRO') NOT NULL,
	`referencia` VARCHAR(100),
	`estado` ENUM('PENDIENTE', 'CONFIRMADO', 'RECHAZADO', 'REEMBOLSADO') NOT NULL DEFAULT 'PENDIENTE',
	PRIMARY KEY(`id_pago`)
);


CREATE TABLE IF NOT EXISTS `movimiento_inventario` (
	`id_movimiento` INTEGER AUTO_INCREMENT,
	`id_variante` INTEGER NOT NULL,
	`id_ubicacion` INTEGER NOT NULL,
	`id_usuario` INTEGER NOT NULL,
	`tipo` ENUM('ENTRADA', 'SALIDA', 'AJUSTE') NOT NULL,
	`cantidad` INTEGER NOT NULL,
	`motivo` VARCHAR(255),
	`fecha_movimiento` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_movimiento`)
);


CREATE TABLE IF NOT EXISTS `compra` (
	`id_compra` INTEGER AUTO_INCREMENT,
	`id_proveedor` INTEGER NOT NULL,
	`id_usuario` INTEGER NOT NULL,
	`fecha_compra` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`numero_comprobante` VARCHAR(80),
	`total` DECIMAL(10,2) NOT NULL DEFAULT 0,
	`estado` ENUM('PENDIENTE', 'RECIBIDA', 'CANCELADA') NOT NULL DEFAULT 'PENDIENTE',
	PRIMARY KEY(`id_compra`)
);


CREATE TABLE IF NOT EXISTS `detalle_compra` (
	`id_detalle_compra` INTEGER AUTO_INCREMENT,
	`id_compra` INTEGER NOT NULL,
	`id_variante` INTEGER NOT NULL,
	`cantidad` INTEGER NOT NULL,
	`costo_unitario` DECIMAL(10,2) NOT NULL,
	PRIMARY KEY(`id_detalle_compra`)
);


CREATE TABLE IF NOT EXISTS `envio` (
	`id_envio` INTEGER AUTO_INCREMENT,
	`id_venta` INTEGER NOT NULL UNIQUE,
	`id_direccion` INTEGER NOT NULL,
	`empresa_transporte` VARCHAR(100),
	`codigo_seguimiento` VARCHAR(100),
	`fecha_envio` DATETIME NOT NULL,
	`fecha_entrega` DATETIME NOT NULL,
	`costo_envio` DECIMAL(10,2) NOT NULL DEFAULT 0,
	`estado` ENUM('PENDIENTE', 'PREPARANDO', 'EN_TRANSITO', 'ENTREGADO', 'DEVUELTO') NOT NULL DEFAULT 'PENDIENTE',
	PRIMARY KEY(`id_envio`)
);


CREATE TABLE IF NOT EXISTS `cupon` (
	`id_cupon` INTEGER AUTO_INCREMENT,
	`codigo` VARCHAR(50) NOT NULL UNIQUE,
	`descripcion` VARCHAR(255),
	`tipo_descuento` ENUM('PORCENTAJE', 'MONTO_FIJO') NOT NULL,
	`valor` DECIMAL(10,2) NOT NULL,
	`fecha_inicio` DATETIME NOT NULL,
	`fecha_fin` DATETIME NOT NULL,
	`usos_maximos` INTEGER NOT NULL,
	`estado` ENUM('ACTIVO', 'INACTIVO') NOT NULL DEFAULT 'ACTIVO',
	PRIMARY KEY(`id_cupon`)
);


CREATE TABLE IF NOT EXISTS `venta_cupon` (
	`id_venta_cupon` INTEGER AUTO_INCREMENT,
	`id_venta` INTEGER NOT NULL,
	`id_cupon` INTEGER NOT NULL,
	`descuento_aplicado` DECIMAL(10,2) NOT NULL,
	PRIMARY KEY(`id_venta_cupon`),
	CONSTRAINT `uq_venta_cupon` UNIQUE (`id_venta`, `id_cupon`)
);


CREATE TABLE IF NOT EXISTS `favorito` (
	`id_favorito` INTEGER AUTO_INCREMENT,
	`id_cliente` INTEGER NOT NULL,
	`id_producto` INTEGER NOT NULL,
	`fecha_agregado` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_favorito`),
	CONSTRAINT `uq_favorito_cliente_producto` UNIQUE (`id_cliente`, `id_producto`)
);


CREATE TABLE IF NOT EXISTS `resena` (
	`id_resena` INTEGER AUTO_INCREMENT,
	`id_cliente` INTEGER NOT NULL,
	`id_producto` INTEGER NOT NULL,
	`calificacion` TINYINT NOT NULL,
	`comentario` VARCHAR(1000),
	`fecha_resena` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	`estado` ENUM('PUBLICADA', 'OCULTA') NOT NULL DEFAULT 'PUBLICADA',
	PRIMARY KEY(`id_resena`)
);


CREATE TABLE IF NOT EXISTS `control_operacion_inventario` (
	`id_control` BIGINT AUTO_INCREMENT,
	`tipo_operacion` ENUM('VENTA', 'COMPRA') NOT NULL,
	`id_referencia` INTEGER NOT NULL,
	`id_ubicacion` INTEGER NOT NULL,
	`id_usuario` INTEGER NOT NULL,
	`fecha_procesamiento` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_control`),
	CONSTRAINT `uq_control_operacion` UNIQUE (`tipo_operacion`, `id_referencia`)
);


CREATE TABLE IF NOT EXISTS `kardex_inventario` (
	`id_kardex` BIGINT AUTO_INCREMENT,
	`id_movimiento` INTEGER NOT NULL,
	`stock_anterior` INTEGER NOT NULL,
	`stock_posterior` INTEGER NOT NULL,
	`referencia_tipo` ENUM('MANUAL', 'VENTA', 'COMPRA') NOT NULL DEFAULT 'MANUAL',
	`referencia_id` INTEGER NOT NULL,
	`fecha_registro` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
	PRIMARY KEY(`id_kardex`),
	CONSTRAINT `uq_kardex_movimiento` UNIQUE (`id_movimiento`)
);


ALTER TABLE `usuario`
ADD FOREIGN KEY(`id_rol`) REFERENCES `rol`(`id_rol`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `cliente`
ADD FOREIGN KEY(`id_usuario`) REFERENCES `usuario`(`id_usuario`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `direccion_cliente`
ADD FOREIGN KEY(`id_cliente`) REFERENCES `cliente`(`id_cliente`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `producto`
ADD FOREIGN KEY(`id_categoria`) REFERENCES `categoria`(`id_categoria`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `producto`
ADD FOREIGN KEY(`id_marca`) REFERENCES `marca`(`id_marca`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `variante_producto`
ADD FOREIGN KEY(`id_producto`) REFERENCES `producto`(`id_producto`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `imagen_producto`
ADD FOREIGN KEY(`id_producto`) REFERENCES `producto`(`id_producto`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `inventario`
ADD FOREIGN KEY(`id_variante`) REFERENCES `variante_producto`(`id_variante`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `inventario`
ADD FOREIGN KEY(`id_ubicacion`) REFERENCES `ubicacion`(`id_ubicacion`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `reserva`
ADD FOREIGN KEY(`id_cliente`) REFERENCES `cliente`(`id_cliente`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_reserva`
ADD FOREIGN KEY(`id_reserva`) REFERENCES `reserva`(`id_reserva`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_reserva`
ADD FOREIGN KEY(`id_variante`) REFERENCES `variante_producto`(`id_variante`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `venta`
ADD FOREIGN KEY(`id_cliente`) REFERENCES `cliente`(`id_cliente`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `venta`
ADD FOREIGN KEY(`id_usuario`) REFERENCES `usuario`(`id_usuario`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_venta`
ADD FOREIGN KEY(`id_venta`) REFERENCES `venta`(`id_venta`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_venta`
ADD FOREIGN KEY(`id_variante`) REFERENCES `variante_producto`(`id_variante`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `pago`
ADD FOREIGN KEY(`id_venta`) REFERENCES `venta`(`id_venta`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `movimiento_inventario`
ADD FOREIGN KEY(`id_variante`) REFERENCES `variante_producto`(`id_variante`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `movimiento_inventario`
ADD FOREIGN KEY(`id_ubicacion`) REFERENCES `ubicacion`(`id_ubicacion`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `movimiento_inventario`
ADD FOREIGN KEY(`id_usuario`) REFERENCES `usuario`(`id_usuario`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `compra`
ADD FOREIGN KEY(`id_proveedor`) REFERENCES `proveedor`(`id_proveedor`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `compra`
ADD FOREIGN KEY(`id_usuario`) REFERENCES `usuario`(`id_usuario`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_compra`
ADD FOREIGN KEY(`id_compra`) REFERENCES `compra`(`id_compra`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `detalle_compra`
ADD FOREIGN KEY(`id_variante`) REFERENCES `variante_producto`(`id_variante`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `envio`
ADD FOREIGN KEY(`id_venta`) REFERENCES `venta`(`id_venta`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `envio`
ADD FOREIGN KEY(`id_direccion`) REFERENCES `direccion_cliente`(`id_direccion`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `venta_cupon`
ADD FOREIGN KEY(`id_venta`) REFERENCES `venta`(`id_venta`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `venta_cupon`
ADD FOREIGN KEY(`id_cupon`) REFERENCES `cupon`(`id_cupon`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `favorito`
ADD FOREIGN KEY(`id_cliente`) REFERENCES `cliente`(`id_cliente`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `favorito`
ADD FOREIGN KEY(`id_producto`) REFERENCES `producto`(`id_producto`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `resena`
ADD FOREIGN KEY(`id_cliente`) REFERENCES `cliente`(`id_cliente`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `resena`
ADD FOREIGN KEY(`id_producto`) REFERENCES `producto`(`id_producto`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `control_operacion_inventario`
ADD FOREIGN KEY(`id_ubicacion`) REFERENCES `ubicacion`(`id_ubicacion`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `control_operacion_inventario`
ADD FOREIGN KEY(`id_usuario`) REFERENCES `usuario`(`id_usuario`)
ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE `kardex_inventario`
ADD FOREIGN KEY(`id_movimiento`) REFERENCES `movimiento_inventario`(`id_movimiento`)
ON UPDATE NO ACTION ON DELETE NO ACTION;