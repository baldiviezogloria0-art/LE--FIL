// Referencia visual de demostración. NO es inventario real ni permite transacciones.
// Los productos reales se cargan desde la API (/api/catalogo/productos).
const modelosDemo = [
  // Conjuntos masculinos
  { id: 'demo-cm-olivo', nombre: 'Conjunto Olivo', categoria: 'Conjuntos', genero: 'Masculino', precio: 280, tallas: ['S','M','L','XL'], colores: [{nombre:'Oliva',hex:'#78866B'},{nombre:'Negro',hex:'#252525'}], descripcion: 'Conjunto masculino de corte cómodo, ideal para uso diario.', demo: true },
  { id: 'demo-cm-urbano', nombre: 'Conjunto Urbano', categoria: 'Conjuntos', genero: 'Masculino', precio: 300, tallas: ['S','M','L','XL'], colores: [{nombre:'Carbón',hex:'#252525'},{nombre:'Arena',hex:'#C0C9B7'}], descripcion: 'Estilo urbano con comodidad para el día a día.', demo: true },
  { id: 'demo-cm-arena', nombre: 'Conjunto Arena', categoria: 'Conjuntos', genero: 'Masculino', precio: 270, tallas: ['S','M','L','XL'], colores: [{nombre:'Arena',hex:'#D8C9A7'},{nombre:'Crema',hex:'#F5F1E8'}], descripcion: 'Tonos suaves y tela ligera para un look relajado.', demo: true },
  { id: 'demo-cm-esencial', nombre: 'Conjunto Esencial', categoria: 'Conjuntos', genero: 'Masculino', precio: 260, tallas: ['S','M','L','XL'], colores: [{nombre:'Verde oscuro',hex:'#263B30'},{nombre:'Gris',hex:'#8A8A8A'}], descripcion: 'Prenda esencial de líneas limpias y calce cómodo.', demo: true },
  { id: 'demo-cm-boston', nombre: 'Conjunto Boston', categoria: 'Conjuntos', genero: 'Masculino', precio: 320, tallas: ['M','L','XL'], colores: [{nombre:'Azul marino',hex:'#2E3A4A'},{nombre:'Oliva',hex:'#78866B'}], descripcion: 'Conjunto de presencia clásica con acabado cuidado.', demo: true },
  { id: 'demo-cm-classic', nombre: 'Conjunto Classic', categoria: 'Conjuntos', genero: 'Masculino', precio: 290, tallas: ['S','M','L','XL'], colores: [{nombre:'Negro',hex:'#252525'},{nombre:'Blanco',hex:'#F5F1E8'}], descripcion: 'Clásico versátil para uso casual o descanso.', demo: true },
  // Pijamas masculinos
  { id: 'demo-pm-noche', nombre: 'Pijama Noche', categoria: 'Pijamas', genero: 'Masculino', precio: 240, tallas: ['S','M','L','XL'], colores: [{nombre:'Azul noche',hex:'#2F3E4E'},{nombre:'Gris',hex:'#9A9A9A'}], descripcion: 'Pijama suave para un descanso cómodo.', demo: true },
  { id: 'demo-pm-relax', nombre: 'Pijama Relax', categoria: 'Pijamas', genero: 'Masculino', precio: 230, tallas: ['S','M','L','XL'], colores: [{nombre:'Verde salvia',hex:'#C0C9B7'},{nombre:'Crema',hex:'#F5F1E8'}], descripcion: 'Tela liviana pensada para relajarse en casa.', demo: true },
  { id: 'demo-pm-oxford', nombre: 'Pijama Oxford', categoria: 'Pijamas', genero: 'Masculino', precio: 250, tallas: ['M','L','XL'], colores: [{nombre:'Gris oxford',hex:'#6E7275'},{nombre:'Carbón',hex:'#252525'}], descripcion: 'Pijama de estilo sobrio y confortable.', demo: true },
  { id: 'demo-pm-comfort', nombre: 'Pijama Comfort', categoria: 'Pijamas', genero: 'Masculino', precio: 235, tallas: ['S','M','L','XL'], colores: [{nombre:'Beige',hex:'#D9CDB8'},{nombre:'Oliva',hex:'#78866B'}], descripcion: 'Comodidad y suavidad para las noches.', demo: true },
  // Conjuntos femeninos
  { id: 'demo-cf-aurora', nombre: 'Conjunto Aurora', categoria: 'Conjuntos', genero: 'Femenino', precio: 290, tallas: ['XS','S','M','L'], colores: [{nombre:'Rosa suave',hex:'#D8C3BC'},{nombre:'Crema',hex:'#F5F1E8'}], descripcion: 'Conjunto femenino de silueta suave y elegante.', demo: true },
  { id: 'demo-cf-siena', nombre: 'Conjunto Siena', categoria: 'Conjuntos', genero: 'Femenino', precio: 295, tallas: ['XS','S','M','L'], colores: [{nombre:'Terracota',hex:'#B8876B'},{nombre:'Arena',hex:'#D8C9A7'}], descripcion: 'Tonos cálidos con caída cómoda.', demo: true },
  { id: 'demo-cf-luna', nombre: 'Conjunto Luna', categoria: 'Conjuntos', genero: 'Femenino', precio: 285, tallas: ['XS','S','M','L','XL'], colores: [{nombre:'Marfil',hex:'#F5F1E8'},{nombre:'Salvia',hex:'#C0C9B7'}], descripcion: 'Ligero y versátil para cualquier momento.', demo: true },
  { id: 'demo-cf-alma', nombre: 'Conjunto Alma', categoria: 'Conjuntos', genero: 'Femenino', precio: 300, tallas: ['S','M','L'], colores: [{nombre:'Verde oliva',hex:'#78866B'},{nombre:'Carbón',hex:'#252525'}], descripcion: 'Diseño femenino con identidad artesanal.', demo: true },
  // Pijamas femeninos
  { id: 'demo-pf-serena', nombre: 'Pijama Serena', categoria: 'Pijamas', genero: 'Femenino', precio: 245, tallas: ['XS','S','M','L'], colores: [{nombre:'Lila suave',hex:'#CFC3D8'},{nombre:'Crema',hex:'#F5F1E8'}], descripcion: 'Pijama delicada para descansar con comodidad.', demo: true },
  { id: 'demo-pf-toscana', nombre: 'Pijama Toscana', categoria: 'Pijamas', genero: 'Femenino', precio: 250, tallas: ['S','M','L'], colores: [{nombre:'Durazno',hex:'#E3C7B8'},{nombre:'Arena',hex:'#D8C9A7'}], descripcion: 'Colores cálidos y tela suave al tacto.', demo: true },
  { id: 'demo-pf-nube', nombre: 'Pijama Nube', categoria: 'Pijamas', genero: 'Femenino', precio: 240, tallas: ['XS','S','M','L','XL'], colores: [{nombre:'Blanco',hex:'#F5F1E8'},{nombre:'Celeste',hex:'#C9D7E3'}], descripcion: 'Liviana y cómoda, ideal para dormir.', demo: true },
  { id: 'demo-pf-celeste', nombre: 'Pijama Celeste', categoria: 'Pijamas', genero: 'Femenino', precio: 245, tallas: ['S','M','L'], colores: [{nombre:'Celeste',hex:'#C9D7E3'},{nombre:'Salvia',hex:'#C0C9B7'}], descripcion: 'Frescura y suavidad en un diseño tranquilo.', demo: true },
];

