# Documentación técnica del sistema LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-05 |
| Issue | #7 |
| Fecha | 20/12/2026 |
| Versión | 1.1 |
| Estado | En desarrollo |

## 2. Introducción

LE-FIL es una plataforma web orientada a la gestión
de las operaciones comerciales de un negocio de
venta, confección y arreglos de prendas de vestir.

La presente documentación describe la arquitectura,
tecnologías, componentes, seguridad, instalación
y limitaciones técnicas del sistema.

## 3. Arquitectura del sistema

El backend utiliza una arquitectura monolítica
con separación lógica de responsabilidades.

El frontend constituye una aplicación de página
única (SPA) que se comunica con la API REST.

```mermaid
flowchart TD
    U[Usuarios] --> F[Frontend Vue.js]
    F -->|HTTP / JSON| B[API REST ASP.NET Core]
    subgraph Backend monolítico
        B --> C[Controladores]
        C --> S[Servicios y lógica del negocio]
        S --> D[Entity Framework Core]
    end
    D --> P[(PostgreSQL)]
```

### 3.1. Capa de presentación

Responsable de la interacción con los usuarios.

- Interfaces desarrolladas en Vue.js.
- Navegación mediante Vue Router.
- Componentes y vistas reutilizables.
- Formularios y validaciones de entrada.
- Consumo de servicios REST.

### 3.2. Capa de aplicación

Responsable de procesar solicitudes y aplicar
las reglas del negocio.

- Controladores ASP.NET Core.
- Validación de datos.
- Autenticación y autorización.
- Gestión de operaciones comerciales.
- Manejo de respuestas HTTP.

### 3.3. Capa de acceso a datos

Responsable de la comunicación con PostgreSQL.

- Entity Framework Core.
- Proveedor Npgsql.
- Modelos de entidades.
- Consultas y transacciones.
- Persistencia de información.

## 4. Tecnologías

| Tecnología | Versión o descripción |
|---|---|
| Vue.js | 3.5.42 |
| Vue Router | 5.3.1 |
| Vite | 8.2.2 |
| ASP.NET Core | .NET 10 |
| C# | Lenguaje del backend |
| PostgreSQL | Motor de base de datos |
| Npgsql EF Core | 10.0.0 |
| Swashbuckle | 10.0.1 |
| JWT Bearer | Autenticación |
| Swagger/OpenAPI | Documentación de la API |
| DrawDB/DBML | Modelado de base de datos |
| Git y GitHub | Control de versiones |
| GitHub Projects | Seguimiento de tareas |

Las versiones del frontend corresponden a las
dependencias declaradas en package.json.

## 5. Estructura del repositorio

```text
LE--FIL/
├── frontend/
├── backend/
│   ├── LEFil.Api/
│   └── LEFil.Api.Tests/
├── database/
│   ├── diagramas/
│   ├── scripts/
│   └── datos_iniciales/
├── docs/
│   ├── diagrmas/
│   ├── requisitos.md
│   ├── casos_de_uso.md
│   ├── flujos_procesos.md
│   ├── criterios_aceptacion.md
│   ├── documentacion_tecnica.md
│   ├── guia_conexion_supabase.md
│   ├── frontend-vistas-vue.md
│   ├── informe_revision_final.md
│   ├── manual_usuario.md
│   ├── manual_administrador.md
│   ├── matriz_pruebas_finales.md
│   ├── checklist_entrega_final.md
│   └── seguimiento_proyecto.md
└── README.md
```

## 6. Módulos del sistema

| Módulo | Responsabilidad |
|---|---|
| Autenticación | Registro, inicio y cierre de sesión. |
| Usuarios | Administración de usuarios, roles y permisos. |
| Clientes | Gestión de perfiles y direcciones. |
| Catálogo | Consulta de productos y variantes. |
| Productos | Administración de prendas y categorías. |
| Reservas | Registro y control de reservas. |
| Ventas | Registro de operaciones comerciales. |
| Pagos | Gestión de métodos y estados de pago. |
| Inventario | Control de existencias y movimientos. |
| Reportes | Consulta de información operativa. |
| Confección | Presentación informativa o demostrativa. |
| Arreglos | Presentación informativa o demostrativa. |

