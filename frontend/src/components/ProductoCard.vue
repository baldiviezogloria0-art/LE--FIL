<script setup>
import { computed, ref, watch } from 'vue'
import { RouterLink } from 'vue-router'
import { srcsetCatalogo } from '../services/imagenesCatalogo'

const props = defineProps({
  producto: { type: Object, required: true },
})

const esDemo = computed(() => !!props.producto.demo)
const id = computed(() => props.producto.idProducto ?? props.producto.id)
const nombre = computed(() => props.producto.nombre ?? props.producto.name ?? 'Producto')
const categoria = computed(() => {
  const cat = props.producto.categoria ?? props.producto.category ?? 'LE-FIL'
  const gen = props.producto.genero ? ` · ${props.producto.genero}` : (props.producto.publicoObjetivo ? ` · ${props.producto.publicoObjetivo}` : '')
  return cat + gen
})
const imagenPrincipal = computed(() => {
  const imgs = props.producto.imagenes || []
  return imgs.find((i) => i.esPrincipal) || imgs[0] || null
})
const imagen = computed(() => imagenPrincipal.value?.urlImagen || null)
const esIlustrativa = computed(() => /^imagen ilustrativa/i.test(imagenPrincipal.value?.textoAlternativo || ''))
const imagenFallida = ref(false)
watch(imagen, () => { imagenFallida.value = false })
const precio = computed(() => {
  if (props.producto.price != null) return props.producto.price
  if (props.producto.precio != null) return props.producto.precio
  const variantes = props.producto.variantes || []
  if (!variantes.length) return null
  return Math.min(...variantes.map((v) => Number(v.precio)))
})
const color = computed(() => {
  if (props.producto.color) return props.producto.color
  const variantes = props.producto.variantes || []
  const colores = [...new Set(variantes.map((v) => v.color || v.nombre).filter(Boolean))]
  if (colores.length) return colores.slice(0, 2).join(' / ')
  const demoCols = (props.producto.colores || []).map(c => c.nombre).filter(Boolean)
  return demoCols.slice(0, 2).join(' / ') || 'Varios colores'
})
const link = computed(() => esDemo.value ? { name: 'producto-demo', params: { id: id.value } } : { name: 'producto', params: { id: id.value } })
</script>

<template>
  <article class="product-card">
    <RouterLink class="product-visual" :to="link" :aria-label="`Ver detalle de ${nombre}`">
      <img v-if="imagen && !imagenFallida" :src="imagen" :srcset="srcsetCatalogo(imagen)" sizes="(max-width: 760px) 50vw, (max-width: 980px) 33vw, 25vw" :alt="imagenPrincipal?.textoAlternativo || nombre" loading="lazy" decoding="async" class="product-photo" @error="imagenFallida = true">
      <div v-else class="product-placeholder">
        <span class="placeholder-brand">LE-FIL</span>
        <span class="placeholder-name">{{ nombre }}</span>
      </div>
      <span v-if="esDemo || esIlustrativa" class="demo-badge">{{ esDemo ? 'Referencia' : 'Imagen ilustrativa' }}</span>
    </RouterLink>
    <div class="product-meta">
      <p>{{ categoria }}</p>
      <strong v-if="precio != null">Bs {{ Number(precio).toFixed(2) }}</strong>
      <strong v-else class="price-pending">Consultar</strong>
    </div>
    <h3><RouterLink :to="link">{{ nombre }}</RouterLink></h3>
    <p class="product-color">{{ color }}</p>
    <div class="card-actions">
      <RouterLink class="detail-link" :to="link">Ver detalles</RouterLink>
      <RouterLink class="card-btn" :to="link" :aria-label="esDemo ? `Ver referencia de ${nombre}` : `Elegir talla y color de ${nombre}`">{{ esDemo ? 'Ver referencia' : 'Elegir opciones' }}</RouterLink>
    </div>
    <div class="card-actions secondary">
      <RouterLink class="card-link-btn" :to="link">Reservar</RouterLink>
      <RouterLink class="card-link-btn" :to="link" aria-label="Favoritos">♡ Favorito</RouterLink>
    </div>
    <p v-if="esDemo" class="demo-note">Demostración: sin compra/reserva real.</p>
  </article>
</template>

<style scoped>
.product-card{min-width:0}
.product-visual{position:relative;aspect-ratio:4/4.8;display:grid;place-items:center;overflow:hidden;background:#E8E2D8}
.product-photo{width:100%;height:100%;object-fit:cover;display:block;transition:transform 220ms ease}
.product-visual:hover .product-photo{transform:scale(1.03)}
.product-placeholder{width:100%;height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:10px;padding:24px;background:linear-gradient(180deg,#C0C9B7,#d9d6cc);color:#263B30;text-align:center}
.placeholder-brand{font-size:11px;font-weight:800;letter-spacing:3px}
.placeholder-name{font-family:"Cormorant Garamond",Georgia,serif;font-size:28px;line-height:1.1}
.demo-badge{position:absolute;top:10px;left:10px;padding:6px 10px;background:rgba(245,241,232,.95);color:#263B30;font-size:10px;font-weight:700;letter-spacing:.5px;border:1px solid #C0C9B7}
.product-meta{display:flex;align-items:baseline;justify-content:space-between;gap:10px;margin-top:13px}
.product-meta p,.product-color{margin:0;color:#62675d;font-size:10px;letter-spacing:1px;text-transform:uppercase}
.product-meta strong{font-size:13px;color:#252525}
.price-pending{color:#78866B;font-weight:600}
.product-card h3{margin:5px 0 0;font-size:16px;font-weight:600}
.product-card h3 a{color:#252525;text-decoration:none}
.product-color{margin-top:4px;font-size:12px;letter-spacing:0;text-transform:none}
.card-actions{display:flex;flex-wrap:wrap;gap:8px;margin-top:10px;align-items:center}
.card-actions.secondary{margin-top:4px}
.detail-link{min-height:40px;display:inline-flex;align-items:center;color:#263B30;font-size:12px;font-weight:700;text-decoration:underline;text-underline-offset:4px}
.card-btn{min-height:40px;padding:0 12px;display:inline-flex;align-items:center;border:1px solid #263B30;color:#263B30;font-size:11px;font-weight:700;text-decoration:none}
.card-btn:hover{background:#263B30;color:#F5F1E8}
.card-link-btn{min-height:36px;display:inline-flex;align-items:center;color:#62675d;font-size:11px;text-decoration:underline;text-underline-offset:3px;background:none;border:0;padding:0}
.demo-note{margin:8px 0 0;color:#78866B;font-size:10px;line-height:1.4}
@media(prefers-reduced-motion:reduce){.product-photo{transition:none}}
</style>
