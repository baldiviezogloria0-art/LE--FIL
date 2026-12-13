# LE-FIL · Identidad visual

**Dirección creativa:** Comodidad esencial
**Versión:** 4.0 · 9 de diciembre de 2026

## Idea de marca

LE-FIL crea conjuntos y pijamas unisex para acompañar el descanso y la vida cotidiana. La identidad combina una base oliva profunda con tonos cálidos de lino y marfil: se siente tranquila, cuidada y actual, mientras las prendas conservan el protagonismo.

**Personalidad:** cómoda, cercana, elegante y contemporánea.
**Frase de marca:** «Tu comodidad. Tu estilo.»
**Gesto propio:** el hilo y la aguja del logotipo evocan la confección; las costuras visibles y los detalles de tela refuerzan el oficio sin llenar la interfaz de adornos.

## Paleta de cinco colores

| Nombre | HEX | Uso |
|---|---|---|
| Oliva LE-FIL | `#414B38` | Cabecera, franja superior, acciones principales y acentos de marca |
| Oliva profundo | `#252C22` | Texto, footer y contraste oscuro |
| Arena | `#E5D8C5` | Panel hero y superficies cálidas para presentar prendas |
| Marfil | `#F6F4EE` | Fondo principal, lectura y etiquetas claras |
| Salvia | `#A7AA98` | Variación suave, filtros y detalles secundarios |

La paleta toma los colores del diseño de referencia. Usar Oliva LE-FIL para acciones principales; reservar Oliva profundo para textos y zonas de contraste. Arena y Marfil dan calidez a las superficies, mientras Salvia acompaña sin competir con el color de cada prenda. El color de las prendas es contenido fotográfico o ilustrativo, no un color adicional de marca.

## Dirección visual y composición

- **Escritorio:** franja superior oliva, cabecera clara con marca, navegación y acciones de cuenta, luego un hero en dos columnas con mensaje y botón a la izquierda y una imagen de prenda a la derecha.
- **Catálogo:** cuatro columnas amplias en escritorio y dos en pantallas medianas; fichas con fotografía vertical, etiqueta discreta, nombre, variante y acción para agregar a la bolsa.
- **Móvil:** cabecera compacta que permite navegar y acceder a búsqueda, cuenta y bolsa; el hero pasa a una columna y el catálogo conserva dos fichas cuando el ancho lo permite.
- **Superficies:** fondos planos en Marfil, Arena y Oliva. Usar texturas fotográficas reales; evitar degradados decorativos y exceso de sombras.
- **Ritmo:** titulares expresivos con serif, textos de interfaz claros y márgenes generosos.

## Tipografía

- **Cormorant Garamond:** titulares y encabezados de sección para una expresión editorial, cálida y elegante.
- **Manrope:** navegación, precios, botones, formularios y texto corrido; usar pesos 400–700.
- **Escala:** titular de portada fluido entre 42 y 84 px; secciones entre 28 y 45 px; producto 16–20 px; lectura 16–18 px; ayudas desde 13 px.
- Cargar las tipografías en el frontend al integrar la identidad; conservar Georgia y Arial como alternativas locales.

## Logotipo

El logotipo combina el nombre LE-FIL en serifas espaciadas, la leyenda «DISEÑO & CONFORT» y un gesto gráfico de hilo y aguja. La línea curva remite al hilo en movimiento y deja una silueta propia, reconocible en la cabecera y el pie de página.

- Usar `logo-le-fil.svg` sobre Marfil o Arena y `logo-le-fil-inverse.svg` sobre Oliva profundo.
- Mantener proporciones y espacio libre alrededor; no estirar, inclinar, añadir efectos ni cambiar el dibujo.
- En pantallas pequeñas, reducirlo sin bajar de 120 px de ancho para conservar la lectura de la leyenda.

## Componentes

- **Acción principal:** fondo Oliva LE-FIL, texto claro, mínimo 48 px de alto y esquinas rectas. Hover con Oliva profundo.
- **Acción secundaria:** fondo transparente y contorno Oliva LE-FIL; conservar contraste en todas las superficies.
- **Ficha de prenda:** fotografía 3:4, etiqueta pequeña en Marfil, nombre y variante debajo y acción de ancho completo.
- **Filtros:** botones compactos con contorno Salvia; el filtro activo se rellena con Oliva LE-FIL.
- **Búsqueda y cuenta:** diálogos sencillos, campos con etiqueta o ayuda y controles táctiles de al menos 44 px.
- **Movimiento:** transiciones breves; respetar `prefers-reduced-motion`.

## Fotografía de producto

- Priorizar fotografías reales de conjuntos y pijamas que muestren textura, caída y confección.
- Mantener encuadre vertical coherente y fondo neutro, combinando Marfil, Arena u Oliva según contraste con la prenda.
- Incluir vistas completas y, cuando aporte valor, detalles de tela, costuras o terminaciones.
- Evitar filtros fuertes, recortes que oculten la silueta y decoraciones superpuestas.
- Las ilustraciones y productos de la vista previa son demostrativos; reemplazarlos por imágenes y precios confirmados al conectar el catálogo.

## Accesibilidad y adaptación

- Usar texto oscuro sobre Marfil, Arena y Salvia; texto claro sobre los fondos oliva. Comprobar contraste de texto normal de al menos 4.5:1.
- Mantener controles con área táctil de 44 px o más, foco visible, etiquetas claras y nombres accesibles.
- Reorganizar hero y catálogo en anchos menores sin ocultar navegación, acciones ni información del producto.
- Las imágenes deben describir la prenda en su texto alternativo; los avisos de disponibilidad no deben depender solo del color.

## Archivos

- [`tokens.css`](./tokens.css): paleta, tipografía, espaciado y preferencias de movimiento.
- [`logo-le-fil.svg`](./logo-le-fil.svg) y [`logo-le-fil-inverse.svg`](./logo-le-fil-inverse.svg): versiones oliva y clara del nuevo logotipo.
- [`preview.html`](./preview.html): maqueta autónoma de la tienda, búsqueda y bolsa.
- [`pagina-principal.md`](./pagina-principal.md): alcance, estructura y criterios de revisión de LF-07.
- [`catalogo.html`](./catalogo.html) y [`catalogo-productos.md`](./catalogo-productos.md): maqueta y criterios de diseño del catálogo LF-08.
