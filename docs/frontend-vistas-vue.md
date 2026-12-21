# Integración de los diseños LE-FIL con Vue Router

## Rutas integradas

| Ruta | Vista | Acceso | Alcance |
| --- | --- | --- | --- |
| `/` | `frontend/src/views/InicioView.vue` | Público | Hero editorial, servicios, prendas destacadas desde la API e identidad LE-FIL. |
| `/catalogo` | `frontend/src/views/CatalogoView.vue` | Público | Catálogo real desde `/api/catalogo/productos` con búsqueda y filtros, más sección claramente separada de referencias demostrativas con imagen. |
| `/productos/:id` | `frontend/src/views/DetalleProducto.vue` | Público | Detalle real con variantes de color/talla, stock disponible descontando reservas activas, agregar al carrito y botón **Reservar ahora** conectado a `POST /api/clientes/mis-reservas`. |
| `/productos/demo/:id` | `frontend/src/views/DetalleDemoView.vue` | Público | Ficha referencial de demostración (sin compra ni reserva). |
| `/carrito` | `frontend/src/views/CarritoView.vue` | Público (reserva requiere sesión) | Carrito persistente en `localStorage`, sincronización de precios/stock con catálogo y conversión a reserva real (`POST /api/clientes/mis-reservas`). |
| `/perfil` | `frontend/src/views/PerfilView.vue` | Protegida (`requiresAuth`) | Edición de datos personales, CRUD de direcciones propias y sección **Mis reservas** (detalle y cancelación). |
| `/admin` | `frontend/src/views/AdminPanelView.vue` | Protegida (`requiresAuth` + `requiresStaff`) | Panel administrativo por permisos: resumen, usuarios, clientes, productos, categorías, variantes, reservas, ventas, pagos, inventario, movimientos y reportes. |
| `/inicio-sesion` | `frontend/src/views/IniciarSecion.vue` | Público | Inicio de sesión JWT y carga de rol/permisos desde `/api/auth/sesion`. |
| `/registro` | `frontend/src/views/Registro.vue` | Público | Registro público con rol `CLIENTE`. |
| `/confeccion` | `frontend/src/views/ConfeccionView.vue` | Público | Información y formulario de cotización referencial (sin persistencia en BD; WhatsApp controlado por `VITE_WHATSAPP_NUMBER`). |
| `/arreglos` | `frontend/src/views/ArreglosView.vue` | Público | Catálogo informativo de arreglos y formulario de cotización referencial (sin persistencia en BD; WhatsApp controlado por `VITE_WHATSAPP_NUMBER`). |

## Alcance y datos

- Los productos reales provienen exclusivamente de la API REST (`/api/catalogo/productos`).
- Las referencias demostrativas (`coleccionDemo.js`) están etiquetadas como *Referencia* y no permiten carrito ni reservas.
- Las vistas de confección y arreglos son informativas/demostrativas: validan campos, generan resumen descargable/copiable y habilitan WhatsApp solo si `VITE_WHATSAPP_NUMBER` está configurado.
- No se procesan pagos en línea ni se simulan transacciones exitosas.

## Notas de seguridad frontend

- El token JWT se almacena en `sessionStorage` y se revoca en backend al cerrar sesión.
- Los guards de Vue Router protegen `/perfil` y `/admin`, pero la autorización real siempre se valida en el backend (`RequierePermisoAttribute` y obtención de identidad desde el JWT).
