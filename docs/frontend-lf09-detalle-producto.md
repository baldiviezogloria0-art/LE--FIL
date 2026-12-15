# LF-09 · Vista de detalle de producto

La vista de detalle está implementada en `frontend/src/views/DetalleProducto.vue` y se sirve mediante la ruta Vue `/productos/:id`.

## Información mostrada

- Nombre, categoría, descripción y precio de muestra.
- Ilustración SVG de referencia con controles para color y vistas.
- Selección visible de color y talla con estados accesibles.
- Mensaje de disponibilidad para confirmar con el taller.
- Navegación de regreso al catálogo y acción de consulta.

## Datos de demostración

La lista local contiene ocho prendas de ejemplo. La página no consulta el backend ni confirma stock, precios, pedidos o pagos. Las ilustraciones son SVG originales para la maqueta; deben sustituirse por fotografías aprobadas cuando estén disponibles. Al integrar con la API, utilizar el identificador de producto, sus variantes e imágenes reales y conectar el flujo de consulta que defina el equipo.

## Responsive y accesibilidad

La vista reorganiza galería e información en una columna en móviles y mantiene dos columnas en pantallas amplias. Los controles de talla, color y galería son botones etiquetados, comunican selección con `aria-pressed` y conservan foco visible.
