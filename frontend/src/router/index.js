import { createMemoryHistory, createRouter, createWebHistory } from 'vue-router'

export default createRouter({
  history: import.meta.env.SSR ? createMemoryHistory() : createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'inicio', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Inicio', descripcion: 'Bienvenido a LE FIL.' } },
    { path: '/catalogo', name: 'catalogo', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Catálogo', descripcion: 'Aquí se mostrará el catálogo de prendas.' } },
    { path: '/productos/:id', name: 'producto', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Detalle del producto', descripcion: 'Aquí irá el detalle de la prenda.' } },
    { path: '/iniciar-sesion', name: 'inicio-sesion', component: () => import('../views/IniciarSecion.vue'), props: { titulo: 'Iniciar sesión', descripcion: 'Aquí irá el formulario de acceso.' } },
    { path: '/registro', name: 'registro', component: () => import('../views/Registro.vue'), props: { titulo: 'Registro', descripcion: 'Aquí irá el formulario de registro.' } },
    { path: '/confeccion', name: 'confeccion', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Confección a medida', descripcion: 'Aquí se solicitarán prendas a medida.' } },
    { path: '/arreglos', name: 'arreglos', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Arreglos', descripcion: 'Aquí se solicitarán arreglos de prendas.' } },
    { path: '/:pathMatch(.*)*', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Página no encontrada', descripcion: 'Puedes volver al inicio desde el menú.' } },
  ],
})
