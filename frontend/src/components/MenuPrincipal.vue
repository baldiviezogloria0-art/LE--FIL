<script setup>
import { RouterLink } from 'vue-router'
</script>

<template>
  <nav class="site-navigation" aria-label="Navegación principal">
    <RouterLink :to="{ name: 'inicio' }">Inicio</RouterLink>
    <RouterLink :to="{ name: 'catalogo' }">Colección</RouterLink>
    <RouterLink :to="{ name: 'confeccion' }">Confección</RouterLink>
    <RouterLink :to="{ name: 'arreglos' }">Arreglos</RouterLink>
    <RouterLink :to="{ name: 'inicio-sesion' }">Cuenta</RouterLink>
    <RouterLink class="register-link" :to="{ name: 'registro' }">Crear cuenta</RouterLink>
  </nav>
</template>
