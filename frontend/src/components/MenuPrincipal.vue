<script setup>
import { RouterLink } from 'vue-router'
</script>

<template>
  <nav aria-label="Navegación principal">
    <RouterLink :to="{ name: 'inicio' }">Inicio</RouterLink>
    <RouterLink :to="{ name: 'catalogo' }">Catálogo</RouterLink>
    <RouterLink :to="{ name: 'inicio-sesion' }">Iniciar sesión</RouterLink>
    <RouterLink :to="{ name: 'registro' }">Registro</RouterLink>
    <RouterLink :to="{ name: 'confeccion' }">Confección a medida</RouterLink>
    <RouterLink :to="{ name: 'arreglos' }">Arreglos</RouterLink>
  </nav>
</template>
