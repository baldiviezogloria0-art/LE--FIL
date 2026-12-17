<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { apiFetch } from '../services/api'
import { clearSession, getSession, logout } from '../services/auth'

const router = useRouter()
const sesion = ref(getSession())
const perfil = ref(null)
const error = ref('')
const cargando = ref(true)

async function cargar() {
  if (!getSession()) {
    router.push({ name: 'inicio-sesion' })
    return
  }
  cargando.value = true
  error.value = ''
  try {
    perfil.value = await apiFetch('/api/clientes/mi-perfil')
  } catch (e) {
    if (e.status === 401) {
      clearSession()
      window.dispatchEvent(new Event('lefil-auth-change'))
      router.push({ name: 'inicio-sesion' })
      return
    }
    error.value = e.message || 'No se pudo cargar el perfil.'
  } finally {
    cargando.value = false
  }
}

async function salir() {
  await logout()
  window.dispatchEvent(new Event('lefil-auth-change'))
  router.push({ name: 'inicio' })
}

onMounted(cargar)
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
        <nav class="menu-links" aria-label="Menú de perfil">
          <span class="active">Mis datos</span>
          <RouterLink :to="{ name: 'carrito' }">Mi carrito</RouterLink>
          <RouterLink :to="{ name: 'catalogo' }">Ir al catálogo</RouterLink>
          <button type="button" class="logout-btn" @click="salir">Cerrar sesión</button>
        </nav>
      </aside>

      <div class="profile-card">
        <h2>Datos personales</h2>
        <dl class="data-list">
          <div><dt>Nombre</dt><dd>{{ perfil?.nombres }} {{ perfil?.apellidos }}</dd></div>
          <div><dt>Correo</dt><dd>{{ perfil?.correo }}</dd></div>
          <div><dt>Teléfono</dt><dd>{{ perfil?.telefono || 'No registrado' }}</dd></div>
          <div><dt>Documento</dt><dd>{{ perfil?.documentoIdentidad || 'No registrado' }}</dd></div>
        </dl>
        <p class="note">Para actualizar datos adicionales (direcciones, favoritos, historial), usa los módulos disponibles según tu rol.</p>
      </div>
    </div>
  </section>
</template>

<style scoped>
.profile-page{max-width:1100px;margin:0 auto;padding:20px 0}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0 0 24px;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(38px,6vw,56px);font-weight:500}
.profile-layout{display:grid;grid-template-columns:280px 1fr;gap:28px;align-items:start}
.profile-menu{padding:24px;border:1px solid #C0C9B7;background:#fff}
.menu-name{margin:0;font-weight:700;color:#252525}
.menu-mail{margin:6px 0 18px;color:#62675d;font-size:13px;word-break:break-word}
.menu-links{display:grid;gap:6px}
.menu-links a,.menu-links span,.logout-btn{min-height:44px;display:flex;align-items:center;padding:0 10px;font-size:14px;text-decoration:none;color:#252525;border:0;background:transparent;text-align:left}
.menu-links a:hover,.logout-btn:hover{background:#F5F1E8;color:#263B30}
.menu-links .active{background:#F5F1E8;color:#263B30;font-weight:700}
.logout-btn{color:#7a2e2e;cursor:pointer}
.profile-card{padding:28px;border:1px solid #C0C9B7;background:#fff}
.profile-card h2{margin:0 0 18px;font-family:"Cormorant Garamond",Georgia,serif;font-size:32px;font-weight:500}
.data-list{display:grid;gap:0;margin:0}
.data-list div{display:grid;grid-template-columns:160px 1fr;gap:16px;padding:12px 0;border-bottom:1px solid #E8E2D8}
dt{font-size:12px;font-weight:800;color:#78866B;text-transform:uppercase;letter-spacing:.5px}
dd{margin:0;color:#252525;font-size:14px}
.note{margin:20px 0 0;color:#62675d;font-size:13px;line-height:1.7}
.state-msg{padding:30px 16px;color:#52594c}
.state-error{color:#7a2e2e;background:#f8ecea;border:1px solid #e7c9c5}
@media(max-width:800px){.profile-layout{grid-template-columns:1fr}.data-list div{grid-template-columns:1fr;gap:4px}}
</style>
