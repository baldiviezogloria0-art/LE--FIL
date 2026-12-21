<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { register } from '../services/auth'

const router = useRouter()
const nombre = ref('')
const apellidos = ref('')
const correo = ref('')
const telefono = ref('')
const clave = ref('')
const confirmarClave = ref('')
const error = ref('')
const cargando = ref(false)

async function registrar() {
  if (cargando.value) return
  error.value = ''
  if (!nombre.value.trim() || !apellidos.value.trim()) {
    error.value = 'Escribe tu nombre y apellidos.'
    return
  }
  if (clave.value.length < 8 || !/\p{L}/u.test(clave.value) || !/\d/.test(clave.value)) {
    error.value = 'La contraseña debe tener al menos 8 caracteres, una letra y un número.'
    return
  }
  if (clave.value !== confirmarClave.value) {
    error.value = 'Las contraseñas no coinciden.'
    return
  }

  cargando.value = true
  try {
    await register({
      nombres: nombre.value.trim(),
      apellidos: apellidos.value.trim(),
      correo: correo.value.trim(),
      contrasena: clave.value,
      telefono: telefono.value.trim() || null,
    })
    window.dispatchEvent(new Event('lefil-auth-change'))
    router.push({ name: 'inicio' })
  } catch (e) {
    error.value = e.message || 'No se pudo crear la cuenta.'
  } finally {
    cargando.value = false
  }
}
</script>

<template>
  <section class="auth-page">
    <div class="auth-card">
      <p class="eyebrow">LE-FIL</p>
      <h1>Crear cuenta</h1>
      <p class="lead">Regístrate para guardar tus datos y consultar tus pedidos.</p>

      <form class="auth-form" @submit.prevent="registrar">
        <div class="row">
          <label>Nombre <input v-model.trim="nombre" autocomplete="given-name" maxlength="100" required></label>
          <label>Apellidos <input v-model.trim="apellidos" autocomplete="family-name" maxlength="100" required></label>
        </div>
        <label>Correo <input v-model.trim="correo" type="email" autocomplete="email" maxlength="150" required></label>
        <label>Teléfono (opcional) <input v-model.trim="telefono" type="tel" autocomplete="tel" maxlength="30"></label>
        <label>Contraseña <input v-model="clave" type="password" autocomplete="new-password" minlength="8" required></label>
        <p class="alt">Usa al menos 8 caracteres, una letra y un número.</p>
        <label>Confirmar contraseña <input v-model="confirmarClave" type="password" autocomplete="new-password" minlength="8" required></label>

        <p v-if="error" class="msg msg-error" role="alert">{{ error }}</p>

        <button class="btn-primary" type="submit" :disabled="cargando">
          {{ cargando ? 'Creando cuenta…' : 'Registrarme' }}
        </button>
      </form>

      <p class="alt">¿Ya tienes cuenta? <RouterLink to="/inicio-sesion">Iniciar sesión</RouterLink></p>
    </div>
  </section>
</template>

<style scoped>
.auth-page{min-height:60vh;display:grid;place-items:center;padding:24px 16px}
.auth-card{width:min(100%,560px);padding:clamp(24px,4vw,44px);background:#fff;border:1px solid #C0C9B7}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0;color:#252525;font-size:clamp(36px,6vw,52px);font-weight:500;line-height:1}
.lead{margin:12px 0 24px;color:#52594c;font-size:14px;line-height:1.7}
.auth-form{display:grid;gap:14px}
.row{display:grid;grid-template-columns:1fr 1fr;gap:14px}
label{display:grid;gap:6px;font-size:13px;font-weight:600;color:#252525}
input{min-height:48px;padding:0 14px;border:1px solid #C0C9B7;background:#F5F1E8;color:#252525;font-size:14px}
.btn-primary{min-height:50px;margin-top:8px;border:0;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700;letter-spacing:.5px}
.btn-primary:hover{background:#252525}
.btn-primary:disabled{opacity:.7;cursor:wait}
.msg{margin:0;padding:10px 12px;font-size:13px}
.msg-error{background:#f8ecea;color:#7a2e2e;border:1px solid #e7c9c5}
.alt{margin:20px 0 0;font-size:13px;color:#52594c}
.alt a{color:#263B30;font-weight:700}
@media(max-width:640px){.row{grid-template-columns:1fr}}
</style>
