import test, { before } from 'node:test'
import assert from 'node:assert/strict'

// auth.js lee la sesión de localStorage; se simula igual que en las pruebas de carrito.
const almacen = new Map()
globalThis.localStorage = {
  getItem: (k) => (almacen.has(k) ? almacen.get(k) : null),
  setItem: (k, v) => almacen.set(k, String(v)),
  removeItem: (k) => almacen.delete(k),
}
globalThis.window = globalThis.window || { dispatchEvent() {}, addEventListener() {}, removeEventListener() {} }

let seccionesAdmin
before(async () => {
  ({ seccionesAdmin } = await import('../src/services/permisosAdmin.js'))
})

// Permisos reales de database/datos_iniciales/01_roles_y_permisos.sql.
const PERMISOS_VENDEDOR = [
  'catalogo.ver', 'catalogo.editar', 'inventario.ver', 'inventario.ajustar',
  'ventas.crear', 'ventas.ver', 'compras.crear', 'compras.recibir', 'envios.gestionar',
]
const SESION = {
  ADMINISTRADOR: { rol: 'ADMINISTRADOR', esPersonal: true, permisos: [] },
  VENDEDOR: { rol: 'VENDEDOR', esPersonal: true, permisos: PERMISOS_VENDEDOR },
  CLIENTE: { rol: 'CLIENTE', esPersonal: false, permisos: ['catalogo.ver'] },
}
const ids = (sesion) => seccionesAdmin(sesion).map((s) => s.id)

test('ADMINISTRADOR ve todas las secciones administrativas', () => {
  const ids_ = ids(SESION.ADMINISTRADOR)
  for (const id of ['resumen', 'usuarios', 'clientes', 'productos', 'categorias', 'variantes', 'reservas', 'ventas', 'pagos', 'inventario', 'movimientos', 'reportes']) {
    assert.ok(ids_.includes(id), `falta la sección ${id}`)
  }
})

test('VENDEDOR gestiona operaciones pero no usuarios ni clientes', () => {
  const lista = ids(SESION.VENDEDOR)
  for (const id of ['resumen', 'productos', 'variantes', 'reservas', 'ventas', 'pagos', 'inventario', 'movimientos', 'reportes']) {
    assert.ok(lista.includes(id), `el vendedor debería ver ${id}`)
  }
  assert.equal(lista.includes('usuarios'), false)
  assert.equal(lista.includes('clientes'), false)
})

test('CLIENTE no obtiene ninguna sección administrativa aunque tenga permisos en la sesión', () => {
  assert.deepEqual(ids(SESION.CLIENTE), [])
  assert.deepEqual(ids({ rol: 'CLIENTE', permisos: ['ventas.ver', 'inventario.ver', 'usuarios.gestionar'] }), [])
})

test('sin sesión no hay secciones', () => {
  assert.deepEqual(ids(null), [])
})

test('un usuario de solo consulta ve reportes y consultas, sin edición de catálogo', () => {
  const consultor = { rol: 'CONSULTOR', esPersonal: true, permisos: ['catalogo.ver', 'inventario.ver', 'ventas.ver'] }
  const lista = ids(consultor)
  assert.ok(lista.includes('reservas') && lista.includes('ventas') && lista.includes('inventario'))
  assert.equal(lista.includes('productos'), false)
  assert.equal(lista.includes('usuarios'), false)
})
