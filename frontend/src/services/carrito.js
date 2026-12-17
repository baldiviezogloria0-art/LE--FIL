import { computed, reactive } from 'vue'

const STORAGE_KEY = 'lefil_carrito'

function cargar() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY)
    return raw ? JSON.parse(raw) : []
  } catch {
    return []
  }
}

const state = reactive({
  items: cargar(), // { idVariante, idProducto, nombre, talla, color, colorHex, precio, cantidad, imagen, stock }
})

function guardar() {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(state.items))
}

function emitir() {
  window.dispatchEvent(new Event('lefil-cart-change'))
}

export function usarCarrito() {
  const totalItems = computed(() => state.items.reduce((a, i) => a + i.cantidad, 0))
  const subtotal = computed(() => state.items.reduce((a, i) => a + (Number(i.precio) * i.cantidad), 0))
  return { state, totalItems, subtotal }
}

export function agregarAlCarrito(item) {
  const existente = state.items.find((i) => i.idVariante === item.idVariante)
  const max = Number(item.stock ?? 999)
  if (existente) {
    existente.cantidad = Math.min(existente.cantidad + (item.cantidad || 1), max)
    existente.stock = item.stock ?? existente.stock
  } else {
    state.items.push({
      idVariante: item.idVariante,
      idProducto: item.idProducto,
      nombre: item.nombre,
      talla: item.talla,
      color: item.color,
      colorHex: item.colorHex || null,
      precio: Number(item.precio),
      cantidad: Math.min(item.cantidad || 1, max),
      imagen: item.imagen || null,
      stock: item.stock ?? null,
    })
  }
  guardar()
  emitir()
}

export function actualizarCantidad(idVariante, cantidad) {
  const item = state.items.find((i) => i.idVariante === idVariante)
  if (!item) return
  const max = Number(item.stock ?? 999)
  item.cantidad = Math.max(1, Math.min(Number(cantidad) || 1, max))
  guardar()
  emitir()
}

export function eliminarDelCarrito(idVariante) {
  const idx = state.items.findIndex((i) => i.idVariante === idVariante)
  if (idx >= 0) state.items.splice(idx, 1)
  guardar()
  emitir()
}

export function vaciarCarrito() {
  state.items.splice(0, state.items.length)
  guardar()
  emitir()
}

export function cantidadEnCarrito() {
  return state.items.reduce((a, i) => a + i.cantidad, 0)
}
