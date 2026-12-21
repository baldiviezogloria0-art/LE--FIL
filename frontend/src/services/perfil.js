import { apiFetch } from './api.js'

export function obtenerPerfil() {
  return apiFetch('/api/clientes/mi-perfil')
}

export function actualizarPerfil(payload) {
  return apiFetch('/api/clientes/mi-perfil', {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

export function listarMisDirecciones() {
  return apiFetch('/api/clientes/mis-direcciones')
}

export function crearDireccion(payload) {
  return apiFetch('/api/clientes/mis-direcciones', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function actualizarDireccion(id, payload) {
  return apiFetch(`/api/clientes/mis-direcciones/${id}`, {
    method: 'PUT',
    body: JSON.stringify(payload),
  })
}

export function eliminarDireccion(id) {
  return apiFetch(`/api/clientes/mis-direcciones/${id}`, {
    method: 'DELETE',
  })
}

export function listarCiudades() {
  return apiFetch('/api/catalogo/ciudades')
}
