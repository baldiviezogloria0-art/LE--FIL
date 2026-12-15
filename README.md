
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

- Registro de reservas de prendas.
- Consulta de reservas.
- Validación de existencias disponibles.
- Actualización de estados.
- Conversión de reservas en ventas.

Actualmente, los endpoints de reservas están orientados a usuarios con permisos de ventas.

El acceso específico para que los clientes puedan registrar y consultar sus propias reservas se encuentra pendiente de implementación.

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

El número definitivo de tablas deberá verificarse considerando los scripts incrementales aplicados.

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
| POST | `/api/auth/registro` | Registro de clientes |
| POST | `/api/auth/login` | Inicio de sesión |
| POST | `/api/auth/logout` | Cierre de sesión |
| GET | `/api/catalogo/productos` | Consultar catálogo |
| GET | `/api/catalogo/productos/{id}` | Consultar producto |
| GET | `/api/clientes/mi-perfil` | Consultar perfil |
| PUT | `/api/clientes/mi-perfil` | Actualizar perfil |
| GET | `/api/clientes/mis-direcciones` | Consultar direcciones |
| GET | `/api/reservas` | Consultar reservas |
| POST | `/api/reservas` | Registrar reserva |
| PUT | `/api/reservas/{id}` | Actualizar reserva |
| GET | `/api/ventas` | Consultar ventas |
| POST | `/api/ventas` | Registrar venta |
| GET | `/api/pagos/{id}` | Consultar pago |
| GET | `/api/inventarios` | Consultar inventario |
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
- PostgreSQL.

### 1. Clonar el repositorio

```bash
git clone https://github.com/baldiviezogloria0-art/LE--FIL.git
cd LE--FIL
```

### 2. Configurar la base de datos

Crear una base de datos PostgreSQL de desarrollo y ejecutar los scripts correspondientes ubicados en:

```text
database/scripts/
database/datos_iniciales/
```

Aplicar los scripts incrementales requeridos por el backend.

### 3. Configurar el backend

Configurar la cadena de conexión a PostgreSQL y los parámetros de autenticación JWT mediante variables de entorno o .NET User Secrets.

No almacenar contraseñas ni claves privadas en el repositorio.

### 4. Ejecutar el backend

```bash
cd backend/LEFil.Api
dotnet restore
dotnet build
dotnet run
```

Consultar Swagger en la dirección indicada por la terminal.

### 5. Ejecutar el frontend

Una vez integrada la estructura de Vue.js al repositorio, instalar las dependencias y ejecutar el servidor de desarrollo.

```bash
cd frontend
npm install
npm run dev
```

Utilizar la dirección proporcionada por el servidor de desarrollo.

Los comandos deberán validarse con el archivo package.json definitivo del frontend.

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

**En desarrollo.**

| Componente | Estado |
|---|---|
| Análisis de requisitos | En desarrollo |
| Diseño de interfaces | En desarrollo |
| Estructura Vue.js | Desarrollada localmente, pendiente de integración |
| Autenticación backend | Implementada, pendiente de validación integral |
| Usuarios y clientes | Backend implementado |
| Productos y catálogo | Backend implementado |
| Reservas operativas | Backend implementado |
| Reservas para clientes | Pendiente |
| Ventas y pagos | Backend implementado |
| Inventario | Backend implementado |
| Reportes operativos | Backend implementado |
| Base de datos | Modelo y scripts desarrollados |
| Confección y arreglos | Alcance demostrativo propuesto |
| Integración frontend y backend | Pendiente |
| Pruebas integrales con PostgreSQL | Pendiente |
| Documentación técnica | En desarrollo |

## Próximas actividades

- Integrar la estructura inicial de Vue.js.
- Implementar los formularios de registro e inicio de sesión.
- Configurar un entorno compartido de pruebas.
- Integrar frontend, backend y PostgreSQL.
- Implementar el acceso de clientes a sus propias reservas.
- Validar las funcionalidades mediante pruebas integrales.
- Completar la documentación técnica y funcional.
- Revisar los criterios de aceptación de cada módulo.

---

Proyecto LE-FIL | Gestión 2026
