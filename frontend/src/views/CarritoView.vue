<script setup>
import { computed, ref } from 'vue'
import { RouterLink } from 'vue-router'
import { actualizarCantidad, eliminarDelCarrito, usarCarrito } from '../services/carrito'

const { state, subtotal, totalItems } = usarCarrito()
const envio = computed(() => 0)
const total = computed(() => subtotal.value + envio.value)
const aviso = ref('')

function formato(n) {
  return `Bs ${Number(n).toFixed(2)}`
}

function cambiarCantidad(idVariante, cantidad) {
  const resultado = actualizarCantidad(idVariante, cantidad)
  if (!resultado.ok) {
    aviso.value = resultado.reason === 'sin-stock'
      ? 'Esta variante no tiene unidades disponibles. Elimina el producto o consulta el catálogo.'
      : 'Ingresa una cantidad válida para este producto.'
  } else {
    aviso.value = resultado.persisted === false
      ? 'No se pudieron guardar los cambios en este navegador. El carrito estará disponible mientras esta pestaña siga abierta.'
      : ''
  }
}

function quitar(idVariante) {
  const resultado = eliminarDelCarrito(idVariante)
  aviso.value = resultado.ok && resultado.persisted === false
    ? 'El producto se quitó de esta sesión, pero no se pudo guardar el cambio en el navegador.'
    : ''
}
</script>

<template>
  <section class="cart-page">
    <p class="eyebrow">LE-FIL</p>
    <h1>Tu carrito</h1>
    <p v-if="aviso" class="cart-alert" role="status">{{ aviso }}</p>
    <p class="lead" v-if="totalItems">{{ totalItems }} {{ totalItems === 1 ? 'prenda' : 'prendas' }} seleccionada(s).</p>

    <div v-if="!state.items.length" class="empty">
      <p>Tu carrito está vacío.</p>
      <RouterLink class="btn-primary" :to="{ name: 'catalogo' }">Explorar colección</RouterLink>
    </div>

    <div v-else class="cart-layout">
      <div class="cart-items">
        <article v-for="item in state.items" :key="item.idVariante" class="cart-item">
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
            <p v-if="item.stock != null" class="stock-note">{{ item.stock > 0 ? `Disponibles: ${item.stock}` : 'Sin stock' }}</p>
          </div>
          <div class="item-total">{{ formato(item.precio * item.cantidad) }}</div>
        </article>
      </div>

      <aside class="cart-summary">
        <h2>Resumen</h2>
        <div class="sum-row"><span>Subtotal</span><strong>{{ formato(subtotal) }}</strong></div>
        <div class="sum-row"><span>Envío</span><span>Se coordina</span></div>
        <div class="sum-row total"><span>Total</span><strong>{{ formato(total) }}</strong></div>
        <p class="note">La disponibilidad y el precio se validan nuevamente al confirmar la operación en el sistema.</p>
        <RouterLink class="btn-primary" :to="{ name: 'catalogo' }">Continuar comprando</RouterLink>
        <p class="note small">El pago/confirmación en línea depende del flujo habilitado. Puedes reservar o coordinar la compra con el equipo LE-FIL.</p>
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
.empty{padding:50px 20px;border:1px solid #C0C9B7;text-align:center;background:#fff}
.empty p{margin:0 0 16px;color:#52594c}
.cart-layout{display:grid;grid-template-columns:1fr 340px;gap:32px;align-items:start;margin-top:24px}
.cart-items{display:grid;gap:16px}
.cart-item{display:grid;grid-template-columns:120px 1fr auto;gap:18px;padding:16px;border:1px solid #C0C9B7;background:#fff}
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
.item-total{font-weight:800;white-space:nowrap}
.cart-summary{padding:24px;border:1px solid #C0C9B7;background:#fff;position:sticky;top:20px}
.cart-summary h2{margin:0 0 16px;font-family:"Cormorant Garamond",Georgia,serif;font-size:30px;font-weight:500}
.sum-row{display:flex;justify-content:space-between;gap:16px;padding:10px 0;border-bottom:1px solid #E8E2D8;font-size:14px}
.sum-row.total{font-size:16px;border-bottom:0;padding-top:14px}
.note{margin:16px 0 0;font-size:12px;color:#62675d;line-height:1.6}
.note.small{margin-top:12px}
.btn-primary{min-height:50px;display:inline-flex;align-items:center;justify-content:center;padding:0 22px;background:#263B30;color:#F5F1E8;font-size:13px;font-weight:700;text-decoration:none;border:0;margin-top:16px;width:100%}
.btn-primary:hover{background:#252525}
@media(max-width:980px){.cart-layout{grid-template-columns:1fr}}
@media(max-width:640px){.cart-item{grid-template-columns:96px 1fr}.item-media{width:96px}.item-total{grid-column:2}}
</style>