// Imágenes ilustrativas. No representan inventario disponible para compra.
const imagenesReferencia = {
  'demo-pm-noche': '/images/catalogo/pijama-cuadros.jpg',
  'demo-pf-nube': '/images/catalogo/pijama-estrellas.jpg',
  'demo-cm-esencial': '/images/catalogo/conjunto-negro-rojo.jpg',
  'demo-cm-olivo': '/images/catalogo/conjunto-negro-dorado.jpg',
  'demo-cm-urbano': '/images/catalogo/conjunto-azul-blanco.jpg',
  'demo-cm-classic': '/images/catalogo/conjunto-negro-blanco.jpg',
}

const coloresReferencia = {
  'demo-pm-noche': [{ nombre: 'Gris y azul', hex: '#596270' }],
  'demo-pf-nube': [{ nombre: 'Gris', hex: '#808080' }],
  'demo-cm-esencial': [{ nombre: 'Negro y rojo', hex: '#252525' }],
  'demo-cm-olivo': [{ nombre: 'Negro y dorado', hex: '#252525' }],
  'demo-cm-urbano': [{ nombre: 'Azul y blanco', hex: '#53728B' }],
  'demo-cm-classic': [{ nombre: 'Negro y blanco', hex: '#252525' }],
}

export const coleccionDemo = modelosDemo.map((modelo) => ({
  ...modelo,
  colores: coloresReferencia[modelo.id] || modelo.colores,
  imagenes: imagenesReferencia[modelo.id]
    ? [{ urlImagen: imagenesReferencia[modelo.id], textoAlternativo: `Imagen ilustrativa de ${modelo.nombre}`, esPrincipal: true }]
    : [],
}))

// Solo se muestran en el catálogo las referencias que tienen imagen asignada.
export const referenciasConImagen = coleccionDemo.filter((modelo) => modelo.imagenes.length > 0)
