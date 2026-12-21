import test, { before, afterEach } from 'node:test'
import assert from 'node:assert/strict'

const storage = new Map()
let storageDisponible = true
const eventos = []

globalThis.localStorage = {
  getItem(key) { return storageDisponible ? (storage.get(key) ?? null) : (() => { throw new Error('Storage bloqueado') })() },
  setItem(key, value) {
    if (!storageDisponible) throw new Error('Storage bloqueado')
    storage.set(key, value)
  },
}
globalThis.window = { dispatchEvent(event) { eventos.push(event.type); return true } }

let carrito
let state
let subtotal
let totalItems

before(async () => {
  carrito = await import('../src/services/carrito.js?tests=cart')
  ;({ state, subtotal, totalItems } = carrito.usarCarrito())
})

afterEach(() => {
  storageDisponible = true
  carrito.vaciarCarrito()
  eventos.length = 0
})

function prenda(overrides = {}) {
  return {
    idVariante: 18,
    idProducto: 3,
    nombre: 'Pijama Serena',
    talla: 'M',
    color: 'Marfil',
    precio: 245,
    cantidad: 1,
    stock: 3,
    ...overrides,
  }
}

test('agrega variante y actualiza el subtotal y total de unidades', () => {
  const result = carrito.agregarAlCarrito(prenda())
  assert.deepEqual(result, { ok: true, persisted: true })
  assert.equal(state.items.length, 1)
  assert.equal(totalItems.value, 1)
  assert.equal(subtotal.value, 245)
  assert.equal(JSON.parse(storage.get('lefil_carrito'))[0].idVariante, 18)
})

test('acumula la misma variante sin exceder existencias', () => {
  carrito.agregarAlCarrito(prenda({ cantidad: 2 }))
  carrito.agregarAlCarrito(prenda({ cantidad: 2 }))
  assert.equal(state.items[0].cantidad, 3)
  assert.equal(totalItems.value, 3)
})

test('rechaza stock cero y datos de variante/precio inválidos', () => {
  assert.equal(carrito.agregarAlCarrito(prenda({ stock: 0 })).reason, 'sin-stock')
  assert.equal(carrito.agregarAlCarrito(prenda({ precio: 'no-numérico' })).reason, 'variante-invalida')
  assert.equal(carrito.agregarAlCarrito(prenda({ idVariante: null })).reason, 'variante-invalida')
  assert.equal(state.items.length, 0)
})

test('limita cantidades al rango disponible y elimina artículos', () => {
  carrito.agregarAlCarrito(prenda())
  carrito.actualizarCantidad(18, 30)
  assert.equal(state.items[0].cantidad, 3)
  carrito.actualizarCantidad(18, -8)
  assert.equal(state.items[0].cantidad, 1)
  carrito.eliminarDelCarrito(18)
  assert.equal(state.items.length, 0)
  assert.equal(subtotal.value, 0)
})

test('mantiene el carrito usable y reporta cuando localStorage falla', () => {
  storageDisponible = false
  const result = carrito.agregarAlCarrito(prenda())
  assert.deepEqual(result, { ok: true, persisted: false })
  assert.equal(state.items.length, 1)
  assert.equal(totalItems.value, 1)
})

test('emite el evento compartido para sincronizar el contador del menú', () => {
  carrito.agregarAlCarrito(prenda())
  assert.deepEqual(eventos, ['lefil-cart-change'])
})

test('descarta JSON corrupto y estructuras guardadas que no sean un arreglo', async () => {
  storage.set('lefil_carrito', '{ roto')
  const moduloCorrupto = await import('../src/services/carrito.js?tests=bad-json')
  assert.equal(moduloCorrupto.usarCarrito().state.items.length, 0)

  storage.set('lefil_carrito', JSON.stringify({ item: prenda() }))
  const moduloEstructura = await import('../src/services/carrito.js?tests=not-array')
  assert.equal(moduloEstructura.usarCarrito().state.items.length, 0)
})

test('filtra artículos inválidos durante la lectura del almacenamiento', async () => {
  storage.set('lefil_carrito', JSON.stringify([prenda(), { idVariante: 99, precio: -5, cantidad: 1 }]))
  const modulo = await import('../src/services/carrito.js?tests=invalid-item')
  assert.deepEqual(modulo.usarCarrito().state.items.map((item) => item.idVariante), [18])
})

test('sincroniza precio y stock desde el catálogo y construye payload sin duplicados', () => {
  carrito.agregarAlCarrito(prenda({ cantidad: 3, stock: 5 }))
  carrito.sincronizarItemConCatalogo({ idVariante: 18, precio: 260, stock: 2 })
  assert.equal(state.items[0].precio, 260)
  assert.equal(state.items[0].cantidad, 2)
  assert.equal(subtotal.value, 520)

  const detalles = carrito.construirDetallesReserva([
    { idVariante: 18, cantidad: 1 },
    { idVariante: '18', cantidad: 2 },
    { idVariante: 22, cantidad: 1 },
  ])
  assert.deepEqual(detalles, [
    { idVariante: 18, cantidad: 3 },
    { idVariante: 22, cantidad: 1 },
  ])
})
