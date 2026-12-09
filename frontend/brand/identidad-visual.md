# LE-FIL · Identidad visual

**Dirección creativa:** Taller nocturno  
**Versión:** 3.0 · 9 de diciembre de 2026

## Idea de marca

LE-FIL acompaña tres momentos: elegir una prenda, encargar una pieza y ajustar lo que ya existe. La dirección toma referencias de un taller al final del día: fondo profundo, luz cálida sobre la tela y marcas de tiza o hilo en puntos precisos. El contraste deja que la prenda sea la protagonista.

**Personalidad:** elegante, experta, actual y acogedora.  
**Frase de marca:** «Tu estilo, a tu medida.»  
**Gesto propio:** una línea de hilo latón que cose la navegación con las imágenes y aparece solo donde guía la mirada.

## Paleta de cuatro colores

| Nombre | HEX | Uso |
|---|---|---|
| Carbón de taller | `#17191A` | Fondo principal, navegación y superficies oscuras |
| Hilo natural | `#F4F1E9` | Titulares, texto y espacios de lectura sobre Carbón |
| Lino salvia | `#C9D4CC` | Tarjetas y fondos de fotografía para separar la prenda del fondo |
| Latón | `#D9AF68` | Puntadas, selección, pequeños detalles y botones destacados |

Usar Carbón con Hilo natural para lectura. Las tarjetas de producto usan Lino salvia y dejan la fotografía sin marcos internos, para que los colores de la prenda resalten. El Latón funciona mejor como hilo y señal breve; para texto sobre Latón, usar Carbón. No se agregan colores a la marca para estados: acompañarlos siempre con texto o icono.

## Dirección visual y composición

- **Escritorio:** cabecera baja y hero de dos columnas. A la izquierda, frase breve y acciones; a la derecha, una prenda grande sobre una tarjeta Lino salvia.
- **Catálogo:** 3 columnas amplias en escritorio, 2 en tabletas y 1 en móvil. Fotografía vertical 4:5, nombre y precio debajo, sin convertir cada atributo en una tarjeta secundaria.
- **Móvil:** navegación compacta desplegable, titular arriba, prenda después, acciones de ancho cómodo y tarjetas a todo el ancho.
- **Alineación:** texto a la izquierda; fotografías limpias y centradas dentro del área de producto. Evitar centrar toda la página.
- **Detalle distintivo:** trazos cortos de hilo Latón pueden bordear una imagen o conectar dos zonas. Usarlos una vez por vista, sin fondos degradados ni decoración repetida.

### Wireframe de escritorio

```text
┌────────────────────────────────────────────────────────────────┐
│ LE-FIL            Colección   A medida   Arreglos   [Consulta] │
├───────────────────────────────┬────────────────────────────────┤
│ Vestir a                      │                                │
│ tu manera.                    │    Prenda destacada            │
│                               │    sobre Lino salvia           │
│ Prendas listas y ajustes      │    con una puntada Latón       │
│ pensados para ti.             │                                │
│ [Ver colección] [Pedir ajuste]│                                │
├───────────────────────────────┴────────────────────────────────┤
│                    Colección             Ver todas             │
│     [prenda]              [prenda]              [prenda]        │
└────────────────────────────────────────────────────────────────┘
```

### Wireframe de móvil

```text
┌─────────────────────────┐
│ LE-FIL             [≡]  │
│ Vestir a                │
│ tu manera.              │
│ Prendas listas y        │
│ ajustes pensados para ti│
│ [Ver colección]         │
│ [Prenda destacada]      │
│ Colección               │
│ [Prenda]                │
│ [Prenda]                │
└─────────────────────────┘
```

## Tipografía

- **Sora:** titulares y logotipo; usar peso 600–700 y frases cortas para una presencia moderna.
- **Manrope:** navegación, precios, botones, formularios y texto corrido; pesos 400–700.
- **Escala:** titular de portada 60–72 px en escritorio y 40–48 px en móvil; sección 30–38 px; producto 20–24 px; lectura 16–18 px; ayuda mínimo 14 px.
- Cargar Sora y Manrope en el frontend cuando se integre la identidad; conservar `Arial` como respaldo de interfaz y `sans-serif` para el logotipo.

## Logotipo

El monograma **L/F** se dibuja como dos líneas de patronaje. Una puntada de Latón entra por el costado y cruza el monograma para sugerir el paso del hilo por la tela. La marca incluye versiones clara y oscura con fondo transparente.

- Usar `logo-le-fil.svg` sobre Lino salvia o Hilo natural y `logo-le-fil-inverse.svg` sobre Carbón.
- No aplicar sombra, bisel, deformación ni una línea de hilo extra alrededor del logotipo.
- Mantener un margen libre del alto del monograma. En móvil, reducir el ancho a 132–150 px.

## Componentes

- **Acción principal:** fondo Latón, texto Carbón, altura mínima 48 px, radio 6 px. Hover: contorno Hilo natural, manteniendo el contraste.
- **Acción secundaria:** texto Hilo natural con contorno sutil de Hilo natural; evitar competir con la acción principal.
- **Tarjeta de prenda:** fondo Lino salvia, radio 10 px y foto 4:5 a sangre. Nombre y precio en Carbón; la disponibilidad se expresa con texto, no solo con color.
- **Formulario:** campos carbón más claro derivado del fondo, borde Hilo natural de baja opacidad y foco Latón; etiqueta siempre visible.
- **Movimiento:** transición breve al abrir menú o seleccionar talla. Respetar `prefers-reduced-motion`; no animar cada tarjeta al cargar.

## Fotografía de producto

- Priorizar prendas reales con luz suave y textura visible. Usar fondo Lino salvia para prendas claras y Carbón para prendas salvia u oscuras.
- Mantener recorte 4:5 consistente; dejar aire alrededor de la silueta para que se entiendan corte y caída.
- Incluir al menos una vista de cuerpo completo y, cuando sea útil, un detalle de costura, tela o terminación.
- Evitar filtros sepia, sombras duras y adornos sobre la prenda.

## Accesibilidad y adaptación

- Texto Hilo natural sobre Carbón; Carbón sobre Lino salvia y Latón. Mantener contraste de texto normal de al menos 4.5:1.
- Botones y controles con área táctil mínima de 44 px, foco visible y nombres claros.
- Al reducir la ventana, pasar de dos columnas a una sin ocultar acciones ni recortar la prenda.
- El menú móvil usa un control desplegable con estado accesible; las imágenes tienen texto alternativo que describe la prenda.

## Archivos

- [`tokens.css`](./tokens.css): paleta de cuatro colores, tipografía y componentes.
- [`logo-le-fil.svg`](./logo-le-fil.svg) y [`logo-le-fil-inverse.svg`](./logo-le-fil-inverse.svg): logotipo en versiones clara y oscura.
- [`preview.html`](./preview.html): muestra responsiva con portada, catálogo y menú móvil.
