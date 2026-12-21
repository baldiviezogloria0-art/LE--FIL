# LE-FIL

## Descripción del proyecto

LE-FIL es una plataforma web desarrollada para un negocio de costura y confección de prendas de vestir, orientada a digitalizar y optimizar sus operaciones comerciales.

El sistema permite centralizar la gestión de productos, clientes, inventario, reservas, ventas y pagos, contemplando una futura integración de los servicios de confección a medida y arreglos de prendas.

## Objetivo general

Desarrollar una plataforma web que facilite la administración de las operaciones comerciales de LE-FIL, garantizando la seguridad, integridad y organización de la información.

## Servicios del negocio

- Venta de prendas confeccionadas.
- Reserva de prendas desde el catálogo.
- Confección de prendas a medida.
- Arreglos y modificaciones de ropa.

Los servicios de confección y arreglos se contemplan inicialmente a nivel informativo y de interfaz demostrativa, debido a las limitaciones del modelo actual de base de datos.

## Tecnologías

| Componente | Tecnología |
|---|---|
| Frontend | Vue.js (SPA) |
| Navegación | Vue Router |
| Backend | ASP.NET Core y C# |
| Comunicación | API REST |
| Base de datos | PostgreSQL |
| Acceso a datos | Entity Framework Core y Npgsql |
| Autenticación | JWT Bearer |
| Documentación de API | Swagger / OpenAPI |
| Diseño de base de datos | DrawDB / DBML |
| Control de versiones | Git y GitHub |
| Gestión del proyecto | GitHub Projects |

## Arquitectura del sistema

LE-FIL utiliza una arquitectura monolítica en el backend, organizada mediante una separación lógica de responsabilidades.

El frontend se comunica con el backend mediante solicitudes HTTP a una API REST. El backend administra la lógica del negocio, la autenticación, las validaciones y el acceso a PostgreSQL.

```text
┌──────────────────────────┐
│         USUARIOS         │
│ Clientes y administradores│
└────────────┬─────────────┘
             │
             ▼
┌──────────────────────────┐
│         FRONTEND         │
│    Vue.js + Vue Router   │
└────────────┬─────────────┘
             │
          API REST
          HTTP / JSON
             │
             ▼
┌──────────────────────────┐
│    BACKEND MONOLÍTICO    │
│     ASP.NET Core / C#    │
│                          │
│  - Controladores         │
│  - Servicios             │
│  - Autenticación JWT     │
│  - Lógica del negocio    │
│  - Acceso a datos        │
└────────────┬─────────────┘
             │
      EF Core / Npgsql
             │
             ▼
┌──────────────────────────┐
│      BASE DE DATOS       │
│        PostgreSQL        │
└──────────────────────────┘
```

## Estructura del proyecto

```text
LE--FIL/
│
├── frontend/
│   └── Aplicación web con Vue.js
│
├── backend/
│   ├── LEFil.Api/
│   │   └── API REST y lógica del negocio
│   │
│   └── LEFil.Api.Tests/
│       └── Pruebas automatizadas
│
├── database/
│   ├── diagramas/
│   │   └── Diagramas y archivos DBML
│   │
│   ├── scripts/
│   │   └── Scripts SQL para PostgreSQL
│   │
│   └── datos_iniciales/
│       └── Datos iniciales y de prueba
│
├── docs/
│   └── Documentación técnica y funcional
│
├── .gitignore
└── README.md
```

## Módulos del sistema

### Autenticación y seguridad

- Registro de clientes.
- Inicio y cierre de sesión.
- Autenticación mediante JWT.
- Validación de contraseñas.
- Control de acceso mediante roles y permisos.
- Revocación de sesiones.

### Usuarios y clientes

- Administración de usuarios.
- Gestión de roles y permisos.
- Registro y actualización de clientes.
- Gestión de perfiles.
- Administración de direcciones.

### Productos y catálogo

- Gestión de productos y categorías.
- Administración de marcas, tallas y colores.
- Gestión de variantes de productos.
- Consulta pública del catálogo.
- Consulta de detalles de prendas.
- Filtrado de productos.

### Reservas

- Registro de reservas de prendas (operativo y para clientes autenticados).
- Consulta de reservas propias del cliente (`GET /api/clientes/mis-reservas` y `GET /api/clientes/mis-reservas/{id}`).
- Creación y cancelación de reservas propias del cliente (`POST /api/clientes/mis-reservas` y `PUT /api/clientes/mis-reservas/{id}/cancelar`), obteniendo la identidad desde el JWT validado.
- Validación de existencias disponibles considerando reservas activas (`PENDIENTE` y `CONFIRMADA`).
- Actualización de estados por personal autorizado y conversión de reservas en ventas.

### Ventas y pagos

- Registro de ventas.
- Registro de detalles de venta.
- Cálculo de importes.
- Gestión de métodos y estados de pago.
- Actualización de existencias.

### Inventario

- Consulta de existencias.
- Control de stock por variante y ubicación.
- Registro de entradas y salidas.
- Historial de movimientos.
- Validación de cantidades disponibles.

### Reportes operativos

