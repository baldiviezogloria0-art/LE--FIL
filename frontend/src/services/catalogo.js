import { apiFetch } from './api.js';
import { normalizarProducto, normalizarProductos } from './catalogoNormalizers.js';

export function listarProductos(params = {}) {
  const search = new URLSearchParams();
  if (params.idCategoria) search.set('idCategoria', params.idCategoria);
  const qs = search.toString();
  return apiFetch(`/api/catalogo/productos${qs ? `?${qs}` : ''}`).then(normalizarProductos);
}

export function obtenerProducto(id) {
  return apiFetch(`/api/catalogo/productos/${id}`).then(normalizarProducto);
}

export function listarCategorias() {
  return apiFetch('/api/catalogo/categorias');
}
