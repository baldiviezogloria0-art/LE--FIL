<script setup>
import { RouterLink } from 'vue-router'

defineProps({
  producto: { type: Object, required: true },
})
</script>

<template>
  <article class="product-card">
    <RouterLink class="product-visual" :to="{ name: 'producto', params: { id: producto.id } }" :aria-label="`Ver detalle de ${producto.name}`" :style="{ '--product-background': producto.background }">
      <svg viewBox="0 0 260 300" role="img" :aria-label="`Ilustración de ${producto.name}, color ${producto.color}`">
        <path d="M81 33 116 20l14 12 14-12 35 13 43 44-24 25-24-21v111H86V81L62 102 38 77z" :fill="producto.fabric" stroke="#414b38" stroke-width="2" stroke-linejoin="round" />
        <path d="M116 20c3 20 8 33 14 33s11-13 14-33M86 81v111m112-111v111" fill="none" stroke="#414b38" stroke-width="2" />
        <path d="M96 205h68l12 75h-31l-15-53-15 53H84z" :fill="producto.fabric" stroke="#414b38" stroke-width="2" stroke-linejoin="round" />
        <path d="M96 216h68m-34 0v11" fill="none" stroke="#414b38" stroke-width="2" />
        <path d="M101 120h58" fill="none" stroke="#252c22" stroke-width="2" stroke-dasharray="5 7" />
      </svg>
      <span class="sample-tag">Prenda de muestra</span>
    </RouterLink>
    <div class="product-meta"><p>{{ producto.category }}</p><strong>Bs {{ producto.price }}</strong></div>
    <h3><RouterLink :to="{ name: 'producto', params: { id: producto.id } }">{{ producto.name }}</RouterLink></h3>
    <p class="product-color">{{ producto.color }}</p>
    <RouterLink class="detail-link" :to="{ name: 'producto', params: { id: producto.id } }">Conocer la prenda <span aria-hidden="true">→</span></RouterLink>
  </article>
</template>

<style scoped>
.product-card{min-width:0}.product-visual{position:relative;aspect-ratio:4/4.7;display:grid;place-items:center;overflow:hidden;background:var(--product-background,#e5d8c5)}.product-visual svg{width:min(78%,245px);height:82%;filter:drop-shadow(5px 9px 6px rgb(37 44 34 / 10%));transition:transform 180ms ease}.product-visual:hover svg{transform:scale(1.035)}.sample-tag{position:absolute;top:12px;left:12px;padding:7px 9px;background:#f6f4ee;color:#252c22;font-size:10px;letter-spacing:.3px}.product-meta{display:flex;align-items:baseline;justify-content:space-between;gap:10px;margin-top:13px}.product-meta p,.product-color{margin:0;color:#62675d;font-size:10px;letter-spacing:1px;text-transform:uppercase}.product-meta strong{font-size:13px}.product-card h3{margin:5px 0 0;font-size:15px;font-weight:700}.product-card h3 a{color:#252c22;text-decoration:none}.product-color{margin-top:4px;font-size:12px;letter-spacing:0;text-transform:none}.detail-link{min-height:44px;display:inline-flex;align-items:center;gap:8px;margin-top:5px;color:#414b38;font-size:12px;font-weight:800;text-decoration:underline;text-underline-offset:4px}
@media(max-width:380px){.sample-tag{top:7px;left:7px;padding:6px;font-size:9px}.product-meta{align-items:flex-start;flex-direction:column;gap:4px}}
@media(prefers-reduced-motion:reduce){.product-visual svg{transition:none}}
</style>
