import { apiFetch } from './api.js'

function qs(params = {}) {
  const s = new URLSearchParams()
  for (const [k, v] of Object.entries(params)) {
    if (v !== '' && v !== null && v !== undefined) s.set(k, String(v))
  }
  const str = s.toString()
  return str ? `?${str}` : ''
}

// Resumen
export const obtenerResumen = () => apiFetch('/api/reportes/resumen')

// Usuarios y roles
export const listarUsuarios = () => apiFetch('/api/admin/usuarios')
export const crearUsuario = (body) => apiFetch('/api/admin/usuarios', { method: 'POST', body: JSON.stringify(body) })
export const actualizarUsuario = (id, body) => apiFetch(`/api/admin/usuarios/${id}`, { method: 'PUT', body: JSON.stringify(body) })
export const cambiarRolUsuario = (id, idRol) => apiFetch(`/api/admin/usuarios/${id}/rol`, { method: 'PUT', body: JSON.stringify({ idRol }) })
export const cambiarEstadoUsuario = (id, estado) => apiFetch(`/api/admin/usuarios/${id}/estado`, { method: 'PUT', body: JSON.stringify({ estado }) })
export const listarRoles = () => apiFetch('/api/admin/roles')

// Clientes
export const listarClientes = () => apiFetch('/api/admin/clientes')
export const crearCliente = (body) => apiFetch('/api/admin/clientes', { method: 'POST', body: JSON.stringify(body) })
export const actualizarCliente = (id, body) => apiFetch(`/api/admin/clientes/${id}`, { method: 'PUT', body: JSON.stringify(body) })
export const listarDireccionesCliente = (id) => apiFetch(`/api/admin/clientes/${id}/direcciones`)

// Catálogo administrativo
export const listarCategoriasAdmin = () => apiFetch('/api/admin/categorias')
export const crearCategoria = (body) => apiFetch('/api/admin/categorias', { method: 'POST', body: JSON.stringify(body) })
export const actualizarCategoria = (id, body) => apiFetch(`/api/admin/categorias/${id}`, { method: 'PUT', body: JSON.stringify(body) })
export const eliminarCategoria = (id) => apiFetch(`/api/admin/categorias/${id}`, { method: 'DELETE' })

export const listarProductosAdmin = () => apiFetch('/api/admin/productos')
export const crearProducto = (body) => apiFetch('/api/admin/productos', { method: 'POST', body: JSON.stringify(body) })
export const actualizarProducto = (id, body) => apiFetch(`/api/admin/productos/${id}`, { method: 'PUT', body: JSON.stringify(body) })
export const cambiarEstadoProducto = (id, estado) => apiFetch(`/api/admin/productos/${id}/estado`, { method: 'PUT', body: JSON.stringify({ estado }) })
export const eliminarProducto = (id) => apiFetch(`/api/admin/productos/${id}`, { method: 'DELETE' })

export const listarVariantesAdmin = () => apiFetch('/api/admin/variantes')
export const crearVariante = (body) => apiFetch('/api/admin/variantes', { method: 'POST', body: JSON.stringify(body) })
export const actualizarVariante = (id, body) => apiFetch(`/api/admin/variantes/${id}`, { method: 'PUT', body: JSON.stringify(body) })
export const eliminarVariante = (id) => apiFetch(`/api/admin/variantes/${id}`, { method: 'DELETE' })

export const listarMarcasAdmin = () => apiFetch('/api/admin/marcas')
export const listarTallasAdmin = () => apiFetch('/api/admin/tallas')
export const listarColoresAdmin = () => apiFetch('/api/admin/colores')
export const listarUbicacionesAdmin = () => apiFetch('/api/admin/ubicaciones')

// Reservas operativas
export const listarReservasOperativas = (params) => apiFetch(`/api/reservas${qs(params)}`)
export const actualizarReservaOperativa = (id, body) => apiFetch(`/api/reservas/${id}`, { method: 'PUT', body: JSON.stringify(body) })

// Ventas y pagos
export const listarVentas = () => apiFetch('/api/ventas')
export const crearVenta = (body) => apiFetch('/api/ventas', { method: 'POST', body: JSON.stringify(body) })
export const listarPagosAdmin = () => apiFetch('/api/admin/pagos')
export const actualizarPago = (id, body) => apiFetch(`/api/pagos/${id}`, { method: 'PUT', body: JSON.stringify(body) })

// Inventario y movimientos
export const listarInventarios = (params) => apiFetch(`/api/inventarios${qs(params)}`)
export const listarMovimientos = (params) => apiFetch(`/api/inventarios/movimientos${qs(params)}`)
export const registrarAjusteInventario = (body) => apiFetch('/api/inventarios/ajustes', { method: 'POST', body: JSON.stringify(body) })

// Reportes
export const reporteVentas = (params) => apiFetch(`/api/reportes/ventas${qs(params)}`)
export const reportePagos = (params) => apiFetch(`/api/reportes/pagos${qs(params)}`)
export const reporteReservas = (params) => apiFetch(`/api/reportes/reservas${qs(params)}`)
export const reporteCompras = (params) => apiFetch(`/api/reportes/compras${qs(params)}`)
export const reporteMovimientos = (params) => apiFetch(`/api/reportes/inventario/movimientos${qs(params)}`)
