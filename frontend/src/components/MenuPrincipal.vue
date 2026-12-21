<script setup>
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { getSession, isStaff, logout } from '../services/auth'
import { cantidadEnCarrito } from '../services/carrito'

const router = useRouter()
const sesion = ref(getSession())
const cartCount = ref(cantidadEnCarrito())
const menuAbierto = ref(false)

function sync() {
  sesion.value = getSession()
  cartCount.value = cantidadEnCarrito()
}

async function salir() {
  await logout()
  sync()
  menuAbierto.value = false
  router.push({ name: 'inicio' })
}

onMounted(() => {
  window.addEventListener('lefil-auth-change', sync)
  window.addEventListener('lefil-cart-change', sync)
})
onBeforeUnmount(() => {
  window.removeEventListener('lefil-auth-change', sync)
  window.removeEventListener('lefil-cart-change', sync)
})

const nombreCorto = computed(() => sesion.value?.nombre?.split(' ')[0] || 'Perfil')
const esPersonal = computed(() => isStaff(sesion.value))
</script>

<template>
  <div class="nav-wrap">
    <button class="mobile-toggle" type="button" @click="menuAbierto = !menuAbierto" :aria-expanded="menuAbierto" aria-controls="main-nav">
      {{ menuAbierto ? 'Cerrar' : 'Menú' }}
    </button>

    <nav id="main-nav" class="site-navigation" :class="{ open: menuAbierto }" aria-label="Navegación principal">
      <RouterLink :to="{ name: 'inicio' }" @click="menuAbierto=false">Inicio</RouterLink>
      <RouterLink :to="{ name: 'catalogo' }" @click="menuAbierto=false">Colección</RouterLink>
      <RouterLink :to="{ name: 'catalogo', query: { categoria: 'Conjuntos' } }" @click="menuAbierto=false">Conjuntos</RouterLink>
      <RouterLink :to="{ name: 'catalogo', query: { categoria: 'Pijamas' } }" @click="menuAbierto=false">Pijamas</RouterLink>
      <RouterLink :to="{ name: 'confeccion' }" @click="menuAbierto=false">Confección</RouterLink>
      <RouterLink :to="{ name: 'arreglos' }" @click="menuAbierto=false">Arreglos</RouterLink>
      <RouterLink v-if="esPersonal" class="admin-nav-link" :to="{ name: 'admin' }" @click="menuAbierto=false">Administración</RouterLink>
    </nav>

    <div class="nav-actions">
      <RouterLink class="icon-link" :to="{ name: 'catalogo' }" aria-label="Buscar en catálogo">
        <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="10" cy="10" r="6" fill="none" stroke="currentColor" stroke-width="1.8"/><path d="m15 15 6 6" fill="none" stroke="currentColor" stroke-width="1.8"/></svg>
      </RouterLink>
      <RouterLink class="icon-link" :to="sesion ? { name: 'perfil', query: { tab: 'reservas' } } : { name: 'inicio-sesion' }" aria-label="Mis reservas">
        <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M5 4h14v16H5zM8 8h8M8 12h8M8 16h5" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/></svg>
      </RouterLink>
      <RouterLink class="icon-link" :to="{ name: 'carrito' }" aria-label="Carrito">
        <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M6 8V6a6 6 0 1 1 12 0v2h1l1 13H4L5 8h1Zm2 0h8V6a4 4 0 1 0-8 0v2Z" fill="currentColor"/></svg>
        <span v-if="cartCount" class="badge" aria-label="Productos en carrito">{{ cartCount }}</span>
      </RouterLink>

      <template v-if="sesion">
        <RouterLink class="icon-link profile-link" :to="{ name: 'perfil' }" aria-label="Mi perfil">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 12a4 4 0 1 0-4-4 4 4 0 0 0 4 4Zm0 2c-4.4 0-8 2.2-8 5v1h16v-1c0-2.8-3.6-5-8-5Z" fill="currentColor"/></svg>
          <span class="profile-name">{{ nombreCorto }}</span>
        </RouterLink>
        <button type="button" class="nav-btn" @click="salir">Cerrar sesión</button>
      </template>
      <template v-else>
        <RouterLink class="nav-btn" :to="{ name: 'inicio-sesion' }">Iniciar sesión</RouterLink>
        <RouterLink class="register-link" :to="{ name: 'registro' }">Crear cuenta</RouterLink>
      </template>
    </div>
  </div>
</template>

<style scoped>
.nav-wrap{display:flex;align-items:center;gap:16px;flex:1;justify-content:space-between}
.mobile-toggle{display:none;min-height:44px;padding:0 14px;border:1px solid #C0C9B7;background:transparent;color:#263B30;font-size:13px;font-weight:700}
.site-navigation{display:flex;flex-wrap:wrap;align-items:center;gap:.35rem .7rem}
.admin-nav-link{border:1px solid #C0C9B7;padding-inline:.75rem;font-weight:700}
.nav-actions{display:flex;align-items:center;gap:10px;margin-left:auto}
.icon-link{position:relative;min-width:44px;min-height:44px;display:inline-flex;align-items:center;justify-content:center;color:#263B30;text-decoration:none}
.icon-link svg{width:22px;height:22px}
.badge{position:absolute;top:4px;right:2px;min-width:18px;height:18px;padding:0 4px;border-radius:999px;background:#263B30;color:#F5F1E8;font-size:10px;font-weight:700;display:grid;place-items:center;line-height:1}
.profile-link{gap:6px;padding:0 6px}
.profile-name{font-size:13px;color:#252525;max-width:90px;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}
.nav-btn{min-height:44px;padding:.5rem .4rem;border:0;background:transparent;color:#263B30;font-size:.82rem;text-decoration:underline;text-underline-offset:.3rem;cursor:pointer}
.register-link{min-height:44px;display:inline-flex;align-items:center;padding:0 .85rem;font-size:.82rem;font-weight:700;text-decoration:none}
@media(max-width:960px){
  .nav-wrap{flex-wrap:wrap}
  .mobile-toggle{display:inline-flex;align-items:center}
  .site-navigation{display:none;width:100%;order:3;flex-direction:column;align-items:flex-start;padding:8px 0;border-top:1px solid #E8E2D8}
  .site-navigation.open{display:flex}
  .nav-actions{margin-left:0}
  .profile-name{display:none}
}
</style>
