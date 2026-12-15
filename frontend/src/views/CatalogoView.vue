<script setup>
import { computed, ref } from 'vue'
import ProductoCard from '../components/ProductoCard.vue'
import { productos } from '../data/productos'

const query = ref('')
const category = ref('Todos')
const categories = ['Todos', 'Conjuntos', 'Pijamas']
const filteredProducts = computed(() => productos.filter((product) => {
  const matchesCategory = category.value === 'Todos' || product.category === category.value
  const text = `${product.name} ${product.category} ${product.color}`.toLocaleLowerCase('es')
  return matchesCategory && text.includes(query.value.trim().toLocaleLowerCase('es'))
}))

function resetFilters() {
  query.value = ''
  category.value = 'Todos'
}
</script>

<template>
  <section class="catalog-page" aria-labelledby="catalog-title">
    <div class="catalog-intro">
      <div><p class="eyebrow">COLECCIÓN LE-FIL</p><h1 id="catalog-title">Prendas para vivir a tu ritmo.</h1><p class="intro-copy">Encuentra conjuntos y pijamas cómodos, con detalles cuidados para acompañarte en casa y fuera de ella.</p></div>
      <p class="catalog-note">Colección ilustrativa · consulta disponibilidad en el taller</p>
    </div>

    <div class="catalog-tools">
      <label class="search-field"><span class="sr-only">Buscar por nombre, categoría o color</span><svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="10" cy="10" r="6"/><path d="m15 15 6 6"/></svg><input v-model="query" type="search" placeholder="Buscar una prenda…" autocomplete="off"></label>
      <div class="filters" role="group" aria-label="Filtrar por categoría"><button v-for="item in categories" :key="item" type="button" :aria-pressed="category === item" @click="category = item">{{ item === 'Todos' ? 'Todas las prendas' : item }}</button></div>
    </div>

    <div class="results-line"><p role="status" aria-live="polite">{{ filteredProducts.length }} {{ filteredProducts.length === 1 ? 'prenda' : 'prendas' }} de muestra</p><p>Precios y disponibilidad de muestra</p></div>
    <div v-if="filteredProducts.length" class="product-grid"><ProductoCard v-for="producto in filteredProducts" :key="producto.id" :producto="producto" /></div>
    <div v-else class="empty-state"><h2>No encontramos prendas</h2><p>Prueba con otro nombre o revisa todas las categorías.</p><button type="button" @click="resetFilters">Limpiar búsqueda y filtros</button></div>
    <p class="catalog-disclaimer">Los productos, colores, precios y disponibilidad son ejemplos visuales. La colección no consulta inventario ni procesa compras.</p>
  </section>
</template>

<style scoped>
.catalog-page{max-width:1280px;margin:0 auto;padding-block:clamp(20px,4vw,48px) 28px}.catalog-intro{display:flex;align-items:flex-end;justify-content:space-between;gap:30px;margin-bottom:32px}.eyebrow{margin:0 0 12px;color:#414b38;font-size:11px;font-weight:800;letter-spacing:2.5px}.catalog-intro h1{max-width:13ch;margin:0;color:#252c22;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(44px,6vw,72px);font-weight:500;line-height:.98;letter-spacing:-1.5px}.intro-copy{max-width:54ch;margin:15px 0 0;color:#52594c;font-size:15px;line-height:1.7}.catalog-note{flex:0 0 auto;margin:0 0 4px;color:#62675d;font-size:12px}.catalog-tools{display:grid;grid-template-columns:minmax(230px,1fr) auto;align-items:center;gap:18px 24px;padding-block:18px;border-top:1px solid #a7aa98;border-bottom:1px solid #a7aa98}.search-field{position:relative;max-width:410px}.search-field svg{position:absolute;top:50%;left:14px;width:18px;height:18px;transform:translateY(-50%);fill:none;stroke:#414b38;stroke-width:1.7;pointer-events:none}.search-field input{width:100%;min-height:48px;padding:0 14px 0 43px;border:1px solid #a7aa98;border-radius:0;color:#252c22;background:transparent}.search-field input::placeholder{color:#62675d}.filters{display:flex;flex-wrap:wrap;justify-content:flex-end;gap:8px}.filters button,.empty-state button{min-height:44px;padding:0 16px;border:1px solid #a7aa98;color:#414b38;background:transparent;font-size:12px}.filters button[aria-pressed=true]{border-color:#414b38;color:#f6f4ee;background:#414b38}.results-line{min-height:48px;display:flex;align-items:center;justify-content:space-between;gap:12px;color:#62675d;font-size:12px}.results-line p{margin:0}.product-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:34px 18px}.catalog-disclaimer{margin:25px 0 0;color:#62675d;font-size:11px;line-height:1.6}.empty-state{padding:52px 20px;border:1px solid #a7aa98;text-align:center}.empty-state h2{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:32px;font-weight:500}.empty-state p{margin:10px 0 18px;color:#62675d;font-size:14px}.sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);white-space:nowrap;border:0}
@media(max-width:980px){.product-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.catalog-note{display:none}.catalog-tools{grid-template-columns:1fr}.search-field{max-width:none}.filters{justify-content:flex-start}}
@media(max-width:760px){.catalog-page{padding-block:24px 20px}.catalog-intro{display:block;margin-bottom:25px}.catalog-intro h1{max-width:11ch;font-size:clamp(42px,12vw,60px)}.intro-copy{max-width:42ch;font-size:14px}.catalog-tools{gap:14px;padding-block:14px}.filters button{flex:1 1 auto;padding-inline:12px}.results-line{align-items:flex-start;flex-direction:column;justify-content:center;gap:0;padding-block:8px}.product-grid{grid-template-columns:repeat(2,minmax(0,1fr));gap:25px 12px}}
@media(max-width:380px){.catalog-page{padding-top:18px}.catalog-intro h1{font-size:42px}.filters{gap:6px}.filters button{padding-inline:8px;font-size:11px}}
</style>
