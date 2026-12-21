import { apiFetch } from './api.js'

export function listarMisReservas() {
  return apiFetch('/api/clientes/mis-reservas')
}

export function obtenerMiReserva(id) {
  return apiFetch(`/api/clientes/mis-reservas/${id}`)
}

export function crearMiReserva(payload) {
  return apiFetch('/api/clientes/mis-reservas', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function cancelarMiReserva(id) {
  return apiFetch(`/api/clientes/mis-reservas/${id}/cancelar`, {
    method: 'PUT',
  })
}
