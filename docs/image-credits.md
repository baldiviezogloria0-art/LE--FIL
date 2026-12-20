# Imágenes del catálogo LE-FIL

La portada utiliza `frontend/public/images/portada/coleccion-editorial.jpg`, imagen editorial proporcionada por el equipo para ilustrar el conjunto negro con detalles rojos. Se convirtió a JPEG optimizado para su presentación web.

## Archivos preparados

Las imágenes de `frontend/public/images/catalogo/` provienen de `Fotos LFL.zip`. Sus nombres originales indican generación con Gemini. Se optimizaron a JPEG de 800 píxeles de ancho con calidad 82. Son ilustraciones para pruebas y referencias. Algunas muestran marcas visibles en el archivo original. Sustituirlas por fotos autorizadas de las prendas antes de publicar una tienda real.

| Archivo | Uso |
| --- | --- |
| `polera-vino.jpg`, `short-gris.jpg`, `pijama-cuadros.jpg` | Nuevos productos de prueba |
| `buzo-negro-ilustrativo.jpg`, `chompa-gris-ilustrativa.jpg` | Recortes ilustrativos para los productos iniciales |
| `conjunto-negro-rojo.jpg`, `conjunto-negro-dorado.jpg`, `conjunto-azul-blanco.jpg`, `conjunto-negro-blanco.jpg`, `pijama-estrellas.jpg` | Referencias de demostración |
| `pantalon-negro.jpg` | Archivo disponible para una futura referencia |

Las tarjetas usan versiones de 480 y 800 píxeles mediante `srcset`, carga diferida y decodificación asíncrona. Las fichas muestran la versión de 800 píxeles. Al añadir un archivo local, generar su versión `-480.jpg` y registrarlo en `imagenesCatalogo.js` para habilitar la selección de tamaño.

Las tarjetas muestran la etiqueta de referencia o de imagen ilustrativa cuando corresponde. Las fotos de productos reales deben representar la prenda y sus variantes.

## Cargar datos de prueba

1. Publicar o ejecutar el frontend con los archivos de `frontend/public/images/catalogo/`.
2. Abrir SQL Editor del proyecto de pruebas de Supabase y revisar `database/pruebas/catalogo_imagenes_prueba.sql`.
3. Ejecutar el script una vez. Añade tres productos ficticios con variantes y stock, y reemplaza únicamente las URL de ejemplo originales de los tres productos iniciales. Si una URL original ya se cambió, se conserva.
4. Recargar el catálogo. Si el esquema inicial no contiene los catálogos indicados, el script revierte sus cambios y muestra el motivo.

Las rutas `/images/catalogo/...` se sirven desde el frontend. Para una instalación bajo un subdirectorio o con otro alojamiento, usar URL completas del sitio o de Storage en el SQL. El script está destinado a una base de pruebas compartida y no debe ejecutarse en producción.

## Usar Supabase Storage

Para alojar las imágenes fuera del frontend, crear o usar un bucket destinado a imágenes públicas de catálogo, siempre que su contenido pueda ser público. Subir los JPEG optimizados, copiar la URL pública de cada archivo y guardarla en `imagen_producto.url_imagen`. Mantener `texto_alternativo` y `es_principal`. No guardar claves en el frontend. Para imágenes privadas se necesitan URL firmadas con caducidad.

Supabase sirve los archivos mediante CDN. Las transformaciones de tamaño sobre la marcha dependen del plan. Preoptimizar los archivos evita depender de ellas. En Vue las tarjetas usan carga diferida y decodificación asíncrona.

Fuentes [CDN de Storage](https://supabase.com/docs/guides/storage/cdn/fundamentals), [transformaciones](https://supabase.com/docs/guides/storage/serving/image-transformations), [carga de archivos](https://supabase.com/docs/guides/storage/uploads/standard-uploads).
