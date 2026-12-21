# Especificación de requisitos del sistema LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-01 |
| Issue | #3 |
| Versión | 1.1 |
| Fecha | 20/12/2026 |
| Estado | Alcance documentado; aceptación manual por evidenciar |

## 2. Introducción

El presente documento establece los requisitos funcionales
y no funcionales del sistema LE-FIL, considerando las
necesidades del negocio, las tareas asignadas al equipo,
la arquitectura tecnológica y las capacidades actuales
de la base de datos.

## 3. Objetivo general

Desarrollar una plataforma web para gestionar las
operaciones comerciales de LE-FIL, facilitando la
administración de productos, clientes, reservas,
ventas, pagos e inventario.

## 4. Objetivos específicos

- Facilitar el acceso de los clientes al catálogo.
- Gestionar el registro y autenticación de usuarios.
- Administrar los productos y sus variantes.
- Permitir la reserva de prendas disponibles.
- Gestionar las ventas y pagos.
- Controlar las existencias del inventario.
- Facilitar la consulta de reportes operativos.
- Presentar los servicios de confección y arreglos.

## 5. Alcance del sistema

### 5.1. Alcance de la entrega actual

- Autenticación y autorización.
- Gestión de usuarios y clientes.
- Catálogo de productos.
- Gestión de reservas de prendas.
- Gestión de ventas y pagos.
- Control de inventario.
- Reportes operativos.
- Interfaces informativas de confección y arreglos.

### 5.2. Alcance futuro

- Órdenes de confección a medida.
- Registro de medidas de clientes.
- Gestión de materiales de costura.
- Órdenes de arreglos y modificaciones.
- Seguimiento de trabajos de confección.

Estas funcionalidades requieren una ampliación del
modelo de datos y no forman parte del alcance
funcional confirmado de la entrega actual.

## 6. Actores del sistema

| Actor | Descripción |
|---|---|
| Visitante | Usuario que consulta información pública y el catálogo. |
| Cliente | Usuario registrado que administra su perfil y solicita reservas. |
| Personal autorizado | Usuario que realiza operaciones según los permisos asignados. |
| Administrador | Usuario responsable de la administración general del sistema. |

Los nombres definitivos de los roles deberán corresponder
con los registros existentes en PostgreSQL.

## 7. Requisitos funcionales

### 7.1. Autenticación y autorización

| Código | Requisito | Prioridad |
|---|---|---|
| RF-01 | Permitir el registro de clientes mediante nombres, apellidos, correo y contraseña. | Alta |
| RF-02 | Permitir el inicio de sesión mediante correo y contraseña. | Alta |
| RF-03 | Permitir el cierre de sesión y revocación del token. | Alta |
| RF-04 | Restringir el acceso a funcionalidades según roles y permisos. | Alta |
| RF-05 | Permitir la administración de usuarios, roles y estados. | Alta |

### 7.2. Clientes

| Código | Requisito | Prioridad |
|---|---|---|
| RF-06 | Permitir al cliente consultar y actualizar su perfil. | Alta |
| RF-07 | Permitir al cliente administrar sus propias direcciones. | Media |
| RF-08 | Permitir al personal autorizado administrar clientes. | Alta |

### 7.3. Productos y catálogo

| Código | Requisito | Prioridad |
|---|---|---|
| RF-09 | Mostrar un catálogo público de productos activos. | Alta |
| RF-10 | Permitir consultar los detalles de cada producto. | Alta |
| RF-11 | Permitir filtrar productos por categorías. | Media |
| RF-12 | Mostrar las variantes disponibles de talla y color. | Alta |
| RF-13 | Permitir administrar productos y categorías. | Alta |
| RF-14 | Permitir administrar las variantes y precios de los productos. | Alta |

### 7.4. Reservas

| Código | Requisito | Prioridad |
|---|---|---|
| RF-15 | Permitir registrar reservas de prendas. | Alta |
| RF-16 | Validar las existencias disponibles antes de confirmar una reserva. | Alta |
| RF-17 | Permitir al personal autorizado consultar y actualizar reservas. | Alta |
| RF-18 | Permitir al cliente solicitar reservas desde el catálogo. | Alta |
| RF-19 | Permitir al cliente consultar únicamente sus propias reservas. | Alta |
| RF-20 | Permitir convertir una reserva en una venta. | Media |

