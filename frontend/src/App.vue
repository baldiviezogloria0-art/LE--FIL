<script setup>
import { RouterLink, RouterView } from 'vue-router'
import MenuPrincipal from './components/MenuPrincipal.vue'
</script>

<template>
  <header>
    <RouterLink class="marca" to="/">LE FIL</RouterLink>
    <MenuPrincipal />
  </header>
  <main><RouterView /></main>
</template>
