# LF-08 · Diseño del catálogo de productos

## Propósito

Presentar las prendas de LE-FIL de forma ordenada y facilitar que el cliente encuentre conjuntos y pijamas por nombre, categoría o color. El diseño comparte la identidad definida en [`identidad-visual.md`](./identidad-visual.md) y continúa la navegación desde la página principal.

## Estructura de la vista

1. **Encabezado:** logotipo, navegación a Inicio, Colección, Servicios y Nosotros, más un acceso visible a los servicios del taller.
2. **Introducción:** título de catálogo, explicación corta y nota de que la colección es ilustrativa.
3. **Búsqueda y filtros:** campo de búsqueda y filtros para todas las prendas, conjuntos o pijamas.
4. **Resultados:** cantidad de prendas encontradas y cuadrícula de productos.
5. **Tarjeta de producto:** ilustración, disponibilidad expresada con texto, categoría, nombre, color y precio de muestra.
6. **Sin resultados:** mensaje claro y acción para limpiar búsqueda y filtros.
7. **Pie de página:** logotipo claro, frase de marca y enlace de regreso a Inicio.

## Comportamiento previsto

- La búsqueda encuentra coincidencias en el nombre, la categoría y el color.
- El filtro de categoría se combina con el texto de búsqueda y comunica su selección con `aria-pressed`.
- El contador informa cuántos resultados hay; el mensaje se anuncia mediante una región accesible.
- Si no hay coincidencias, se muestra el estado vacío y una acción restaura el catálogo completo.
- El botón de menú móvil abre y cierra la navegación y anuncia el estado con `aria-expanded`.
- Los productos, colores, precios y la disponibilidad son ejemplos visuales. La maqueta no consulta inventario ni procesa compras.

## Adaptación a pantallas

- Escritorio: cuatro columnas para las tarjetas.
- Pantalla intermedia: tres columnas.
- Móvil: dos columnas; búsqueda encima de los filtros y menú de navegación desplegable.
- Las tarjetas conservan la proporción de imagen y los datos principales sin desbordarse en anchos de 320 px.

## Accesibilidad

- El campo de búsqueda tiene nombre accesible y el grupo de filtros está etiquetado.
- Las ilustraciones SVG describen la prenda con texto alternativo accesible.
- Los filtros y el menú son botones con estados comunicados; todos los controles muestran foco visible.
- La disponibilidad incluye texto y los controles táctiles tienen al menos 44 px de altura.
- Se respeta `prefers-reduced-motion`.

## Criterios de revisión

- Se muestran prendas con imagen, nombre, precio y categoría.
- La búsqueda y los filtros actualizan los resultados y pueden usarse juntos.
- El estado vacío permite volver al catálogo completo.
- El diseño usa el logo y la paleta actuales y se adapta a escritorio, tablet y móvil.
- La navegación conecta Inicio y Servicios con las secciones correspondientes de la página principal.
- Los datos de ejemplo se identifican claramente como demostrativos.

## Entregable

La vista autónoma está en [`catalogo.html`](./catalogo.html). Incluye estructura, estilos, logotipos, ilustraciones y comportamiento de búsqueda y filtros en un solo archivo. Sirve como referencia visual para implementar la vista de catálogo del sitio web responsivo en Vue y conectarla con la API en las tareas de integración.
