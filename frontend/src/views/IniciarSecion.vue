<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { login } from '../services/auth'

const route = useRoute()
const router = useRouter()
const correo = ref('')
const clave = ref('')
const error = ref('')
const cargando = ref(false)

async function iniciarSesion() {
  error.value = ''
  if (!correo.value || !clave.value.trim()) {
    error.value = 'Completa el correo y la contraseña.'
    return
  }
  cargando.value = true
  try {
    await login(correo.value.trim(), clave.value)
    window.dispatchEvent(new Event('lefil-auth-change'))
    const redirect = typeof route.query.redirect === 'string' ? route.query.redirect : null
    router.push(redirect || { name: 'inicio' })
  } catch (e) {
    error.value = e.message || 'No se pudo iniciar sesión.'
  } finally {
    cargando.value = false
  }
}
</script>

<template>
  <section class="auth-page">
    <div class="auth-card">
      <p class="eyebrow">LE-FIL</p>
      <h1>Inicio de sesión</h1>
      <p class="lead">Ingresa a tu cuenta para ver tu perfil y tus pedidos.</p>

      <form class="auth-form" @submit.prevent="iniciarSesion">
        <label>
          Correo
          <input v-model.trim="correo" type="email" autocomplete="username" required>
        </label>
        <label>
          Contraseña
          <input v-model="clave" type="password" autocomplete="current-password" required>
        </label>

        <p v-if="error" class="msg msg-error" role="alert">{{ error }}</p>

        <button class="btn-primary" type="submit" :disabled="cargando">
          {{ cargando ? 'Ingresando…' : 'Iniciar sesión' }}
        </button>
      </form>

      <p class="alt">¿No tienes cuenta? <RouterLink to="/registro">Crear una cuenta</RouterLink></p>
    </div>
  </section>
</template>

<style scoped>
.auth-page{min-height:60vh;display:grid;place-items:center;padding:24px 16px}
.auth-card{width:min(100%,460px);padding:clamp(24px,4vw,44px);background:#fff;border:1px solid #C0C9B7}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0;color:#252525;font-size:clamp(36px,6vw,52px);font-weight:500;line-height:1}
.lead{margin:12px 0 24px;color:#52594c;font-size:14px;line-height:1.7}
.auth-form{display:grid;gap:14px}
label{display:grid;gap:6px;font-size:13px;font-weight:600;color:#252525}
input{min-height:48px;padding:0 14px;border:1px solid #C0C9B7;background:#F5F1E8;color:#252525;font-size:14px}
input:focus{outline:2px solid #263B30;outline-offset:1px}
.btn-primary{min-height:50px;margin-top:8px;border:0;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700;letter-spacing:.5px}
.btn-primary:hover{background:#252525}
.btn-primary:disabled{opacity:.7;cursor:wait}
.msg{margin:0;padding:10px 12px;font-size:13px}
.msg-error{background:#f8ecea;color:#7a2e2e;border:1px solid #e7c9c5}
.alt{margin:20px 0 0;font-size:13px;color:#52594c}
.alt a{color:#263B30;font-weight:700}
</style>
