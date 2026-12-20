<script setup>
import { onMounted, ref } from 'vue'
import { RouterLink } from 'vue-router'
import CarruselProductos from '../components/CarruselProductos.vue'
import { listarProductos } from '../services/catalogo'

const destacados = ref([])
const cargando = ref(true)

onMounted(async () => {
  try {
    const productos = await listarProductos()
    destacados.value = Array.isArray(productos) ? productos.slice(0, 8) : []
  } catch {
    destacados.value = []
  } finally {
    cargando.value = false
  }
})
</script>

<template>
  <div class="home-page">
    <div class="announcement">LE-FIL · COMODIDAD QUE VA CONTIGO</div>
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-copy">
        <p class="eyebrow">ESTILO ESENCIAL / LE-FIL</p>
        <h1 id="hero-title">La comodidad<br>también tiene<br>estilo.</h1>
        <p>Conjuntos y pijamas para hombre y mujer, con confección cuidada y una identidad artesanal y moderna.</p>
        <RouterLink class="button-primary" :to="{ name: 'catalogo' }">Explorar colección <span aria-hidden="true">→</span></RouterLink>
      </div>
      <div class="hero-art">
        <div class="hero-photo">
          <img src="/images/portada/coleccion-editorial.jpg" alt="Modelo con conjunto negro de capucha y detalles rojos en un estudio" fetchpriority="high" decoding="async">
          <span class="art-label">COLECCIÓN LE-FIL · HOMBRE &amp; MUJER</span>
        </div>
      </div>
    </section>

    <section class="services" id="servicios" aria-labelledby="services-title">
      <div class="section-heading"><p class="eyebrow">LO QUE HACEMOS</p><h2 id="services-title">Tu prenda, a tu manera.</h2></div>
      <div class="service-list">
        <RouterLink class="service" :to="{ name: 'catalogo' }"><span>01 / COLECCIÓN</span><strong>Prendas listas</strong><p>Conjuntos y pijamas pensados para acompañarte.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
        <RouterLink class="service" :to="{ name: 'confeccion' }"><span>02 / CONFECCIÓN</span><strong>Hecho a tu medida</strong><p>Servicio personalizado sujeto a coordinación con el taller.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
        <RouterLink class="service" :to="{ name: 'arreglos' }"><span>03 / ARREGLOS</span><strong>Ajustes con cuidado</strong><p>Renueva el calce de una prenda que ya te gusta.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
      </div>
    </section>

    <section class="collection" aria-labelledby="collection-title">
      <div class="collection-heading">
        <div><p class="eyebrow">ENCUENTRA TU ESTILO</p><h2 id="collection-title">Una colección para sentirte bien.</h2></div>
        <RouterLink class="text-link" :to="{ name: 'catalogo' }">Ver toda la colección <span aria-hidden="true">→</span></RouterLink>
      </div>
      <p v-if="cargando" class="state-msg">Cargando productos…</p>
      <CarruselProductos v-else-if="destacados.length" :productos="destacados" />
      <p v-else class="state-msg">Los productos destacados se mostrarán cuando el catálogo esté disponible.</p>
    </section>

    <section class="brand-story" id="nosotros">
      <div><p class="eyebrow">LA ESENCIA DE LE-FIL</p><h2>Hecho para sentirte bien.</h2></div>
      <p>LE-FIL nace de la confección cuidadosa. Creamos prendas cómodas, versátiles y con identidad propia, con especial atención al detalle y al bienestar de quien las usa.</p>
      <RouterLink :to="{ name: 'catalogo' }">Descubre LE-FIL <span aria-hidden="true">→</span></RouterLink>
    </section>
  </div>
</template>

