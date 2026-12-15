# Integración de los diseños LE-FIL con Vue Router

## Rutas integradas

| Ruta | Vista | Alcance |
| --- | --- | --- |
| `/` | `frontend/src/views/InicioView.vue` | Hero, servicios, prendas destacadas e identidad LE-FIL. |
| `/catalogo` | `frontend/src/views/CatalogoView.vue` | Búsqueda por nombre/categoría/color, filtros de conjuntos y pijamas, estado vacío y tarjetas enlazadas al detalle. |
| `/productos/:id` | `frontend/src/views/DetalleProducto.vue` | Descripción, precio de ejemplo, variantes visuales, galería ilustrativa y disponibilidad por confirmar. |
| `/confeccion` | `frontend/src/views/ServicioView.vue` | Información del servicio, preparación de una consulta y pasos de atención. |
| `/arreglos` | `frontend/src/views/ServicioView.vue` | Información de arreglos, qué llevar al taller y pasos de atención. |

La cabecera, navegación, logotipos y pie de página compartidos están en `App.vue` y `MenuPrincipal.vue`. La paleta está centralizada en `frontend/src/assets/base.css`; los datos visuales de muestra se comparten desde `frontend/src/data/productos.js`.

## Alcance y datos

Las prendas, colores y precios son demostrativos. Las páginas de confección y arreglos explican el servicio, pero no crean solicitudes ni confirman precio, disponibilidad o fecha. Las vistas aún no llaman al backend. Al conectar la API, sustituir `productos.js` por el servicio de catálogo, usar identificadores y variantes persistidas, y conectar los CTA a los flujos acordados por el equipo.

## Revisiones de aceptación

- Navegar desde Inicio a Catálogo, detalle, Confección, Arreglos y volver mediante la cabecera.
- Buscar por texto y combinarlo con los filtros; comprobar estado vacío y reinicio.
- Seleccionar talla, color y vista en el detalle.
- Revisar Inicio, Catálogo, Detalle y servicios en anchos 320, 375, 768 y 1280 px.
- Confirmar que los datos de muestra se distinguen y que no hay desbordamiento horizontal.