- Reportes de ventas.
- Reportes de pagos.
- Reportes de reservas.
- Reportes de compras.
- Reportes de movimientos de inventario.
- Consultas mediante filtros.

### Confección y arreglos

Estos servicios forman parte del alcance comercial de LE-FIL.

Durante la etapa actual se contempla su presentación mediante interfaces informativas o demostrativas.

La implementación completa de órdenes de trabajo, medidas de clientes, materiales y seguimiento de confección queda pendiente de una futura ampliación del sistema.

## Base de datos

El proyecto utiliza un modelo relacional para PostgreSQL, diseñado bajo los principios de la Tercera Forma Normal (3FN).

El modelo base documentado está compuesto por 33 tablas y 2 vistas SQL de totales:

- `vw_venta_totales`
- `vw_compra_totales`

Las estructuras existentes permiten gestionar:

- Usuarios, roles y permisos.
- Clientes y direcciones.
- Departamentos y ciudades.
- Categorías, marcas, tallas y colores.
- Proveedores y productos.
- Variantes e imágenes.
- Inventario y ubicaciones de stock.
- Movimientos de inventario y kardex.
- Reservas, ventas y pagos.
- Cupones y envíos.
- Compras a proveedores.
- Favoritos y reseñas de clientes.

Adicionalmente, el backend incorpora un script incremental para gestionar la revocación de sesiones mediante la tabla `sesion_revocada`.

El esquema versionado contiene 34 tablas en total (33 base y 1 incremental), 2 vistas y 14 tipos enumerados. La instancia compartida debe mantenerse alineada con estos scripts.

Durante la entrega actual no se incorporarán nuevas tablas sin la aprobación del equipo.

### Documentación de base de datos

- [Informe de base de datos](docs/informe_base_datos.md)
- [Modelo y diccionario de datos](docs/modelo_base_datos.md)
- [Diagrama oficial DBML](database/diagramas/diagrama-db.dbml)

## API REST

La API permite la comunicación entre el frontend y el backend del sistema.

### Entorno local

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

Estas direcciones estarán disponibles cuando el backend se encuentre ejecutándose localmente.

### Endpoints principales

| Método | Ruta | Funcionalidad |
|---|---|---|
| GET | `/api/health` | Estado de la API y conexión a PostgreSQL |
| POST | `/api/auth/registro` | Registro de clientes |
| POST | `/api/auth/login` | Inicio de sesión |
| GET | `/api/auth/sesion` | Información, rol y permisos de la sesión actual |
| POST | `/api/auth/logout` | Cierre de sesión y revocación del token |
| GET | `/api/catalogo/productos` | Consultar catálogo público |
| GET | `/api/catalogo/productos/{id}` | Consultar producto y variantes |
| GET | `/api/catalogo/categorias` | Consultar categorías activas |
| GET | `/api/catalogo/ciudades` | Consultar ciudades para direcciones |
| GET | `/api/clientes/mi-perfil` | Consultar perfil |
| PUT | `/api/clientes/mi-perfil` | Actualizar perfil |
| GET/POST/PUT/DELETE | `/api/clientes/mis-direcciones` | Administrar direcciones propias |
| GET | `/api/clientes/mis-reservas` | Consultar reservas propias del cliente |
| GET | `/api/clientes/mis-reservas/{id}` | Consultar detalle de reserva propia |
| POST | `/api/clientes/mis-reservas` | Crear reserva propia del cliente |
| PUT | `/api/clientes/mis-reservas/{id}/cancelar` | Cancelar reserva propia |
| GET | `/api/reservas` | Consultar reservas (personal autorizado) |
| POST | `/api/reservas` | Registrar reserva (personal autorizado) |
| PUT | `/api/reservas/{id}` | Actualizar reserva (personal autorizado) |
| GET | `/api/ventas` | Consultar ventas |
| POST | `/api/ventas` | Registrar venta |
| GET/PUT | `/api/pagos/{id}` | Consultar y actualizar pago |
| GET | `/api/inventarios` | Consultar inventario |
| POST | `/api/inventarios/ajustes` | Registrar ajuste de inventario |
| GET | `/api/reportes/resumen` | Resumen operativo del panel |
| GET | `/api/reportes/ventas` | Consultar reporte de ventas |

Las rutas protegidas requieren autenticación mediante JWT y los permisos correspondientes.

### Documentación del backend

- [Resumen del backend](docs/RESUMEN_BACKEND.md)
- [Documentación de operaciones](docs/backend_operaciones.md)
- [Documentación de la API](backend/LEFil.Api/README.md)

## Instalación y ejecución

### Requisitos previos

- Git.
- Node.js y npm.
- .NET SDK compatible con el proyecto.
- Acceso a PostgreSQL en Supabase compartido (no requiere instalación local).

### 1. Clonar el repositorio

```bash
git clone https://github.com/baldiviezogloria0-art/LE--FIL.git
cd LE--FIL
```

### 2. Configurar la base de datos

Para el entorno compartido, seguir la [guía de conexión a Supabase](docs/guia_conexion_supabase.md). No volver a ejecutar el esquema ni los datos iniciales en la base compartida. Solo para una base independiente de desarrollo, consultar:

