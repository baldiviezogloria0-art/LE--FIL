import { apiFetch } from './api';

export function listarProductos(params = {}) {
  const search = new URLSearchParams();
  if (params.idCategoria) search.set('idCategoria', params.idCategoria);
  const qs = search.toString();
  return apiFetch(`/api/catalogo/productos${qs ? `?${qs}` : ''}`);
}

export function obtenerProducto(id) {
  return apiFetch(`/api/catalogo/productos/${id}`);
}

export function listarCategorias() {
  return apiFetch('/api/catalogo/categorias');
}
