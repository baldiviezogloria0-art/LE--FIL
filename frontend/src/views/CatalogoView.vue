<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import ProductoCard from '../components/ProductoCard.vue'
import { listarCategorias, listarProductos } from '../services/catalogo'
import { referenciasConImagen } from '../data/coleccionDemo'

const route = useRoute()
const productos = ref([])
const categorias = ref([])
const cargando = ref(true)
const error = ref('')
const query = ref('')
const categoriaSeleccionada = ref('Todas')
const generoSeleccionado = ref('Todos')
const tallaSeleccionada = ref('Todas')
const colorSeleccionado = ref('Todos')
const orden = ref('nombre')
const precioMin = ref('')
const precioMax = ref('')
const pagina = ref(1)
const porPagina = 8

function aplicarQuery() {
  const q = route.query || {}
  if (typeof q.q === 'string') query.value = q.q
  if (typeof q.categoria === 'string' && q.categoria) categoriaSeleccionada.value = q.categoria
  if (typeof q.genero === 'string' && q.genero) generoSeleccionado.value = q.genero
}
aplicarQuery()
watch(() => route.query, () => { aplicarQuery(); pagina.value = 1 }, { deep: true })

const categoriasFiltro = computed(() => {
  const names = new Set(categorias.value.map(c => c.nombre))
  productos.value.forEach(p => p.categoria && names.add(p.categoria))
  return ['Todas', ...[...names]]
})

const tallasFiltro = computed(() => {
  const s = new Set()
  productos.value.forEach(p => (p.variantes||[]).forEach(v => v.talla && s.add(v.talla)))
  return ['Todas', ...[...s]]
})
const coloresFiltro = computed(() => {
  const s = new Set()
  productos.value.forEach(p => (p.variantes||[]).forEach(v => v.color && s.add(v.color)))
  return ['Todos', ...[...s]]
})

function precioDe(p) {
  const vals = (p.variantes || []).map(v => Number(v.precio)).filter(n => !Number.isNaN(n))
  return vals.length ? Math.min(...vals) : null
}

const filtrados = computed(() => {
  const q = query.value.trim().toLocaleLowerCase('es')
  let list = productos.value.filter((p) => {
    const nombreCat = p.categoria || ''
    const matchCat = categoriaSeleccionada.value === 'Todas' || nombreCat === categoriaSeleccionada.value
    const gen = (p.publicoObjetivo || '').toUpperCase()
    const matchGen = generoSeleccionado.value === 'Todos' ||
      (generoSeleccionado.value === 'Masculino' && gen === 'MASCULINO') ||
      (generoSeleccionado.value === 'Femenino' && gen === 'FEMENINO') ||
      (generoSeleccionado.value === 'Unisex' && gen === 'UNISEX')
    const vars = p.variantes || []
    const matchTalla = tallaSeleccionada.value === 'Todas' || vars.some(v => v.talla === tallaSeleccionada.value)
    const matchColor = colorSeleccionado.value === 'Todos' || vars.some(v => v.color === colorSeleccionado.value)
    const pr = precioDe(p)
    const min = precioMin.value === '' ? null : Number(precioMin.value)
    const max = precioMax.value === '' ? null : Number(precioMax.value)
    const matchPrecio = (min === null || (pr !== null && pr >= min)) && (max === null || (pr !== null && pr <= max))
    const texto = `${p.nombre || ''} ${nombreCat} ${vars.map(v=>v.color).join(' ')} ${p.publicoObjetivo||''}`.toLocaleLowerCase('es')
    return matchCat && matchGen && matchTalla && matchColor && matchPrecio && (!q || texto.includes(q))
  })
  list = [...list].sort((a,b) => {
    if (orden.value === 'precio-asc') return (precioDe(a) ?? 1e9) - (precioDe(b) ?? 1e9)
    if (orden.value === 'precio-desc') return (precioDe(b) ?? -1) - (precioDe(a) ?? -1)
    return (a.nombre||'').localeCompare(b.nombre||'', 'es')
  })
  return list
})

const totalPaginas = computed(() => Math.max(1, Math.ceil(filtrados.value.length / porPagina)))
const paginaActual = computed(() => Math.min(pagina.value, totalPaginas.value))
const paginados = computed(() => {
  const start = (paginaActual.value - 1) * porPagina
  return filtrados.value.slice(start, start + porPagina)
})
watch([query,categoriaSeleccionada,generoSeleccionado,tallaSeleccionada,colorSeleccionado,orden,precioMin,precioMax], () => { pagina.value = 1 })

