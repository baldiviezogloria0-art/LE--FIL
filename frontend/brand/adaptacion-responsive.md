# LF-10 · Adaptación responsive de las vistas LE-FIL

## Objetivo y alcance

Definir y ajustar la presentación de Inicio ([`preview.html`](./preview.html)), Colección ([`catalogo.html`](./catalogo.html)) y Detalle ([`detalle-producto.html`](./detalle-producto.html)) para que sean legibles y utilizables en celulares, tablets y computadoras. Son referencias visuales para la futura implementación con Vue; no se crea una aplicación móvil ni se conecta el backend en esta tarea.

## Comportamiento por rango

| Vista | Móvil (320–760 px) | Tablet (761–980 px) | Escritorio (más de 980 px) |
| --- | --- | --- | --- |
| Inicio | Hero, servicios e historia en una columna; productos en dos columnas; navegación y controles con espacio táctil suficiente. | Hero y bloques mantienen jerarquía sin comprimir texto e ilustración. | Hero en dos columnas; servicios y productos distribuidos en varias columnas. |
| Colección | Búsqueda encima de filtros; tarjetas en dos columnas; metadatos apilados. | Catálogo en tres columnas y herramientas en una composición compacta. | Catálogo en cuatro columnas y herramientas en una fila. |
| Detalle | Galería primero, ficha después; miniaturas y opciones fluidas; acción principal de ancho completo. | Galería y ficha en dos columnas ajustadas. | Galería amplia junto a la información y opciones. |

Los diseños usan ancho fluido con límites de lectura, cuadrículas con columnas mínimas seguras y cambios de composición en puntos de quiebre. En pantallas de 320 px se reducen márgenes y espacios antes de permitir desbordamiento horizontal.

## Accesibilidad y uso táctil

- Los controles importantes conservan un área táctil mínima de 44 × 44 px.
- Las acciones y selecciones mantienen etiquetas visibles y estados accesibles.
- Se conserva foco de teclado visible y contraste de la identidad visual.
- La navegación móvil de Colección y Detalle se despliega con un botón que actualiza `aria-expanded`.
- Las ilustraciones tienen descripciones; el contenido no depende solo del color.
- Se respeta la preferencia del sistema para movimiento reducido.

## Lista de revisión

- [ ] Inicio, Colección y Detalle en 320 px, 375 px, 768 px y 1280 px.
- [ ] Sin desplazamiento horizontal accidental ni texto o botones cortados.
- [ ] Navegación, filtros, galería, tallas y colores siguen siendo alcanzables.
- [ ] Imágenes e ilustraciones conservan proporción y no empujan el contenido fuera de pantalla.
- [ ] Encabezado, marca, paleta y tipografía se mantienen consistentes entre vistas.
- [ ] Contenido demostrativo y acciones no funcionales se explican claramente.

## Alcance de la implementación Vue

Al pasar de la maqueta HTML a Vue, conservar estos breakpoints y estados visuales en los componentes de las tres vistas. Centralizar tokens y reglas compartidas, y verificar el comportamiento responsive con datos reales antes de conectar los flujos de pedidos y pagos.
