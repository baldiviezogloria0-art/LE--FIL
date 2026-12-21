<script setup>
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { clearSession, getSession, isStaff, logout } from '../services/auth'
import {
  actualizarDireccion,
  actualizarPerfil,
  crearDireccion,
  eliminarDireccion,
  listarCiudades,
  listarMisDirecciones,
  obtenerPerfil,
} from '../services/perfil'
import { cancelarMiReserva, listarMisReservas } from '../services/reservas'

const route = useRoute()
const router = useRouter()
const sesion = ref(getSession())
const tab = ref('datos')
const cargando = ref(true)
const error = ref('')
const aviso = ref('')
const tipoAviso = ref('success')

const perfil = ref(null)
const formPerfil = reactive({
  nombres: '',
  apellidos: '',
  telefono: '',
  documentoIdentidad: '',
  fechaNacimiento: '',
  observaciones: '',
})
const guardandoPerfil = ref(false)

const direcciones = ref([])
const ciudades = ref([])
const editandoDireccionId = ref(null)
const guardandoDireccion = ref(false)
const formDireccion = reactive({
  idCiudad: '',
  alias: '',
  zona: '',
  direccion: '',
  referencia: '',
  esPrincipal: false,
})

const reservas = ref([])
const reservaActiva = ref(null)
const cargandoReservas = ref(false)
const cancelandoId = ref(null)

const esPersonal = computed(() => isStaff(sesion.value))

function notificar(texto, tipo = 'success') {
  aviso.value = texto
  tipoAviso.value = tipo
}

function manejarNoAutorizado(e) {
  if (e?.status === 401) {
    clearSession()
    window.dispatchEvent(new Event('lefil-auth-change'))
    router.push({ name: 'inicio-sesion', query: { redirect: route.fullPath } })
    return true
  }
  return false
}

function aplicarTabDeRuta() {
  const q = route.query?.tab
  if (q === 'direcciones' || q === 'reservas' || q === 'datos') {
    tab.value = q
  }
  if (route.query?.aviso === 'acceso-restringido') {
    notificar('Esta sección es exclusiva para personal autorizado.', 'error')
  }
}

function sincronizarFormPerfil(data) {
  formPerfil.nombres = data?.nombres || ''
  formPerfil.apellidos = data?.apellidos || ''
  formPerfil.telefono = data?.telefono || ''
  formPerfil.documentoIdentidad = data?.documentoIdentidad || ''
  formPerfil.fechaNacimiento = data?.fechaNacimiento || ''
  formPerfil.observaciones = data?.observaciones || ''
}

function limpiarFormDireccion() {
  editandoDireccionId.value = null
  formDireccion.idCiudad = ciudades.value[0]?.idCiudad || ''
  formDireccion.alias = ''
  formDireccion.zona = ''
  formDireccion.direccion = ''
  formDireccion.referencia = ''
  formDireccion.esPrincipal = false
}

function editarDireccion(dir) {
  editandoDireccionId.value = dir.idDireccion
  formDireccion.idCiudad = dir.idCiudad
  formDireccion.alias = dir.alias || ''
  formDireccion.zona = dir.zona || ''
  formDireccion.direccion = dir.direccion || ''
  formDireccion.referencia = dir.referencia || ''
  formDireccion.esPrincipal = !!dir.esPrincipal
  aviso.value = ''
}

function nombreCiudad(idCiudad) {
  const c = ciudades.value.find((x) => Number(x.idCiudad) === Number(idCiudad))
  return c ? `${c.nombre} (${c.departamento})` : `Ciudad #${idCiudad}`
}

function formatoFecha(valor) {
  if (!valor) return '—'
  const fecha = new Date(valor)
  if (Number.isNaN(fecha.getTime())) return String(valor)
  return fecha.toLocaleString('es-BO', { dateStyle: 'medium', timeStyle: 'short' })
}

function formatoMoneda(valor) {
  return `Bs ${Number(valor || 0).toFixed(2)}`
}

async function cargarTodo() {
  if (!getSession()) {
    router.push({ name: 'inicio-sesion', query: { redirect: route.fullPath } })
    return
  }
  cargando.value = true
  error.value = ''
  try {
    const [perfilData, ciudadesData] = await Promise.all([
      obtenerPerfil(),
      listarCiudades().catch(() => []),
    ])
    perfil.value = perfilData
    ciudades.value = Array.isArray(ciudadesData) ? ciudadesData : []
    sincronizarFormPerfil(perfilData)
    if (!formDireccion.idCiudad && ciudades.value.length) {
      formDireccion.idCiudad = ciudades.value[0].idCiudad
    }
    const [dirsData, resData] = await Promise.all([
      listarMisDirecciones().catch(() => []),
      listarMisReservas().catch(() => []),
    ])
    direcciones.value = Array.isArray(dirsData) ? dirsData : []
    reservas.value = Array.isArray(resData) ? resData : []
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    error.value = e.message || 'No se pudo cargar el perfil.'
  } finally {
    cargando.value = false
  }
}

