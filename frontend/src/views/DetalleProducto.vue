<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { obtenerProducto } from '../services/catalogo'
import { agregarAlCarrito } from '../services/carrito'
import { clearSession, getSession } from '../services/auth'
import { crearMiReserva } from '../services/reservas'

const route = useRoute()
const router = useRouter()
const producto = ref(null)
const cargando = ref(true)
const reservando = ref(false)
const error = ref('')
const selectedColor = ref('')
const selectedSize = ref('')
const cantidad = ref(1)
const imagenActiva = ref(0)
const imagenFallida = ref(false)
const mensaje = ref('')
const tipoMensaje = ref('info')
const observacionesReserva = ref('')

const imagenes = computed(() => producto.value?.imagenes || [])
const imagenActual = computed(() => imagenes.value[imagenActiva.value]?.urlImagen || null)
const esIlustrativa = computed(() => /^imagen ilustrativa/i.test(imagenes.value[imagenActiva.value]?.textoAlternativo || ''))
watch(imagenActual, () => { imagenFallida.value = false })

const colores = computed(() => {
  const map = new Map()
  for (const v of (producto.value?.variantes || [])) {
    if (!v.color) continue
    if (!map.has(v.color)) map.set(v.color, { nombre: v.color, hex: v.colorHex || '#C0C9B7' })
  }
  return [...map.values()]
})

const tallasDisponibles = computed(() => {
  const map = new Map()
  for (const v of (producto.value?.variantes || [])) {
    if (selectedColor.value && v.color !== selectedColor.value) continue
    if (!map.has(v.talla)) map.set(v.talla, { talla: v.talla, stock: 0 })
    map.get(v.talla).stock += Number(v.stock || 0)
  }
  return [...map.values()]
})

const varianteSeleccionada = computed(() => {
  const vars = producto.value?.variantes || []
  return vars.find((v) => v.color === selectedColor.value && v.talla === selectedSize.value) || null
})

const precio = computed(() => varianteSeleccionada.value ? Number(varianteSeleccionada.value.precio) : null)
const stock = computed(() => varianteSeleccionada.value ? Number(varianteSeleccionada.value.stock || 0) : null)
const stockReservado = computed(() => varianteSeleccionada.value ? Number(varianteSeleccionada.value.stockReservado || 0) : 0)
const sinStock = computed(() => stock.value !== null && stock.value <= 0)

watch(colores, (c) => { if (c.length && !selectedColor.value) selectedColor.value = c[0].nombre })
watch(selectedColor, () => { selectedSize.value = ''; cantidad.value = 1; mensaje.value = '' })

async function cargar() {
  cargando.value = true
  error.value = ''
  mensaje.value = ''
  producto.value = null
  try {
    producto.value = await obtenerProducto(route.params.id)
    selectedColor.value = ''
    selectedSize.value = ''
    cantidad.value = 1
    imagenActiva.value = 0
  } catch (e) {
    error.value = e.message || 'No se pudo cargar el producto.'
  } finally {
    cargando.value = false
  }
}

function mostrarMensaje(texto, tipo = 'info') {
  mensaje.value = texto
  tipoMensaje.value = tipo
}

function agregar() {
  if (!varianteSeleccionada.value) {
    mostrarMensaje('Selecciona color y talla para continuar.', 'error')
    return
  }
  if (sinStock.value) {
    mostrarMensaje('La variante seleccionada no tiene existencias disponibles.', 'error')
    return
  }
  const qty = Math.max(1, Math.min(Math.floor(Number(cantidad.value) || 1), stock.value))
  const resultado = agregarAlCarrito({
    idVariante: varianteSeleccionada.value.idVariante,
    idProducto: producto.value.idProducto,
    nombre: producto.value.nombre,
    talla: varianteSeleccionada.value.talla,
    color: varianteSeleccionada.value.color,
    colorHex: varianteSeleccionada.value.colorHex,
    precio: varianteSeleccionada.value.precio,
    cantidad: qty,
    imagen: imagenActual.value,
    stock: stock.value,
  })
  if (!resultado.ok) {
    mostrarMensaje(
      resultado.reason === 'sin-stock'
        ? 'La variante se quedó sin existencias. Actualiza la página para consultar disponibilidad.'
        : 'No se pudo agregar esta variante. Revisa la talla, el color y el precio.',
      'error'
    )
    return
  }
  mostrarMensaje(
    resultado.persisted
      ? 'Producto agregado al carrito.'
      : 'Producto agregado al carrito de esta sesión. El navegador no permitió guardar los cambios.',
    'success'
  )
}

