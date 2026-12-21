import test from 'node:test'
import assert from 'node:assert/strict'
import {
  agregarLinea,
  construirVenta,
  construirVentaDesdeReserva,
  lineasDesdeReserva,
  quitarLinea,
  reservaConvertible,
  reservasConvertibles,
  totalEstimado,
  validarVenta,
} from '../src/services/ventasAdmin.js'

const AHORA = new Date('2026-12-20T12:00:00Z')
const MANANA = '2026-12-21T12:00:00Z'
const AYER = '2026-12-19T12:00:00Z'

function reservaDePrueba(extra = {}) {
  return {
    idReserva: 7,
    idCliente: 3,
    estado: 'CONFIRMADA',
    fechaVencimiento: MANANA,
    detalles: [
      { idVariante: 11, cantidad: 2, precioUnitario: 250 },
      { idVariante: 12, cantidad: 1, precioUnitario: 180 },
    ],
    ...extra,
  }
}

test('una reserva activa y vigente es convertible', () => {
  assert.equal(reservaConvertible(reservaDePrueba(), AHORA), true)
})

test('una reserva vencida o convertida ya no es convertible', () => {
  assert.equal(reservaConvertible(reservaDePrueba({ fechaVencimiento: AYER }), AHORA), false)
  assert.equal(reservaConvertible(reservaDePrueba({ estado: 'VENCIDA' }), AHORA), false)
  assert.equal(reservaConvertible(reservaDePrueba({ estado: 'CONVERTIDA_VENTA' }), AHORA), false)
  assert.equal(reservaConvertible(reservaDePrueba({ estado: 'CANCELADA' }), AHORA), false)
})

test('reservasConvertibles filtra solo las reservas que pueden convertirse', () => {
  const lista = [reservaDePrueba({ idReserva: 1 }), reservaDePrueba({ idReserva: 2, fechaVencimiento: AYER }), reservaDePrueba({ idReserva: 3, estado: 'PENDIENTE' })]
  assert.deepEqual(reservasConvertibles(lista, AHORA).map((r) => r.idReserva), [1, 3])
})

test('al seleccionar una reserva se cargan todas sus variantes y cantidades', () => {
  assert.deepEqual(lineasDesdeReserva(reservaDePrueba()), [
    { idVariante: 11, cantidad: 2 },
    { idVariante: 12, cantidad: 1 },
  ])
})

test('convertir una reserva íntegramente produce el cuerpo de venta esperado', () => {
  const cuerpo = construirVentaDesdeReserva(reservaDePrueba(), { idUbicacion: 1, metodoPago: 'QR', codigoCupon: ' ' }, AHORA)
  assert.deepEqual(cuerpo, {
    idCliente: 3,
    idUbicacion: 1,
    metodoPago: 'QR',
    detalles: [
      { idVariante: 11, cantidad: 2 },
      { idVariante: 12, cantidad: 1 },
    ],
    codigoCupon: null,
    idReserva: 7,
  })
})

test('una venta desde reserva no puede omitir ni cambiar variantes o cantidades', () => {
  const reserva = reservaDePrueba()
  const parcial = [{ idVariante: 11, cantidad: 2 }]
  const cantidadDistinta = [{ idVariante: 11, cantidad: 1 }, { idVariante: 12, cantidad: 1 }]
  const base = { idCliente: 3, idUbicacion: 1, idReserva: 7 }
  assert.match(validarVenta({ ...base, lineas: parcial }, [reserva], AHORA), /todas sus variantes/)
  assert.match(validarVenta({ ...base, lineas: cantidadDistinta }, [reserva], AHORA), /todas sus variantes/)
  assert.equal(validarVenta({ ...base, lineas: lineasDesdeReserva(reserva) }, [reserva], AHORA), null)
})

test('la validación acepta el mismo conjunto de líneas en otro orden', () => {
  const reserva = reservaDePrueba()
  const invertidas = [{ idVariante: 12, cantidad: 1 }, { idVariante: 11, cantidad: 2 }]
  assert.equal(validarVenta({ idCliente: 3, idUbicacion: 1, lineas: invertidas, idReserva: 7 }, [reserva], AHORA), null)
})

test('una venta no puede usar una reserva de otro cliente ni una vencida', () => {
  const lineas = lineasDesdeReserva(reservaDePrueba())
  assert.match(validarVenta({ idCliente: 99, idUbicacion: 1, lineas, idReserva: 7 }, [reservaDePrueba()], AHORA), /otro cliente/)
  assert.match(validarVenta({ idCliente: 3, idUbicacion: 1, lineas, idReserva: 7 }, [reservaDePrueba({ fechaVencimiento: AYER })], AHORA), /vencida/)
  assert.match(validarVenta({ idCliente: 3, idUbicacion: 1, lineas, idReserva: 999 }, [reservaDePrueba()], AHORA), /no está disponible/)
})

test('una venta manual admite varios productos y rechaza datos incompletos', () => {
  let lineas = agregarLinea([], 11, 2)
  lineas = agregarLinea(lineas, 12, 1)
  lineas = agregarLinea(lineas, 11, 1)
  assert.deepEqual(lineas, [
    { idVariante: 11, cantidad: 3 },
    { idVariante: 12, cantidad: 1 },
  ])
  assert.equal(validarVenta({ idCliente: 3, idUbicacion: 1, lineas, idReserva: null }, [], AHORA), null)
  assert.match(validarVenta({ idCliente: 3, idUbicacion: 1, lineas: [] }, [], AHORA), /al menos un producto/)
  assert.match(validarVenta({ idCliente: '', idUbicacion: 1, lineas }, [], AHORA), /cliente/)
  assert.match(validarVenta({ idCliente: 3, idUbicacion: '', lineas }, [], AHORA), /ubicación/)
})

test('agregarLinea y quitarLinea validan la entrada y no mutan la lista original', () => {
  const original = [{ idVariante: 11, cantidad: 1 }]
  assert.throws(() => agregarLinea(original, 0, 1), /variante válida/)
  assert.throws(() => agregarLinea(original, 11, 0), /entero mayor que cero/)
  assert.throws(() => agregarLinea(original, 11, 1.5), /entero mayor que cero/)
  const quitada = quitarLinea(original, 11)
  assert.deepEqual(quitada, [])
  assert.deepEqual(original, [{ idVariante: 11, cantidad: 1 }])
})

test('construirVenta lanza error si la venta no es válida y limpia el cupón vacío', () => {
  assert.throws(() => construirVenta({ idCliente: 3, idUbicacion: 1, lineas: [] }), /al menos un producto/)
  const cuerpo = construirVenta({ idCliente: '3', idUbicacion: '1', metodoPago: 'EFECTIVO', lineas: [{ idVariante: 11, cantidad: 1 }], codigoCupon: '  ' }, [], AHORA)
  assert.equal(cuerpo.codigoCupon, null)
  assert.equal(cuerpo.idReserva, null)
  assert.equal(cuerpo.idCliente, 3)
})

test('el total estimado usa los precios del catálogo y omite variantes desconocidas', () => {
  const variantes = [{ idVariante: 11, precio: 250 }, { idVariante: 12, precio: 180 }]
  const lineas = [{ idVariante: 11, cantidad: 2 }, { idVariante: 12, cantidad: 1 }, { idVariante: 99, cantidad: 5 }]
  assert.equal(totalEstimado(lineas, variantes), 680)
})