Los requisitos RF-18 y RF-19 están implementados en el backend (`MisReservasController`, rutas `/api/clientes/mis-reservas`) y conectados al frontend (detalle de producto, carrito y sección *Mis reservas* en el perfil).

El cliente se identifica mediante el JWT validado, sin recibir permisos generales de ventas ni acceso a reservas ajenas.

### 7.5. Ventas y pagos

| Código | Requisito | Prioridad |
|---|---|---|
| RF-21 | Permitir registrar ventas y sus detalles. | Alta |
| RF-22 | Calcular los importes de las ventas. | Alta |
| RF-23 | Registrar los métodos de pago utilizados. | Alta |
| RF-24 | Permitir consultar ventas y pagos. | Alta |
| RF-25 | Permitir actualizar el estado de los pagos mediante usuarios autorizados. | Media |

### 7.6. Inventario

| Código | Requisito | Prioridad |
|---|---|---|
| RF-26 | Permitir consultar existencias por variante y ubicación. | Alta |
| RF-27 | Registrar movimientos de entrada y salida. | Alta |
| RF-28 | Actualizar las existencias mediante operaciones comerciales. | Alta |
| RF-29 | Evitar operaciones que generen existencias negativas. | Alta |
| RF-30 | Permitir consultar el historial de movimientos. | Media |

### 7.7. Reportes operativos

| Código | Requisito | Prioridad |
|---|---|---|
| RF-31 | Permitir consultar reportes de ventas. | Media |
| RF-32 | Permitir consultar reportes de pagos. | Media |
| RF-33 | Permitir consultar reportes de reservas. | Media |
| RF-34 | Permitir consultar movimientos de inventario. | Media |
| RF-35 | Permitir filtrar reportes por fechas y estados aplicables. | Media |
| RF-36 | Permitir consultar reportes de compras. | Media |

### 7.8. Confección y arreglos

| Código | Requisito | Prioridad |
|---|---|---|
| RF-37 | Mostrar información sobre los servicios de confección. | Media |
| RF-38 | Mostrar información sobre los servicios de arreglos. | Media |
| RF-39 | Presentar interfaces demostrativas de solicitud de confección. | Baja |
| RF-40 | Presentar interfaces demostrativas de solicitud de arreglos. | Baja |

Las interfaces demostrativas no deberán indicar que una
solicitud fue registrada correctamente si no existe
persistencia de datos en el backend.

## 8. Requisitos no funcionales

| Código | Categoría | Requisito |
|---|---|---|
| RNF-01 | Seguridad | Almacenar las contraseñas mediante funciones de hash seguras. |
| RNF-02 | Autenticación | Utilizar tokens JWT para las rutas protegidas. |
| RNF-03 | Autorización | Verificar los permisos del usuario desde el backend. |
| RNF-04 | Privacidad | Impedir que un cliente acceda a información privada de otro cliente. |
| RNF-05 | Usabilidad | Presentar interfaces claras y fáciles de utilizar. |
| RNF-06 | Adaptabilidad | Permitir una visualización adecuada en celulares, tablets y computadoras. |
| RNF-07 | Integridad | Mantener la consistencia de datos mediante restricciones y transacciones. |
| RNF-08 | Rendimiento | Proponer tiempos de respuesta inferiores a 3 segundos para consultas habituales en el entorno de pruebas. |
| RNF-09 | Mantenibilidad | Organizar el código en componentes, controladores, servicios y modelos. |
| RNF-10 | Compatibilidad | Garantizar el funcionamiento en los navegadores definidos para las pruebas. |
| RNF-11 | Manejo de errores | Mostrar mensajes comprensibles ante errores de validación y conexión. |
| RNF-12 | Documentación | Documentar los endpoints mediante Swagger y archivos Markdown. |
| RNF-13 | Configuración | Evitar almacenar credenciales reales en el repositorio. |
| RNF-14 | Recuperación | Definir y comprobar procedimientos de respaldo y restauración de datos. |
| RNF-15 | Versionamiento | Gestionar los cambios mediante ramas, commits y pull requests. |
| RNF-16 | Verificabilidad | Establecer pruebas y criterios de aceptación para cada funcionalidad. |