async function reservar() {
  if (!getSession()) {
    router.push({ name: 'inicio-sesion', query: { redirect: route.fullPath } })
    return
  }
  if (!varianteSeleccionada.value) {
    mostrarMensaje('Selecciona color y talla antes de reservar.', 'error')
    return
  }
  if (sinStock.value) {
    mostrarMensaje('La variante seleccionada no tiene existencias disponibles para reservar.', 'error')
    return
  }
  const qty = Math.floor(Number(cantidad.value) || 0)
  if (qty < 1 || qty > stock.value) {
    mostrarMensaje(`Ingresa una cantidad válida entre 1 y ${stock.value}.`, 'error')
    return
  }

  reservando.value = true
  try {
    const creada = await crearMiReserva({
      observaciones: observacionesReserva.value.trim() || null,
      detalles: [{ idVariante: varianteSeleccionada.value.idVariante, cantidad: qty }],
    })
    observacionesReserva.value = ''
    await cargar()
    mostrarMensaje(`Reserva #${creada.idReserva} creada en estado ${creada.estado}. Puedes consultarla en "Mis reservas".`, 'success')
  } catch (e) {
    if (e.status === 401) {
      clearSession()
      window.dispatchEvent(new Event('lefil-auth-change'))
      router.push({ name: 'inicio-sesion', query: { redirect: route.fullPath } })
      return
    }
    mostrarMensaje(e.message || 'No se pudo registrar la reserva.', 'error')
  } finally {
    reservando.value = false
  }
}

onMounted(cargar)
watch(() => route.params.id, cargar)
</script>

