export function normalizarNumeroWhatsApp(raw) {
  if (typeof raw !== 'string') return ''
  const digits = raw.replace(/\D/g, '')
  return digits.length >= 8 && digits.length <= 15 ? digits : ''
}

export function obtenerNumeroWhatsApp() {
  const raw = (typeof import.meta !== 'undefined' && import.meta.env?.VITE_WHATSAPP_NUMBER) || ''
  return normalizarNumeroWhatsApp(raw)
}

export function construirUrlWhatsApp(texto, numero = obtenerNumeroWhatsApp()) {
  const limpio = normalizarNumeroWhatsApp(numero)
  if (!limpio || !texto) return null
  return `https://wa.me/${limpio}?text=${encodeURIComponent(texto)}`
}

export function validarSolicitudConfeccion(form, hoy = new Date()) {
  if (!form?.nombre?.trim()) return 'Ingresa tu nombre completo.'
  if (!form?.contacto?.trim() || form.contacto.replace(/\D/g, '').length < 7) {
    return 'Ingresa un número de contacto válido (al menos 7 dígitos).'
  }
  const cantidad = Number(form.cantidad)
  if (!Number.isInteger(cantidad) || cantidad < 1) {
    return 'La cantidad debe ser un número entero mayor que cero.'
  }
  if (!form?.descripcion?.trim() || form.descripcion.trim().length < 10) {
    return 'Describe el diseño con al menos 10 caracteres.'
  }
  if (form.fechaDeseada) {
    const fecha = new Date(`${form.fechaDeseada}T23:59:59`)
    const inicioHoy = new Date(hoy.getFullYear(), hoy.getMonth(), hoy.getDate())
    if (Number.isNaN(fecha.getTime()) || fecha < inicioHoy) {
      return 'La fecha deseada no puede ser anterior a hoy.'
    }
  }
  return null
}

export function validarSolicitudArreglo(form, hoy = new Date()) {
  if (!form?.nombre?.trim()) return 'Ingresa tu nombre completo.'
  if (!form?.contacto?.trim() || form.contacto.replace(/\D/g, '').length < 7) {
    return 'Ingresa un número de contacto válido (al menos 7 dígitos).'
  }
  if (!form?.tipoArreglo?.trim()) return 'Selecciona el tipo de arreglo.'
  const cantidad = Number(form.cantidad)
  if (!Number.isInteger(cantidad) || cantidad < 1) {
    return 'La cantidad debe ser un número entero mayor que cero.'
  }
  if (!form?.descripcion?.trim() || form.descripcion.trim().length < 10) {
    return 'Describe el problema o ajuste deseado con al menos 10 caracteres.'
  }
  if (form.fechaDeseada) {
    const fecha = new Date(`${form.fechaDeseada}T23:59:59`)
    const inicioHoy = new Date(hoy.getFullYear(), hoy.getMonth(), hoy.getDate())
    if (Number.isNaN(fecha.getTime()) || fecha < inicioHoy) {
      return 'La fecha deseada no puede ser anterior a hoy.'
    }
  }
  return null
}
