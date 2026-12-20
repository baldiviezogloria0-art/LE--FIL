import test from 'node:test'
import assert from 'node:assert/strict'
import { existsSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { srcsetCatalogo } from '../src/services/imagenesCatalogo.js'

test('ofrece tamaños para imágenes locales optimizadas', () => {
  assert.equal(srcsetCatalogo('/images/catalogo/polera-vino.jpg'), '/images/catalogo/polera-vino-480.jpg 480w, /images/catalogo/polera-vino.jpg 800w')
  for (const name of ['polera-vino', 'short-gris', 'pijama-cuadros', 'buzo-negro-ilustrativo', 'chompa-gris-ilustrativa', 'pijama-estrellas', 'conjunto-negro-rojo', 'conjunto-negro-dorado', 'conjunto-azul-blanco', 'conjunto-negro-blanco', 'pantalon-negro']) {
    for (const suffix of ['', '-480']) {
      assert.ok(existsSync(fileURLToPath(new URL(`../public/images/catalogo/${name}${suffix}.jpg`, import.meta.url))))
    }
  }
})

test('conserva las URL externas sin inventar miniaturas', () => {
  assert.equal(srcsetCatalogo('https://example.com/prenda.jpg'), undefined)
  assert.equal(srcsetCatalogo('/images/catalogo/nueva.jpg'), undefined)
})
