<script setup>
import { ref } from 'vue'
import ProductoCard from './ProductoCard.vue'

defineProps({
  productos: { type: Array, default: () => [] },
  titulo: { type: String, default: '' },
})

const track = ref(null)
function mover(dir) {
  const el = track.value
  if (!el) return
  const amount = Math.max(el.clientWidth * 0.8, 280)
  el.scrollBy({ left: dir * amount, behavior: 'smooth' })
}
</script>

<template>
  <div class="carousel">
    <div class="carousel-head" v-if="titulo">
      <h3>{{ titulo }}</h3>
      <div class="carousel-controls">
        <button type="button" class="ctrl" @click="mover(-1)" aria-label="Anterior">←</button>
        <button type="button" class="ctrl" @click="mover(1)" aria-label="Siguiente">→</button>
      </div>
    </div>
    <div v-else class="carousel-controls solo">
      <button type="button" class="ctrl" @click="mover(-1)" aria-label="Anterior">←</button>
      <button type="button" class="ctrl" @click="mover(1)" aria-label="Siguiente">→</button>
    </div>
    <div ref="track" class="carousel-track">
      <div v-for="p in productos" :key="p.idProducto ?? p.id" class="carousel-item">
        <ProductoCard :producto="p" />
      </div>
    </div>
  </div>
</template>

<style scoped>
.carousel-head{display:flex;align-items:center;justify-content:space-between;gap:16px;margin-bottom:14px}
.carousel-head h3{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:28px;font-weight:500}
.carousel-controls{display:flex;gap:8px}
.carousel-controls.solo{justify-content:flex-end;margin-bottom:12px}
.ctrl{width:44px;height:44px;border:1px solid #C0C9B7;background:#fff;color:#263B30;font-size:18px;cursor:pointer}
.ctrl:hover{background:#F5F1E8}
.carousel-track{display:grid;grid-auto-flow:column;grid-auto-columns:calc(25% - 14px);gap:18px;overflow-x:auto;scroll-snap-type:x mandatory;padding-bottom:8px;-webkit-overflow-scrolling:touch}
.carousel-item{scroll-snap-align:start;min-width:0}
@media(max-width:980px){.carousel-track{grid-auto-columns:calc(33.333% - 12px)}}
@media(max-width:760px){.carousel-track{grid-auto-columns:calc(72% - 10px)}}
</style>
