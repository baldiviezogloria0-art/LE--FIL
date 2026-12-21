import test from 'node:test'
import assert from 'node:assert/strict'

const sessionData = new Map()
globalThis.sessionStorage = {
  getItem(k) { return sessionData.get(k) ?? null },
  setItem(k, v) { sessionData.set(k, v) },
  removeItem(k) { sessionData.delete(k) },
}

const { hasPermission, isStaff } = await import('../src/services/auth.js')

test('restringe funciones administrativas a personal autorizado', () => {
  const cliente = { rol: 'CLIENTE', esPersonal: false, permisos: ['catalogo.ver', 'ventas.crear'] }
  assert.equal(isStaff(cliente), false)
  assert.equal(hasPermission('ventas.crear', cliente), false)

  const vendedor = { rol: 'VENDEDOR', esPersonal: true, permisos: ['ventas.ver', 'ventas.crear'] }
  assert.equal(isStaff(vendedor), true)
  assert.equal(hasPermission('ventas.ver', vendedor), true)
  assert.equal(hasPermission('usuarios.gestionar', vendedor), false)

  const admin = { rol: 'ADMINISTRADOR', esPersonal: true, permisos: [] }
  assert.equal(isStaff(admin), true)
  assert.equal(hasPermission('usuarios.gestionar', admin), true)
})