<template>
  <section class="product-detail" aria-labelledby="product-title">
    <nav class="breadcrumbs" aria-label="Ruta de navegación">
      <RouterLink :to="{ name: 'inicio' }">Inicio</RouterLink><span aria-hidden="true">/</span>
      <RouterLink :to="{ name: 'catalogo' }">Catálogo</RouterLink><span aria-hidden="true">/</span>
      <span aria-current="page">{{ producto?.nombre || 'Producto' }}</span>
    </nav>

    <p v-if="cargando" class="state-msg">Cargando producto…</p>
    <p v-else-if="error" class="state-msg state-error" role="alert">{{ error }}</p>

    <div v-else-if="producto" class="product-layout">
      <div class="product-gallery">
        <div class="product-art">
          <img v-if="imagenActual && !imagenFallida" :src="imagenActual" :alt="imagenes[imagenActiva]?.textoAlternativo || producto.nombre" decoding="async" class="main-photo" @error="imagenFallida = true">
          <div v-else class="photo-placeholder">
            <span class="placeholder-brand">LE-FIL</span>
            <span class="placeholder-name">{{ producto.nombre }}</span>
          </div>
          <span v-if="esIlustrativa && !imagenFallida" class="image-note">Imagen ilustrativa</span>
        </div>
        <div v-if="imagenes.length > 1" class="gallery-views">
          <button v-for="(img, i) in imagenes" :key="i" type="button" :aria-pressed="imagenActiva === i" @click="imagenActiva = i">
            <img v-if="img.urlImagen" :src="img.urlImagen" :alt="img.textoAlternativo || `Vista ${i+1}`" class="thumb">
            <span v-else>Vista {{ i + 1 }}</span>
          </button>
        </div>
      </div>

      <div class="product-info">
        <p class="eyebrow">{{ producto.categoria || 'LE-FIL' }} · {{ producto.publicoObjetivo || 'Colección' }}</p>
        <h1 id="product-title">{{ producto.nombre }}</h1>
        <p class="description">{{ producto.descripcion || 'Prenda LE-FIL con confección cuidada.' }}</p>

        <p class="price" v-if="precio != null">Bs {{ precio.toFixed(2) }}</p>
        <p class="price price-muted" v-else>Selecciona una variante para ver el precio</p>

        <fieldset class="option-group" v-if="colores.length">
          <legend>Color <span>{{ selectedColor || 'Selecciona' }}</span></legend>
          <div class="swatches">
            <button v-for="c in colores" :key="c.nombre" type="button" class="swatch"
              :class="{ active: selectedColor === c.nombre }"
              :style="{ '--swatch': c.hex || '#C0C9B7' }"
              :aria-label="c.nombre" :aria-pressed="selectedColor === c.nombre"
              @click="selectedColor = c.nombre">
              <span class="swatch-dot"></span>
            </button>
          </div>
        </fieldset>

        <fieldset class="option-group">
          <legend>Talla <span>{{ selectedSize || 'Selecciona una talla' }}</span></legend>
          <div class="sizes">
            <button v-for="t in tallasDisponibles" :key="t.talla" type="button"
              :aria-pressed="selectedSize === t.talla"
              :disabled="t.stock <= 0"
              :class="{ 'out': t.stock <= 0 }"
              @click="selectedSize = t.talla">
              {{ t.talla }}
            </button>
          </div>
          <p class="hint" v-if="!tallasDisponibles.length">No hay tallas activas para este color.</p>
        </fieldset>

        <div class="stock-box">
          <p v-if="stock === null">Selecciona color y talla para ver disponibilidad.</p>
          <p v-else-if="stock > 0" class="in-stock">
            Disponible para reservar: {{ stock }} unidad(es)
            <span v-if="stockReservado > 0" class="reserved-info"> ({{ stockReservado }} apartada(s) en reservas activas)</span>
          </p>
          <p v-else class="no-stock">Sin existencias disponibles para la variante seleccionada.</p>
        </div>

        <label class="qty-label">Cantidad
          <input class="qty-input" type="number" min="1" :max="Math.max(stock || 1, 1)" v-model.number="cantidad" :disabled="!varianteSeleccionada || sinStock">
        </label>

        <label class="obs-label">Observaciones para reserva (opcional)
          <input class="obs-input" type="text" maxlength="500" v-model.trim="observacionesReserva" placeholder="Ej: recogeré el sábado por la tarde" :disabled="!varianteSeleccionada || sinStock">
        </label>

        <p v-if="mensaje" class="msg" :class="`msg-${tipoMensaje}`" role="status">
          {{ mensaje }}
          <RouterLink v-if="tipoMensaje === 'success' && mensaje.includes('Reserva #')" :to="{ name: 'perfil', query: { tab: 'reservas' } }">Ver mis reservas</RouterLink>
        </p>

        <div class="actions">
          <button type="button" class="btn-primary" @click="agregar" :disabled="!varianteSeleccionada || sinStock || reservando">Agregar al carrito</button>
          <button type="button" class="btn-secondary" @click="reservar" :disabled="!varianteSeleccionada || sinStock || reservando">
            {{ reservando ? 'Reservando…' : 'Reservar ahora' }}
          </button>
        </div>
        <p class="sample-note">El precio y las existencias disponibles se validan nuevamente en el servidor considerando las reservas activas.</p>
      </div>
    </div>
  </section>
</template>

