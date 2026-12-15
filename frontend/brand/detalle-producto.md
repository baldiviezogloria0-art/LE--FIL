# LF-09 · Diseño del detalle de productos

## Propósito

Dar al visitante una vista clara de una prenda de LE-FIL y de sus opciones antes de consultar al taller. La página continúa la identidad de [`identidad-visual.md`](./identidad-visual.md) y la navegación del [`catálogo`](./catalogo.html).

## Contenido de la vista

1. Encabezado y navegación compartidos visualmente con Inicio y Colección.
2. Ruta Inicio / Colección / prenda para conservar el contexto.
3. Galería con vistas ilustrativas de referencia.
4. Nombre, categoría, descripción corta y precio de muestra.
5. Opciones de color y talla con estado seleccionado visible.
6. Disponibilidad indicada como dato por confirmar con el taller.
7. Acción para consultar la prenda y enlace para volver al catálogo.
8. Nota que identifica los datos como demostrativos y aclara que no se realizan pedidos ni pagos.

## Comportamiento de referencia

- Las tarjetas del catálogo enlazan al detalle usando el nombre de muestra en el parámetro `prenda`.
- El detalle reconoce las ocho prendas de muestra del catálogo y muestra la primera como alternativa si no recibe un nombre válido.
- La selección de color actualiza el nombre y el tono ilustrado; la selección de talla actualiza el estado visible.
- Las miniaturas cambian la vista/caption de la galería. Las imágenes del prototipo son ilustraciones SVG, no fotografías de producto.
- El menú móvil informa su estado con `aria-expanded`.
- Los enlaces y controles son utilizables con teclado y tienen foco visible.

## Datos e integración

Los nombres, descripciones, precios, colores, tallas e inventario de esta maqueta son ejemplos estáticos. No representa disponibilidad real, no envía una solicitud, no consulta la API y no procesa pagos. Al implementar los componentes Vue, los datos deben reemplazarse por respuesta del backend y fotografías aprobadas del producto; la interacción de consulta debe conectarse al flujo que defina el equipo.

## Adaptación y accesibilidad

- Escritorio: galería y ficha del producto en dos columnas.
- Tablet: dos columnas con espacios y galería más compactos.
- Móvil: galería primero y ficha debajo; opciones con salto de línea y una sola columna de características.
- A 320 px, el contenido reduce márgenes y conserva botones táctiles de al menos 44 px sin forzar una cuadrícula fija.
- Botones de color y talla comunican selección con `aria-pressed`; las miniaturas describen su función.
- Se conserva contraste de texto, foco visible y respeto a `prefers-reduced-motion`.

## Criterios de revisión

- El visitante puede llegar desde una tarjeta del catálogo y regresar a la colección.
- Se muestran galería, descripción, precio, tallas, colores y nota de disponibilidad.
- Se puede seleccionar un color y talla y distinguir la selección.
- La página comparte logo, navegación, paleta y tipografía de LE-FIL.
- Los valores de demostración se identifican claramente y no se presentan como datos confirmados.
- El diseño se acomoda a computadora, tablet y celular.

## Entregable

La vista visual está en [`detalle-producto.html`](./detalle-producto.html). Es una maqueta autocontenida y una referencia para trasladar la estructura y los estados visuales a componentes Vue; no sustituye la integración funcional.
