# LE-FIL

## Descripción del proyecto

LE-FIL es una plataforma web desarrollada para un negocio de costura y confección de prendas de vestir. El sistema permitirá gestionar la venta de prendas confeccionadas, la confección de prendas a medida y los servicios de arreglos o modificaciones de ropa.

## Servicios

- Venta de prendas confeccionadas.
- Confección de prendas a medida.
- Arreglos y modificaciones de ropa.

## Tecnologías

- **Frontend:** Vue.js.
- **Backend:** ASP.NET Core y C#.
- **Base de datos:** SQL Server.
- **Diseño de base de datos:** DrawDB.
- **Control de versiones:** Git y GitHub.

## Estructura del proyecto

```text
LE--FIL/
│
├── frontend/
│   └── Aplicación web con Vue.js
│
├── backend/
│   └── API y lógica del sistema con ASP.NET Core
│
├── database/
│   ├── diagramas/
│   │   └── Diagramas de la base de datos
│   │
│   ├── scripts/
│   │   └── Scripts SQL Server
│   │
│   └── datos_iniciales/
│       └── Datos de prueba e iniciales
│
├── docs/
│   └── Documentación del proyecto
│
├── .gitignore
└── README.md
```

## Base de datos

El proyecto utiliza un modelo de base de datos de **27 tablas**, diseñado en DrawDB y adaptado para SQL Server.

Estas tablas permiten gestionar:

- Usuarios y roles.
- Clientes y direcciones.
- Categorías, marcas y proveedores.
- Productos y variantes.
- Inventario y ubicaciones.
- Reservas y detalles de reservas.
- Ventas, pagos y cupones.
- Compras y proveedores.
- Envíos.
- Favoritos y reseñas.
- Movimientos y control del inventario.

En futuras etapas se podrán incorporar tablas específicas para gestionar órdenes de confección, medidas de clientes y materiales de costura.

## Estado del proyecto

**En desarrollo.**

Actualmente se trabaja en la organización del repositorio, el diseño de la base de datos y la preparación de los scripts SQL Server.