## 9. Reglas del negocio

| Código | Regla |
|---|---|
| RN-01 | El correo de cada usuario debe ser único. |
| RN-02 | La contraseña debe contener al menos ocho caracteres, una letra y un número. |
| RN-03 | El registro público asignará el rol CLIENTE. |
| RN-04 | Solo los productos y variantes activos podrán mostrarse en el catálogo público. |
| RN-05 | Las cantidades solicitadas deberán ser mayores que cero. |
| RN-06 | No podrán registrarse operaciones que excedan las existencias disponibles. |
| RN-07 | La fecha de vencimiento de una reserva deberá ser posterior a su fecha de registro. |
| RN-08 | Las reservas pendientes y confirmadas comprometen existencias mientras no hayan vencido. |
| RN-09 | Los precios de las reservas deberán obtenerse desde el backend. |
| RN-10 | Cada cliente deberá acceder únicamente a sus propios datos y reservas. |
| RN-11 | Las operaciones administrativas requerirán permisos específicos. |
| RN-12 | Las funcionalidades demostrativas no deberán generar registros ficticios. |
| RN-13 | No se incorporarán nuevas tablas sin aprobación del equipo. |

## 10. Restricciones tecnológicas

- Frontend: Vue.js y Vue Router.
- Backend: ASP.NET Core y C#.
- Arquitectura del backend: monolítica.
- Comunicación: API REST mediante HTTP y JSON.
- Base de datos: PostgreSQL.
- Acceso a datos: Entity Framework Core y Npgsql.
- Autenticación: JWT Bearer.
- Documentación de API: Swagger/OpenAPI.
- Control de versiones: Git y GitHub.
- Seguimiento: GitHub Projects.

## 11. Matriz de trazabilidad

La matriz permite relacionar los requisitos con las
tareas asignadas al equipo.

| Requisitos | Issues relacionados | Área |
|---|---|---|
| RF-01 al RF-05 | #15, #19, #20 | Frontend y backend |
| RF-06 al RF-08 | #16, #21 | Frontend y backend |
| RF-09 al RF-14 | #10, #11, #22 | Diseño y backend |
| RF-15 al RF-20 | #17, #23 | Frontend y backend |
| RF-21 al RF-25 | #24 | Backend |
| RF-26 al RF-30 | #25, #26 | Backend |
| RF-31 al RF-36 | #27 | Backend |
| RF-37 al RF-40 | #14, #17 | Frontend |
| RNF-01 al RNF-16 | Transversales | Equipo de desarrollo |

Las interfaces administrativas de ventas, pagos,
inventario e informes requieren una revisión adicional
de la distribución de tareas.

## 12. Riesgos y dependencias

| Código | Riesgo | Acción propuesta |
|---|---|---|
| R-01 | Interrupción o configuración incorrecta de Supabase. | Verificar health y secretos locales. |
| R-02 | Restricción de permisos en las reservas. | Implementar endpoints específicos para clientes. |
| R-03 | Diferencias entre documentación y código. | Actualizar los documentos del repositorio. |
| R-04 | Regresiones después de integrar frontend. | Ejecutar pruebas y registrar evidencias. |
| R-05 | Limitaciones del modelo de datos. | Delimitar el alcance de confección y arreglos. |
| R-06 | Validación manual del panel administrativo. | Probar ventas, permisos, inventario y reportes. |
| R-07 | Pruebas integrales pendientes. | Ejecutar pruebas de frontend, backend y PostgreSQL. |

## 13. Documentos de referencia

- [README principal](../README.md)
- [Resumen del backend](RESUMEN_BACKEND.md)
- [Operaciones del backend](backend_operaciones.md)
- [Informe de base de datos](informe_base_datos.md)
- [Modelo de base de datos](modelo_base_datos.md)

## 14. Validación y aprobación

Los requisitos deberán ser revisados por los responsables
de frontend, backend, diseño y base de datos.

La responsable de análisis y coordinación verificará
su correspondencia con las tareas del proyecto.

La aprobación de este documento no implica que todos
los requisitos se encuentren implementados.

## 15. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Elaboración inicial de requisitos. |
| 1.1 | 20/12/2026 | Coordinación | Reglas de vencimiento y riesgos actualizados tras PR #42. |
