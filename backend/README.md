# Backend de LE-FIL

Esta carpeta contiene la parte del proyecto que recibe las peticiones de la página y guarda la información en SQL Server.

## ¿Qué hay dentro?

- `LEFil.Api/Models`: las clases que representan las tablas de la base de datos.
- `LEFil.Api/Data/LeFilDbContext.cs`: conecta esas clases con SQL Server.
- `LEFil.Api/Controllers`: las rutas que puede usar el frontend.
- `LEFil.Api/Dtos`: ejemplos de los datos que recibe la API, como el inicio de sesión o una venta.

Las 27 clases de `Models` salen del diagrama de base de datos que ya está en el proyecto.

## Para abrirlo

En VS Code, abre la carpeta `backend/LEFil.Api`. Necesitas tener instalado .NET 10 y SQL Server LocalDB.

La primera vez, abre la terminal de VS Code y ejecuta:

```powershell
dotnet user-secrets init
dotnet user-secrets set "BootstrapAdmin:Email" "tu-correo@ejemplo.com"
dotnet user-secrets set "BootstrapAdmin:Password" "pon-aqui-una-clave-propia-de-12-caracteres"
dotnet user-secrets set "Jwt:Key" "pon-aqui-una-clave-larga-que-no-sea-la-del-ejemplo"
dotnet restore
dotnet run
```

La primera vez que inicia, crea la base `le_fil` y los roles de usuario. También crea el administrador si configuraste su correo y contraseña.

Cuando la terminal muestre la dirección local, ábrela en el navegador y agrega `/swagger` al final. Ahí puedes probar las rutas de la API.

Si tu SQL Server tiene otra dirección, cambia `ConnectionStrings:LeFil` en `LEFil.Api/appsettings.json`.

## Rutas que pueden probar

- `POST /api/auth/registro`: crea una cuenta de cliente.
- `POST /api/auth/login`: inicia sesión.
- `GET /api/catalogo/productos`: muestra los productos.
- `/api/clientes/mi-perfil`: muestra o cambia los datos del cliente conectado.
- `/api/ventas`: registra una venta y descuenta los productos del inventario.
- `/api/compras`: registra una compra; al recibirla, agrega productos al inventario.
- `/api/inventarios`: muestra el inventario y permite hacer ajustes.

Las demás rutas sirven para administrar categorías, marcas, productos, reservas, cupones, envíos y otros datos del diagrama. Algunas requieren iniciar sesión como administrador.

## Algo que falta en el diagrama

El proyecto habla de confección a medida y arreglos, pero todavía no tiene tablas para órdenes de costura ni medidas de clientes. Cuando el grupo decida cómo guardar esos datos, se pueden agregar al diagrama y luego al backend.