```text
database/scripts/
database/datos_iniciales/
```

Aplicar los scripts incrementales requeridos por el backend.

### 3. Configurar el backend

Configurar la cadena de conexión a PostgreSQL y los parámetros de autenticación JWT mediante variables de entorno o .NET User Secrets.

No almacenar contraseñas ni claves privadas en el repositorio.

### 4. Ejecutar el backend

```powershell
cd backend/LEFil.Api
dotnet restore
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --urls "http://localhost:5000"
```

Consultar Swagger en la dirección indicada por la terminal.

### 5. Ejecutar el frontend

En una segunda terminal, desde la raíz del repositorio:

```bash
cd frontend
npm ci
npm run dev
```

Utilizar la dirección proporcionada por el servidor de desarrollo.

Mantener las dos terminales activas. Abrir `http://localhost:5000/api/health` y comprobar que `baseDatos` sea `disponible`. Si no lo es, revisar la cadena de conexión local sin publicar secretos.

## Organización del equipo

| Integrante | Área de responsabilidad |
|---|---|
| Gloria | Análisis, documentación y coordinación |
| Alex | Diseño de interfaces y experiencia de usuario |
| Ángel | Desarrollo frontend |
| Julieth | Backend, autenticación y administración |
| Neysa | Backend y operaciones comerciales |
| Ryan | Base de datos PostgreSQL |

## Gestión del proyecto

El seguimiento de actividades se realiza mediante GitHub Projects, utilizando tareas individuales, responsables, prioridades y fechas de entrega.

[Tablero de seguimiento LE-FIL](https://github.com/users/baldiviezogloria0-art/projects/5/views/1)

### Flujo de trabajo

1. Seleccionar una tarea asignada.
2. Crear una rama independiente.
3. Desarrollar la funcionalidad.
4. Realizar pruebas.
5. Registrar los cambios mediante commits.
6. Crear un pull request.
7. Revisar y aprobar los cambios.
8. Integrar los cambios a main.
9. Actualizar el estado de la tarea.

### Convención de ramas

- `main`: rama principal.
- `feature/`: nuevas funcionalidades.
- `fix/`: correcciones de errores.
- `docs/`: cambios de documentación.

### Convención de commits

```text
feat: incorporar nueva funcionalidad
fix: corregir error
docs: actualizar documentación
refactor: reorganizar código
test: incorporar pruebas
style: actualizar estilos visuales
```

## Estado actual del proyecto

**Entrega académica integrada en `main` mediante el PR #42 (`9dbf53a`), con Supabase compartido y evidencias de aceptación final por completar.**

| Componente | Estado |
|---|---|
| Análisis de requisitos | Documentado y actualizado |
| Diseño de interfaces | Integrado en Vue.js |
| Estructura Vue.js + Vue Router | Integrada y compilada (`npm run build` OK) |
| Autenticación backend | Implementada con JWT, hash, revocación y validación de clave segura |
| Usuarios y clientes | Backend y panel administrativo implementados |
| Productos y catálogo | Backend, catálogo público, filtros y panel administrativo implementados |
| Reservas operativas | Backend y panel administrativo implementados |
| Reservas para clientes | Implementadas (`/api/clientes/mis-reservas`, botón Reservar y sección Mis reservas) |
| Ventas y pagos | Backend y panel administrativo implementados (sin pagos en línea simulados) |
| Inventario | Backend y panel administrativo implementados (protege stock negativo y reservas activas) |
| Reportes operativos | Backend y panel administrativo implementados (incluye resumen operativo) |
| Base de datos | 33 tablas base + 1 tabla incremental (`sesion_revocada`) + 2 vistas SQL en Supabase |
| Confección y arreglos | Interfaces informativas y demostrativas con validación y resumen (sin persistencia) |
| Integración frontend y backend | Implementada mediante API REST y proxy/CORS |
| Pruebas automatizadas | 48/48 backend reportadas con arnés offline; 41/41 frontend verificadas en la revisión de registro |
| Pruebas integrales con Supabase | Conectividad verificada (`/api/health` y catálogo); flujos con datos de prueba pendientes de evidencia visual |
| Documentación técnica | Actualizada (incluye manuales, matriz de pruebas y checklist final) |

## Documentación de entrega

- [Índice de documentación](docs/README.md)
- [Informe de revisión final](docs/informe_revision_final.md)
- [Manual de usuario](docs/manual_usuario.md) y [manual de administrador](docs/manual_administrador.md)
- [Matriz de pruebas finales](docs/matriz_pruebas_finales.md) y [checklist](docs/checklist_entrega_final.md)

## Próximas actividades

- PR #42 integrado en `main`; repetir pruebas automatizadas en una instalación limpia y documentar resultados.
- Ejecutar en Supabase compartido la verificación de permisos del rol `CLIENTE` (no debe tener permisos administrativos).
- Realizar y registrar capturas de pantalla de la presentación final con datos ficticios.
- Configurar `VITE_WHATSAPP_NUMBER` cuando el negocio defina su número oficial.

---

Proyecto LE-FIL | Gestión 2026
