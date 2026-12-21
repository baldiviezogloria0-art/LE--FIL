import test from 'node:test'
import assert from 'node:assert/strict'
import {
  construirUrlWhatsApp,
  normalizarNumeroWhatsApp,
  validarSolicitudArreglo,
  validarSolicitudConfeccion,
} from '../src/services/serviciosTaller.js'

test('normaliza numero de WhatsApp y deshabilita URL si falta o es invalido', () => {
  assert.equal(normalizarNumeroWhatsApp(''), '')
  assert.equal(normalizarNumeroWhatsApp('+591 7000-0000'), '59170000000')
  assert.equal(construirUrlWhatsApp('Hola', ''), null)
  assert.equal(construirUrlWhatsApp('Hola', '123'), null)
  assert.equal(
    construirUrlWhatsApp('Consulta LE-FIL', '59170000000'),
    'https://wa.me/59170000000?text=Consulta%20LE-FIL',
  )
})

test('valida campos obligatorios y reglas en solicitud de confeccion', () => {
  const hoy = new Date('2026-12-20T12:00:00')
  assert.ok(validarSolicitudConfeccion({ nombre: '', contacto: '70000000', cantidad: 1, descripcion: 'Descripcion valida' }, hoy))
  assert.ok(validarSolicitudConfeccion({ nombre: 'Ana', contacto: '123', cantidad: 1, descripcion: 'Descripcion valida' }, hoy))
  assert.ok(validarSolicitudConfeccion({ nombre: 'Ana', contacto: '70000000', cantidad: 0, descripcion: 'Descripcion valida' }, hoy))
  assert.ok(validarSolicitudConfeccion({ nombre: 'Ana', contacto: '70000000', cantidad: 1, descripcion: 'Corta' }, hoy))
  assert.ok(validarSolicitudConfeccion({ nombre: 'Ana', contacto: '70000000', cantidad: 1, descripcion: 'Conjunto lino verde', fechaDeseada: '2026-12-19' }, hoy))
  assert.equal(validarSolicitudConfeccion({ nombre: 'Ana', contacto: '70000000', cantidad: 2, descripcion: 'Conjunto lino verde oliva', fechaDeseada: '2026-12-25' }, hoy), null)
})

test('valida campos obligatorios y tipo de arreglo en solicitud de arreglo', () => {
  const hoy = new Date('2026-12-20T12:00:00')
  assert.ok(validarSolicitudArreglo({ nombre: 'Ana', contacto: '70000000', tipoArreglo: '', cantidad: 1, descripcion: 'Ajustar cintura pantalon' }, hoy))
  assert.equal(validarSolicitudArreglo({ nombre: 'Ana', contacto: '70000000', tipoArreglo: 'Ajuste de cintura', cantidad: 1, descripcion: 'Ajustar cintura pantalon' }, hoy), null)
})
