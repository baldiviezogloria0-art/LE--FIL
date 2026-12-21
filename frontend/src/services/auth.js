import { apiFetch, clearSession, getSession, setSession } from './api.js';

export { getSession, clearSession };

export async function login(correo, contrasena) {
  const session = await apiFetch('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ correo, contrasena }),
  });
  setSession(session);
  try {
    return await fetchSesion();
  } catch {
    return session;
  }
}

export async function register(payload) {
  const session = await apiFetch('/api/auth/registro', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
  setSession(session);
  try {
    return await fetchSesion();
  } catch {
    return session;
  }
}

export async function fetchSesion() {
  const current = getSession();
  if (!current?.token) return null;
  const info = await apiFetch('/api/auth/sesion');
  const merged = {
    ...current,
    idUsuario: info.idUsuario,
    nombre: info.nombre,
    nombres: info.nombres,
    apellidos: info.apellidos,
    correo: info.correo,
    telefono: info.telefono,
    rol: info.rol,
    esPersonal: !!info.esPersonal,
    tienePerfilCliente: !!info.tienePerfilCliente,
    permisos: Array.isArray(info.permisos) ? info.permisos : [],
  };
  setSession(merged);
  return merged;
}

export async function logout() {
  try {
    await apiFetch('/api/auth/logout', { method: 'POST' });
  } finally {
    clearSession();
  }
}

export function isAuthenticated() {
  return !!getSession()?.token;
}

export function isStaff(session = getSession()) {
  if (!session) return false;
  if (typeof session.esPersonal === 'boolean') return session.esPersonal;
  return !!session.rol && session.rol !== 'CLIENTE';
}

export function hasPermission(codigo, session = getSession()) {
  if (!session || !isStaff(session)) return false;
  if (session.rol === 'ADMINISTRADOR') return true;
  return Array.isArray(session.permisos) && session.permisos.includes(codigo);
}
