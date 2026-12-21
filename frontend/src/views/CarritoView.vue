<script setup>
import { computed, ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import {
  actualizarCantidad,
  construirDetallesReserva,
  eliminarDelCarrito,
  sincronizarItemConCatalogo,
  usarCarrito,
  vaciarCarrito,
} from '../services/carrito'
import { listarProductos } from '../services/catalogo'
import { clearSession, getSession } from '../services/auth'
import { crearMiReserva } from '../services/reservas'

const router = useRouter()
const { state, subtotal, totalItems } = usarCarrito()
const envio = computed(() => 0)
const total = computed(() => subtotal.value + envio.value)
const aviso = ref('')
const tipoAviso = ref('info')
const observaciones = ref('')
const procesando = ref(false)
const validandoStock = ref(false)
const reservaCreada = ref(null)

function formato(n) {
  return `Bs ${Number(n).toFixed(2)}`
}

function setAviso(texto, tipo = 'info') {
  aviso.value = texto
  tipoAviso.value = tipo
}

function cambiarCantidad(idVariante, cantidad) {
  const resultado = actualizarCantidad(idVariante, cantidad)
  if (!resultado.ok) {
    setAviso(
      resultado.reason === 'sin-stock'
        ? 'Esta variante no tiene unidades disponibles. Elimina el producto o consulta el catálogo.'
        : 'Ingresa una cantidad válida para este producto.',
      'error'
    )
  } else if (resultado.persisted === false) {
    setAviso('No se pudieron guardar los cambios en este navegador. El carrito estará disponible mientras esta pestaña siga abierta.', 'info')
  } else {
    aviso.value = ''
  }
}

function quitar(idVariante) {
  const resultado = eliminarDelCarrito(idVariante)
  if (resultado.ok && resultado.persisted === false) {
    setAviso('El producto se quitó de esta sesión, pero no se pudo guardar el cambio en el navegador.', 'info')
  } else {
    aviso.value = ''
  }
}

async function verificarExistencias() {
  if (!state.items.length) return
  validandoStock.value = true
  try {
    const productos = await listarProductos()
    const mapaVariantes = new Map()
    for (const p of productos || []) {
      for (const v of p.variantes || []) {
        mapaVariantes.set(String(v.idVariante), v)
      }
    }
    let ajustes = 0
    for (const item of [...state.items]) {
      const real = mapaVariantes.get(String(item.idVariante))
      if (!real) {
        sincronizarItemConCatalogo({ idVariante: item.idVariante, stock: 0 })
        ajustes++
        continue
      }
      const cambioPrecio = Number(item.precio) !== Number(real.precio)
      const cambioStock = item.stock !== real.stock || item.cantidad > real.stock
      if (cambioPrecio || cambioStock) ajustes++
      sincronizarItemConCatalogo(real)
    }
    if (ajustes > 0) {
      setAviso('Se actualizaron precios o existencias del carrito según la información vigente del catálogo.', 'info')
    } else {
      setAviso('Todas las prendas del carrito tienen existencias y precios actualizados.', 'success')
    }
  } catch (e) {
    setAviso(e.message || 'No se pudo verificar el inventario en el servidor.', 'error')
  } finally {
    validandoStock.value = false
  }
}

async function convertirEnReserva() {
  reservaCreada.value = null
  if (!getSession()) {
    router.push({ name: 'inicio-sesion', query: { redirect: '/carrito' } })
    return
  }
  const detalles = construirDetallesReserva(state.items)
  if (!detalles.length) {
    setAviso('Tu carrito no tiene variantes válidas para reservar.', 'error')
    return
  }
  if (state.items.some((i) => i.sinStock || (i.stock != null && i.stock <= 0))) {
    setAviso('Retira del carrito las prendas sin stock disponible antes de reservar.', 'error')
    return
  }

  procesando.value = true
  try {
    const creada = await crearMiReserva({
      observaciones: observaciones.value.trim() || null,
      detalles,
    })
    reservaCreada.value = creada
    observaciones.value = ''
    vaciarCarrito()
    setAviso(`Reserva #${creada.idReserva} registrada en estado ${creada.estado}. Los precios e inventario fueron validados por el servidor.`, 'success')
  } catch (e) {
    if (e.status === 401) {
      clearSession()
      window.dispatchEvent(new Event('lefil-auth-change'))
      router.push({ name: 'inicio-sesion', query: { redirect: '/carrito' } })
      return
    }
    setAviso(e.message || 'No se pudo registrar la reserva.', 'error')
  } finally {
    procesando.value = false
  }
}
</script>

<template>
  <section class="cart-page">
    <p class="eyebrow">LE-FIL</p>
    <h1>Tu carrito</h1>
    <p v-if="aviso" class="cart-alert" :class="`alert-${tipoAviso}`" role="status">
      {{ aviso }}
      <RouterLink v-if="reservaCreada" :to="{ name: 'perfil', query: { tab: 'reservas' } }">Ir a Mis reservas</RouterLink>
    </p>
    <p class="lead" v-if="totalItems">{{ totalItems }} {{ totalItems === 1 ? 'prenda' : 'prendas' }} seleccionada(s).</p>

    <div v-if="!state.items.length" class="empty">
      <p v-if="reservaCreada">Tu reserva #{{ reservaCreada.idReserva }} quedó registrada por un total de {{ formato(reservaCreada.total) }}.</p>
      <p v-else>Tu carrito está vacío.</p>
      <div class="empty-actions">
        <RouterLink class="btn-primary" :to="{ name: 'catalogo' }">Explorar colección</RouterLink>
        <RouterLink v-if="reservaCreada" class="btn-secondary" :to="{ name: 'perfil', query: { tab: 'reservas' } }">Ver mis reservas</RouterLink>
      </div>
    </div>

    <div v-else class="cart-layout">
      <div class="cart-items">
        <article v-for="item in state.items" :key="item.idVariante" class="cart-item" :class="{ 'item-out': item.sinStock || item.stock === 0 }">
          <div class="item-media">
            <img v-if="item.imagen" :src="item.imagen" :alt="item.nombre" loading="lazy">
            <div v-else class="media-fallback">LE-FIL</div>
          </div>
          <div class="item-info">
            <h2>{{ item.nombre }}</h2>
            <p class="meta">Talla: {{ item.talla }} · Color: {{ item.color }}</p>
            <p class="price">{{ formato(item.precio) }}</p>
            <div class="qty-row">
              <label class="qty-label">Cantidad
                <div class="qty-control">
                  <button type="button" @click="cambiarCantidad(item.idVariante, item.cantidad - 1)" :aria-label="`Disminuir cantidad de ${item.nombre}`" :disabled="item.cantidad <= 1">−</button>
                  <input type="number" min="1" :max="item.stock ?? 999" :value="item.cantidad" :aria-label="`Cantidad de ${item.nombre}`" @change="cambiarCantidad(item.idVariante, $event.target.value)">
                  <button type="button" @click="cambiarCantidad(item.idVariante, item.cantidad + 1)" :aria-label="`Aumentar cantidad de ${item.nombre}`" :disabled="item.stock != null && item.cantidad >= item.stock">+</button>
                </div>
              </label>
              <button type="button" class="remove" @click="quitar(item.idVariante)">Eliminar</button>
            </div>
            <p v-if="item.stock != null" class="stock-note" :class="{ 'no-stock': item.stock <= 0 }">
              {{ item.stock > 0 ? `Disponibles: ${item.stock}` : 'Sin stock disponible' }}
            </p>
          </div>
          <div class="item-total">{{ formato(item.precio * item.cantidad) }}</div>
        </article>
      </div>

      <aside class="cart-summary">
        <h2>Resumen</h2>
        <div class="sum-row"><span>Subtotal referencial</span><strong>{{ formato(subtotal) }}</strong></div>
        <div class="sum-row"><span>Envío</span><span>Se coordina</span></div>
        <div class="sum-row total"><span>Total estimado</span><strong>{{ formato(total) }}</strong></div>

        <label class="obs-label">Observaciones de reserva (opcional)
          <textarea v-model.trim="observaciones" rows="2" maxlength="500" placeholder="Horario preferido de recojo u observaciones"></textarea>
        </label>

        <button type="button" class="btn-primary" @click="convertirEnReserva" :disabled="procesando || validandoStock">
          {{ procesando ? 'Registrando reserva…' : 'Solicitar reserva' }}
        </button>
        <button type="button" class="btn-secondary" @click="verificarExistencias" :disabled="validandoStock || procesando">
          {{ validandoStock ? 'Verificando…' : 'Actualizar precios y stock' }}
        </button>
        <RouterLink class="continue-link" :to="{ name: 'catalogo' }">Continuar explorando el catálogo</RouterLink>

        <p class="note">El servidor valida precios vigentes, cantidades y existencias libres antes de registrar la reserva en estado PENDIENTE.</p>
        <p class="note small">No se procesan pagos en línea. La venta y el pago se registran en tienda por el personal autorizado.</p>
      </aside>
    </div>
  </section>
</template>

<style scoped>
.cart-page{max-width:1200px;margin:0 auto;padding:20px 0}
.eyebrow{margin:0 0 8px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(38px,6vw,60px);font-weight:500}
.lead{color:#52594c;margin:10px 0 24px}
.cart-alert{margin:14px 0;padding:12px 14px;border:1px solid #9b5b35;background:#fff8ef;color:#603a24;font-size:13px;line-height:1.5}
.cart-alert a{margin-left:8px;font-weight:700;text-decoration:underline}
.alert-error{border-color:#e7c9c5;background:#f8ecea;color:#7a2e2e}
.alert-success{border-color:#9fb499;background:#edf3ec;color:#263B30}
.empty{padding:50px 20px;border:1px solid #C0C9B7;text-align:center;background:#fff}
.empty p{margin:0 0 16px;color:#52594c}
.empty-actions{display:flex;flex-wrap:wrap;justify-content:center;gap:10px}
.cart-layout{display:grid;grid-template-columns:1fr 360px;gap:32px;align-items:start;margin-top:24px}
.cart-items{display:grid;gap:16px}
.cart-item{display:grid;grid-template-columns:120px 1fr auto;gap:18px;padding:16px;border:1px solid #C0C9B7;background:#fff}
.item-out{border-color:#e7c9c5;background:#fdf8f7}
.item-media{width:120px;aspect-ratio:4/5;background:#E8E2D8;overflow:hidden}
.item-media img{width:100%;height:100%;object-fit:cover;display:block}
.media-fallback{width:100%;height:100%;display:grid;place-items:center;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
.item-info h2{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:28px;font-weight:500}
.meta{margin:6px 0;color:#62675d;font-size:13px}
.price{margin:6px 0;font-weight:700}
.qty-row{display:flex;align-items:end;gap:16px;flex-wrap:wrap;margin-top:10px}
.qty-label{font-size:12px;font-weight:700;display:grid;gap:6px}
.qty-control{display:inline-flex;border:1px solid #C0C9B7}
.qty-control button{width:40px;min-height:40px;border:0;background:#F5F1E8;color:#263B30;font-size:18px}
.qty-control button:disabled{opacity:.45;cursor:not-allowed}
.qty-control input{width:56px;min-height:40px;border:0;border-left:1px solid #C0C9B7;border-right:1px solid #C0C9B7;text-align:center;background:#fff}
.remove{min-height:40px;border:0;background:transparent;color:#7a2e2e;text-decoration:underline;font-size:13px}
.stock-note{margin:8px 0 0;font-size:12px;color:#78866B}
.stock-note.no-stock{color:#7a2e2e;font-weight:700}
.item-total{font-weight:800;white-space:nowrap}
.cart-summary{padding:24px;border:1px solid #C0C9B7;background:#fff;position:sticky;top:20px}
.cart-summary h2{margin:0 0 16px;font-family:"Cormorant Garamond",Georgia,serif;font-size:30px;font-weight:500}
.sum-row{display:flex;justify-content:space-between;gap:16px;padding:10px 0;border-bottom:1px solid #E8E2D8;font-size:14px}
.sum-row.total{font-size:16px;border-bottom:0;padding-top:14px}
.obs-label{display:grid;gap:6px;margin-top:14px;font-size:12px;font-weight:700;color:#252525}
.obs-label textarea{padding:8px 10px;border:1px solid #C0C9B7;background:#F5F1E8;font:inherit;font-size:13px;font-weight:400;resize:vertical}
.note{margin:16px 0 0;font-size:12px;color:#62675d;line-height:1.6}
.note.small{margin-top:10px}
.btn-primary{min-height:48px;display:inline-flex;align-items:center;justify-content:center;padding:0 22px;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700;text-decoration:none;border:0;margin-top:14px;width:100%}
.btn-primary:hover:not(:disabled){background:#252525}
.btn-secondary{min-height:44px;display:inline-flex;align-items:center;justify-content:center;padding:0 18px;background:transparent;color:#263B30;font-size:13px;font-weight:700;text-decoration:none;border:1px solid #263B30;margin-top:10px;width:100%}
.btn-secondary:hover:not(:disabled){background:#F5F1E8}
.btn-primary:disabled,.btn-secondary:disabled{opacity:.55;cursor:not-allowed}
.continue-link{display:block;text-align:center;margin-top:14px;font-size:13px;text-decoration:underline;text-underline-offset:4px}
@media(max-width:980px){.cart-layout{grid-template-columns:1fr}}
@media(max-width:640px){.cart-item{grid-template-columns:96px 1fr}.item-media{width:96px}.item-total{grid-column:2}}
</style>
