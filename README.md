# LE-FIL

## Descripción del proyecto

LE-FIL es un sitio web responsivo para un negocio de costura y confección de prendas de vestir. Permitirá consultar y gestionar la venta de prendas confeccionadas, la confección de prendas a medida y los servicios de arreglos o modificaciones de ropa desde un navegador en computadoras y celulares.

## Servicios

- Venta de prendas confeccionadas.
- Confección de prendas a medida.
- Arreglos y modificaciones de ropa.

## Tecnologías

- **Frontend:** Vue.js para el sitio web responsivo.
- **Backend:** ASP.NET Core y C# (API REST).
- **Base de datos:** PostgreSQL.
- **Diseño de base de datos:** DrawDB / DBML.
- **Control de versiones:** Git y GitHub.

## Estructura del proyecto

```text
LE--FIL/
│
├── frontend/
│   └── Sitio web responsivo con Vue.js
│
├── backend/
│   └── API y lógica del sistema con ASP.NET Core
│
├── database/
│   ├── diagramas/
│   │   └── Diagramas y archivos DBML de la base de datos
│   │
│   ├── scripts/
│   │   └── Scripts DDL e índices para PostgreSQL
│   │
│   └── datos_iniciales/
│       └── Datos iniciales y de prueba (separados del esquema)
│
├── docs/
│   └── Documentación técnica y diccionario de datos
│
├── .gitignore
└── README.md
```

## Base de datos

El proyecto utiliza un modelo relacional normalizado en **3ra Forma Normal (3FN pura)** para **PostgreSQL**, compuesto por **33 tablas** y **2 vistas SQL** de totales (`vw_venta_totales` y `vw_compra_totales`).

Estas tablas permiten gestionar:

- Usuarios, roles, permisos granulares (`rol_permiso`) y clientes.
- Departamentos, ciudades, direcciones de entrega y ubicaciones de stock.
- Categorías, marcas, tallas, colores, proveedores, productos, variantes e imágenes.
- Inventario por ubicación, movimientos, control de operaciones y kardex.
- Reservas, ventas, pagos, cupones y envíos.
- Compras a proveedores.
- Favoritos y reseñas de clientes.

Consulta el informe técnico completo en [docs/informe_base_datos.md](docs/informe_base_datos.md), el diccionario de datos en [docs/modelo_base_datos.md](docs/modelo_base_datos.md) y el diagrama oficial en [database/diagramas/diagrama-db.dbml](database/diagramas/diagrama-db.dbml).

En futuras etapas se podrán incorporar tablas específicas para gestionar órdenes de confección, medidas de clientes y materiales de costura.

## Alcance y visión

El proyecto final se desarrolla y presenta como un **sitio web responsivo**. Su interfaz se utilizará desde el navegador en computadoras, tabletas y celulares. La aplicación móvil no forma parte del alcance ni de los entregables actuales.

Como visión a largo plazo, después de lanzar el sitio web y cuando el negocio se expanda, LE-FIL podrá evaluar una aplicación móvil complementaria que reutilice los servicios y datos del sistema.

## Estado del proyecto

**En desarrollo.**

Actualmente se trabaja en el diseño del sitio web, la documentación, la normalización a 3FN y la migración completa de la base de datos a PostgreSQL. La estructura e implementación del frontend Vue se desarrollarán en sus tareas correspondientes.
