<script setup>
import { computed, ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'

const route = useRoute()
const products = [
  { name: 'Conjunto Brisa', category: 'Conjuntos', color: 'Arena', price: 320, fabric: '#c6aa84', background: '#e7dccb', description: 'Una silueta relajada y ligera, pensada para acompañarte con comodidad durante todo el día. Su diseño sencillo deja que los detalles de confección hablen por sí mismos.' },
  { name: 'Conjunto Olivo', category: 'Conjuntos', color: 'Oliva', price: 350, fabric: '#667254', background: '#d4d8c8', description: 'Un conjunto de líneas sencillas en un tono natural, con una propuesta cómoda para descansar o disfrutar momentos tranquilos.' },
  { name: 'Conjunto Nube', category: 'Conjuntos', color: 'Marfil', price: 310, fabric: '#f6f4ee', background: '#d8d9d0', description: 'Una propuesta clara y versátil, con una silueta relajada y detalles sobrios de inspiración artesanal.' },
  { name: 'Pijama Lino', category: 'Pijamas', color: 'Salvia', price: 290, fabric: '#a7aa98', background: '#e3ded1', description: 'Pijama de apariencia ligera en tono salvia, pensada para sumar comodidad a tus momentos de descanso.' },
  { name: 'Pijama Noche', category: 'Pijamas', color: 'Oliva profundo', price: 340, fabric: '#384137', background: '#d0d2c8', description: 'Una opción de descanso en un tono profundo y sobrio, con una ilustración de referencia de su conjunto.' },
  { name: 'Pijama Serena', category: 'Pijamas', color: 'Rosa arena', price: 330, fabric: '#c89c8b', background: '#e8dbce', description: 'Una paleta cálida y suave acompaña esta propuesta de pijama para sentirte cómoda en casa.' },
  { name: 'Conjunto Alba', category: 'Conjuntos', color: 'Marfil y oliva', price: 365, fabric: '#e8e2d5', background: '#d9d9cf', description: 'Conjunto de inspiración natural con tonos claros y acentos oliva, ilustrado como referencia visual.' },
  { name: 'Pijama Calma', category: 'Pijamas', color: 'Grafito', price: 345, fabric: '#555b52', background: '#e4ddd0', description: 'Una propuesta sencilla en tono grafito para una rutina de descanso cómoda y sin complicaciones.' },
]
const product = computed(() => products.find((item) => String(products.indexOf(item) + 1) === String(route.params.id)) ?? products[0])
const alternateColors = [
  { name: 'Arena', hex: '#c6aa84' },
  { name: 'Oliva', hex: '#667254' },
  { name: 'Marfil', hex: '#f6f4ee' },
]
const colors = computed(() => [
  { name: product.value.color, hex: product.value.fabric },
  ...alternateColors.filter((color) => color.name !== product.value.color),
].slice(0, 3))
const sizes = ['XS', 'S', 'M', 'L', 'XL']
const selectedColor = ref(product.value.color)
const selectedSize = ref('')
const selectedView = ref('front')

watch(product, (next) => {
  selectedColor.value = next.color
  selectedSize.value = ''
  selectedView.value = 'front'
})

const selectedColorHex = computed(() => colors.value.find((color) => color.name === selectedColor.value)?.hex ?? product.value.fabric)
</script>

<template>
  <section class="product-detail" aria-labelledby="product-title">
    <nav class="breadcrumbs" aria-label="Ruta de navegación">
      <RouterLink :to="{ name: 'inicio' }">Inicio</RouterLink><span aria-hidden="true">/</span>
      <RouterLink :to="{ name: 'catalogo' }">Catálogo</RouterLink><span aria-hidden="true">/</span>
      <span aria-current="page">{{ product.name }}</span>
    </nav>

    <div class="product-layout">
      <div class="product-gallery">
        <div class="product-art" :style="{ '--art-background': product.background }" :data-view="selectedView">
          <svg viewBox="0 0 280 340" role="img" :aria-label="`Ilustración de referencia de ${product.name}, color ${selectedColor}`">
            <path d="m78 36 39-16 23 15 23-15 39 16 43 47-27 27-26-23v104H88V87l-26 23-27-27z" :fill="selectedColorHex" stroke="#414b38" stroke-width="3" stroke-linejoin="round" />
            <path d="M117 20c5 22 13 35 23 35s18-13 23-35M88 87v104m104-104v104" fill="none" stroke="#414b38" stroke-width="2.5" />
            <path d="M96 207h88l15 105h-39l-20-73-20 73H81z" :fill="selectedColorHex" stroke="#414b38" stroke-width="3" stroke-linejoin="round" />
            <path d="M97 222h86m-43 0v17" fill="none" stroke="#414b38" stroke-width="2.5" />
            <path d="M103 117h74" fill="none" stroke="#252c22" stroke-width="2" stroke-dasharray="5 7" />
          </svg>
          <p class="art-caption" aria-live="polite">
            {{ selectedView === 'front' ? 'Ilustración frontal de referencia' : selectedView === 'fabric' ? 'Acercamiento ilustrativo de la tela' : 'Vista invertida ilustrativa' }}
          </p>
        </div>
        <div class="gallery-views" role="group" aria-label="Vistas ilustrativas de la prenda">
          <button type="button" :aria-pressed="selectedView === 'front'" @click="selectedView = 'front'">Frente</button>
          <button type="button" :aria-pressed="selectedView === 'fabric'" @click="selectedView = 'fabric'">Detalle</button>
          <button type="button" :aria-pressed="selectedView === 'back'" @click="selectedView = 'back'">Posterior</button>
        </div>
      </div>

      <div class="product-info">
        <p class="eyebrow">{{ product.category }} · Colección LE-FIL</p>
        <h1 id="product-title">{{ product.name }}</h1>
        <p class="description">{{ product.description }}</p>
        <p class="price">Bs {{ product.price }}</p>
        <p class="sample-note">Precio de muestra · confirmar precio final en el taller.</p>

        <fieldset class="option-group">
          <legend>Color <span>{{ selectedColor }}</span></legend>
          <div class="swatches">
            <button v-for="color in colors" :key="color.name" type="button" :aria-label="color.name" :aria-pressed="selectedColor === color.name" :style="{ '--swatch-color': color.hex }" @click="selectedColor = color.name">
              <span aria-hidden="true"></span>
            </button>
          </div>
        </fieldset>

        <fieldset class="option-group">
          <legend>Talla <span>{{ selectedSize || 'Selecciona una talla' }}</span></legend>
          <div class="sizes">
            <button v-for="size in sizes" :key="size" type="button" :aria-pressed="selectedSize === size" @click="selectedSize = size">{{ size }}</button>
          </div>
        </fieldset>

        <p class="availability">Disponibilidad de muestra: consulta existencias en el taller.</p>
        <RouterLink class="primary-action" :to="{ name: 'confeccion' }">Consultar esta prenda</RouterLink>
        <p class="sample-note">Esta vista es demostrativa: colores, tallas, precio e inventario se confirmarán con el taller. No procesa pedidos ni pagos.</p>
        <RouterLink class="back-link" :to="{ name: 'catalogo' }">← Volver al catálogo</RouterLink>
      </div>
    </div>

    <div class="product-benefits" aria-label="Características LE-FIL">
      <p><strong>Confección cuidada</strong><span>Detalles pensados para acompañarte en cada uso.</span></p>
      <p><strong>Tu talla, tu elección</strong><span>Las opciones disponibles se confirman al consultar.</span></p>
      <p><strong>Atención del taller</strong><span>Consulta disponibilidad y opciones de confección.</span></p>
    </div>
  </section>
</template>

<style scoped>
.product-detail{max-width:1280px;margin:0 auto}.breadcrumbs{display:flex;flex-wrap:wrap;gap:9px;margin:0 0 24px;color:#62675d;font-size:12px}.breadcrumbs a{text-decoration:underline;text-underline-offset:3px}.product-layout{display:grid;grid-template-columns:minmax(0,1.15fr) minmax(320px,.85fr);gap:clamp(36px,7vw,96px);align-items:start}.product-gallery{min-width:0}.product-art{position:relative;min-height:480px;aspect-ratio:1/1.08;display:grid;place-items:center;overflow:hidden;background:var(--art-background,#e7dccb)}.product-art svg{width:min(74%,400px);height:82%;filter:drop-shadow(8px 14px 8px rgb(37 44 34 / 12%));transition:transform 180ms ease}.product-art[data-view=fabric] svg{transform:scale(1.22) rotate(-3deg)}.product-art[data-view=back] svg{transform:scaleX(-1)}.art-caption{position:absolute;right:16px;bottom:14px;left:16px;margin:0;padding:10px 12px;background:rgb(246 244 238 / 90%);font-size:11px}.gallery-views{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:10px;margin-top:12px}.gallery-views button{min-height:44px;border:1px solid #a7aa98;background:#f6f4ee;color:#252c22;font-size:12px}.gallery-views button[aria-pressed=true]{border-color:#414b38;box-shadow:inset 0 0 0 1px #414b38}.product-info{padding-top:10px}.eyebrow{margin:0 0 12px;color:#414b38;font-size:11px;font-weight:800;letter-spacing:2px;text-transform:uppercase}.product-info h1{margin:0;font-family:Georgia,serif;font-size:clamp(42px,5vw,68px);font-weight:500;line-height:1;letter-spacing:-1.5px}.description{max-width:48ch;margin:18px 0;color:#52594c;font-size:14px;line-height:1.75}.price{margin:22px 0 5px;font-size:22px;font-weight:800}.sample-note{margin:8px 0;color:#62675d;font-size:11px;line-height:1.6}.option-group{min-width:0;margin:24px 0 0;padding:18px 0 0;border:0;border-top:1px solid #a7aa98}.option-group legend{width:100%;margin-bottom:12px;font-size:12px;font-weight:800}.option-group legend span{float:right;color:#62675d;font-weight:500}.swatches,.sizes{display:flex;flex-wrap:wrap;gap:10px}.swatches button{width:44px;height:44px;padding:4px;border:1px solid #a7aa98;border-radius:50%;background:transparent}.swatches button[aria-pressed=true]{border:2px solid #414b38}.swatches button span{display:block;width:100%;height:100%;border-radius:50%;background:var(--swatch-color)}.sizes button{min-width:48px;min-height:46px;padding:0 12px;border:1px solid #a7aa98;background:transparent;color:#252c22;font-size:12px}.sizes button[aria-pressed=true]{border-color:#414b38;background:#414b38;color:#f6f4ee}.availability{margin:24px 0 0;padding:13px 14px;border:1px solid #a7aa98;font-size:12px;line-height:1.5}.primary-action{min-height:52px;display:flex;align-items:center;justify-content:center;margin-top:16px;padding:0 16px;background:#414b38;color:#f6f4ee;font-size:12px;font-weight:800}.primary-action:hover{background:#252c22}.back-link{min-height:44px;display:inline-flex;align-items:center;margin-top:4px;color:#414b38;font-size:12px;text-decoration:underline;text-underline-offset:4px}.product-benefits{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:1px;margin-top:64px;border:1px solid #a7aa98;background:#a7aa98}.product-benefits p{margin:0;padding:20px;background:#f6f4ee}.product-benefits strong,.product-benefits span{display:block}.product-benefits strong{font-family:Georgia,serif;font-size:20px;font-weight:600}.product-benefits span{margin-top:5px;color:#62675d;font-size:11px;line-height:1.55}
@media(max-width:980px){.product-layout{grid-template-columns:minmax(0,1fr) minmax(280px,.9fr);gap:32px}.product-art{min-height:400px}}
@media(max-width:760px){.breadcrumbs{margin-bottom:18px}.product-layout{grid-template-columns:1fr;gap:26px}.product-art{min-height:0;aspect-ratio:1/1}.product-info{padding-top:0}.product-info h1{font-size:clamp(42px,11vw,58px)}.description{margin-block:14px}.price{margin-top:16px}.option-group{margin-top:20px;padding-top:16px}.product-benefits{grid-template-columns:1fr;margin-top:38px}.product-benefits p{padding:16px 18px}}
@media(max-width:380px){.product-art{aspect-ratio:1/1.05}.product-info h1{font-size:42px}.gallery-views{gap:6px}.gallery-views button{font-size:11px}}
@media(prefers-reduced-motion:reduce){.product-art svg{transition:none}}
</style>