La existencia de un módulo en el backend no implica
que su interfaz frontend esté integrada y probada.

## 7. Base de datos

El sistema utiliza PostgreSQL con un modelo relacional
diseñado bajo los principios de la Tercera Forma
Normal (3FN).

El modelo base documentado contiene 33 tablas y
dos vistas SQL:

- vw_venta_totales.
- vw_compra_totales.

El backend incorpora adicionalmente un script
incremental para la revocación de sesiones.

El esquema versionado comprende 34 tablas (33 base y una incremental), 2 vistas y 14 enums.

### 7.1. Grupos de entidades

- Usuarios, roles y permisos.
- Clientes y direcciones.
- Productos y variantes.
- Categorías, marcas, tallas y colores.
- Inventario, ubicaciones y movimientos.
- Reservas y detalles.
- Ventas, pagos y detalles.
- Compras y proveedores.
- Cupones y envíos.
- Favoritos y reseñas.

### 7.2. Integridad de datos

La integridad de los datos se establece mediante:

- Claves primarias.
- Claves foráneas.
- Restricciones de unicidad.
- Validaciones de negocio.
- Transacciones.
- Restricciones de cantidades y relaciones.

### 7.3. Restricciones

No se incorporarán nuevas tablas sin aprobación
del equipo.

La gestión completa de confección y arreglos
permanece pendiente por falta de estructuras
específicas para órdenes, medidas y materiales.

## 8. Comunicación mediante API REST

Dirección local configurada:

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

### 8.1. Endpoints principales

| Método | Endpoint | Función |
|---|---|---|
| GET | /api/health | Estado de API y BD |
| POST | /api/auth/registro | Registro de clientes |
| POST | /api/auth/login | Autenticación |
| GET | /api/auth/sesion | Perfil, rol y permisos de sesión |
| POST | /api/auth/logout | Cierre de sesión y revocación |
| GET | /api/catalogo/productos | Catálogo público |
| GET | /api/catalogo/productos/{id} | Detalle de producto |
| GET | /api/catalogo/categorias | Categorías activas |
| GET | /api/catalogo/ciudades | Ciudades para direcciones |
| GET | /api/clientes/mi-perfil | Consultar perfil |
| PUT | /api/clientes/mi-perfil | Actualizar perfil |
| GET/POST/PUT/DELETE | /api/clientes/mis-direcciones | Direcciones del cliente |
| GET | /api/clientes/mis-reservas | Reservas del cliente autenticado |
| GET | /api/clientes/mis-reservas/{id} | Detalle de reserva propia |
| POST | /api/clientes/mis-reservas | Crear reserva propia |
| PUT | /api/clientes/mis-reservas/{id}/cancelar | Cancelar reserva propia |
| GET | /api/reservas | Consultar reservas (personal) |
| POST | /api/reservas | Registrar reserva (personal) |
| PUT | /api/reservas/{id} | Actualizar reserva (personal) |
| GET | /api/ventas | Consultar ventas |
| POST | /api/ventas | Registrar venta |
| GET | /api/pagos/{id} | Consultar pago |
| PUT | /api/pagos/{id} | Actualizar pago |
| GET | /api/inventarios | Consultar existencias |
| POST | /api/inventarios/ajustes | Ajustar existencias |
| GET | /api/inventarios/movimientos | Consultar movimientos |
| GET | /api/reportes/resumen | Resumen operativo |
| GET | /api/reportes/ventas | Reporte de ventas |
| GET | /api/reportes/pagos | Reporte de pagos |
| GET | /api/reportes/reservas | Reporte de reservas |

Las rutas protegidas requieren autenticación
y los permisos correspondientes.

## 9. Seguridad del sistema

### 9.1. Autenticación

El backend utiliza JWT Bearer para autenticar
las solicitudes protegidas.

Las contraseñas se almacenan mediante funciones
de hash y no en texto plano.

### 9.2. Autorización

Los permisos se verifican mediante la información
de usuarios, roles y permisos de PostgreSQL.

### 9.3. Protección de datos

