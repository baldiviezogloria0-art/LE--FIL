const PUBLICOS_POR_ENUM = ['Masculino', 'Femenino', 'Unisex']

const ETIQUETAS_PUBLICO = new Map([
  ['MASCULINO', 'Masculino'],
  ['FEMENINO', 'Femenino'],
  ['UNISEX', 'Unisex'],
])

export function normalizarPublicoObjetivo(value) {
  if (typeof value === 'number') return PUBLICOS_POR_ENUM[value] || ''
  if (typeof value !== 'string') return ''
  return ETIQUETAS_PUBLICO.get(value.trim().toUpperCase()) || value
}

export function normalizarProducto(producto) {
  if (!producto || typeof producto !== 'object') return producto
  return {
    ...producto,
    publicoObjetivo: normalizarPublicoObjetivo(producto.publicoObjetivo),
  }
}

export function normalizarProductos(productos) {
  return Array.isArray(productos) ? productos.map(normalizarProducto) : productos
}