async function recargarReservas() {
  cargandoReservas.value = true
  try {
    const resData = await listarMisReservas()
    reservas.value = Array.isArray(resData) ? resData : []
    if (reservaActiva.value) {
      reservaActiva.value = reservas.value.find((r) => r.idReserva === reservaActiva.value.idReserva) || null
    }
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    notificar(e.message || 'No se pudieron actualizar las reservas.', 'error')
  } finally {
    cargandoReservas.value = false
  }
}

async function guardarPerfil() {
  if (!formPerfil.nombres.trim() || !formPerfil.apellidos.trim()) {
    notificar('Nombres y apellidos son obligatorios.', 'error')
    return
  }
  guardandoPerfil.value = true
  try {
    await actualizarPerfil({
      nombres: formPerfil.nombres.trim(),
      apellidos: formPerfil.apellidos.trim(),
      telefono: formPerfil.telefono.trim() || null,
      documentoIdentidad: formPerfil.documentoIdentidad.trim() || null,
      fechaNacimiento: formPerfil.fechaNacimiento || null,
      observaciones: formPerfil.observaciones.trim() || null,
    })
    perfil.value = await obtenerPerfil()
    sincronizarFormPerfil(perfil.value)
    notificar('Datos personales actualizados correctamente.')
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    notificar(e.message || 'No se pudo actualizar el perfil.', 'error')
  } finally {
    guardandoPerfil.value = false
  }
}

async function guardarDireccion() {
  if (!formDireccion.idCiudad || !formDireccion.direccion.trim()) {
    notificar('Selecciona una ciudad e ingresa la dirección.', 'error')
    return
  }
  guardandoDireccion.value = true
  const payload = {
    idCiudad: Number(formDireccion.idCiudad),
    alias: formDireccion.alias.trim() || null,
    zona: formDireccion.zona.trim() || null,
    direccion: formDireccion.direccion.trim(),
    referencia: formDireccion.referencia.trim() || null,
    esPrincipal: !!formDireccion.esPrincipal,
  }
  try {
    if (editandoDireccionId.value) {
      await actualizarDireccion(editandoDireccionId.value, payload)
      notificar('Dirección actualizada correctamente.')
    } else {
      await crearDireccion(payload)
      notificar('Dirección registrada correctamente.')
    }
    direcciones.value = await listarMisDirecciones()
    limpiarFormDireccion()
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    notificar(e.message || 'No se pudo guardar la dirección.', 'error')
  } finally {
    guardandoDireccion.value = false
  }
}

async function borrarDireccion(dir) {
  if (!window.confirm(`¿Eliminar la dirección "${dir.alias || dir.direccion}"?`)) return
  try {
    await eliminarDireccion(dir.idDireccion)
    direcciones.value = await listarMisDirecciones()
    if (editandoDireccionId.value === dir.idDireccion) limpiarFormDireccion()
    notificar('Dirección eliminada correctamente.')
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    notificar(e.message || 'No se pudo eliminar la dirección.', 'error')
  }
}

async function cancelarReserva(reserva) {
  if (!window.confirm(`¿Cancelar la reserva #${reserva.idReserva}? Las unidades apartadas volverán a estar disponibles.`)) return
  cancelandoId.value = reserva.idReserva
  try {
    await cancelarMiReserva(reserva.idReserva)
    await recargarReservas()
    notificar(`Reserva #${reserva.idReserva} cancelada correctamente.`)
  } catch (e) {
    if (manejarNoAutorizado(e)) return
    notificar(e.message || 'No se pudo cancelar la reserva.', 'error')
  } finally {
    cancelandoId.value = null
  }
}

function puedeCancelar(estado) {
  return estado === 'PENDIENTE' || estado === 'CONFIRMADA'
}

async function salir() {
  await logout()
  window.dispatchEvent(new Event('lefil-auth-change'))
  router.push({ name: 'inicio' })
}

watch(() => route.query, aplicarTabDeRuta)
onMounted(() => {
  aplicarTabDeRuta()
  cargarTodo()
})
</script>