const demoFiltrados = computed(() => {
  const q = query.value.trim().toLocaleLowerCase('es')
  return referenciasConImagen.filter(p => {
    const matchCat = categoriaSeleccionada.value === 'Todas' || p.categoria === categoriaSeleccionada.value
    const matchGen = generoSeleccionado.value === 'Todos' || p.genero === generoSeleccionado.value
    const matchTalla = tallaSeleccionada.value === 'Todas' || p.tallas.includes(tallaSeleccionada.value)
    const matchColor = colorSeleccionado.value === 'Todos' || p.colores.some(c => c.nombre === colorSeleccionado.value)
    const min = precioMin.value === '' ? null : Number(precioMin.value)
    const max = precioMax.value === '' ? null : Number(precioMax.value)
    const matchPrecio = (min === null || p.precio >= min) && (max === null || p.precio <= max)
    const texto = `${p.nombre} ${p.categoria} ${p.genero} ${p.colores.map(c=>c.nombre).join(' ')}`.toLocaleLowerCase('es')
    return matchCat && matchGen && matchTalla && matchColor && matchPrecio && (!q || texto.includes(q))
  })
})

async function cargar() {
  cargando.value = true
  error.value = ''
  try {
    const [prods, cats] = await Promise.all([
      listarProductos(),
      listarCategorias().catch(() => []),
    ])
    productos.value = Array.isArray(prods) ? prods : []
    categorias.value = Array.isArray(cats) ? cats : []
  } catch (e) {
    error.value = e.message || 'No se pudo cargar el catálogo real. Se muestran referencias de demostración.'
  } finally {
    cargando.value = false
  }
}

function limpiar() {
  query.value = ''; categoriaSeleccionada.value = 'Todas'; generoSeleccionado.value = 'Todos'
  tallaSeleccionada.value = 'Todas'; colorSeleccionado.value = 'Todos'; orden.value = 'nombre'
  precioMin.value = ''; precioMax.value = ''; pagina.value = 1
}

onMounted(cargar)
</script>

<template>
  <section class="catalog-page" aria-labelledby="catalog-title">
    <div class="catalog-intro">
      <div>
        <p class="eyebrow">COLECCIÓN LE-FIL</p>
        <h1 id="catalog-title">Prendas para vivir a tu ritmo.</h1>
        <p class="intro-copy">Conjuntos y pijamas para hombre y mujer. Filtra por género, talla, color y precio.</p>
      </div>
    </div>

    <div class="catalog-tools">
      <label class="search-field">
        <span class="sr-only">Buscar</span>
        <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="10" cy="10" r="6"/><path d="m15 15 6 6"/></svg>
        <input v-model="query" type="search" placeholder="Buscar una prenda…" autocomplete="off">
      </label>
      <div class="filters" role="group" aria-label="Categoría">
        <button v-for="item in categoriasFiltro" :key="item" type="button" :aria-pressed="categoriaSeleccionada === item" @click="categoriaSeleccionada = item">
          {{ item === 'Todas' ? 'Todas' : item }}
        </button>
      </div>
    </div>

    <div class="extra-filters">
      <label>Género
        <select v-model="generoSeleccionado"><option>Todos</option><option>Masculino</option><option>Femenino</option><option>Unisex</option></select>
      </label>
      <label>Talla
        <select v-model="tallaSeleccionada"><option v-for="t in tallasFiltro" :key="t" :value="t">{{ t }}</option></select>
      </label>
      <label>Color
        <select v-model="colorSeleccionado"><option v-for="c in coloresFiltro" :key="c" :value="c">{{ c }}</option></select>
      </label>
      <label>Precio mín. <input v-model="precioMin" type="number" min="0" placeholder="0"></label>
      <label>Precio máx. <input v-model="precioMax" type="number" min="0" placeholder="999"></label>
      <label>Ordenar
        <select v-model="orden"><option value="nombre">Nombre</option><option value="precio-asc">Precio: menor a mayor</option><option value="precio-desc">Precio: mayor a menor</option></select>
      </label>
      <button type="button" class="clear-btn" @click="limpiar">Limpiar</button>
    </div>

    <div class="results-line">
      <p role="status">{{ filtrados.length }} producto(s) reales</p>
      <p v-if="filtrados.length">Página {{ paginaActual }} de {{ totalPaginas }}</p>
    </div>

    <p v-if="cargando" class="state-msg">Cargando catálogo…</p>
    <p v-if="error" class="state-msg state-error" role="alert">{{ error }}</p>

    <div v-if="!cargando && paginados.length" class="product-grid">
      <ProductoCard v-for="producto in paginados" :key="'r-'+producto.idProducto" :producto="producto" />
    </div>
    <div v-else-if="!cargando && !error" class="empty-state">
      <h2>No hay productos reales para mostrar</h2>
      <p>Cuando se registren productos en el sistema, aparecerán aquí automáticamente.</p>
    </div>

    <nav v-if="totalPaginas > 1 && paginados.length" class="pagination" aria-label="Paginación">
      <button type="button" :disabled="paginaActual <= 1" @click="pagina = paginaActual - 1">Anterior</button>
      <span>{{ paginaActual }} / {{ totalPaginas }}</span>
      <button type="button" :disabled="paginaActual >= totalPaginas" @click="pagina = paginaActual + 1">Siguiente</button>
    </nav>

    <div class="demo-section">
      <div class="demo-head">
        <div>
          <p class="eyebrow">REFERENCIA DE COLECCIÓN</p>
          <h2>Conjuntos y pijamas LE-FIL</h2>
          <p class="demo-note">Modelos de referencia (demostración). Sirven para visualizar la colección; no corresponden a inventario real ni permiten compra/reserva.</p>
        </div>
      </div>
      <div class="product-grid">
        <ProductoCard v-for="producto in demoFiltrados" :key="producto.id" :producto="producto" />
      </div>
      <p v-if="!demoFiltrados.length" class="state-msg">No hay referencias que coincidan con los filtros.</p>
    </div>
  </section>
