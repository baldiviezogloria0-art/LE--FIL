<script setup>
import { computed, onMounted, reactive, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { clearSession, getSession, hasPermission, isStaff } from '../services/auth'
import {
  actualizarCategoria,
  actualizarPago,
  actualizarProducto,
  actualizarReservaOperativa,
  actualizarVariante,
  cambiarEstadoProducto,
  cambiarEstadoUsuario,
  cambiarRolUsuario,
  crearCategoria,
  crearCliente,
  crearProducto,
  crearUsuario,
  crearVariante,
  crearVenta,
  eliminarCategoria,
  eliminarProducto,
  eliminarVariante,
  listarCategoriasAdmin,
  listarClientes,
  listarColoresAdmin,
  listarInventarios,
  listarMarcasAdmin,
  listarMovimientos,
  listarPagosAdmin,
  listarProductosAdmin,
  listarReservasOperativas,
  listarRoles,
  listarTallasAdmin,
  listarUbicacionesAdmin,
  listarUsuarios,
  listarVariantesAdmin,
  listarVentas,
  obtenerResumen,
  registrarAjusteInventario,
  reporteCompras,
  reporteMovimientos,
  reportePagos,
  reporteReservas,
  reporteVentas,
} from '../services/admin'
import { seccionesAdmin } from '../services/permisosAdmin'
import {
  agregarLinea,
  construirVenta,
  lineasDesdeReserva,
  quitarLinea,
  reservaConvertible,
  reservasConvertibles,
  totalEstimado,
} from '../services/ventasAdmin'

const router = useRouter()
const sesion = ref(getSession())

const secciones = computed(() => seccionesAdmin(sesion.value))

const tab = ref('')
const cargando = ref(false)
const aviso = ref('')
const tipoAviso = ref('success')

const resumen = ref(null)
const usuarios = ref([])
const roles = ref([])
const clientes = ref([])
const categorias = ref([])
const productos = ref([])
const variantes = ref([])
const marcas = ref([])
const tallas = ref([])
const colores = ref([])
const ubicaciones = ref([])
const reservas = ref([])
const ventas = ref([])
const pagos = ref([])
const inventarios = ref([])
const movimientos = ref([])
const reporteDatos = ref([])
const reporteTipo = ref('ventas')
const filtrosReporte = reactive({ desde: '', hasta: '', estado: '' })

// Formularios
const formUsuario = reactive({ nombres: '', apellidos: '', correo: '', contrasena: '', telefono: '', idRol: '' })
const formCliente = reactive({ nombres: '', apellidos: '', correo: '', contrasena: '', telefono: '', documentoIdentidad: '', observaciones: '' })
const formCategoria = reactive({ idCategoria: null, nombre: '', descripcion: '', estado: 'ACTIVO' })
const formProducto = reactive({ idProducto: null, idCategoria: '', idMarca: '', nombre: '', descripcion: '', publicoObjetivo: 'UNISEX', estado: 'ACTIVO' })
const formVariante = reactive({ idVariante: null, idProducto: '', idTalla: '', idColor: '', sku: '', precio: 0, costo: 0, procedencia: 'BOLIVIA', estado: 'ACTIVO' })
const formAjuste = reactive({ idVariante: '', idUbicacion: '', tipo: 'ENTRADA', cantidad: 1, motivo: '' })
const formVenta = reactive({ idCliente: '', idUbicacion: '', metodoPago: 'EFECTIVO', idVariante: '', cantidad: 1, codigoCupon: '', idReserva: '', lineas: [] })
const guardandoVenta = ref(false)
const reservasConvertiblesVenta = computed(() => reservasConvertibles(reservas.value))
const totalVentaEstimado = computed(() => totalEstimado(formVenta.lineas, variantes.value))
const formPago = reactive({ idPago: null, metodo: 'EFECTIVO', estado: 'CONFIRMADO', referencia: '' })

function notificar(texto, tipo = 'success') {
  aviso.value = texto
  tipoAviso.value = tipo
}

function manejarError(e) {
  if (e?.status === 401) {
    clearSession()
    window.dispatchEvent(new Event('lefil-auth-change'))
    router.push({ name: 'inicio-sesion', query: { redirect: '/admin' } })
    return
  }
  notificar(e?.message || 'No se pudo completar la operación.', 'error')
}

function formatoMoneda(v) {
  return `Bs ${Number(v || 0).toFixed(2)}`
}

function formatoFecha(v) {
  if (!v) return '—'
  const d = new Date(v)
  return Number.isNaN(d.getTime()) ? String(v) : d.toLocaleString('es-BO', { dateStyle: 'short', timeStyle: 'short' })
}

async function cargarSeccion(id = tab.value) {
  if (!id) return
  cargando.value = true
  try {
    if (id === 'resumen') {
      resumen.value = await obtenerResumen()
    } else if (id === 'usuarios') {
      const [u, r] = await Promise.all([listarUsuarios(), listarRoles().catch(() => [])])
      usuarios.value = u
      roles.value = r
      if (!formUsuario.idRol && r.length) formUsuario.idRol = r[0].idRol
    } else if (id === 'clientes') {
      clientes.value = await listarClientes()
    } else if (id === 'categorias') {
      categorias.value = await listarCategoriasAdmin()
    } else if (id === 'productos') {
      const [p, c, m] = await Promise.all([listarProductosAdmin(), listarCategoriasAdmin(), listarMarcasAdmin().catch(() => [])])
      productos.value = p
      categorias.value = c
      marcas.value = m
      if (!formProducto.idCategoria && c.length) formProducto.idCategoria = c[0].idCategoria
      if (!formProducto.idMarca && m.length) formProducto.idMarca = m[0].idMarca
    } else if (id === 'variantes') {
      const [v, p, t, col] = await Promise.all([listarVariantesAdmin(), listarProductosAdmin(), listarTallasAdmin().catch(() => []), listarColoresAdmin().catch(() => [])])
      variantes.value = v
      productos.value = p
      tallas.value = t
      colores.value = col
      if (!formVariante.idProducto && p.length) formVariante.idProducto = p[0].idProducto
      if (!formVariante.idTalla && t.length) formVariante.idTalla = t[0].idTalla
      if (!formVariante.idColor && col.length) formVariante.idColor = col[0].idColor
    } else if (id === 'reservas') {
      reservas.value = await listarReservasOperativas()
    } else if (id === 'ventas') {
      const [v, c, u, vars, res] = await Promise.all([
        listarVentas(),
        hasPermission('usuarios.gestionar', sesion.value) ? listarClientes().catch(() => []) : Promise.resolve([]),
        hasPermission('catalogo.editar', sesion.value) ? listarUbicacionesAdmin().catch(() => []) : Promise.resolve([]),
        hasPermission('catalogo.editar', sesion.value) ? listarVariantesAdmin().catch(() => []) : Promise.resolve([]),
        listarReservasOperativas().catch(() => []),
      ])
      ventas.value = v
      clientes.value = c
      ubicaciones.value = u
      variantes.value = vars
      reservas.value = res
    } else if (id === 'pagos') {
      pagos.value = await listarPagosAdmin()
    } else if (id === 'inventario') {
      const [inv, vars, ubs] = await Promise.all([
        listarInventarios(),
        hasPermission('catalogo.editar', sesion.value) ? listarVariantesAdmin().catch(() => []) : Promise.resolve([]),
        hasPermission('catalogo.editar', sesion.value) ? listarUbicacionesAdmin().catch(() => []) : Promise.resolve([]),
      ])
      inventarios.value = inv
      variantes.value = vars
      ubicaciones.value = ubs
    } else if (id === 'movimientos') {
      movimientos.value = await listarMovimientos()
    } else if (id === 'reportes') {
      await ejecutarReporte()
    }
  } catch (e) {
    manejarError(e)
  } finally {
    cargando.value = false
  }
}

async function ejecutarReporte() {
  const params = {}
  if (filtrosReporte.desde) params.desde = new Date(`${filtrosReporte.desde}T00:00:00Z`).toISOString()
  if (filtrosReporte.hasta) params.hasta = new Date(`${filtrosReporte.hasta}T23:59:59Z`).toISOString()
  if (filtrosReporte.estado) {
    if (reporteTipo.value === 'movimientos') params.tipo = filtrosReporte.estado
    else params.estado = filtrosReporte.estado
  }
  try {
    if (reporteTipo.value === 'ventas') reporteDatos.value = await reporteVentas(params)
    else if (reporteTipo.value === 'pagos') reporteDatos.value = await reportePagos(params)
    else if (reporteTipo.value === 'reservas') reporteDatos.value = await reporteReservas(params)
    else if (reporteTipo.value === 'compras') reporteDatos.value = await reporteCompras(params)
    else if (reporteTipo.value === 'movimientos') reporteDatos.value = await reporteMovimientos(params)
  } catch (e) {
    manejarError(e)
  }
}

// Acciones de usuarios
async function guardarUsuario() {
  try {
    await crearUsuario({ ...formUsuario, idRol: Number(formUsuario.idRol) })
    Object.assign(formUsuario, { nombres: '', apellidos: '', correo: '', contrasena: '', telefono: '' })
    notificar('Usuario creado correctamente.')
    await cargarSeccion('usuarios')
  } catch (e) { manejarError(e) }
}

async function toggleEstadoUsuario(u) {
  const nuevo = u.estado === 'ACTIVO' ? 'INACTIVO' : 'ACTIVO'
  try {
    await cambiarEstadoUsuario(u.idUsuario, nuevo)
    notificar(`Usuario ${u.correo} actualizado a ${nuevo}.`)
    await cargarSeccion('usuarios')
  } catch (e) { manejarError(e) }
}

async function actualizarRol(u, idRol) {
  try {
    await cambiarRolUsuario(u.idUsuario, Number(idRol))
    notificar('Rol actualizado correctamente.')
    await cargarSeccion('usuarios')
  } catch (e) { manejarError(e) }
}

// Acciones de clientes
async function guardarCliente() {
  try {
    await crearCliente({ ...formCliente })
    Object.assign(formCliente, { nombres: '', apellidos: '', correo: '', contrasena: '', telefono: '', documentoIdentidad: '', observaciones: '' })
    notificar('Cliente registrado correctamente.')
    await cargarSeccion('clientes')
  } catch (e) { manejarError(e) }
}

// Acciones de categorías
function editarCategoria(c) {
  Object.assign(formCategoria, { idCategoria: c.idCategoria, nombre: c.nombre, descripcion: c.descripcion || '', estado: c.estado })
}
function resetCategoria() {
  Object.assign(formCategoria, { idCategoria: null, nombre: '', descripcion: '', estado: 'ACTIVO' })
}
async function guardarCategoria() {
  const body = { nombre: formCategoria.nombre, descripcion: formCategoria.descripcion || null, estado: formCategoria.estado }
  try {
    if (formCategoria.idCategoria) await actualizarCategoria(formCategoria.idCategoria, body)
    else await crearCategoria(body)
    resetCategoria()
    notificar('Categoría guardada correctamente.')
    await cargarSeccion('categorias')
  } catch (e) { manejarError(e) }
}
async function borrarCategoria(c) {
  if (!window.confirm(`¿Eliminar categoría "${c.nombre}"?`)) return
  try {
    await eliminarCategoria(c.idCategoria)
    notificar('Categoría eliminada.')
    await cargarSeccion('categorias')
  } catch (e) { manejarError(e) }
}

// Acciones de productos
function editarProducto(p) {
  Object.assign(formProducto, { idProducto: p.idProducto, idCategoria: p.idCategoria, idMarca: p.idMarca, nombre: p.nombre, descripcion: p.descripcion || '', publicoObjetivo: p.publicoObjetivo, estado: p.estado })
}
function resetProducto() {
  Object.assign(formProducto, { idProducto: null, nombre: '', descripcion: '', publicoObjetivo: 'UNISEX', estado: 'ACTIVO' })
}
async function guardarProducto() {
  const body = {
    idCategoria: Number(formProducto.idCategoria),
    idMarca: Number(formProducto.idMarca),
    nombre: formProducto.nombre,
    descripcion: formProducto.descripcion || null,
    publicoObjetivo: formProducto.publicoObjetivo,
    estado: formProducto.estado,
  }
  try {
    if (formProducto.idProducto) await actualizarProducto(formProducto.idProducto, body)
    else await crearProducto(body)
    resetProducto()
    notificar('Producto guardado correctamente.')
    await cargarSeccion('productos')
  } catch (e) { manejarError(e) }
}
async function toggleEstadoProducto(p) {
  const nuevo = p.estado === 'ACTIVO' ? 'INACTIVO' : 'ACTIVO'
  try {
    await cambiarEstadoProducto(p.idProducto, nuevo)
    notificar(`Producto actualizado a ${nuevo}.`)
    await cargarSeccion('productos')
  } catch (e) { manejarError(e) }
}
async function borrarProducto(p) {
  if (!window.confirm(`¿Eliminar producto "${p.nombre}"?`)) return
  try {
    await eliminarProducto(p.idProducto)
    notificar('Producto eliminado.')
    await cargarSeccion('productos')
  } catch (e) { manejarError(e) }
}

// Acciones de variantes
function editarVariante(v) {
  Object.assign(formVariante, { idVariante: v.idVariante, idProducto: v.idProducto, idTalla: v.idTalla, idColor: v.idColor, sku: v.sku, precio: v.precio, costo: v.costo, procedencia: v.procedencia, estado: v.estado })
}
function resetVariante() {
  Object.assign(formVariante, { idVariante: null, sku: '', precio: 0, costo: 0, procedencia: 'BOLIVIA', estado: 'ACTIVO' })
}
async function guardarVariante() {
  const body = {
    idProducto: Number(formVariante.idProducto),
    idTalla: Number(formVariante.idTalla),
    idColor: Number(formVariante.idColor),
    sku: formVariante.sku,
    precio: Number(formVariante.precio),
    costo: Number(formVariante.costo),
    procedencia: formVariante.procedencia,
    estado: formVariante.estado,
  }
  try {
    if (formVariante.idVariante) await actualizarVariante(formVariante.idVariante, body)
    else await crearVariante(body)
    resetVariante()
    notificar('Variante guardada correctamente.')
    await cargarSeccion('variantes')
  } catch (e) { manejarError(e) }
}
async function borrarVariante(v) {
  if (!window.confirm(`¿Eliminar variante SKU "${v.sku}"?`)) return
  try {
    await eliminarVariante(v.idVariante)
    notificar('Variante eliminada.')
    await cargarSeccion('variantes')
  } catch (e) { manejarError(e) }
}

// Acciones de reservas operativas
async function cambiarEstadoReserva(r, nuevoEstado) {
  try {
    await actualizarReservaOperativa(r.idReserva, {
      idCliente: r.idCliente,
      fechaReserva: r.fechaReserva,
      fechaVencimiento: r.fechaVencimiento,
      estado: nuevoEstado,
      observaciones: r.observaciones || null,
      detalles: (r.detalles || []).map((d) => ({ idVariante: d.idVariante, cantidad: d.cantidad })),
    })
    notificar(`Reserva #${r.idReserva} actualizada a ${nuevoEstado}.`)
    await cargarSeccion('reservas')
  } catch (e) { manejarError(e) }
}

// Acciones de ventas
function limpiarFormVenta() {
  Object.assign(formVenta, { idReserva: '', idCliente: '', idVariante: '', cantidad: 1, codigoCupon: '', lineas: [] })
}

function agregarLineaVenta() {
  try {
    formVenta.lineas = agregarLinea(formVenta.lineas, formVenta.idVariante, formVenta.cantidad)
    Object.assign(formVenta, { idVariante: '', cantidad: 1 })
  } catch (e) { notificar(e.message, 'error') }
}

function quitarLineaVenta(idVariante) {
  formVenta.lineas = quitarLinea(formVenta.lineas, idVariante)
}

// Al elegir una reserva se cargan su cliente y todas sus variantes y cantidades (no editables).
function seleccionarReservaVenta(idReserva) {
  if (!idReserva) {
    limpiarFormVenta()
    return
  }
  const reserva = reservas.value.find((r) => Number(r.idReserva) === Number(idReserva))
  if (!reserva || !reservaConvertible(reserva)) {
    notificar('La reserva está vencida o ya no está activa.', 'error')
    limpiarFormVenta()
    return
  }
  Object.assign(formVenta, { idReserva: reserva.idReserva, idCliente: reserva.idCliente, idVariante: '', cantidad: 1, lineas: lineasDesdeReserva(reserva) })
}

// Desde la pestaña Reservas: abre el formulario de ventas ya cargado con la reserva.
function convertirReservaEnVenta(r) {
  if (!reservaConvertible(r)) {
    notificar('La reserva está vencida o ya no está activa.', 'error')
    return
  }
  limpiarFormVenta()
  Object.assign(formVenta, { idReserva: r.idReserva, idCliente: r.idCliente, lineas: lineasDesdeReserva(r) })
  tab.value = 'ventas'
}

async function guardarVenta() {
  let cuerpo
  try {
    cuerpo = construirVenta(formVenta, reservas.value)
  } catch (e) {
    notificar(e.message, 'error')
    return
  }
  guardandoVenta.value = true
  try {
    const res = await crearVenta(cuerpo)
    notificar(`Venta #${res.venta} registrada por ${formatoMoneda(res.total)}.`)
    limpiarFormVenta()
    await cargarSeccion('ventas')
  } catch (e) {
    manejarError(e)
  } finally {
    guardandoVenta.value = false
  }
}

// Acciones de pagos
function seleccionarPago(p) {
  Object.assign(formPago, { idPago: p.idPago, metodo: p.metodo, estado: p.estado, referencia: p.referencia || '' })
}
async function guardarPago() {
  if (!formPago.idPago) return
  try {
    await actualizarPago(formPago.idPago, {
      metodo: formPago.metodo,
      estado: formPago.estado,
      referencia: formPago.referencia || null,
    })
    formPago.idPago = null
    notificar('Pago actualizado correctamente.')
    await cargarSeccion('pagos')
  } catch (e) { manejarError(e) }
}

// Ajustes de inventario
async function guardarAjuste() {
  try {
    const res = await registrarAjusteInventario({
      idVariante: Number(formAjuste.idVariante),
      idUbicacion: Number(formAjuste.idUbicacion),
      tipo: formAjuste.tipo,
      cantidad: Number(formAjuste.cantidad),
      motivo: formAjuste.motivo || null,
    })
    formAjuste.motivo = ''
    formAjuste.cantidad = 1
    notificar(`Stock actualizado a ${res.stock} unidad(es).`)
    await cargarSeccion('inventario')
  } catch (e) { manejarError(e) }
}

const reporteColumnas = computed(() => {
  const primero = reporteDatos.value?.[0]
  return primero ? Object.keys(primero) : []
})

watch(tab, (nuevo) => {
  aviso.value = ''
  cargarSeccion(nuevo)
})

onMounted(() => {
  sesion.value = getSession()
  if (!isStaff(sesion.value)) {
    router.replace({ name: 'perfil', query: { aviso: 'acceso-restringido' } })
    return
  }
  tab.value = secciones.value[0]?.id || ''
})
</script>

<template>
  <section class="admin-page">
    <div class="admin-header">
      <div>
        <p class="eyebrow">LE-FIL · ADMINISTRACIÓN</p>
        <h1>Panel administrativo</h1>
      </div>
      <p class="role-chip">{{ sesion?.rol }} · {{ sesion?.nombre }}</p>
    </div>

    <p v-if="!secciones.length" class="state-error">Tu cuenta no tiene permisos administrativos asignados.</p>

    <template v-else>
      <nav class="admin-tabs" aria-label="Módulos administrativos">
        <button v-for="s in secciones" :key="s.id" type="button" :class="{ active: tab === s.id }" @click="tab = s.id">
          {{ s.label }}
        </button>
      </nav>

      <p v-if="aviso" class="notice" :class="`notice-${tipoAviso}`" role="status">{{ aviso }}</p>
      <p v-if="cargando" class="state-msg">Cargando datos…</p>

      <div v-else class="admin-panel">
        <!-- RESUMEN -->
        <div v-if="tab === 'resumen' && resumen" class="kpi-grid">
          <div class="kpi-card"><span>Usuarios activos</span><strong>{{ resumen.usuariosActivos }}</strong></div>
          <div class="kpi-card"><span>Clientes</span><strong>{{ resumen.clientes }}</strong></div>
          <div class="kpi-card"><span>Productos activos</span><strong>{{ resumen.productosActivos }}</strong></div>
          <div class="kpi-card"><span>Variantes activas</span><strong>{{ resumen.variantesActivas }}</strong></div>
          <div class="kpi-card"><span>Reservas activas</span><strong>{{ resumen.reservasActivas }}</strong></div>
          <div class="kpi-card"><span>Ventas registradas</span><strong>{{ resumen.ventas }}</strong></div>
          <div class="kpi-card"><span>Pagos confirmados</span><strong>{{ formatoMoneda(resumen.pagosConfirmados) }}</strong></div>
          <div class="kpi-card"><span>Alertas stock bajo</span><strong>{{ resumen.stockBajo }}</strong></div>
        </div>

        <!-- USUARIOS -->
        <div v-else-if="tab === 'usuarios'">
          <h2>Usuarios y roles</h2>
          <form class="inline-form" @submit.prevent="guardarUsuario">
            <input v-model.trim="formUsuario.nombres" placeholder="Nombres" required>
            <input v-model.trim="formUsuario.apellidos" placeholder="Apellidos" required>
            <input v-model.trim="formUsuario.correo" type="email" placeholder="Correo" required>
            <input v-model="formUsuario.contrasena" type="password" placeholder="Contraseña (mín. 8)" required>
            <input v-model.trim="formUsuario.telefono" placeholder="Teléfono">
            <select v-model="formUsuario.idRol" required>
              <option v-for="r in roles" :key="r.idRol" :value="r.idRol">{{ r.nombre }}</option>
            </select>
            <button type="submit" class="btn-primary">Crear usuario</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Nombre</th><th>Correo</th><th>Rol</th><th>Estado</th><th>Acciones</th></tr></thead>
              <tbody>
                <tr v-for="u in usuarios" :key="u.idUsuario">
                  <td>{{ u.idUsuario }}</td>
                  <td>{{ u.nombres }} {{ u.apellidos }}</td>
                  <td>{{ u.correo }}</td>
                  <td>
                    <select :value="u.idRol" @change="actualizarRol(u, $event.target.value)">
                      <option v-for="r in roles" :key="r.idRol" :value="r.idRol">{{ r.nombre }}</option>
                    </select>
                  </td>
                  <td><span class="badge">{{ u.estado }}</span></td>
                  <td><button type="button" class="btn-link" @click="toggleEstadoUsuario(u)">{{ u.estado === 'ACTIVO' ? 'Desactivar' : 'Activar' }}</button></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- CLIENTES -->
        <div v-else-if="tab === 'clientes'">
          <h2>Clientes</h2>
          <form class="inline-form" @submit.prevent="guardarCliente">
            <input v-model.trim="formCliente.nombres" placeholder="Nombres" required>
            <input v-model.trim="formCliente.apellidos" placeholder="Apellidos" required>
            <input v-model.trim="formCliente.correo" type="email" placeholder="Correo" required>
            <input v-model="formCliente.contrasena" type="password" placeholder="Contraseña (mín. 8)" required>
            <input v-model.trim="formCliente.telefono" placeholder="Teléfono">
            <input v-model.trim="formCliente.documentoIdentidad" placeholder="CI / Documento">
            <button type="submit" class="btn-primary">Registrar cliente</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Nombre</th><th>Correo</th><th>Teléfono</th><th>Documento</th><th>Estado</th></tr></thead>
              <tbody>
                <tr v-for="c in clientes" :key="c.idCliente">
                  <td>{{ c.idCliente }}</td>
                  <td>{{ c.nombres }} {{ c.apellidos }}</td>
                  <td>{{ c.correo }}</td>
                  <td>{{ c.telefono || '—' }}</td>
                  <td>{{ c.documentoIdentidad || '—' }}</td>
                  <td><span class="badge">{{ c.estado }}</span></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- CATEGORÍAS -->
        <div v-else-if="tab === 'categorias'">
          <h2>Categorías</h2>
          <form class="inline-form" @submit.prevent="guardarCategoria">
            <input v-model.trim="formCategoria.nombre" placeholder="Nombre" required>
            <input v-model.trim="formCategoria.descripcion" placeholder="Descripción">
            <select v-model="formCategoria.estado"><option>ACTIVO</option><option>INACTIVO</option></select>
            <button type="submit" class="btn-primary">{{ formCategoria.idCategoria ? 'Actualizar' : 'Crear' }}</button>
            <button v-if="formCategoria.idCategoria" type="button" class="btn-secondary" @click="resetCategoria">Cancelar</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Nombre</th><th>Descripción</th><th>Estado</th><th>Acciones</th></tr></thead>
              <tbody>
                <tr v-for="c in categorias" :key="c.idCategoria">
                  <td>{{ c.idCategoria }}</td>
                  <td>{{ c.nombre }}</td>
                  <td>{{ c.descripcion || '—' }}</td>
                  <td><span class="badge">{{ c.estado }}</span></td>
                  <td class="row-actions">
                    <button type="button" class="btn-link" @click="editarCategoria(c)">Editar</button>
                    <button type="button" class="btn-link danger" @click="borrarCategoria(c)">Eliminar</button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- PRODUCTOS -->
        <div v-else-if="tab === 'productos'">
          <h2>Productos</h2>
          <form class="inline-form" @submit.prevent="guardarProducto">
            <input v-model.trim="formProducto.nombre" placeholder="Nombre del producto" required>
            <select v-model="formProducto.idCategoria" required>
              <option v-for="c in categorias" :key="c.idCategoria" :value="c.idCategoria">{{ c.nombre }}</option>
            </select>
            <select v-model="formProducto.idMarca" required>
              <option v-for="m in marcas" :key="m.idMarca" :value="m.idMarca">{{ m.nombre }}</option>
            </select>
            <select v-model="formProducto.publicoObjetivo"><option>UNISEX</option><option>FEMENINO</option><option>MASCULINO</option></select>
            <select v-model="formProducto.estado"><option>ACTIVO</option><option>INACTIVO</option></select>
            <input v-model.trim="formProducto.descripcion" placeholder="Descripción">
            <button type="submit" class="btn-primary">{{ formProducto.idProducto ? 'Actualizar' : 'Crear' }}</button>
            <button v-if="formProducto.idProducto" type="button" class="btn-secondary" @click="resetProducto">Cancelar</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Nombre</th><th>Categoría</th><th>Marca</th><th>Público</th><th>Estado</th><th>Acciones</th></tr></thead>
              <tbody>
                <tr v-for="p in productos" :key="p.idProducto">
                  <td>{{ p.idProducto }}</td>
                  <td>{{ p.nombre }}</td>
                  <td>{{ p.categoria }}</td>
                  <td>{{ p.marca || '—' }}</td>
                  <td>{{ p.publicoObjetivo }}</td>
                  <td><span class="badge">{{ p.estado }}</span></td>
                  <td class="row-actions">
                    <button type="button" class="btn-link" @click="editarProducto(p)">Editar</button>
                    <button type="button" class="btn-link" @click="toggleEstadoProducto(p)">{{ p.estado === 'ACTIVO' ? 'Desactivar' : 'Activar' }}</button>
                    <button type="button" class="btn-link danger" @click="borrarProducto(p)">Eliminar</button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- VARIANTES -->
        <div v-else-if="tab === 'variantes'">
          <h2>Variantes de producto</h2>
          <form class="inline-form" @submit.prevent="guardarVariante">
            <select v-model="formVariante.idProducto" required>
              <option v-for="p in productos" :key="p.idProducto" :value="p.idProducto">{{ p.nombre }}</option>
            </select>
            <select v-model="formVariante.idTalla" required>
              <option v-for="t in tallas" :key="t.idTalla" :value="t.idTalla">{{ t.codigo }}</option>
            </select>
            <select v-model="formVariante.idColor" required>
              <option v-for="c in colores" :key="c.idColor" :value="c.idColor">{{ c.nombre }}</option>
            </select>
            <input v-model.trim="formVariante.sku" placeholder="SKU" required>
            <input v-model.number="formVariante.precio" type="number" step="0.01" min="0" placeholder="Precio" required>
            <input v-model.number="formVariante.costo" type="number" step="0.01" min="0" placeholder="Costo" required>
            <select v-model="formVariante.procedencia"><option>BOLIVIA</option><option>PERU</option></select>
            <button type="submit" class="btn-primary">{{ formVariante.idVariante ? 'Actualizar' : 'Crear' }}</button>
            <button v-if="formVariante.idVariante" type="button" class="btn-secondary" @click="resetVariante">Cancelar</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>SKU</th><th>Producto</th><th>Talla</th><th>Color</th><th>Precio</th><th>Costo</th><th>Estado</th><th>Acciones</th></tr></thead>
              <tbody>
                <tr v-for="v in variantes" :key="v.idVariante">
                  <td>{{ v.idVariante }}</td>
                  <td>{{ v.sku }}</td>
                  <td>#{{ v.idProducto }}</td>
                  <td>#{{ v.idTalla }}</td>
                  <td>#{{ v.idColor }}</td>
                  <td>{{ formatoMoneda(v.precio) }}</td>
                  <td>{{ formatoMoneda(v.costo) }}</td>
                  <td><span class="badge">{{ v.estado }}</span></td>
                  <td class="row-actions">
                    <button type="button" class="btn-link" @click="editarVariante(v)">Editar</button>
                    <button type="button" class="btn-link danger" @click="borrarVariante(v)">Eliminar</button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- RESERVAS -->
        <div v-else-if="tab === 'reservas'">
          <h2>Reservas</h2>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Cliente</th><th>Fecha</th><th>Vence</th><th>Líneas</th><th>Estado</th><th>Actualizar</th></tr></thead>
              <tbody>
                <tr v-for="r in reservas" :key="r.idReserva">
                  <td>#{{ r.idReserva }}</td>
                  <td>#{{ r.idCliente }}</td>
                  <td>{{ formatoFecha(r.fechaReserva) }}</td>
                  <td>{{ formatoFecha(r.fechaVencimiento) }}</td>
                  <td>{{ (r.detalles || []).map(d => `Var ${d.idVariante} ×${d.cantidad}`).join(', ') }}</td>
                  <td><span class="badge">{{ r.estado }}</span></td>
                  <td>
                    <template v-if="hasPermission('ventas.crear', sesion) && r.estado !== 'CONVERTIDA_VENTA'">
                      <select :value="r.estado" @change="cambiarEstadoReserva(r, $event.target.value)">
                        <option>PENDIENTE</option><option>CONFIRMADA</option><option>CANCELADA</option><option>VENCIDA</option>
                      </select>
                      <button v-if="reservaConvertible(r)" type="button" class="btn-link" @click="convertirReservaEnVenta(r)">Convertir en venta</button>
                    </template>
                    <span v-else class="muted">Solo lectura</span>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- VENTAS -->
        <div v-else-if="tab === 'ventas'">
          <h2>Ventas</h2>
          <form v-if="hasPermission('ventas.crear', sesion)" class="venta-form" @submit.prevent="guardarVenta">
            <div class="inline-form">
              <select :value="formVenta.idReserva" @change="seleccionarReservaVenta($event.target.value)">
                <option value="">Venta libre (sin reserva)</option>
                <option v-for="r in reservasConvertiblesVenta" :key="r.idReserva" :value="r.idReserva">Reserva #{{ r.idReserva }} · cliente #{{ r.idCliente }} · vence {{ formatoFecha(r.fechaVencimiento) }}</option>
                <option v-if="formVenta.idReserva && !reservasConvertiblesVenta.some((r) => r.idReserva === Number(formVenta.idReserva))" :value="formVenta.idReserva">Reserva #{{ formVenta.idReserva }}</option>
              </select>
              <input v-model="formVenta.idCliente" type="number" min="1" placeholder="ID Cliente" required :disabled="!!formVenta.idReserva" list="clientes-dl">
              <datalist id="clientes-dl"><option v-for="c in clientes" :key="c.idCliente" :value="c.idCliente">{{ c.nombres }} {{ c.apellidos }}</option></datalist>
              <input v-model="formVenta.idUbicacion" type="number" min="1" placeholder="ID Ubicación" required list="ubicaciones-dl">
              <datalist id="ubicaciones-dl"><option v-for="u in ubicaciones" :key="u.idUbicacion" :value="u.idUbicacion">{{ u.nombre }}</option></datalist>
              <select v-model="formVenta.metodoPago"><option>EFECTIVO</option><option>QR</option><option>TRANSFERENCIA</option><option>TARJETA</option><option>OTRO</option></select>
              <input v-model.trim="formVenta.codigoCupon" placeholder="Cupón (opcional)">
            </div>
            <div v-if="!formVenta.idReserva" class="inline-form">
              <input v-model="formVenta.idVariante" type="number" min="1" placeholder="ID Variante" list="variantes-dl">
              <datalist id="variantes-dl"><option v-for="v in variantes" :key="v.idVariante" :value="v.idVariante">{{ v.sku }}</option></datalist>
              <input v-model.number="formVenta.cantidad" type="number" min="1" placeholder="Cantidad">
              <button type="button" class="btn-secondary" @click="agregarLineaVenta">Agregar producto</button>
            </div>
            <div class="table-wrap" v-if="formVenta.lineas.length">
              <table>
                <thead><tr><th>Variante</th><th>Cantidad</th><th>Precio ref.</th><th v-if="!formVenta.idReserva">Quitar</th></tr></thead>
                <tbody>
                  <tr v-for="l in formVenta.lineas" :key="l.idVariante">
                    <td>{{ variantes.find((v) => v.idVariante === l.idVariante)?.sku || `Variante #${l.idVariante}` }}</td>
                    <td>{{ l.cantidad }}</td>
                    <td>{{ formatoMoneda((variantes.find((v) => v.idVariante === l.idVariante)?.precio || 0) * l.cantidad) }}</td>
                    <td v-if="!formVenta.idReserva"><button type="button" class="btn-link" @click="quitarLineaVenta(l.idVariante)">Quitar</button></td>
                  </tr>
                </tbody>
              </table>
            </div>
            <p class="muted">
              Total referencial: {{ formatoMoneda(totalVentaEstimado) }}.
              <template v-if="formVenta.idReserva">Venta desde reserva #{{ formVenta.idReserva }}: debe incluir todas sus variantes y cantidades.</template>
            </p>
            <div class="inline-form">
              <button type="submit" class="btn-primary" :disabled="guardandoVenta">Registrar venta</button>
              <button v-if="formVenta.idReserva" type="button" class="btn-secondary" @click="limpiarFormVenta">Quitar reserva</button>
            </div>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Cliente</th><th>Usuario</th><th>Fecha</th><th>Estado</th></tr></thead>
              <tbody>
                <tr v-for="v in ventas" :key="v.idVenta">
                  <td>#{{ v.idVenta }}</td>
                  <td>#{{ v.idCliente }}</td>
                  <td>#{{ v.idUsuario }}</td>
                  <td>{{ formatoFecha(v.fechaVenta) }}</td>
                  <td><span class="badge">{{ v.estado }}</span></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- PAGOS -->
        <div v-else-if="tab === 'pagos'">
          <h2>Pagos</h2>
          <form v-if="formPago.idPago" class="inline-form" @submit.prevent="guardarPago">
            <span class="muted">Editando pago #{{ formPago.idPago }}</span>
            <select v-model="formPago.metodo"><option>EFECTIVO</option><option>QR</option><option>TRANSFERENCIA</option><option>TARJETA</option><option>OTRO</option></select>
            <select v-model="formPago.estado"><option>PENDIENTE</option><option>CONFIRMADO</option><option>RECHAZADO</option><option>REEMBOLSADO</option></select>
            <input v-model.trim="formPago.referencia" maxlength="100" placeholder="Referencia">
            <button type="submit" class="btn-primary">Guardar pago</button>
            <button type="button" class="btn-secondary" @click="formPago.idPago = null">Cancelar</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Venta</th><th>Fecha</th><th>Monto</th><th>Método</th><th>Estado</th><th>Referencia</th><th>Acción</th></tr></thead>
              <tbody>
                <tr v-for="p in pagos" :key="p.idPago">
                  <td>#{{ p.idPago }}</td>
                  <td>#{{ p.idVenta }}</td>
                  <td>{{ formatoFecha(p.fechaPago) }}</td>
                  <td>{{ formatoMoneda(p.monto) }}</td>
                  <td>{{ p.metodo }}</td>
                  <td><span class="badge">{{ p.estado }}</span></td>
                  <td>{{ p.referencia || '—' }}</td>
                  <td><button v-if="hasPermission('ventas.crear', sesion)" type="button" class="btn-link" @click="seleccionarPago(p)">Editar</button></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- INVENTARIO -->
        <div v-else-if="tab === 'inventario'">
          <h2>Inventario</h2>
          <form v-if="hasPermission('inventario.ajustar', sesion)" class="inline-form" @submit.prevent="guardarAjuste">
            <input v-model="formAjuste.idVariante" type="number" min="1" placeholder="ID Variante" required list="inv-var-dl">
            <datalist id="inv-var-dl"><option v-for="v in variantes" :key="v.idVariante" :value="v.idVariante">{{ v.sku }}</option></datalist>
            <input v-model="formAjuste.idUbicacion" type="number" min="1" placeholder="ID Ubicación" required list="inv-ub-dl">
            <datalist id="inv-ub-dl"><option v-for="u in ubicaciones" :key="u.idUbicacion" :value="u.idUbicacion">{{ u.nombre }}</option></datalist>
            <select v-model="formAjuste.tipo"><option>ENTRADA</option><option>SALIDA</option><option>AJUSTE</option></select>
            <input v-model.number="formAjuste.cantidad" type="number" min="1" required>
            <input v-model.trim="formAjuste.motivo" placeholder="Motivo del ajuste">
            <button type="submit" class="btn-primary">Aplicar ajuste</button>
          </form>
          <div class="table-wrap">
            <table>
              <thead><tr><th>SKU</th><th>Producto</th><th>Talla</th><th>Color</th><th>Ubicación</th><th>Stock</th><th>Mín.</th><th>Actualizado</th></tr></thead>
              <tbody>
                <tr v-for="i in inventarios" :key="i.idInventario" :class="{ 'low-stock': i.stock <= i.stockMinimo }">
                  <td>{{ i.sku }}</td>
                  <td>{{ i.producto }}</td>
                  <td>{{ i.talla }}</td>
                  <td>{{ i.color }}</td>
                  <td>{{ i.ubicacion }}</td>
                  <td><strong>{{ i.stock }}</strong></td>
                  <td>{{ i.stockMinimo }}</td>
                  <td>{{ formatoFecha(i.fechaActualizacion) }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- MOVIMIENTOS -->
        <div v-else-if="tab === 'movimientos'">
          <h2>Movimientos y kardex</h2>
          <div class="table-wrap">
            <table>
              <thead><tr><th>ID</th><th>Fecha</th><th>Tipo</th><th>Var.</th><th>Ubic.</th><th>Cant.</th><th>Anterior</th><th>Posterior</th><th>Motivo</th></tr></thead>
              <tbody>
                <tr v-for="m in movimientos" :key="m.idMovimiento">
                  <td>#{{ m.idMovimiento }}</td>
                  <td>{{ formatoFecha(m.fechaMovimiento) }}</td>
                  <td><span class="badge">{{ m.tipo }}</span></td>
                  <td>#{{ m.idVariante }}</td>
                  <td>#{{ m.idUbicacion }}</td>
                  <td>{{ m.cantidad }}</td>
                  <td>{{ m.stockAnterior ?? '—' }}</td>
                  <td>{{ m.stockPosterior ?? '—' }}</td>
                  <td>{{ m.motivo || '—' }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- REPORTES -->
        <div v-else-if="tab === 'reportes'">
          <h2>Reportes operativos</h2>
          <form class="inline-form" @submit.prevent="ejecutarReporte">
            <select v-model="reporteTipo">
              <option value="ventas">Ventas</option>
              <option value="pagos">Pagos</option>
              <option value="reservas">Reservas</option>
              <option value="compras">Compras</option>
              <option value="movimientos">Movimientos de inventario</option>
            </select>
            <input v-model="filtrosReporte.desde" type="date" aria-label="Fecha desde">
            <input v-model="filtrosReporte.hasta" type="date" aria-label="Fecha hasta">
            <input v-model.trim="filtrosReporte.estado" placeholder="Estado / tipo (opcional)">
            <button type="submit" class="btn-primary">Consultar</button>
          </form>
          <p v-if="!reporteDatos.length" class="muted">No hay resultados para los filtros seleccionados.</p>
          <div v-else class="table-wrap">
            <table>
              <thead><tr><th v-for="col in reporteColumnas" :key="col">{{ col }}</th></tr></thead>
              <tbody>
                <tr v-for="(row, idx) in reporteDatos" :key="idx">
                  <td v-for="col in reporteColumnas" :key="col">{{ row[col] ?? '—' }}</td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </template>
  </section>
</template>

<style scoped>
.admin-page{max-width:1320px;margin:0 auto;padding:10px 0 30px}
.admin-header{display:flex;justify-content:space-between;align-items:flex-end;gap:16px;flex-wrap:wrap;margin-bottom:20px}
.eyebrow{margin:0 0 6px;color:#263B30;font-size:11px;font-weight:800;letter-spacing:2px}
h1{margin:0;font-family:"Cormorant Garamond",Georgia,serif;font-size:clamp(38px,5vw,56px);font-weight:500}
h2{margin:0 0 14px;font-family:"Cormorant Garamond",Georgia,serif;font-size:30px;font-weight:500}
.role-chip{margin:0;padding:6px 12px;border:1px solid #C0C9B7;background:#fff;font-size:12px;font-weight:700;color:#263B30}
.admin-tabs{display:flex;flex-wrap:wrap;gap:6px;margin-bottom:18px;border-bottom:1px solid #C0C9B7;padding-bottom:10px}
.admin-tabs button{min-height:42px;padding:0 14px;border:1px solid #C0C9B7;background:#fff;color:#263B30;font-size:12px;font-weight:700}
.admin-tabs button.active{background:#263B30;color:#F5F1E8;border-color:#263B30}
.admin-panel{padding:22px;border:1px solid #C0C9B7;background:#fff}
.kpi-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:14px}
.kpi-card{padding:18px;border:1px solid #C0C9B7;background:#F5F1E8;display:grid;gap:6px}
.kpi-card span{font-size:12px;color:#52594c;font-weight:700}
.kpi-card strong{font-size:28px;color:#263B30;font-family:"Cormorant Garamond",Georgia,serif}
.inline-form{display:flex;flex-wrap:wrap;gap:8px;margin-bottom:18px;align-items:center}
.inline-form input,.inline-form select{min-height:40px;padding:6px 10px;border:1px solid #C0C9B7;background:#F5F1E8;font-size:13px}
.table-wrap{overflow-x:auto}
table{width:100%;border-collapse:collapse;font-size:13px}
th,td{padding:8px 10px;border-bottom:1px solid #E8E2D8;text-align:left;vertical-align:middle}
th{font-size:11px;text-transform:uppercase;letter-spacing:.5px;color:#52594c;background:#F5F1E8}
td select{min-height:34px;padding:2px 6px;border:1px solid #C0C9B7;background:#fff;font-size:12px}
.badge{display:inline-block;padding:3px 8px;border:1px solid #C0C9B7;background:#F5F1E8;font-size:11px;font-weight:700;color:#263B30}
.low-stock{background:#fdf3f2}
.row-actions{display:flex;gap:10px;flex-wrap:wrap}
.btn-primary{min-height:40px;padding:0 16px;border:0;background:#263B30;color:#F5F1E8;font-size:12px;font-weight:700}
.btn-secondary{min-height:40px;padding:0 14px;border:1px solid #263B30;background:transparent;color:#263B30;font-size:12px;font-weight:700}
.btn-link{border:0;background:transparent;color:#263B30;text-decoration:underline;font-size:12px;padding:2px 0}
.btn-link.danger{color:#7a2e2e}
.notice{margin:0 0 14px;padding:10px 12px;font-size:13px;border:1px solid #9fb499;background:#edf3ec;color:#263B30}
.notice-error{border-color:#e7c9c5;background:#f8ecea;color:#7a2e2e}
.muted,.state-msg{color:#62675d;font-size:13px}
.state-error{padding:14px;color:#7a2e2e;background:#f8ecea;border:1px solid #e7c9c5}
@media(max-width:960px){.kpi-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}
@media(max-width:560px){.kpi-grid{grid-template-columns:1fr}.admin-panel{padding:14px}}
</style>
