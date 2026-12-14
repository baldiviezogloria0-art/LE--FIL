<script setup>
import { ref } from 'vue'

const correo = ref('')
const clave = ref('')
const error = ref('')
const mensaje = ref('')

function validarInicioSesion() {
  error.value = ''
  mensaje.value = ''

  if (!correo.value || !clave.value.trim()) {
    error.value = 'Completa el correo y la contraseña.'
    return
  }

  mensaje.value = 'Datos válidos. Todavía no se inició sesión.'
}
</script>

<template>
  <section>
    <h1>Inicio de sesión</h1>

    <form @submit.prevent="validarInicioSesion">
      <p>
        <label>
          Correo
          <input v-model.trim="correo" type="email" autocomplete="username" required>
        </label>
      </p>
      <p>
        <label>
          Contraseña
          <input v-model="clave" type="password" autocomplete="current-password" required>
        </label>
      </p>

      <p v-if="error" role="alert">{{ error }}</p>
      <p v-if="mensaje" role="status">{{ mensaje }}</p>

      <button type="submit">Iniciar sesión</button>
    </form>

    <p><RouterLink to="/registro">Crear una cuenta</RouterLink></p>
  </section>
</template>