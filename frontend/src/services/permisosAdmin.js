import { hasPermission } from './auth.js'

// Secciones del panel administrativo visibles para la sesión indicada.
// Cada sección exige al menos un permiso del catálogo de la base de datos (database/datos_iniciales).
// Un cliente (no personal) no obtiene ninguna sección.
export function seccionesAdmin(sesion) {
  const list = []
  const puede = (codigo) => hasPermission(codigo, sesion)
  if (puede('ventas.ver')) list.push({ id: 'resumen', label: 'Resumen' })
  if (puede('usuarios.gestionar')) list.push({ id: 'usuarios', label: 'Usuarios' })
  if (puede('usuarios.gestionar')) list.push({ id: 'clientes', label: 'Clientes' })
  if (puede('catalogo.editar')) list.push({ id: 'productos', label: 'Productos' })
  if (puede('catalogo.editar')) list.push({ id: 'categorias', label: 'Categorías' })
  if (puede('catalogo.editar')) list.push({ id: 'variantes', label: 'Variantes' })
  if (puede('ventas.ver')) list.push({ id: 'reservas', label: 'Reservas' })
  if (puede('ventas.ver')) list.push({ id: 'ventas', label: 'Ventas' })
  if (puede('ventas.ver')) list.push({ id: 'pagos', label: 'Pagos' })
  if (puede('inventario.ver')) list.push({ id: 'inventario', label: 'Inventario' })
  if (puede('inventario.ver')) list.push({ id: 'movimientos', label: 'Movimientos' })
  if (puede('ventas.ver') || puede('inventario.ver') || puede('compras.recibir')) {
    list.push({ id: 'reportes', label: 'Reportes' })
  }
  return list
}
