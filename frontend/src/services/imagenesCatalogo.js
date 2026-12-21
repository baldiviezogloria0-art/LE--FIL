// Archivos que incluyen una versión reducida para las tarjetas.
const conMiniatura = new Set([
  'buzo-negro-ilustrativo', 'chompa-gris-ilustrativa', 'conjunto-azul-blanco',
  'conjunto-negro-blanco', 'conjunto-negro-dorado', 'conjunto-negro-rojo',
  'pantalon-negro', 'pijama-cuadros', 'pijama-estrellas', 'polera-vino', 'short-gris',
  'chompa-polo-midnight', 'polo-tejido-ivory', 'jogger-urban-gris', 'short-navy-sport',
  'jogger-street-black', 'short-olive-comfort', 'polera-dual-sand', 'cargo-linen',
  'jogger-navy-line', 'jogger-contrast', 'short-graphite', 'cargo-olive',
  'chaqueta-heritage', 'short-colorblock', 'pantalon-tailored-sand', 'polera-sport-bordeaux',
])

export function srcsetCatalogo(url) {
  const match = typeof url === 'string' && url.match(/^\/images\/catalogo\/([a-z0-9-]+)\.jpg$/)
  if (!match || !conMiniatura.has(match[1])) return undefined
  return `/images/catalogo/${match[1]}-480.jpg 480w, ${url} 800w`
}
