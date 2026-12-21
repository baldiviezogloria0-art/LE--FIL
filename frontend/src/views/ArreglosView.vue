<script setup>
import { computed, reactive, ref } from 'vue'
import {
  construirUrlWhatsApp,
  obtenerNumeroWhatsApp,
  validarSolicitudArreglo,
} from '../services/serviciosTaller'

const whatsappConfigurado = computed(() => !!obtenerNumeroWhatsApp())

const servicios = [
  { nombre: 'Ajuste de cintura', desc: 'Ajustamos la cintura para un mejor calce.' },
  { nombre: 'Ajuste de mangas', desc: 'Acortamos o ajustamos mangas según tu medida.' },
  { nombre: 'Reducción de talla', desc: 'Adaptamos la prenda a una talla más cómoda.' },
  { nombre: 'Ajuste de largo', desc: 'Ajustamos el largo de pantalones, faldas o vestidos.' },
  { nombre: 'Arreglo de bastillas', desc: 'Rehacemos bastillas con acabado prolijo.' },
  { nombre: 'Cambio de cierres', desc: 'Reemplazo de cierres dañados o defectuosos.' },
  { nombre: 'Cambio de botones', desc: 'Cambio o reposición de botones.' },
  { nombre: 'Reparación de costuras', desc: 'Reforzamos o reparamos costuras abiertas.' },
  { nombre: 'Otros arreglos', desc: 'Cuéntanos qué necesita tu prenda.' },
]

const form = reactive({
  nombre: '', contacto: '', tipoPrenda: '', tipoArreglo: '', cantidad: 1,
  descripcion: '', medidas: '', fechaDeseada: '', observaciones: ''
})
const imagenNombre = ref('')
const enviado = ref(false)
const error = ref('')
const formRef = ref(null)

function seleccionarServicio(nombre) {
  form.tipoArreglo = nombre
  formRef.value?.scrollIntoView({ behavior: 'smooth', block: 'start' })
}

const resumen = computed(() => [
  'SOLICITUD DE ARREGLO - LE-FIL (CONSULTA INFORMATIVA)',
  '----------------------------------------------------',
  `Cliente: ${form.nombre}`,
  `Contacto: ${form.contacto}`,
  `Tipo de prenda: ${form.tipoPrenda || 'No especificado'}`,
  `Tipo de arreglo: ${form.tipoArreglo}`,
  `Cantidad: ${form.cantidad}`,
  `Descripción del problema: ${form.descripcion || 'Sin descripción'}`,
  `Medidas necesarias: ${form.medidas || 'No especificadas'}`,
  `Fecha deseada: ${form.fechaDeseada || 'A coordinar'}`,
  `Referencia de imagen: ${imagenNombre.value || 'No adjunta'}`,
  `Observaciones: ${form.observaciones || 'Ninguna'}`,
  '',
  'Importante: Esta solicitud es únicamente una consulta demostrativa y NO se registra en la base de datos. Cotizaciones, precios y plazos deben confirmarse directamente con el taller LE-FIL.'
].join('\n'))

const whatsappUrl = computed(() => enviado.value ? construirUrlWhatsApp(resumen.value) : null)

function onFile(e) {
  imagenNombre.value = e.target.files?.[0]?.name || ''
}

function validar() {
  const msg = validarSolicitudArreglo(form)
  error.value = msg || ''
  return !msg
}

function preparar() {
  enviado.value = validar()
}

function descargar() {
  if (!validar()) return
  enviado.value = true
  const a = document.createElement('a')
  a.href = URL.createObjectURL(new Blob([resumen.value], { type: 'text/plain;charset=utf-8' }))
  a.download = 'consulta-arreglo-lefil.txt'
  a.click()
  URL.revokeObjectURL(a.href)
}

async function copiar() {
  if (!validar()) return
  enviado.value = true
  try {
    await navigator.clipboard?.writeText(resumen.value)
  } catch {
    // El resumen queda visible en pantalla para copia manual.
  }
}
</script>

