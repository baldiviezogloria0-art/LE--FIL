import test from 'node:test'
import assert from 'node:assert/strict'
import { readFileSync, existsSync } from 'node:fs'
import { srcsetCatalogo } from '../src/services/imagenesCatalogo.js'
import { filtrarProductos, paginarProductos } from '../src/services/filtrosCatalogo.js'
import { agregarAlCarrito, usarCarrito, vaciarCarrito } from '../src/services/carrito.js'

const sql = readFileSync(new URL('../../database/pruebas/catalogo_16_prendas.sql', import.meta.url), 'utf8')
const filas = [...sql.matchAll(/^\s*\('(\d{2})', '([^']+)', '([^']+)', '([^']+)', '(#[\da-fA-F]{6})', (\d+), '([a-z0-9-]+)', (\d+)\)/gm)]

test('las 16 prendas de prueba tienen nombres, números e imágenes distintos', () => {
  assert.equal(filas.length, 16)
  for (const indice of [1, 2, 7]) assert.equal(new Set(filas.map(f => f[indice])).size, 16)
})

const productos = filas.map(([, numero, nombre, categoria, color, , precio]) => ({
  idProducto: Number(numero), nombre, categoria, publicoObjetivo: 'Unisex',
  variantes: ['S', 'M', 'L', 'XL'].map((talla, i) => ({
    idVariante: Number(numero) * 10 + i, talla, color, precio: Number(precio), stock: 8,
  })),
}))

test('filtra las prendas nuevas y pagina los 16 resultados', () => {
  const todos = filtrarProductos(productos, {})
  const primera = paginarProductos(todos, 1, 8)
  const segunda = paginarProductos(todos, 2, 8)
  assert.equal(primera.totalPaginas, 2)
  assert.equal(primera.productos.length, 8)
  assert.equal(segunda.productos.length, 8)
  assert.equal(new Set([...primera.productos, ...segunda.productos]).size, 16)
  assert.equal(paginarProductos(todos, 9, 8).paginaActual, 2)
  const pantalones = filtrarProductos(productos, { categoria: 'Pantalones', talla: 'M', genero: 'Unisex' })
  assert.equal(pantalones.length, 7)
  assert.equal(filtrarProductos(productos, { query: 'midnight', precioMax: '190' }).length, 1)
  assert.equal(filtrarProductos(productos, { query: 'midnight', precioMax: '100' }).length, 0)
  const precios = filtrarProductos(productos, { orden: 'precio-asc' }).map(p => p.variantes[0].precio)
  assert.deepEqual(precios, [...precios].sort((a, b) => a - b))
})

test('una variante con stock de las prendas nuevas se agrega al carrito', () => {
  const producto = productos[0]
  const variante = producto.variantes[1]
  vaciarCarrito()
  try {
    assert.equal(agregarAlCarrito({ ...variante, idProducto: producto.idProducto, nombre: producto.nombre, cantidad: 2 }).ok, true)
    assert.equal(usarCarrito().subtotal.value, 370)
    assert.equal(usarCarrito().totalItems.value, 2)
  } finally {
    vaciarCarrito()
  }
})

test('cada prenda tiene JPEG de 480 y 800 píxeles y srcset disponible', () => {
  for (const [, , nombre, , , , precio, archivo, stock] of filas) {
    assert.ok(Number(precio) > 0 && Number(stock) > 0, nombre)
    for (const sufijo of ['', '-480']) {
      const ruta = new URL(`../public/images/catalogo/${archivo}${sufijo}.jpg`, import.meta.url)
      assert.ok(existsSync(ruta), nombre)
      const bytes = readFileSync(ruta)
      assert.equal(bytes[0], 0xff)
      assert.equal(bytes[1], 0xd8)
      let pos = 2
      while (pos < bytes.length) {
        const marker = bytes[pos + 1]
        if ([0xc0, 0xc1, 0xc2].includes(marker)) break
        pos += 2 + bytes.readUInt16BE(pos + 2)
      }
      assert.ok(pos < bytes.length, nombre)
      assert.equal(bytes.readUInt16BE(pos + 7), sufijo ? 480 : 800, nombre)
    }
    assert.ok(srcsetCatalogo(`/images/catalogo/${archivo}.jpg`)?.includes('-480.jpg 480w'), nombre)
  }
})