</template>

<style scoped>
.catalog-page{max-width:1280px;margin:0 auto;padding-block:clamp(20px,4vw,48px) 28px}
.catalog-intro{display:flex;align-items:flex-end;justify-content:space-between;gap:30px;margin-bottom:28px}
.eyebrow{margin:0 0 12px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2.5px}
.catalog-intro h1{max-width:13ch;margin:0;color:#252525;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(44px,6vw,72px);font-weight:500;line-height:.98;letter-spacing:-1.5px}
.intro-copy{max-width:54ch;margin:15px 0 0;color:#52594c;font-size:15px;line-height:1.7}
.catalog-tools{display:grid;grid-template-columns:minmax(230px,1fr) auto;align-items:center;gap:18px 24px;padding-block:18px;border-top:1px solid #C0C9B7;border-bottom:1px solid #C0C9B7}
.search-field{position:relative;max-width:410px}
.search-field svg{position:absolute;top:50%;left:14px;width:18px;height:18px;transform:translateY(-50%);fill:none;stroke:#263B30;stroke-width:1.7;pointer-events:none}
.search-field input{width:100%;min-height:48px;padding:0 14px 0 43px;border:1px solid #C0C9B7;background:transparent}
.filters{display:flex;flex-wrap:wrap;justify-content:flex-end;gap:8px}
.filters button,.empty-state button,.pagination button,.clear-btn{min-height:44px;padding:0 16px;border:1px solid #C0C9B7;color:#263B30;background:transparent;font-size:12px}
.filters button[aria-pressed=true]{border-color:#263B30;color:#F5F1E8;background:#263B30}
.extra-filters{display:grid;grid-template-columns:repeat(7,minmax(0,1fr));gap:12px;margin-top:16px;align-items:end}
.extra-filters label{display:grid;gap:6px;font-size:12px;font-weight:700;color:#252525}
.extra-filters select,.extra-filters input{min-height:44px;padding:0 10px;border:1px solid #C0C9B7;background:#fff;font-size:13px}
.clear-btn{align-self:end}
.results-line{min-height:48px;display:flex;align-items:center;justify-content:space-between;gap:12px;color:#62675d;font-size:12px}
.results-line p{margin:0}
.product-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:34px 18px}
.state-msg{padding:28px 16px;text-align:center;color:#52594c}
.state-error{color:#7a2e2e;background:#f8ecea;border:1px solid #e7c9c5}
.empty-state{padding:40px 20px;border:1px solid #C0C9B7;text-align:center;margin-bottom:10px}
.empty-state h2{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:30px;font-weight:500}
.empty-state p{margin:10px 0 0;color:#62675d;font-size:14px}
.pagination{display:flex;justify-content:center;align-items:center;gap:16px;margin-top:28px}
.pagination button:disabled{opacity:.45}
.demo-section{margin-top:48px;padding-top:28px;border-top:1px solid #C0C9B7}
.demo-head{margin-bottom:20px}
.demo-head h2{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(30px,4vw,44px);font-weight:500;color:#252525}
.demo-note{margin:8px 0 0;color:#62675d;font-size:13px;line-height:1.6;max-width:70ch}
.sr-only{position:absolute;width:1px;height:1px;padding:0;margin:-1px;overflow:hidden;clip:rect(0,0,0,0);white-space:nowrap;border:0}
@media(max-width:1200px){.extra-filters{grid-template-columns:repeat(4,minmax(0,1fr))}}
@media(max-width:980px){.product-grid{grid-template-columns:repeat(3,minmax(0,1fr))}.catalog-tools{grid-template-columns:1fr}.filters{justify-content:flex-start}}
@media(max-width:760px){.catalog-intro{display:block}.extra-filters{grid-template-columns:repeat(2,minmax(0,1fr))}.product-grid{grid-template-columns:repeat(2,minmax(0,1fr));gap:25px 12px}}
@media(max-width:480px){.extra-filters{grid-template-columns:1fr}}
</style>