<template>
  <section class="profile-page">
    <p class="eyebrow">LE-FIL</p>
    <h1>Mi perfil</h1>

    <p v-if="cargando" class="state-msg">Cargando perfil…</p>
    <p v-else-if="error" class="state-msg state-error" role="alert">{{ error }}</p>

    <div v-else class="profile-layout">
      <aside class="profile-menu">
        <p class="menu-name">{{ perfil?.nombres }} {{ perfil?.apellidos }}</p>
        <p class="menu-mail">{{ perfil?.correo }}</p>
        <p class="menu-role">Rol: {{ sesion?.rol || 'CLIENTE' }}</p>
        <nav class="menu-links" aria-label="Menú de perfil">
          <button type="button" :class="{ active: tab === 'datos' }" @click="tab = 'datos'; aviso = ''">Mis datos</button>
          <button type="button" :class="{ active: tab === 'direcciones' }" @click="tab = 'direcciones'; aviso = ''">Mis direcciones ({{ direcciones.length }})</button>
          <button type="button" :class="{ active: tab === 'reservas' }" @click="tab = 'reservas'; aviso = ''; recargarReservas()">Mis reservas ({{ reservas.length }})</button>
          <RouterLink :to="{ name: 'carrito' }">Mi carrito</RouterLink>
          <RouterLink :to="{ name: 'catalogo' }">Ir al catálogo</RouterLink>
          <RouterLink v-if="esPersonal" class="admin-link" :to="{ name: 'admin' }">Panel administrativo</RouterLink>
          <button type="button" class="logout-btn" @click="salir">Cerrar sesión</button>
        </nav>
      </aside>

      <div class="profile-card">
        <p v-if="aviso" class="notice" :class="`notice-${tipoAviso}`" role="status">{{ aviso }}</p>

        <div v-if="tab === 'datos'">
          <h2>Datos personales</h2>
          <form class="form-grid" @submit.prevent="guardarPerfil">
            <label>Nombres
              <input v-model.trim="formPerfil.nombres" maxlength="100" required>
            </label>
            <label>Apellidos
              <input v-model.trim="formPerfil.apellidos" maxlength="100" required>
            </label>
            <label>Correo (solo lectura)
              <input :value="perfil?.correo" disabled>
            </label>
            <label>Teléfono
              <input v-model.trim="formPerfil.telefono" maxlength="30" type="tel">
            </label>
            <label>Documento de identidad
              <input v-model.trim="formPerfil.documentoIdentidad" maxlength="30">
            </label>
            <label>Fecha de nacimiento
              <input v-model="formPerfil.fechaNacimiento" type="date">
            </label>
            <label class="full">Observaciones
              <textarea v-model.trim="formPerfil.observaciones" rows="2" maxlength="500"></textarea>
            </label>
            <div class="full form-actions">
              <button type="submit" class="btn-primary" :disabled="guardandoPerfil">
                {{ guardandoPerfil ? 'Guardando…' : 'Guardar cambios' }}
              </button>
            </div>
          </form>
        </div>

        <div v-else-if="tab === 'direcciones'">
          <h2>Mis direcciones</h2>
          <p v-if="!direcciones.length" class="muted">Todavía no registraste direcciones de entrega.</p>
          <div v-else class="address-list">
            <article v-for="dir in direcciones" :key="dir.idDireccion" class="address-card">
              <div>
                <p class="address-title">
                  <strong>{{ dir.alias || 'Dirección' }}</strong>
                  <span v-if="dir.esPrincipal" class="pill">Principal</span>
                </p>
                <p>{{ dir.direccion }}</p>
                <p class="muted">{{ nombreCiudad(dir.idCiudad) }}<span v-if="dir.zona"> · Zona {{ dir.zona }}</span></p>
                <p v-if="dir.referencia" class="muted">Ref: {{ dir.referencia }}</p>
              </div>
              <div class="card-actions">
                <button type="button" class="btn-link" @click="editarDireccion(dir)">Editar</button>
                <button type="button" class="btn-link danger" @click="borrarDireccion(dir)">Eliminar</button>
              </div>
            </article>
          </div>

          <form class="form-grid subform" @submit.prevent="guardarDireccion">
            <h3 class="full">{{ editandoDireccionId ? 'Editar dirección' : 'Agregar nueva dirección' }}</h3>
            <label>Ciudad
              <select v-model="formDireccion.idCiudad" required>
                <option value="" disabled>Selecciona una ciudad</option>
                <option v-for="c in ciudades" :key="c.idCiudad" :value="c.idCiudad">{{ c.nombre }} ({{ c.departamento }})</option>
              </select>
            </label>
            <label>Alias
              <input v-model.trim="formDireccion.alias" maxlength="50" placeholder="Casa, Oficina…">
            </label>
            <label>Zona / Barrio
              <input v-model.trim="formDireccion.zona" maxlength="100">
            </label>
            <label>Dirección completa
              <input v-model.trim="formDireccion.direccion" maxlength="255" required>
            </label>
            <label class="full">Referencia
              <input v-model.trim="formDireccion.referencia" maxlength="255" placeholder="Color de fachada, punto cercano…">
            </label>
            <label class="full checkbox-row">
              <input v-model="formDireccion.esPrincipal" type="checkbox">
              Marcar como dirección principal
            </label>
            <div class="full form-actions">
              <button type="submit" class="btn-primary" :disabled="guardandoDireccion">
                {{ guardandoDireccion ? 'Guardando…' : (editandoDireccionId ? 'Actualizar dirección' : 'Registrar dirección') }}
              </button>
              <button v-if="editandoDireccionId" type="button" class="btn-secondary" @click="limpiarFormDireccion">Cancelar edición</button>
            </div>
          </form>
        </div>

        <div v-else-if="tab === 'reservas'">
          <div class="section-head">
            <h2>Mis reservas</h2>
            <button type="button" class="btn-secondary small-btn" @click="recargarReservas" :disabled="cargandoReservas">
              {{ cargandoReservas ? 'Actualizando…' : 'Actualizar' }}
            </button>
          </div>
          <p v-if="!reservas.length" class="muted">Aún no tienes reservas registradas. Puedes reservar prendas desde el <RouterLink :to="{ name: 'catalogo' }">catálogo</RouterLink> o tu <RouterLink :to="{ name: 'carrito' }">carrito</RouterLink>.</p>
          <div v-else class="reservas-list">
            <article v-for="r in reservas" :key="r.idReserva" class="reserva-card">
              <div class="reserva-top">
                <div>
                  <strong>Reserva #{{ r.idReserva }}</strong>
                  <p class="muted">Creada: {{ formatoFecha(r.fechaReserva) }} · Vence: {{ formatoFecha(r.fechaVencimiento) }}</p>
                </div>
                <span class="status-badge" :class="`status-${r.estado}`">{{ r.estado }}</span>
              </div>
              <div class="reserva-meta">
                <span>{{ r.totalUnidades }} unidad(es)</span>
                <strong>{{ formatoMoneda(r.total) }}</strong>
              </div>
              <div class="card-actions">
                <button type="button" class="btn-link" @click="reservaActiva = reservaActiva?.idReserva === r.idReserva ? null : r">
                  {{ reservaActiva?.idReserva === r.idReserva ? 'Ocultar detalle' : 'Ver detalle' }}
                </button>
                <button v-if="puedeCancelar(r.estado)" type="button" class="btn-link danger" :disabled="cancelandoId === r.idReserva" @click="cancelarReserva(r)">
                  {{ cancelandoId === r.idReserva ? 'Cancelando…' : 'Cancelar reserva' }}
                </button>
              </div>
              <div v-if="reservaActiva?.idReserva === r.idReserva" class="reserva-detail">
                <p v-if="r.observaciones" class="muted">Observaciones: {{ r.observaciones }}</p>
                <table class="mini-table">
                  <thead>
                    <tr><th>Prenda</th><th>SKU</th><th>Talla</th><th>Color</th><th>Cant.</th><th>Precio</th><th>Subtotal</th></tr>
                  </thead>
                  <tbody>
                    <tr v-for="d in r.detalles" :key="d.idDetalleReserva">
                      <td>{{ d.producto }}</td>
                      <td>{{ d.sku }}</td>
                      <td>{{ d.talla }}</td>
                      <td>{{ d.color }}</td>
                      <td>{{ d.cantidad }}</td>
                      <td>{{ formatoMoneda(d.precioUnitario) }}</td>
                      <td>{{ formatoMoneda(d.subtotal) }}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </article>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
