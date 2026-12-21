// En desarrollo Vite reenvía /api al backend, incluso si el puerto frontend cambia.
const API_URL = (import.meta.env?.VITE_API_URL?.trim() || (import.meta.env?.DEV ? '' : 'http://localhost:5000')).replace(/\/$/, '');
const API_TIMEOUT_MS = 45_000;
const AUTH_PUBLIC_PATHS = new Set(['/api/auth/registro', '/api/auth/login']);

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
  const esAccesoPublico = AUTH_PUBLIC_PATHS.has(path.split('?')[0]);
  if (esAccesoPublico) {
    headers.delete('Authorization');
  } else {
    const token = getToken();
    if (token) headers.set('Authorization', `Bearer ${token}`);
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
      throw new Error(esAccesoPublico && path === '/api/auth/registro'
        ? 'El servidor tardó demasiado. La cuenta podría haberse creado: intenta iniciar sesión antes de repetir el registro.'
        : 'El backend tardó demasiado en responder. Verifica su conexión con Supabase e inténtalo de nuevo.');
    }
    throw new Error('No se pudo conectar con el backend. Verifica que esté activo en http://localhost:5000.');
  }

  if (response.status === 204) return null;

  const contentType = (response.headers.get('content-type') || '').toLowerCase().split(';')[0].trim();
  const body = await response.text();
  let data = body;
  if (contentType === 'application/json' || contentType.endsWith('+json')) {
    try {
      data = body ? JSON.parse(body) : null;
    } catch {
      const error = new Error('El servidor devolvió una respuesta inválida. Revisa la terminal del backend.');
      error.status = response.status;
      throw error;
    }
  }

  if (!response.ok) {
    let mensaje = 'Ocurrió un error al procesar la solicitud.';
    if (data && typeof data === 'object') {
      if (data.mensaje) {
        mensaje = data.mensaje;
      } else if (data.errors && typeof data.errors === 'object') {
        const primero = Object.values(data.errors).flat().find(Boolean);
        mensaje = primero || data.title || mensaje;
      } else if (data.detail) {
        mensaje = data.detail;
      } else if (data.title) {
        mensaje = data.title;
      }
    } else if (typeof data === 'string' && data.trim() && contentType === 'text/plain') {
      mensaje = data;
    } else if (response.status === 401) {
      mensaje = 'Tu sesión expiró o no es válida. Inicia sesión nuevamente.';
    } else if (response.status === 403) {
      mensaje = 'No tienes permisos para realizar esta acción.';
    } else if (response.status === 404) {
      mensaje = 'No se encontró el recurso solicitado.';
    } else if (response.status >= 500) {
      mensaje = 'No se pudo completar la operación. Revisa que el backend y Supabase estén disponibles.';
    }
    const error = new Error(mensaje);
    error.status = response.status;
    error.data = data;
    throw error;
  }

  if (esAccesoPublico && (!data || typeof data.token !== 'string' || !data.token.trim())) {
    throw new Error('El servidor no devolvió una sesión válida. Revisa que la API esté ejecutándose.');
  }
  return data;
}
