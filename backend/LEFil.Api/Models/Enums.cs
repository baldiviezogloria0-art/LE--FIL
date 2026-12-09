namespace LEFil.Api.Models;

// Estos valores deben escribirse igual que en los tipos ENUM de PostgreSQL.
public enum EstadoRegistro { ACTIVO, INACTIVO }
public enum PublicoObjetivo { MASCULINO, FEMENINO, UNISEX }
public enum PaisOrigen { BOLIVIA, PERU, OTRO }
public enum Procedencia { BOLIVIA, PERU }
public enum TipoUbicacion { TIENDA, ALMACEN, OTRO }
public enum EstadoReserva { PENDIENTE, CONFIRMADA, CANCELADA, VENCIDA, CONVERTIDA_VENTA }
public enum EstadoVenta { PENDIENTE, PAGADA, ANULADA, ENVIADA, ENTREGADA }
public enum MetodoPago { EFECTIVO, QR, TRANSFERENCIA, TARJETA, OTRO }
public enum EstadoPago { PENDIENTE, CONFIRMADO, RECHAZADO, REEMBOLSADO }
public enum TipoMovimiento { ENTRADA, SALIDA, AJUSTE }
public enum EstadoCompra { PENDIENTE, RECIBIDA, CANCELADA }
public enum EstadoEnvio { PENDIENTE, PREPARANDO, EN_TRANSITO, ENTREGADO, DEVUELTO }
public enum TipoDescuento { PORCENTAJE, MONTO_FIJO }
public enum EstadoResena { PUBLICADA, OCULTA }
