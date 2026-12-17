<script setup>
import { computed, reactive, ref } from 'vue'

const WHATSAPP = '' // Configurar número oficial (ej: '59170000000') para habilitar WhatsApp.

const form = reactive({
  nombre: '', contacto: '', tipoPrenda: 'Conjunto', publico: 'Femenino', talla: '',
  medidas: '', tela: '', color: '', cantidad: 1, descripcion: '', fechaDeseada: '', observaciones: ''
})
const imagenNombre = ref('')
const enviado = ref(false)
const error = ref('')

const resumen = computed(() => {
  return [
    'SOLICITUD DE CONFECCIÓN - LE-FIL',
    '--------------------------------',
    `Cliente: ${form.nombre}`,
    `Contacto: ${form.contacto}`,
    `Tipo de prenda: ${form.tipoPrenda}`,
    `Público: ${form.publico}`,
    `Talla: ${form.talla || 'A definir'}`,
    `Medidas: ${form.medidas || 'No especificadas'}`,
    `Tela: ${form.tela || 'A definir'}`,
    `Color: ${form.color || 'A definir'}`,
    `Cantidad: ${form.cantidad}`,
    `Fecha deseada: ${form.fechaDeseada || 'A coordinar'}`,
    `Descripción: ${form.descripcion || 'Sin descripción'}`,
    `Referencia de imagen: ${imagenNombre.value || 'No adjunta'}`,
    `Observaciones: ${form.observaciones || 'Ninguna'}`,
    '',
    'Nota: Esta solicitud es una cotización/preparación. El precio y plazo se confirman con el taller. No se registra automáticamente en la base de datos.'
  ].join('\n')
})

function onFile(e) {
  const f = e.target.files?.[0]
  imagenNombre.value = f ? f.name : ''
}

function validar() {
  if (!form.nombre.trim() || !form.contacto.trim() || !form.descripcion.trim()) {
    error.value = 'Completa nombre, contacto y descripción de la prenda.'
    return false
  }
  error.value = ''
  return true
}

function preparar() {
  enviado.value = validar()
}

function descargar() {
  if (!validar()) return
  const blob = new Blob([resumen.value], { type: 'text/plain;charset=utf-8' })
  const a = document.createElement('a')
  a.href = URL.createObjectURL(blob)
  a.download = 'solicitud-confeccion-lefil.txt'
  a.click()
  URL.revokeObjectURL(a.href)
}

function whatsappUrl() {
  if (!WHATSAPP) return null
  return `https://wa.me/${WHATSAPP}?text=${encodeURIComponent(resumen.value)}`
}
</script>

