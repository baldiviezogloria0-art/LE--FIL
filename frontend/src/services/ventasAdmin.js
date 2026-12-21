// Lógica pura del formulario de ventas del panel administrativo.
// Mantiene las mismas reglas que el backend (VentasController) para que el usuario vea el error antes de enviar.

export const ESTADOS_RESERVA_ACTIVOS = ['PENDIENTE', 'CONFIRMADA']

// Una reserva puede convertirse en venta solo si sigue activa y su plazo no ha vencido.
export function reservaConvertible(reserva, ahora = new Date()) {
  if (!reserva || !ESTADOS_RESERVA_ACTIVOS.includes(reserva.estado)) return false
  const vence = new Date(reserva.fechaVencimiento)
  return !Number.isNaN(vence.getTime()) && vence.getTime() > ahora.getTime()
}

export function reservasConvertibles(reservas = [], ahora = new Date()) {
  return reservas.filter((r) => reservaConvertible(r, ahora))
}

// Líneas de una reserva en el formato que espera la venta.
export function lineasDesdeReserva(reserva) {
  return (reserva?.detalles || []).map((d) => ({ idVariante: Number(d.idVariante), cantidad: Number(d.cantidad) }))
}

// Agrega una variante. Si ya existe en la lista, suma la cantidad (el backend también agrupa duplicados).
export function agregarLinea(lineas, idVariante, cantidad) {
  const id = Number(idVariante)
  const cant = Number(cantidad)
  if (!Number.isInteger(id) || id < 1) throw new Error('Seleccione una variante válida.')
  if (!Number.isInteger(cant) || cant < 1) throw new Error('La cantidad debe ser un número entero mayor que cero.')
  if (lineas.some((l) => l.idVariante === id)) {
    return lineas.map((l) => (l.idVariante === id ? { ...l, cantidad: l.cantidad + cant } : l))
  }
  return [...lineas, { idVariante: id, cantidad: cant }]
}

export function quitarLinea(lineas, idVariante) {
  const id = Number(idVariante)
  return lineas.filter((l) => l.idVariante !== id)
}

// Compara dos listas de líneas sin importar el orden.
function mismasLineas(a, b) {
  const normalizar = (lista) =>
    lista.map((l) => `${Number(l.idVariante)}:${Number(l.cantidad)}`).sort().join('|')
  return normalizar(a) === normalizar(b)
}

// Devuelve un mensaje de error o null si la venta puede enviarse.
export function validarVenta({ idCliente, idUbicacion, lineas, idReserva }, reservas = [], ahora = new Date()) {
  if (!Number.isInteger(Number(idCliente)) || Number(idCliente) < 1) return 'Indique el cliente de la venta.'
  if (!Number.isInteger(Number(idUbicacion)) || Number(idUbicacion) < 1) return 'Indique la ubicación de la venta.'
  if (!Array.isArray(lineas) || lineas.length === 0) return 'Agregue al menos un producto a la venta.'
  if (lineas.some((l) => !Number.isInteger(l.cantidad) || l.cantidad < 1)) return 'Cada línea debe tener una cantidad mayor que cero.'
  if (new Set(lineas.map((l) => l.idVariante)).size !== lineas.length) return 'Cada variante debe aparecer una sola vez.'

  if (idReserva) {
    const reserva = reservas.find((r) => Number(r.idReserva) === Number(idReserva))
    if (!reserva) return 'La reserva seleccionada no está disponible. Actualice la lista.'
    if (!reservaConvertible(reserva, ahora)) return 'La reserva está vencida o ya no está activa.'
    if (Number(reserva.idCliente) !== Number(idCliente)) return 'La reserva pertenece a otro cliente.'
    if (!mismasLineas(lineas, lineasDesdeReserva(reserva))) {
      return 'Para convertir la reserva, la venta debe incluir exactamente todas sus variantes y cantidades.'
    }
  }
  return null
}

// Cuerpo de POST /api/ventas. Lanza Error si la venta no es válida.
export function construirVenta(form, reservas = [], ahora = new Date()) {
  const error = validarVenta(form, reservas, ahora)
  if (error) throw new Error(error)
  return {
    idCliente: Number(form.idCliente),
    idUbicacion: Number(form.idUbicacion),
    metodoPago: form.metodoPago,
    detalles: form.lineas.map((l) => ({ idVariante: l.idVariante, cantidad: l.cantidad })),
    codigoCupon: form.codigoCupon?.trim() || null,
    idReserva: form.idReserva ? Number(form.idReserva) : null,
  }
}

// Conversión íntegra: toma cliente y todas las líneas de la reserva.
export function construirVentaDesdeReserva(reserva, { idUbicacion, metodoPago, codigoCupon } = {}, ahora = new Date()) {
  return construirVenta(
    {
      idCliente: reserva?.idCliente,
      idUbicacion,
      metodoPago: metodoPago || 'EFECTIVO',
      lineas: lineasDesdeReserva(reserva),
      codigoCupon,
      idReserva: reserva?.idReserva,
    },
    [reserva],
    ahora,
  )
}

// Total referencial con los precios del catálogo cargado. Las variantes desconocidas no suman.
export function totalEstimado(lineas = [], variantes = []) {
  return lineas.reduce((acc, l) => {
    const v = variantes.find((x) => Number(x.idVariante) === Number(l.idVariante))
    return acc + (v ? Number(v.precio) * Number(l.cantidad) : 0)
  }, 0)
}