<style scoped>
.product-detail{max-width:1280px;margin:0 auto}
.breadcrumbs{display:flex;flex-wrap:wrap;gap:9px;margin:0 0 24px;color:#62675d;font-size:12px}
.breadcrumbs a{text-decoration:underline;text-underline-offset:3px}
.product-layout{display:grid;grid-template-columns:minmax(0,1.1fr) minmax(320px,.9fr);gap:clamp(28px,5vw,72px);align-items:start}
.product-art{position:relative;min-height:460px;aspect-ratio:1/1.08;display:grid;place-items:center;overflow:hidden;background:#E8E2D8}
.main-photo{width:100%;height:100%;object-fit:cover;display:block}
.image-note{position:absolute;top:12px;left:12px;padding:6px 10px;background:#F5F1E8;color:#263B30;font-size:11px;font-weight:700}
.photo-placeholder{width:100%;height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:10px;padding:24px;background:linear-gradient(180deg,#C0C9B7,#d9d6cc);color:#263B30;text-align:center}
.placeholder-brand{font-size:11px;font-weight:800;letter-spacing:3px}
.placeholder-name{font-family:"Cormorant Garamond",Georgia,serif;font-size:34px;line-height:1.1}
.gallery-views{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:10px;margin-top:12px}
.gallery-views button{aspect-ratio:1;border:1px solid #C0C9B7;background:#F5F1E8;padding:0;overflow:hidden;min-height:56px}
.gallery-views button[aria-pressed=true]{border-color:#263B30;box-shadow:inset 0 0 0 1px #263B30}
.thumb{width:100%;height:100%;object-fit:cover;display:block}
.eyebrow{margin:0 0 12px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px;text-transform:uppercase}
.product-info h1{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(40px,5vw,62px);font-weight:500;line-height:1}
.description{max-width:48ch;margin:18px 0;color:#52594c;font-size:14px;line-height:1.75}
.price{margin:18px 0 5px;font-size:26px;font-weight:800;color:#252525}
.price-muted{color:#78866B;font-size:16px;font-weight:600}
.option-group{margin:22px 0 0;padding:18px 0 0;border:0;border-top:1px solid #C0C9B7}
.option-group legend{width:100%;margin-bottom:12px;font-size:12px;font-weight:800}
.option-group legend span{float:right;color:#62675d;font-weight:500}
.swatches{display:flex;flex-wrap:wrap;gap:10px}
.swatch{width:42px;height:42px;border-radius:999px;border:2px solid #C0C9B7;background:transparent;padding:4px;display:grid;place-items:center}
.swatch.active{border-color:#263B30;box-shadow:0 0 0 2px #F5F1E8,0 0 0 4px #263B30}
.swatch-dot{width:100%;height:100%;border-radius:999px;background:var(--swatch);border:1px solid rgba(37,37,37,.15)}
.sizes{display:flex;flex-wrap:wrap;gap:10px}
.sizes button{min-width:48px;min-height:46px;padding:0 12px;border:1px solid #C0C9B7;background:transparent;color:#252525;font-size:12px}
.sizes button[aria-pressed=true]{border-color:#263B30;background:#263B30;color:#F5F1E8}
.sizes button.out{opacity:.45;text-decoration:line-through}
.stock-box{margin-top:18px;padding:12px 14px;border:1px solid #C0C9B7;font-size:13px;color:#52594c}
.in-stock{color:#263B30;font-weight:600;margin:0}
.reserved-info{font-weight:400;color:#62675d;font-size:12px}
.no-stock{color:#7a2e2e;font-weight:600;margin:0}
.qty-label,.obs-label{display:grid;gap:6px;margin-top:14px;font-size:12px;font-weight:800}
.qty-label{max-width:140px}
.qty-input,.obs-input{min-height:46px;padding:0 12px;border:1px solid #C0C9B7;background:#fff;font-size:14px;font-weight:400}
.actions{display:flex;flex-wrap:wrap;gap:10px;margin-top:18px}
.btn-primary{min-height:50px;padding:0 22px;border:0;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700}
.btn-primary:hover{background:#252525}
.btn-primary:disabled,.btn-secondary:disabled{opacity:.55;cursor:not-allowed}
.btn-secondary{min-height:50px;padding:0 22px;border:1px solid #263B30;background:transparent;color:#263B30;font-size:13px;font-weight:700}
.btn-secondary:hover:not(:disabled){background:#263B30;color:#F5F1E8}
.msg{margin:12px 0 0;padding:10px 12px;background:#F5F1E8;border:1px solid #C0C9B7;color:#263B30;font-size:13px;line-height:1.5}
.msg a{margin-left:8px;font-weight:700;text-decoration:underline}
.msg-error{background:#f8ecea;border-color:#e7c9c5;color:#7a2e2e}
.msg-success{background:#edf3ec;border-color:#9fb499;color:#263B30}
.sample-note{margin:14px 0 0;color:#62675d;font-size:11px;line-height:1.6}
.hint{margin:8px 0 0;color:#62675d;font-size:12px}
.state-msg{padding:40px 16px;text-align:center;color:#52594c}
.state-error{color:#7a2e2e;background:#f8ecea;border:1px solid #e7c9c5}
@media(max-width:900px){.product-layout{grid-template-columns:1fr}.product-art{min-height:340px}}
</style>
