<script setup>
import { ref } from 'vue'

const nombre = ref('')
const apellidos = ref('')
const correo = ref('')
const telefono = ref('')
const clave = ref('')
const confirmarClave = ref('')
const error = ref('')
const mensaje = ref('')

function validarRegistro() {
  error.value = ''
  mensaje.value = ''

  if (!nombre.value || !apellidos.value) {
    error.value = 'Escribe tu nombre y apellidos.'
  } else if (clave.value.length < 8 || !/\p{L}/u.test(clave.value) || !/\d/.test(clave.value)) {
    error.value = 'La contraseña debe tener al menos 8 caracteres, una letra y un número.'
  } else if (clave.value !== confirmarClave.value) {
    error.value = 'Las contraseñas no coinciden.'
  } else {
    mensaje.value = 'Datos válidos. Todavía no se creó ninguna cuenta.'
  }
}
</script>

<template>
  <section>
    <h1>Registro</h1>

    <form @submit.prevent="validarRegistro">
      <p><label>Nombre <input v-model.trim="nombre" autocomplete="given-name" required></label></p>
      <p><label>Apellidos <input v-model.trim="apellidos" autocomplete="family-name" required></label></p>
      <p><label>Correo <input v-model.trim="correo" type="email" autocomplete="email" required></label></p>
      <p><label>Teléfono (opcional) <input v-model.trim="telefono" type="tel" autocomplete="tel"></label></p>
      <p><label>Contraseña <input v-model="clave" type="password" autocomplete="new-password" required></label></p>
      <p><label>Confirmar contraseña <input v-model="confirmarClave" type="password" autocomplete="new-password" required></label></p>

      <p v-if="error" role="alert">{{ error }}</p>
      <p v-if="mensaje" role="status">{{ mensaje }}</p>

      <button type="submit">Registrarme</button>
    </form>
  </section>
</template>