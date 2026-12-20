<script setup>
import { computed, ref } from 'vue'
import { useRoute } from 'vue-router'
import { coleccionDemo } from '../data/coleccionDemo'

const route = useRoute()
const producto = computed(() => coleccionDemo.find(p => p.id === route.params.id) || null)
const colorSel = ref('')
const tallaSel = ref('')
const cantidad = ref(1)

const colores = computed(() => producto.value?.colores || [])
const tallas = computed(() => producto.value?.tallas || [])
const colorActual = computed(() => colores.value.find(c => c.nombre === colorSel.value) || colores.value[0])
const imagen = computed(() => producto.value?.imagenes?.[0] || null)
</script>

<template>
  <section class="product-detail" v-if="producto">
    <nav class="breadcrumbs">
      <RouterLink :to="{ name: 'inicio' }">Inicio</RouterLink><span>/</span>
      <RouterLink :to="{ name: 'catalogo' }">Colección</RouterLink><span>/</span>
      <span>{{ producto.nombre }}</span>
    </nav>
    <div class="notice">Producto de referencia (demostración). No forma parte del inventario real y no permite compra ni reserva.</div>
    <div class="product-layout">
      <div class="product-gallery">
        <div class="product-art" :style="{ background: `linear-gradient(180deg, ${colorActual?.hex || '#C0C9B7'}33, #E8E2D8)` }">
          <img v-if="imagen" :src="imagen.urlImagen" :alt="imagen.textoAlternativo || producto.nombre" decoding="async" class="demo-photo">
          <div v-else class="photo-placeholder">
            <span class="placeholder-brand">LE-FIL</span>
            <span class="placeholder-name">{{ producto.nombre }}</span>
            <span class="placeholder-note">Espacio para fotografía</span>
          </div>
        </div>
      </div>
      <div class="product-info">
        <p class="eyebrow">{{ producto.categoria }} · {{ producto.genero }}</p>
        <h1>{{ producto.nombre }}</h1>
        <p class="description">{{ producto.descripcion }}</p>
        <p class="price">Bs {{ Number(producto.precio).toFixed(2) }} <small>(referencial)</small></p>

        <fieldset class="option-group">
          <legend>Color <span>{{ colorSel || 'Selecciona' }}</span></legend>
          <div class="swatches">
            <button v-for="c in colores" :key="c.nombre" type="button" class="swatch" :class="{active: colorSel===c.nombre}" :style="{'--swatch': c.hex}" @click="colorSel=c.nombre" :aria-label="c.nombre">
              <span class="swatch-dot"></span>
            </button>
          </div>
        </fieldset>

        <fieldset class="option-group">
          <legend>Talla <span>{{ tallaSel || 'Selecciona' }}</span></legend>
          <div class="sizes">
            <button v-for="t in tallas" :key="t" type="button" :aria-pressed="tallaSel===t" @click="tallaSel=t">{{ t }}</button>
          </div>
        </fieldset>

        <label class="qty-label">Cantidad
          <input class="qty-input" type="number" min="1" v-model.number="cantidad">
        </label>

        <div class="actions">
          <button type="button" class="btn-primary" disabled>Solo referencia</button>
          <button type="button" class="btn-secondary" disabled>Reservar</button>
          <button type="button" class="btn-icon" disabled aria-label="Favoritos">♡</button>
        </div>
        <p class="sample-note">Este artículo es una referencia de demostración. Las compras/reservas solo aplican a productos reales registrados en el sistema.</p>
      </div>
    </div>
  </section>
  <section v-else class="product-detail"><p class="state-msg">No se encontró la referencia. <RouterLink :to="{name:'catalogo'}">Volver al catálogo</RouterLink></p></section>
</template>

<style scoped>
.product-detail{max-width:1280px;margin:0 auto}
.breadcrumbs{display:flex;gap:9px;margin:0 0 20px;color:#62675d;font-size:12px;flex-wrap:wrap}
.breadcrumbs a{text-decoration:underline;text-underline-offset:3px}
.notice{margin-bottom:18px;padding:12px 14px;background:#F5F1E8;border:1px solid #C0C9B7;color:#52594c;font-size:13px}
.product-layout{display:grid;grid-template-columns:minmax(0,1.1fr) minmax(320px,.9fr);gap:clamp(28px,5vw,72px);align-items:start}
.product-art{min-height:420px;aspect-ratio:1/1.08;display:grid;place-items:center;overflow:hidden;background:#E8E2D8}
.demo-photo{width:100%;height:100%;object-fit:cover;display:block}
.photo-placeholder{width:100%;height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:10px;padding:24px;color:#263B30;text-align:center}
.placeholder-brand{font-size:11px;font-weight:800;letter-spacing:3px}
.placeholder-name{font-family:"Cormorant Garamond",Georgia,serif;font-size:40px;line-height:1.1}
.placeholder-note{font-size:12px;color:#78866B}
.eyebrow{margin:0 0 12px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px;text-transform:uppercase}
h1{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(40px,5vw,62px);font-weight:500}
.description{max-width:48ch;margin:18px 0;color:#52594c;font-size:14px;line-height:1.75}
.price{margin:18px 0 5px;font-size:26px;font-weight:800;color:#252525}
.price small{font-size:12px;font-weight:500;color:#78866B}
.option-group{margin:22px 0 0;padding:18px 0 0;border:0;border-top:1px solid #C0C9B7}
.option-group legend{width:100%;margin-bottom:12px;font-size:12px;font-weight:800}
.option-group legend span{float:right;color:#62675d;font-weight:500}
.swatches,.sizes,.actions{display:flex;flex-wrap:wrap;gap:10px}
.swatch{width:42px;height:42px;border-radius:999px;border:2px solid #C0C9B7;background:transparent;padding:4px}
.swatch.active{border-color:#263B30;box-shadow:0 0 0 2px #F5F1E8,0 0 0 4px #263B30}
.swatch-dot{display:block;width:100%;height:100%;border-radius:999px;background:var(--swatch);border:1px solid rgba(37,37,37,.15)}
.sizes button{min-width:48px;min-height:46px;padding:0 12px;border:1px solid #C0C9B7;background:transparent}
.sizes button[aria-pressed=true]{border-color:#263B30;background:#263B30;color:#F5F1E8}
.qty-label{display:grid;gap:6px;margin-top:16px;font-size:12px;font-weight:800;max-width:140px}
.qty-input{min-height:46px;padding:0 12px;border:1px solid #C0C9B7;background:#fff}
.actions{margin-top:18px}
.btn-primary{min-height:50px;padding:0 22px;border:0;background:#263B30;color:#F5F1E8;font-weight:700;opacity:.55}
.btn-secondary{min-height:50px;padding:0 22px;border:1px solid #263B30;background:transparent;color:#263B30;font-weight:700;opacity:.55}
.btn-icon{min-width:50px;min-height:50px;border:1px solid #C0C9B7;background:transparent;font-size:22px;opacity:.55}
.sample-note{margin:14px 0 0;color:#62675d;font-size:11px;line-height:1.6}
.state-msg{padding:40px 16px;color:#52594c}
@media(max-width:900px){.product-layout{grid-template-columns:1fr}}
</style>