- Validación de tokens.
- Control de acceso por permisos.
- Revocación de sesiones.
- Validación de datos recibidos.
- Protección de información privada.
- Restricción del acceso a recursos de otros clientes.

Las rutas de reservas propias están implementadas; el backend toma la identidad del JWT y restringe el acceso por propietario. La validación manual integral sigue pendiente de evidencia.

### 9.4. Credenciales

Las claves JWT y contraseñas de PostgreSQL deben
configurarse mediante variables de entorno o
.NET User Secrets.

No se deben publicar credenciales reales en GitHub.

## 10. Instalación y ejecución

### 10.1. Requisitos previos

- Git.
- .NET SDK 10.
- Acceso a Supabase (PostgreSQL compartido).
- Node.js compatible con package.json.
- npm.

### 10.2. Clonar el proyecto

```bash
git clone https://github.com/baldiviezogloria0-art/LE--FIL.git
cd LE--FIL
```

### 10.3. Configurar PostgreSQL

Consultar la [guía de Supabase](guia_conexion_supabase.md). En la instancia compartida no ejecutar de nuevo los scripts de creación ni datos iniciales. Para una instancia independiente, aplicar los scripts originales e incrementales en orden.

### 10.4. Ejecutar el backend

```powershell
cd backend/LEFil.Api
dotnet restore
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --urls "http://localhost:5000"
```

Configurar previamente la conexión PostgreSQL
y los parámetros JWT.

Abrir Swagger en la dirección indicada por
la terminal.

### 10.5. Ejecutar el frontend

Desde la raíz del repositorio:

```bash
cd frontend
npm ci
npm run dev
```

Abrir la dirección local indicada por Vite.

### 10.6. Compilar el frontend

```bash
npm run build
```

La configuración de la URL de la API y la conexión
integral deberán verificarse con el equipo.

## 11. Pruebas del sistema

### 11.1. Pruebas funcionales

Verifican el cumplimiento de los requisitos y
casos de uso.

### 11.2. Pruebas automatizadas

El proyecto incorpora pruebas automatizadas
del backend.

Para ejecutarlas desde la raíz:

```bash
dotnet test backend/LEFil.Api.Tests
```

### 11.3. Pruebas de integración

Deberán comprobar la comunicación entre:

- Frontend y backend.
- Backend y PostgreSQL.
- Autenticación y rutas protegidas.
- Reservas, ventas, pagos e inventario.

Tras el PR #42 se reportaron 48/48 pruebas backend con arnés offline y 36/36 frontend; la revisión posterior del registro verificó 41/41 frontend. No equivalen a una validación E2E en Supabase. Consultar [matriz de pruebas](matriz_pruebas_finales.md).

## 12. Gestión de versiones

| Rama | Propósito |
|---|---|
| main | Versión principal |
| feature/ | Desarrollo de funcionalidades |
| fix/ | Correcciones |
| docs/ | Documentación |

Los cambios deberán revisarse mediante pull requests
antes de integrarse a la rama principal.

## 13. Limitaciones y pendientes

- Adjuntar evidencias E2E del catálogo, registro, reservas, ventas, pagos, inventario y reportes.
- Confirmar permisos del rol CLIENTE con Ryan y repetir las pruebas .NET con NuGet.
- Confección y arreglos se mantienen informativos, sin persistencia; WhatsApp es opcional.
- No existe un proceso programado de barrido de reservas; el vencimiento se evalúa en operaciones y mediante `POST /api/reservas/vencer`.

## 14. Documentos relacionados

- [README](../README.md)
- [Requisitos](requisitos.md)
- [Casos de uso](casos_de_uso.md)
- [Procesos del negocio](flujos_procesos.md)
- [Criterios de aceptación](criterios_aceptacion.md)
- [Resumen del backend](RESUMEN_BACKEND.md)
- [Operaciones del backend](backend_operaciones.md)
- [Modelo de datos](modelo_base_datos.md)
- [Informe de base de datos](informe_base_datos.md)
- [Seguimiento del proyecto](seguimiento_proyecto.md)

## 15. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Documentación técnica inicial. |
| 1.1 | 20/12/2026 | Coordinación | Estado de integración, ejecución local, seguridad y pruebas. |
