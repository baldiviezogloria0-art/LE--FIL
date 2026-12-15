import { createMemoryHistory, createRouter, createWebHistory } from 'vue-router'

export default createRouter({
  history: import.meta.env.SSR ? createMemoryHistory() : createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'inicio', component: () => import('../views/InicioView.vue') },
    { path: '/catalogo', name: 'catalogo', component: () => import('../views/CatalogoView.vue') },
    { path: '/productos/:id', name: 'producto', component: () => import('../views/DetalleProducto.vue') },
    { path: '/iniciar-sesion', name: 'inicio-sesion', component: () => import('../views/IniciarSecion.vue'), props: { titulo: 'Iniciar sesión', descripcion: 'Aquí irá el formulario de acceso.' } },
    { path: '/registro', name: 'registro', component: () => import('../views/Registro.vue'), props: { titulo: 'Registro', descripcion: 'Aquí irá el formulario de registro.' } },
    { path: '/confeccion', name: 'confeccion', component: () => import('../views/ServicioView.vue') },
    { path: '/arreglos', name: 'arreglos', component: () => import('../views/ServicioView.vue') },
    { path: '/:pathMatch(.*)*', component: () => import('../views/PaginaPendiente.vue'), props: { titulo: 'Página no encontrada', descripcion: 'Puedes volver al inicio desde el menú.' } },
  ],
})
