import { apiFetch, clearSession, getSession, setSession } from './api';

export { getSession, clearSession };

export async function login(correo, contrasena) {
  const session = await apiFetch('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ correo, contrasena }),
  });
  setSession(session);
  return session;
}

export async function register(payload) {
  const session = await apiFetch('/api/auth/registro', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
  setSession(session);
  return session;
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
