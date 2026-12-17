import test from 'node:test'
import assert from 'node:assert/strict'
import { normalizarProducto, normalizarProductos, normalizarPublicoObjetivo } from '../src/services/catalogoNormalizers.js'

test('normaliza los valores numéricos del enum del backend', () => {
  assert.equal(normalizarPublicoObjetivo(0), 'Masculino')
  assert.equal(normalizarPublicoObjetivo(1), 'Femenino')
  assert.equal(normalizarPublicoObjetivo(2), 'Unisex')
})

test('acepta también los nombres de enum en texto', () => {
  assert.equal(normalizarPublicoObjetivo('MASCULINO'), 'Masculino')
  assert.equal(normalizarPublicoObjetivo('femenino'), 'Femenino')
  assert.equal(normalizarPublicoObjetivo('UNISEX'), 'Unisex')
})

test('normaliza productos y conserva las variantes, precios y existencias', () => {
  const item = {
    idProducto: 1,
    nombre: 'Polera Basica Algodon',
    publicoObjetivo: 0,
    variantes: [{ idVariante: 1, talla: 'L', precio: 85, stock: 30 }],
  }
  const producto = normalizarProducto(item)
  assert.equal(producto.publicoObjetivo, 'Masculino')
  assert.deepEqual(producto.variantes, item.variantes)
  assert.deepEqual(normalizarProductos([item]).map((p) => p.nombre), ['Polera Basica Algodon'])
})