.profile-page{max-width:1160px;margin:0 auto;padding:20px 0}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0 0 24px;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(38px,6vw,56px);font-weight:500}
.profile-layout{display:grid;grid-template-columns:280px 1fr;gap:28px;align-items:start}
.profile-menu{padding:24px;border:1px solid #C0C9B7;background:#fff}
.menu-name{margin:0;font-weight:700;color:#252525}
.menu-mail{margin:6px 0 4px;color:#62675d;font-size:13px;word-break:break-word}
.menu-role{margin:0 0 18px;font-size:11px;font-weight:700;letter-spacing:1px;color:#263B30;text-transform:uppercase}
.menu-links{display:grid;gap:6px}
.menu-links a,.menu-links button{min-height:44px;display:flex;align-items:center;padding:0 10px;font-size:14px;text-decoration:none;color:#252525;border:0;background:transparent;text-align:left;width:100%}
.menu-links a:hover,.menu-links button:hover{background:#F5F1E8;color:#263B30}
.menu-links .active{background:#F5F1E8;color:#263B30;font-weight:700}
.admin-link{border:1px solid #C0C9B7 !important;font-weight:700}
.logout-btn{color:#7a2e2e !important}
.profile-card{padding:28px;border:1px solid #C0C9B7;background:#fff}
.profile-card h2{margin:0 0 18px;font-family:"Cormorant Garamond",Georgia,serif;font-size:32px;font-weight:500}
.profile-card h3{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:24px;font-weight:500}
.notice{margin:0 0 16px;padding:10px 12px;font-size:13px;border:1px solid #9fb499;background:#edf3ec;color:#263B30}
.notice-error{border-color:#e7c9c5;background:#f8ecea;color:#7a2e2e}
.form-grid{display:grid;grid-template-columns:1fr 1fr;gap:14px}
.subform{margin-top:24px;padding-top:20px;border-top:1px solid #E8E2D8}
.full{grid-column:1/-1}
label{display:grid;gap:6px;font-size:12px;font-weight:700;color:#252525}
input,select,textarea{min-height:44px;padding:8px 12px;border:1px solid #C0C9B7;background:#F5F1E8;font:inherit;font-size:14px;font-weight:400;color:#252525}
input:disabled{opacity:.65}
.checkbox-row{display:flex;align-items:center;gap:8px;font-weight:500}
.checkbox-row input{min-height:auto;width:18px;height:18px}
.form-actions{display:flex;flex-wrap:wrap;gap:10px}
.btn-primary{min-height:44px;padding:0 20px;border:0;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700}
.btn-primary:disabled{opacity:.6;cursor:not-allowed}
.btn-secondary{min-height:44px;padding:0 18px;border:1px solid #263B30;background:transparent;color:#263B30;font-size:13px;font-weight:700}
.small-btn{min-height:38px;padding:0 14px}
.btn-link{border:0;background:transparent;color:#263B30;text-decoration:underline;text-underline-offset:3px;font-size:13px;padding:4px 0}
.btn-link.danger{color:#7a2e2e}
.address-list,.reservas-list{display:grid;gap:12px}
.address-card,.reserva-card{padding:14px;border:1px solid #C0C9B7;background:#fcfbf8}
.address-card{display:flex;justify-content:space-between;gap:14px;align-items:flex-start}
.address-card p{margin:3px 0;font-size:14px}
.address-title{display:flex;align-items:center;gap:8px}
.pill{padding:2px 8px;background:#263B30;color:#F5F1E8;font-size:10px;text-transform:uppercase;letter-spacing:.5px}
.card-actions{display:flex;gap:14px;flex-wrap:wrap;margin-top:8px}
.section-head,.reserva-top,.reserva-meta{display:flex;justify-content:space-between;align-items:center;gap:12px;flex-wrap:wrap}
.reserva-meta{margin-top:8px;font-size:14px}
.status-badge{padding:4px 10px;font-size:11px;font-weight:700;letter-spacing:.5px;border:1px solid #C0C9B7;background:#F5F1E8;color:#263B30}
.status-CANCELADA,.status-VENCIDA{border-color:#e7c9c5;background:#f8ecea;color:#7a2e2e}
.status-CONVERTIDA_VENTA,.status-CONFIRMADA{border-color:#9fb499;background:#edf3ec;color:#263B30}
.reserva-detail{margin-top:12px;padding-top:12px;border-top:1px solid #E8E2D8;overflow-x:auto}
.mini-table{width:100%;border-collapse:collapse;font-size:12px}
.mini-table th,.mini-table td{padding:6px 8px;border-bottom:1px solid #E8E2D8;text-align:left;white-space:nowrap}
.muted{color:#62675d;font-size:13px}
.state-msg{padding:30px 16px;color:#52594c}
.state-error{color:#7a2e2e;background:#f8ecea;border:1px solid #e7c9c5}
@media(max-width:860px){.profile-layout{grid-template-columns:1fr}.form-grid{grid-template-columns:1fr}.address-card{flex-direction:column}}
</style>