<template>
  <section class="service-page">
    <div class="hero">
      <p class="eyebrow">LE-FIL · ARREGLOS (INFORMATIVO)</p>
      <h1>Arreglos con cuidado</h1>
      <p class="lead">Ajustamos, reparamos y damos nueva vida a tus prendas. Elige el tipo de arreglo y prepara una consulta demostrativa para coordinar con el taller.</p>
      <p class="scope-banner" role="note">
        <strong>Alcance informativo y demostrativo:</strong> esta pantalla no registra órdenes en la base de datos. Las cotizaciones, precios y plazos deberán confirmarse directamente con el taller.
      </p>
      <button type="button" class="btn-primary hero-btn" @click="formRef?.scrollIntoView({behavior:'smooth'})">Preparar consulta de arreglo</button>
    </div>

    <div class="services-grid">
      <article v-for="s in servicios" :key="s.nombre" class="service-card">
        <h3>{{ s.nombre }}</h3>
        <p>{{ s.desc }}</p>
        <button type="button" class="link-btn" @click="seleccionarServicio(s.nombre)">Seleccionar arreglo</button>
      </article>
    </div>

    <div class="layout" ref="formRef" id="form-arreglo">
      <form class="form-card" @submit.prevent="preparar" novalidate>
        <h2>Formulario de cotización referencial</h2>
        <div class="grid">
          <label>Nombre del cliente * <input v-model.trim="form.nombre" required placeholder="Nombre y apellido"></label>
          <label>Número de contacto * <input v-model.trim="form.contacto" required type="tel" placeholder="Ej: 70000000"></label>
          <label>Tipo de prenda <input v-model.trim="form.tipoPrenda" placeholder="Ej: pantalón, camisa"></label>
          <label>Tipo de arreglo *
            <select v-model="form.tipoArreglo" required>
              <option value="" disabled>Selecciona un servicio</option>
              <option v-for="s in servicios" :key="s.nombre" :value="s.nombre">{{ s.nombre }}</option>
            </select>
          </label>
          <label>Cantidad <input v-model.number="form.cantidad" type="number" min="1" step="1"></label>
          <label>Fecha de entrega deseada <input v-model="form.fechaDeseada" type="date"></label>
          <label class="full">Descripción del problema * <textarea v-model.trim="form.descripcion" rows="3" required placeholder="Describe el ajuste o reparación que necesitas (mínimo 10 caracteres)"></textarea></label>
          <label class="full">Medidas necesarias <textarea v-model.trim="form.medidas" rows="2" placeholder="Indica medidas o referencias"></textarea></label>
          <label>Fotografía de referencia (opcional) <input type="file" accept="image/*" @change="onFile"></label>
          <label>Observaciones <input v-model.trim="form.observaciones"></label>
        </div>
        <p v-if="error" class="msg error" role="alert">{{ error }}</p>
        <div class="actions">
          <button type="submit" class="btn-primary">Preparar consulta</button>
          <button type="button" class="btn-secondary" @click="descargar">Descargar resumen</button>
          <button type="button" class="btn-secondary" @click="copiar">Copiar texto</button>
          <a v-if="whatsappUrl" class="btn-secondary" :href="whatsappUrl" target="_blank" rel="noopener noreferrer">Enviar por WhatsApp</a>
          <button v-else type="button" class="btn-secondary" disabled title="Configura VITE_WHATSAPP_NUMBER para habilitar el envío.">WhatsApp no configurado</button>
        </div>
        <p v-if="!whatsappConfigurado" class="hint">El envío directo por WhatsApp está deshabilitado hasta configurar la variable <code>VITE_WHATSAPP_NUMBER</code> con el número oficial del taller.</p>
      </form>

      <aside class="preview" aria-live="polite">
        <h2>Resumen de la consulta</h2>
        <p v-if="!enviado" class="muted">Completa el formulario y presiona “Preparar consulta” para revisar el mensaje antes de enviarlo o descargarlo.</p>
        <template v-else>
          <pre class="summary">{{ resumen }}</pre>
          <p class="hint">No se realizó ningún registro automático en PostgreSQL. Confirma los detalles con el taller LE-FIL.</p>
        </template>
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
.scope-banner{margin:16px 0 0;padding:12px 14px;border:1px solid #C0C9B7;background:#fff;color:#42483d;font-size:13px;line-height:1.6}
.hero-btn{margin-top:18px}
.services-grid{display:grid;grid-template-columns:repeat(3,1fr);gap:14px;margin:24px 0}
.service-card{padding:20px;border:1px solid #C0C9B7;background:#fff}
.service-card h3{margin:0 0 8px;font-family:"Cormorant Garamond",Georgia,serif;font-size:24px;font-weight:500}
.service-card p{margin:0 0 12px;color:#62675d;font-size:13px;line-height:1.6}
.link-btn{padding:0;border:0;background:none;color:#263B30;font-weight:700;text-decoration:underline;text-underline-offset:4px;cursor:pointer;min-height:44px}
.layout{display:grid;grid-template-columns:1.2fr .8fr;gap:24px;align-items:start}
.form-card,.preview{padding:24px;border:1px solid #C0C9B7;background:#fff}
h2{margin:0 0 16px;font-family:"Cormorant Garamond",Georgia,serif;font-size:32px;font-weight:500}
.grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}
label{display:grid;gap:6px;font-size:13px;font-weight:600}
.full{grid-column:1/-1}
input,select,textarea{min-height:46px;padding:10px 12px;border:1px solid #C0C9B7;background:#F5F1E8;font:inherit;font-weight:400}
textarea{min-height:auto}
.actions{display:flex;flex-wrap:wrap;gap:10px;margin-top:18px;align-items:center}
.btn-primary{min-height:48px;padding:0 20px;border:0;background:#263B30;color:#F5F1E8;font-weight:700;cursor:pointer;display:inline-flex;align-items:center}
.btn-secondary{min-height:48px;padding:0 18px;border:1px solid #263B30;background:transparent;color:#263B30;font-weight:700;text-decoration:none;display:inline-flex;align-items:center;cursor:pointer}
.btn-secondary:disabled{opacity:.5;cursor:not-allowed}
.msg.error{margin:12px 0 0;padding:10px 12px;background:#f8ecea;border:1px solid #e7c9c5;color:#7a2e2e;font-size:13px}
.hint,.muted{color:#62675d;font-size:13px;line-height:1.6;margin:12px 0 0}
.summary{white-space:pre-wrap;font-size:12px;line-height:1.7;color:#252525;background:#F5F1E8;padding:14px;border:1px solid #E8E2D8;margin:0}
@media(max-width:900px){.layout{grid-template-columns:1fr}.services-grid{grid-template-columns:1fr 1fr}}
@media(max-width:600px){.grid,.services-grid{grid-template-columns:1fr}}
</style>
