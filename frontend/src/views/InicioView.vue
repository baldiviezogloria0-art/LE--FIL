<script setup>
import { RouterLink } from 'vue-router'
import ProductoCard from '../components/ProductoCard.vue'
import { productos } from '../data/productos'

const destacados = productos.slice(0, 4)
</script>

<template>
  <div class="home-page">
    <div class="announcement">LE-FIL · COMODIDAD QUE VA CONTIGO</div>
    <section class="hero" aria-labelledby="hero-title">
      <div class="hero-copy">
        <p class="eyebrow">ESTILO ESENCIAL / LE-FIL</p>
        <h1 id="hero-title">La comodidad<br>también tiene<br>estilo.</h1>
        <p>Prendas listas para llevar, confección a medida y arreglos con el cuidado que cada detalle merece.</p>
        <RouterLink class="button-primary" :to="{ name: 'catalogo' }">Explorar colección <span aria-hidden="true">→</span></RouterLink>
      </div>
      <div class="hero-art">
        <svg viewBox="0 0 360 400" role="img" aria-label="Ilustración de conjunto LE-FIL color oliva">
          <path d="M98 38 145 18Q180 48 215 18L262 38 320 100 273 145 246 119 246 204H114V119L87 145 40 100Z" fill="#667254" stroke="#414b38" stroke-width="3" stroke-linejoin="round" />
          <path d="M145 18Q180 68 215 18M114 190H246" fill="none" stroke="#414b38" stroke-width="2.5" />
          <path d="M111 231H249L265 384H202L180 284 158 384H95Z" fill="#667254" stroke="#414b38" stroke-width="3" stroke-linejoin="round" />
          <path d="M111 245H249M180 245V284" fill="none" stroke="#414b38" stroke-width="2.5" />
          <path d="M126 110H234" fill="none" stroke="#252c22" stroke-width="2" stroke-dasharray="6 8" />
        </svg>
        <span class="art-label">COLECCIÓN ESENCIAL · UNISEX</span>
      </div>
    </section>

    <section class="services" id="servicios" aria-labelledby="services-title">
      <div class="section-heading"><p class="eyebrow">LO QUE HACEMOS</p><h2 id="services-title">Tu prenda, a tu manera.</h2></div>
      <div class="service-list">
        <RouterLink class="service" :to="{ name: 'catalogo' }"><span>01 / COLECCIÓN</span><strong>Prendas listas</strong><p>Explora conjuntos y pijamas pensados para acompañarte.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
        <RouterLink class="service" :to="{ name: 'confeccion' }"><span>02 / CONFECCIÓN</span><strong>Hecho a tu medida</strong><p>Cuéntanos tu idea y descubre cómo trabajamos cada prenda.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
        <RouterLink class="service" :to="{ name: 'arreglos' }"><span>03 / ARREGLOS</span><strong>Ajustes con cuidado</strong><p>Renueva el calce de una prenda que ya te gusta.</p><span class="service-arrow" aria-hidden="true">↗</span></RouterLink>
      </div>
    </section>

    <section class="collection" aria-labelledby="collection-title">
      <div class="collection-heading"><div><p class="eyebrow">ENCUENTRA TU ESTILO</p><h2 id="collection-title">Una colección para sentirte bien.</h2></div><RouterLink class="text-link" :to="{ name: 'catalogo' }">Ver toda la colección <span aria-hidden="true">→</span></RouterLink></div>
      <div class="product-grid"><ProductoCard v-for="producto in destacados" :key="producto.id" :producto="producto" /></div>
      <p class="sample-notice">Catálogo ilustrativo de demostración. Productos, colores y precios no corresponden a inventario confirmado.</p>
    </section>

    <section class="brand-story" id="nosotros"><div><p class="eyebrow">LA ESENCIA DE LE-FIL</p><h2>Hecho para sentirte bien.</h2></div><p>Creemos en prendas cómodas, versátiles y con identidad propia. Conjuntos y pijamas pensados para acompañar tus días y tus momentos de descanso.</p><RouterLink :to="{ name: 'catalogo' }">Descubre LE-FIL <span aria-hidden="true">→</span></RouterLink></section>
  </div>
</template>

