<script setup>
import { RouterLink, RouterView } from 'vue-router'
import MenuPrincipal from './components/MenuPrincipal.vue'
import logo from './assets/logo-le-fil.svg'
import logoInverse from './assets/logo-le-fil-inverse.svg'
</script>

<template>
  <header>
    <RouterLink class="marca" :to="{ name: 'inicio' }" aria-label="LE-FIL, inicio"><img :src="logo" alt=""></RouterLink>
    <MenuPrincipal />
  </header>
  <main><RouterView /></main>
  <footer class="site-footer">
    <RouterLink class="footer-brand" :to="{ name: 'inicio' }" aria-label="LE-FIL, volver al inicio"><img :src="logoInverse" alt=""></RouterLink>
    <p>Tu comodidad. Tu estilo.</p>
    <div class="footer-links"><RouterLink :to="{ name: 'catalogo' }">Colección</RouterLink><RouterLink :to="{ name: 'confeccion' }">Confección</RouterLink><RouterLink :to="{ name: 'arreglos' }">Arreglos</RouterLink></div>
  </footer>
</template>

<style>
header .marca{width:156px;display:block;line-height:0}
header .marca img{display:block;width:100%;height:auto}
.site-footer{display:flex;align-items:center;justify-content:space-between;gap:24px;padding:30px max(32px,calc((100vw - 1280px)/2));background:#252c22;color:#f6f4ee}
.site-footer p{margin:0;color:#dedbd2;font-size:12px}
.footer-brand{width:150px;flex:0 0 auto;line-height:0}
.footer-brand img{display:block;width:100%;height:auto}
.footer-links{display:flex;flex-wrap:wrap;gap:16px}
.footer-links a{min-height:44px;display:inline-flex;align-items:center;color:#f6f4ee;font-size:12px;text-decoration:underline;text-decoration-color:#e5d8c5;text-underline-offset:5px}
@media(max-width:760px){header .marca{width:140px}.site-footer{align-items:flex-start;flex-direction:column;padding:26px 18px}.footer-links{gap:8px 16px}}
</style>
