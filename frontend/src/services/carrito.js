import { computed, reactive } from 'vue'

const STORAGE_KEY = 'lefil_carrito'
const MAX_SIN_STOCK_DECLARADO = 999

function esItemValido(item) {
  return item && typeof item === 'object'
    && item.idVariante != null
    && Number.isFinite(Number(item.precio)) && Number(item.precio) >= 0
    && Number.isInteger(Number(item.cantidad)) && Number(item.cantidad) >= 1
    && (item.stock == null || (Number.isInteger(Number(item.stock)) && Number(item.stock) >= Number(item.cantidad)))
}

function cargar() {
  try {
    if (typeof localStorage === 'undefined') return []
    const raw = localStorage.getItem(STORAGE_KEY)
    const parsed = raw ? JSON.parse(raw) : []
    return Array.isArray(parsed) ? parsed.filter(esItemValido) : []
  } catch {
    return []
  }
}

const state = reactive({
  items: cargar(), // { idVariante, idProducto, nombre, talla, color, colorHex, precio, cantidad, imagen, stock }
})

function guardar() {
  try {
    if (typeof localStorage === 'undefined') return false
    localStorage.setItem(STORAGE_KEY, JSON.stringify(state.items))
    return true
  } catch {
    // Keep the in-memory cart usable when storage is disabled or full.
    return false
  }
}

function emitir() {
  if (typeof window !== 'undefined' && typeof Event !== 'undefined') {
    window.dispatchEvent(new Event('lefil-cart-change'))
  }
}

function resultadoGuardado() {
  emitir()
  return { ok: true, persisted: guardar() }
}

export function usarCarrito() {
  const totalItems = computed(() => state.items.reduce((a, i) => a + i.cantidad, 0))
  const subtotal = computed(() => state.items.reduce((a, i) => a + (Number(i.precio) * i.cantidad), 0))
  return { state, totalItems, subtotal }
}

export function agregarAlCarrito(item) {
  if (!item || item.idVariante == null || !Number.isFinite(Number(item.precio)) || Number(item.precio) < 0) {
    return { ok: false, reason: 'variante-invalida' }
  }
  const stock = item.stock == null ? null : Number(item.stock)
  if (stock !== null && (!Number.isInteger(stock) || stock <= 0)) {
    return { ok: false, reason: 'sin-stock' }
  }
  const max = stock ?? MAX_SIN_STOCK_DECLARADO
  const cantidadSolicitada = Math.max(1, Math.floor(Number(item.cantidad) || 1))
  const existente = state.items.find((i) => String(i.idVariante) === String(item.idVariante))

  if (existente) {
    existente.stock = stock ?? existente.stock ?? null
    const maxActual = existente.stock == null ? MAX_SIN_STOCK_DECLARADO : Number(existente.stock)
    existente.cantidad = Math.min(existente.cantidad + cantidadSolicitada, maxActual)
  } else {
    state.items.push({
      idVariante: item.idVariante,
      idProducto: item.idProducto,
      nombre: item.nombre || 'Producto LE-FIL',
      talla: item.talla || '',
      color: item.color || '',
      colorHex: item.colorHex || null,
      precio: Number(item.precio),
      cantidad: Math.min(cantidadSolicitada, max),
      imagen: item.imagen || null,
      stock,
    })
  }
  return resultadoGuardado()
}

export function actualizarCantidad(idVariante, cantidad) {
  const item = state.items.find((i) => String(i.idVariante) === String(idVariante))
  if (!item) return { ok: false, reason: 'no-encontrado' }
  const max = item.stock == null ? MAX_SIN_STOCK_DECLARADO : Number(item.stock)
  if (max <= 0) return { ok: false, reason: 'sin-stock' }
  const numeric = Number(cantidad)
  if (!Number.isFinite(numeric)) return { ok: false, reason: 'cantidad-invalida' }
  item.cantidad = Math.max(1, Math.min(Math.floor(numeric), max))
  return resultadoGuardado()
}

export function eliminarDelCarrito(idVariante) {
  const idx = state.items.findIndex((i) => String(i.idVariante) === String(idVariante))
  if (idx < 0) return { ok: false, reason: 'no-encontrado' }
  state.items.splice(idx, 1)
  return resultadoGuardado()
}

export function vaciarCarrito() {
  state.items.splice(0, state.items.length)
  return resultadoGuardado()
}

export function sincronizarItemConCatalogo(varianteActualizada) {
  if (!varianteActualizada || varianteActualizada.idVariante == null) return { ok: false, reason: 'no-encontrado' }
  const item = state.items.find((i) => String(i.idVariante) === String(varianteActualizada.idVariante))
  if (!item) return { ok: false, reason: 'no-encontrado' }
  if (Number.isFinite(Number(varianteActualizada.precio)) && Number(varianteActualizada.precio) >= 0) {
    item.precio = Number(varianteActualizada.precio)
  }
  const stock = varianteActualizada.stock == null ? null : Math.max(0, Math.floor(Number(varianteActualizada.stock)))
  item.stock = stock
  if (stock === 0) {
    item.sinStock = true
  } else {
    delete item.sinStock
    if (stock !== null && item.cantidad > stock) item.cantidad = stock
  }
  return resultadoGuardado()
}

export function construirDetallesReserva(items = state.items) {
  const agrupado = new Map()
  for (const item of items) {
    if (!item || item.idVariante == null) continue
    const key = String(item.idVariante)
    const cantidad = Math.max(1, Math.floor(Number(item.cantidad) || 0))
    const actual = agrupado.get(key)
    if (actual) {
      actual.cantidad += cantidad
    } else {
      agrupado.set(key, { idVariante: Number(item.idVariante), cantidad })
    }
  }
  return [...agrupado.values()]
}

export function cantidadEnCarrito() {
  return state.items.reduce((a, i) => a + i.cantidad, 0)
}