<style scoped>
.home-page{max-width:1440px;margin:-3rem auto -1.5rem}
.announcement{padding:10px 16px;background:#263B30;color:#F5F1E8;text-align:center;font-size:11px;letter-spacing:2px}
.hero{display:grid;grid-template-columns:.85fr 1.15fr;min-height:560px;margin:32px clamp(20px,6vw,86px);background:#E8E2D8}
.hero-copy{align-self:center;padding:clamp(30px,5vw,80px)}
.eyebrow{margin:0 0 12px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2.5px}
.hero h1,.services h2,.collection h2,.brand-story h2{font-family:"Cormorant Garamond",Georgia,serif;font-weight:500}
.hero h1{margin:22px 0;font-size:clamp(46px,6vw,82px);line-height:.98;letter-spacing:-2px}
.hero-copy>p:not(.eyebrow){max-width:42ch;color:#42483d;font-size:15px;line-height:1.75}
.button-primary{min-height:50px;display:inline-flex;align-items:center;gap:14px;margin-top:14px;padding:0 22px;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700;text-decoration:none}
.button-primary:hover{background:#252525}
.hero-art{min-height:420px}
.hero-photo{position:relative;isolation:isolate;overflow:hidden;width:100%;height:100%;min-height:420px;background:#b4ab99;display:flex;align-items:flex-end;padding:24px}
.hero-photo::before{content:"";position:absolute;inset:-24px;z-index:-1;background:url('/images/portada/coleccion-editorial.jpg') center / cover;filter:blur(22px);opacity:.7}
.hero-photo img{position:absolute;inset:0;width:100%;height:100%;object-fit:contain;object-position:center}
.art-label{position:relative;padding:9px 12px;background:rgba(37,37,37,.78);color:#F5F1E8;font-size:10px;letter-spacing:1.5px}
.services{padding:42px clamp(20px,6vw,86px);background:#263B30;color:#F5F1E8}
.services .eyebrow{color:#C0C9B7}
.services h2,.collection h2,.brand-story h2{margin:8px 0 24px;font-size:clamp(34px,4vw,52px);line-height:1.04}
.service-list{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));border-top:1px solid rgba(245,241,232,.35)}
.service{position:relative;min-height:160px;display:block;padding:24px 28px 22px 0;border-right:1px solid rgba(245,241,232,.25);color:#F5F1E8;text-decoration:none}
.service+.service{padding-left:26px}.service:last-child{border-right:0}
.service>span:first-child{color:#C0C9B7;font-size:10px;letter-spacing:1.8px}
.service strong{display:block;margin-top:10px;font-family:"Cormorant Garamond",Georgia,serif;font-size:25px;font-weight:600}
.service p{max-width:32ch;margin:7px 28px 0 0;color:#F5F1E8;font-size:13px;line-height:1.6}
.service-arrow{position:absolute;right:20px;bottom:24px;color:#C0C9B7}
.collection{padding:70px clamp(20px,6vw,86px)}
.collection-heading{display:flex;align-items:end;justify-content:space-between;gap:20px;margin-bottom:25px}
.collection h2{max-width:18ch;margin-bottom:0;color:#252525}
.text-link,.brand-story>a{min-height:44px;display:inline-flex;align-items:center;gap:9px;color:#263B30;font-size:12px;font-weight:800;text-decoration:underline;text-underline-offset:5px}
.product-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:26px 18px}
.state-msg{color:#62675d;font-size:14px}
.brand-story{display:grid;grid-template-columns:1fr 1.2fr auto;align-items:center;gap:34px;padding:46px clamp(20px,8vw,115px);background:#E8E2D8}
.brand-story h2{max-width:10ch;margin-bottom:0}
.brand-story>p{max-width:54ch;margin:0;color:#42483d;font-size:14px;line-height:1.8}
@media(max-width:980px){.product-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.brand-story{grid-template-columns:1fr 1.3fr}.brand-story>a{grid-column:1/-1}}
@media(max-width:760px){.hero{grid-template-columns:1fr;min-height:0;margin:16px 4%}.hero-copy{padding:32px}.hero-art,.hero-photo{min-height:320px}.service-list{grid-template-columns:1fr}.service,.service+.service{min-height:0;padding:18px 30px 18px 0;border-right:0;border-bottom:1px solid rgba(245,241,232,.25);padding-left:0}.service:last-child{border-bottom:0}.collection{padding:46px 5%}.product-grid{grid-template-columns:repeat(2,minmax(0,1fr));gap:25px 12px}.brand-story{grid-template-columns:1fr;gap:12px;padding:34px 6%}}
@media(max-width:760px){.hero-art{min-height:0}.hero-photo{height:auto;min-height:0;aspect-ratio:3 / 4;padding:14px}.art-label{font-size:9px;letter-spacing:1px}}
</style>