<template>
  <section class="service-page">
    <div class="hero">
      <p class="eyebrow">LE-FIL · CONFECCIÓN</p>
      <h1>Confección a tu medida</h1>
      <p class="lead">Fabricamos prendas según tus preferencias, medidas y necesidades. Describe tu idea y prepara una solicitud para coordinarla con el taller.</p>
    </div>

    <div class="steps">
      <div class="step"><span>1</span><p>Describe la prenda y el diseño.</p></div>
      <div class="step"><span>2</span><p>Elige tela, color, talla y medidas.</p></div>
      <div class="step"><span>3</span><p>Descarga o envía la solicitud.</p></div>
      <div class="step"><span>4</span><p>El taller confirma precio y plazo.</p></div>
    </div>

    <div class="layout">
      <form class="form-card" @submit.prevent="preparar">
        <h2>Solicitud de confección</h2>
        <div class="grid">
          <label>Nombre del cliente <input v-model.trim="form.nombre" required></label>
          <label>Número de contacto <input v-model.trim="form.contacto" required placeholder="Ej: 70000000"></label>
          <label>Tipo de prenda
            <select v-model="form.tipoPrenda">
              <option>Conjunto</option><option>Pijama</option><option>Prenda personalizada</option><option>Confección a medida</option>
            </select>
          </label>
          <label>Público
            <select v-model="form.publico"><option>Femenino</option><option>Masculino</option><option>Unisex</option></select>
          </label>
          <label>Talla <input v-model.trim="form.talla" placeholder="S, M, L o medida"></label>
          <label>Cantidad <input v-model.number="form.cantidad" type="number" min="1"></label>
          <label>Tipo de tela <input v-model.trim="form.tela" placeholder="Ej: algodón, lino"></label>
          <label>Color <input v-model.trim="form.color" placeholder="Ej: oliva, crema"></label>
          <label class="full">Medidas personalizadas <textarea v-model.trim="form.medidas" rows="2" placeholder="Busto, cintura, largo, etc."></textarea></label>
          <label class="full">Descripción del diseño <textarea v-model.trim="form.descripcion" rows="3" required placeholder="Describe la prenda que deseas"></textarea></label>
          <label>Imagen de referencia (opcional) <input type="file" accept="image/*" @change="onFile"></label>
          <label>Fecha de entrega deseada <input v-model="form.fechaDeseada" type="date"></label>
          <label class="full">Observaciones adicionales <textarea v-model.trim="form.observaciones" rows="2"></textarea></label>
        </div>
        <p v-if="error" class="msg error" role="alert">{{ error }}</p>
        <div class="actions">
          <button type="submit" class="btn-primary">Preparar solicitud</button>
          <button type="button" class="btn-secondary" @click="descargar">Descargar solicitud</button>
          <a v-if="whatsappUrl()" class="btn-secondary" :href="whatsappUrl()" target="_blank" rel="noopener">Consultar por WhatsApp</a>
          <span v-else class="hint">WhatsApp disponible cuando se configure el número oficial.</span>
        </div>
      </form>

      <aside class="preview" aria-live="polite">
        <h2>Vista previa</h2>
        <p v-if="!enviado" class="muted">Completa el formulario y presiona “Preparar solicitud” para ver el resumen.</p>
        <pre v-else class="summary">{{ resumen }}</pre>
      </aside>
    </div>
  </section>
</template>

<style scoped>
.service-page{max-width:1200px;margin:0 auto;padding:10px 0 30px}
.hero{padding:28px 0 18px;border-bottom:1px solid #C0C9B7}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(40px,6vw,64px);font-weight:500}
.lead{max-width:60ch;margin:14px 0 0;color:#52594c;line-height:1.75}
.steps{display:grid;grid-template-columns:repeat(4,1fr);gap:14px;margin:22px 0}
.step{padding:16px;border:1px solid #C0C9B7;background:#fff}
.step span{display:inline-grid;place-items:center;width:28px;height:28px;background:#263B30;color:#F5F1E8;font-size:12px;font-weight:700;margin-bottom:8px}
.step p{margin:0;font-size:13px;color:#52594c;line-height:1.6}
.layout{display:grid;grid-template-columns:1.2fr .8fr;gap:24px;align-items:start}
.form-card,.preview{padding:24px;border:1px solid #C0C9B7;background:#fff}
h2{margin:0 0 16px;font-family:"Cormorant Garamond",Georgia,serif;font-size:32px;font-weight:500}
.grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}
label{display:grid;gap:6px;font-size:13px;font-weight:600}
.full{grid-column:1/-1}
input,select,textarea{min-height:46px;padding:10px 12px;border:1px solid #C0C9B7;background:#F5F1E8;font:inherit;font-weight:400}
textarea{min-height:auto}
.actions{display:flex;flex-wrap:wrap;gap:10px;margin-top:18px;align-items:center}
.btn-primary{min-height:48px;padding:0 20px;border:0;background:#263B30;color:#F5F1E8;font-weight:700;cursor:pointer}
.btn-secondary{min-height:48px;padding:0 20px;border:1px solid #263B30;background:transparent;color:#263B30;font-weight:700;text-decoration:none;display:inline-flex;align-items:center;cursor:pointer}
.msg.error{margin:12px 0 0;color:#7a2e2e;font-size:13px}
.hint,.muted{color:#62675d;font-size:13px;line-height:1.6}
.summary{white-space:pre-wrap;font-size:12px;line-height:1.7;color:#252525;background:#F5F1E8;padding:14px;border:1px solid #E8E2D8;margin:0}
@media(max-width:900px){.layout{grid-template-columns:1fr}.steps{grid-template-columns:1fr 1fr}}
@media(max-width:600px){.grid,.steps{grid-template-columns:1fr}}
</style>
