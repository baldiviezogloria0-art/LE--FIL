# Probar las 16 prendas de LE-FIL

Las imágenes de `fotod.zip` se optimizaron a JPEG de 800 y 480 píxeles. Son ilustraciones generadas para pruebas. Algunas incluyen marcas visibles. Para una tienda real, sustituirlas por fotografías autorizadas de las prendas.

## Preparación

1. Trabajar en `feature/catalogo-16-prendas` y abrir la carpeta del repositorio.
2. En Supabase, abrir **SQL Editor** del proyecto de pruebas. El esquema y los datos base deben existir.
3. Copiar y ejecutar `database/pruebas/catalogo_16_prendas.sql`. En PowerShell se puede copiar con `Get-Content .\database\pruebas\catalogo_16_prendas.sql -Raw | Set-Clipboard`.
4. El resultado final debe mostrar 16 filas con cuatro variantes cada una. El script conserva el stock y los registros existentes al repetirse. No ejecutarlo en producción.

## Abrir la web

En una terminal, desde la raíz del repositorio, configurar la conexión del backend a la base de pruebas mediante la configuración habitual del equipo y ejecutar

```powershell
dotnet run --project .\backend\LEFil.Api --urls http://localhost:5000
```

En otra terminal, desde la raíz del repositorio, ejecutar

```powershell
Set-Location .\frontend
npm install
npm run dev
```

Abrir http://localhost:5173/catalogo. Buscar por ejemplo **Chompa Polo Midnight**, elegir opciones y agregar al carrito. Revisar también la segunda página y el filtro de pantalones. Si Vite utiliza otro puerto, usar el que indique la terminal y comprobar CORS en el backend.

Las rutas de imágenes se resuelven desde el frontend. La base guarda las rutas y los datos de inventario. No se suben archivos a Supabase Storage.

## Verificación

Desde `frontend`, ejecutar `npm test` y `npm run build`. La API expone los productos en `/api/catalogo/productos` y el detalle en `/api/catalogo/productos/{id}`.
