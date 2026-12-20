import test from 'node:test'
import assert from 'node:assert/strict'
import { existsSync } from 'node:fs'
import { coleccionDemo, referenciasConImagen } from '../src/data/coleccionDemo.js'

test('las referencias visibles tienen una imagen local disponible', () => {
  assert.ok(referenciasConImagen.length > 0)
  assert.deepEqual(referenciasConImagen, coleccionDemo.filter((modelo) => modelo.imagenes.length > 0))
  for (const modelo of referenciasConImagen) {
    assert.ok(modelo.imagenes.some(({ urlImagen }) =>
      typeof urlImagen === 'string' && existsSync(new URL(`../public${urlImagen}`, import.meta.url)),
    ), modelo.nombre)
  }
})
