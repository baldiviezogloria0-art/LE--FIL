const API_URL = (import.meta.env.VITE_API_URL || 'http://localhost:5000').replace(/\/$/, '');
const API_TIMEOUT_MS = 12_000;

export function getToken() {
  return sessionStorage.getItem('lefil_token');
}

export function getSession() {
  const raw = sessionStorage.getItem('lefil_session');
  if (!raw) return null;
  try {
    return JSON.parse(raw);
  } catch {
    return null;
  }
}

export function setSession(session) {
  sessionStorage.setItem('lefil_token', session.token);
  sessionStorage.setItem('lefil_session', JSON.stringify(session));
}

export function clearSession() {
  sessionStorage.removeItem('lefil_token');
  sessionStorage.removeItem('lefil_session');
}

export async function apiFetch(path, options = {}) {
  const headers = new Headers(options.headers || {});
  if (!headers.has('Content-Type') && options.body) {
    headers.set('Content-Type', 'application/json');
  }
  const token = getToken();
  if (token) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  let response;
  const timeoutSignal = AbortSignal.timeout(API_TIMEOUT_MS);
  const signal = options.signal
    ? AbortSignal.any([options.signal, timeoutSignal])
    : timeoutSignal;
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers, signal });
  } catch (cause) {
    if (cause?.name === 'TimeoutError') {
      throw new Error('El backend tardó demasiado en responder. Verifica su conexión con Supabase e inténtalo de nuevo.');
    }
    throw new Error('No se pudo conectar con el backend. Verifica que esté activo en http://localhost:5000 y que CORS permita http://localhost:5173.');
  }

  if (response.status === 204) return null;

  const contentType = response.headers.get('content-type') || '';
  const data = contentType.includes('application/json') ? await response.json() : await response.text();

  if (!response.ok) {
    const mensaje = (data && typeof data === 'object' && data.mensaje)
      ? data.mensaje
      : (typeof data === 'string' && data) || 'Ocurrió un error al procesar la solicitud.';
    const error = new Error(mensaje);
    error.status = response.status;
    error.data = data;
    throw error;
  }

  return data;
}
