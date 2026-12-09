-- LE-FIL | PostgreSQL DDL (00): Tipos ENUM
-- Ejecutar primero antes de crear las tablas.

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_registro_enum') THEN
        CREATE TYPE estado_registro_enum AS ENUM ('ACTIVO', 'INACTIVO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'publico_objetivo_enum') THEN
        CREATE TYPE publico_objetivo_enum AS ENUM ('MASCULINO', 'FEMENINO', 'UNISEX');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'pais_origen_enum') THEN
        CREATE TYPE pais_origen_enum AS ENUM ('BOLIVIA', 'PERU', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'procedencia_enum') THEN
        CREATE TYPE procedencia_enum AS ENUM ('BOLIVIA', 'PERU');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_ubicacion_enum') THEN
        CREATE TYPE tipo_ubicacion_enum AS ENUM ('TIENDA', 'ALMACEN', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_reserva_enum') THEN
        CREATE TYPE estado_reserva_enum AS ENUM ('PENDIENTE', 'CONFIRMADA', 'CANCELADA', 'VENCIDA', 'CONVERTIDA_VENTA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_venta_enum') THEN
        CREATE TYPE estado_venta_enum AS ENUM ('PENDIENTE', 'PAGADA', 'ANULADA', 'ENVIADA', 'ENTREGADA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'metodo_pago_enum') THEN
        CREATE TYPE metodo_pago_enum AS ENUM ('EFECTIVO', 'QR', 'TRANSFERENCIA', 'TARJETA', 'OTRO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_pago_enum') THEN
        CREATE TYPE estado_pago_enum AS ENUM ('PENDIENTE', 'CONFIRMADO', 'RECHAZADO', 'REEMBOLSADO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_movimiento_enum') THEN
        CREATE TYPE tipo_movimiento_enum AS ENUM ('ENTRADA', 'SALIDA', 'AJUSTE');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_compra_enum') THEN
        CREATE TYPE estado_compra_enum AS ENUM ('PENDIENTE', 'RECIBIDA', 'CANCELADA');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_envio_enum') THEN
        CREATE TYPE estado_envio_enum AS ENUM ('PENDIENTE', 'PREPARANDO', 'EN_TRANSITO', 'ENTREGADO', 'DEVUELTO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'tipo_descuento_enum') THEN
        CREATE TYPE tipo_descuento_enum AS ENUM ('PORCENTAJE', 'MONTO_FIJO');
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_type WHERE typname = 'estado_resena_enum') THEN
        CREATE TYPE estado_resena_enum AS ENUM ('PUBLICADA', 'OCULTA');
    END IF;
END $$;