<style scoped>
.home-page{max-width:1440px;margin:-3rem auto -1.5rem}.announcement{padding:10px 16px;background:#414b38;color:#f6f4ee;text-align:center;font-size:11px;letter-spacing:2px}.hero{display:grid;grid-template-columns:.85fr 1.15fr;min-height:570px;margin:32px clamp(20px,6vw,86px);background:#e5d8c5}.hero-copy{align-self:center;padding:clamp(30px,5vw,80px)}.eyebrow{margin:0 0 12px;color:#414b38;font-size:11px;font-weight:800;letter-spacing:2.5px}.hero h1,.services h2,.collection h2,.brand-story h2{font-family:"Cormorant Garamond",Georgia,serif;font-weight:500}.hero h1{margin:22px 0;font-size:clamp(46px,6vw,82px);line-height:.98;letter-spacing:-2px}.hero-copy>p:not(.eyebrow){max-width:40ch;color:#42483d;font-size:15px;line-height:1.75}.button-primary{min-height:50px;display:inline-flex;align-items:center;gap:14px;margin-top:14px;padding:0 22px;background:#414b38;color:#f6f4ee;font-size:13px;font-weight:700;text-decoration:none}.button-primary:hover{background:#252c22}.hero-art{position:relative;min-height:450px;display:grid;place-items:center;overflow:hidden;background:#a7aa98}.hero-art svg{width:min(68%,360px);height:74%;filter:drop-shadow(7px 13px 8px rgb(37 44 34 / 14%))}.art-label{position:absolute;bottom:24px;left:24px;padding:9px 12px;background:rgb(37 44 34 / 84%);color:#f6f4ee;font-size:10px;letter-spacing:1.5px}.services{padding:42px clamp(20px,6vw,86px);background:#414b38;color:#f6f4ee}.services .eyebrow{color:#e5d8c5}.services h2,.collection h2,.brand-story h2{margin:8px 0 24px;font-size:clamp(34px,4vw,52px);line-height:1.04}.service-list{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));border-top:1px solid rgb(246 244 238 / 35%)}.service{position:relative;min-height:160px;display:block;padding:24px 28px 22px 0;border-right:1px solid rgb(246 244 238 / 25%);color:#f6f4ee;text-decoration:none}.service+.service{padding-left:26px}.service:last-child{border-right:0}.service>span:first-child{color:#e5d8c5;font-size:10px;letter-spacing:1.8px}.service strong{display:block;margin-top:10px;font-family:"Cormorant Garamond",Georgia,serif;font-size:25px;font-weight:600}.service p{max-width:32ch;margin:7px 28px 0 0;color:#f6f4ee;font-size:13px;line-height:1.6}.service-arrow{position:absolute;right:20px;bottom:24px;color:#e5d8c5}.collection{padding:70px clamp(20px,6vw,86px)}.collection-heading{display:flex;align-items:end;justify-content:space-between;gap:20px;margin-bottom:25px}.collection h2{max-width:18ch;margin-bottom:0;color:#252c22}.text-link,.brand-story>a{min-height:44px;display:inline-flex;align-items:center;gap:9px;color:#414b38;font-size:12px;font-weight:800;text-decoration:underline;text-underline-offset:5px}.product-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:26px 18px}.sample-notice{margin:20px 0 0;color:#62675d;font-size:11px;line-height:1.6}.brand-story{display:grid;grid-template-columns:1fr 1.2fr auto;align-items:center;gap:34px;padding:46px clamp(20px,8vw,115px);background:#e5d8c5}.brand-story h2{max-width:10ch;margin-bottom:0}.brand-story>p{max-width:54ch;margin:0;color:#42483d;font-size:14px;line-height:1.8}
@media(max-width:980px){.hero{min-height:500px}.product-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.collection-heading{align-items:flex-start;flex-direction:column}.brand-story{grid-template-columns:1fr 1.3fr}.brand-story>a{grid-column:1/-1}}
@media(max-width:760px){.home-page{margin:-1.5rem auto -1.5rem}.hero{grid-template-columns:1fr;min-height:0;margin:16px 4%}.hero-copy{padding:32px}.hero h1{font-size:clamp(46px,12vw,68px)}.hero-art{min-height:340px}.services{padding:34px 5%}.service-list{grid-template-columns:1fr}.service,.service+.service{min-height:0;padding:18px 30px 18px 0;border-right:0;border-bottom:1px solid rgb(246 244 238 / 25%)}.service:last-child{border-bottom:0}.service-arrow{right:5px;bottom:22px}.collection{padding:46px 5%}.collection-heading{gap:10px}.collection h2{font-size:clamp(34px,9vw,46px)}.product-grid{grid-template-columns:repeat(2,minmax(0,1fr));gap:25px 12px}.brand-story{grid-template-columns:1fr;gap:12px;padding:34px 6%}.brand-story>a{grid-column:auto}.brand-story h2{max-width:unset}}
@media(max-width:380px){.hero{margin-inline:12px}.hero-copy{padding:25px 20px}.hero h1{font-size:44px;letter-spacing:-1.5px}.hero-art{min-height:290px}.collection{padding-inline:14px}.product-grid{gap:18px 10px}.service{padding-right:22px}}
</style>
