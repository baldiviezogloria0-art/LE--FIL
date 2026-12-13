# LF-07 · Diseño de la página principal

## Propósito

Presentar LE-FIL y dejar claros los tres caminos para el cliente: elegir prendas disponibles, solicitar confección a medida o pedir un arreglo. La página principal usa la identidad visual definida en [`identidad-visual.md`](./identidad-visual.md) y sirve como referencia para el sitio web responsivo que se implementará con Vue.

## Estructura de la página

1. **Franja de marca:** comunica una frase breve de LE-FIL.
2. **Encabezado y navegación:** logotipo, enlaces a Inicio, Colección, Servicios y Nosotros, además de accesos identificados para búsqueda, cuenta y bolsa.
3. **Presentación principal:** titular «La comodidad también tiene estilo», descripción de la propuesta del negocio e invitación a explorar la colección, junto a una ilustración de prenda.
4. **Servicios:** tres opciones visibles: prendas listas, confección a medida y arreglos. Cada una tiene una descripción breve y un enlace a la zona relacionada.
5. **Acceso al catálogo:** sección de colección con filtros por conjuntos y pijamas y tarjetas de ejemplo. Productos y precios se identifican como demostrativos.
6. **Presentación de LE-FIL:** texto breve sobre la marca y cierre con el logotipo y acceso a la colección.

## Adaptación a pantallas

- En escritorio, el encabezado mantiene marca, navegación y accesos en una fila; la presentación principal usa dos columnas.
- En pantallas estrechas, la presentación pasa a una sola columna, la navegación se distribuye en el ancho disponible y las tarjetas del catálogo se muestran en dos columnas.
- Los servicios pasan de tres columnas a una lista apilada en móvil; cada opción conserva su título, explicación y área táctil.
- Las acciones principales y los controles mantienen nombres accesibles, foco visible y espacio suficiente para interacción táctil.

## Criterios de revisión

- La primera pantalla identifica LE-FIL y explica qué ofrece el negocio.
- Se distinguen visualmente prendas listas, confección a medida y arreglos.
- Hay una acción clara que lleva a la colección y a sus categorías.
- La navegación y el botón principal abren la vista de catálogo LF-08.
- El diseño reutiliza la paleta y el logotipo nuevos y se adapta a móvil y escritorio.
- El catálogo de la vista previa está marcado como demostrativo y no simula inventario confirmado.

## Entregable

La vista completa está en [`preview.html`](./preview.html). Es una maqueta visual autónoma que se puede abrir sin instalar el proyecto; su estructura, estilos, ilustraciones y logotipos están incluidos en el archivo. La navegación a la colección continúa en [`catalogo.html`](./catalogo.html). En LF-11 y LF-12 se prepararán la estructura Vue y la navegación del sitio web.
