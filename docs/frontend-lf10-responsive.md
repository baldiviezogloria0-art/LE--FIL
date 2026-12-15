# LF-10 · Adaptación a dispositivos

El estilo global de Vue está en `frontend/src/assets/base.css`. Los estilos de la vista de producto están en `frontend/src/views/DetalleProducto.vue`.

## Reglas de composición

- En pantallas amplias, la cabecera mantiene la marca y la navegación en una fila; la ficha de producto muestra galería e información en dos columnas.
- Hasta 760 px, la navegación se acomoda debajo de la marca y la ficha pasa a una sola columna.
- Hasta 380 px, se reducen espacios y tamaños de navegación, manteniendo el ancho mínimo previsto de 320 px.
- Las opciones, controles de galería y enlaces táctiles mantienen una altura mínima aproximada de 44 px.
- Se conservan foco visible, etiquetas accesibles y respeto a `prefers-reduced-motion`.

## Comprobación antes de entregar

Revisar Inicio, formularios y producto a 320, 375, 768 y 1280 px; confirmar que no aparezca desplazamiento horizontal, que los textos no se corten y que navegación y controles sigan siendo utilizables. La maqueta aún usa productos ilustrativos y no sustituye una revisión con datos e imágenes reales.
