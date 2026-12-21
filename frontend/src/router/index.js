import { createMemoryHistory, createRouter, createWebHistory } from 'vue-router'
import { getSession, isStaff } from '../services/auth'

const router = createRouter({
  history: import.meta.env.SSR ? createMemoryHistory() : createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'inicio', component: () => import('../views/InicioView.vue') },
    { path: '/catalogo', name: 'catalogo', component: () => import('../views/CatalogoView.vue') },
    { path: '/productos/:id', name: 'producto', component: () => import('../views/DetalleProducto.vue') },
    { path: '/productos/demo/:id', name: 'producto-demo', component: () => import('../views/DetalleDemoView.vue') },
    { path: '/carrito', name: 'carrito', component: () => import('../views/CarritoView.vue') },
    { path: '/perfil', name: 'perfil', component: () => import('../views/PerfilView.vue'), meta: { requiresAuth: true } },
    { path: '/admin', name: 'admin', component: () => import('../views/AdminPanelView.vue'), meta: { requiresAuth: true, requiresStaff: true } },
    { path: '/inicio-sesion', name: 'inicio-sesion', component: () => import('../views/IniciarSecion.vue') },
    { path: '/registro', name: 'registro', component: () => import('../views/Registro.vue') },
    { path: '/confeccion', name: 'confeccion', component: () => import('../views/ConfeccionView.vue') },
    { path: '/arreglos', name: 'arreglos', component: () => import('../views/ArreglosView.vue') },
    { path: '/:pathMatch(.*)*', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Página no encontrada', descripcion: 'Puedes volver al inicio desde el menú.' } },
  ],
  scrollBehavior() {
    return { top: 0 }
  },
})

router.beforeEach((to) => {
  const sesion = getSession()
  if (to.meta.requiresAuth && !sesion) {
    return { name: 'inicio-sesion', query: { redirect: to.fullPath } }
  }
  if (to.meta.requiresStaff && !isStaff(sesion)) {
    return { name: 'perfil', query: { aviso: 'acceso-restringido' } }
  }
  if ((to.name === 'inicio-sesion' || to.name === 'registro') && sesion) {
    return { name: 'inicio' }
  }
  return true
})

export default router
