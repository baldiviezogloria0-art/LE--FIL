import test, { afterEach } from 'node:test'
import assert from 'node:assert/strict'

const store = new Map()
globalThis.sessionStorage = {
  getItem: key => store.get(key) ?? null,
  setItem: (key, value) => store.set(key, value),
  removeItem: key => store.delete(key),
}
const { apiFetch } = await import('../src/services/api.js')
const { register, login } = await import('../src/services/auth.js')
const fetchOriginal = globalThis.fetch

afterEach(() => { globalThis.fetch = fetchOriginal; store.clear() })

const sesion = { idUsuario: 7, nombre: 'Prueba', rol: 'CLIENTE', token: 'token-nuevo-de-prueba' }
const json = (data, status = 200, type = 'application/json') =>
  new Response(JSON.stringify(data), { status, headers: { 'Content-Type': type } })

test('registro y login no envían tokens antiguos; la sesión nueva sí autoriza el perfil', async () => {
  for (const accion of [() => register({ correo: 'demo@example.com' }), () => login('demo@example.com', 'Clave1234')]) {
    store.set('lefil_token', 'token-antiguo')
    const calls = []
    globalThis.fetch = async (url, options) => {
      calls.push({ url, headers: options.headers })
      return calls.length === 1 ? json(sesion) : json({ ...sesion, esPersonal: false })
    }
    await accion()
    assert.equal(calls[0].headers.has('Authorization'), false)
    assert.equal(calls[1].headers.get('Authorization'), 'Bearer token-nuevo-de-prueba')
    assert.equal(store.get('lefil_token'), sesion.token)
  }
})

test('muestra el mensaje de validación ASP.NET application/problem+json', async () => {
  globalThis.fetch = async () => json({ title: 'Error de validación', errors: { Correo: ['Correo no válido.'] } }, 400, 'application/problem+json; charset=utf-8')
  await assert.rejects(apiFetch('/api/auth/registro', { method: 'POST' }), e => e.message === 'Correo no válido.' && e.status === 400)
})

test('respeta mensaje de correo duplicado sin confundirlo con otros errores', async () => {
  globalThis.fetch = async () => json({ mensaje: 'Ya existe una cuenta con ese correo.' }, 409)
  await assert.rejects(apiFetch('/api/auth/registro', { method: 'POST' }), e => e.message === 'Ya existe una cuenta con ese correo.' && e.status === 409)
  globalThis.fetch = async () => json({ mensaje: 'No se pudo guardar la cuenta.' }, 500)
  await assert.rejects(apiFetch('/api/auth/registro', { method: 'POST' }), e => e.message === 'No se pudo guardar la cuenta.' && e.status === 500)
})

test('no considera una respuesta HTML o una sesión sin token como registro exitoso', async () => {
  globalThis.fetch = async () => new Response('<html>frontend</html>', { status: 200, headers: { 'Content-Type': 'text/html' } })
  await assert.rejects(register({}), /sesión válida/)
  assert.equal(store.has('lefil_token'), false)
  globalThis.fetch = async () => json({ idUsuario: 7 })
  await assert.rejects(register({}), /sesión válida/)
})

test('timeout de registro avisa que la cuenta podría haberse creado', async () => {
  globalThis.fetch = async () => { throw new DOMException('timeout', 'TimeoutError') }
  await assert.rejects(register({}), /podría haberse creado/)
})
