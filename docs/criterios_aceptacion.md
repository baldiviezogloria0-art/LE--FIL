# Criterios de aceptación del sistema LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-04 |
| Issue | #6 |
| Fecha | 15/12/2026 |
| Versión | 1.0 |
| Estado | Pendiente de validación |

## 2. Objetivo

Establecer las condiciones funcionales, técnicas y de
calidad que deberá cumplir cada módulo del sistema
LE-FIL para considerarse correctamente desarrollado,
verificado y aceptado.

## 3. Metodología de evaluación

Los criterios de aceptación se evaluarán mediante
pruebas funcionales, revisión del código, comprobación
de la base de datos y pruebas de integración.

Cada criterio tendrá uno de los siguientes estados:

- Pendiente: todavía no fue evaluado.
- Aprobado: cumple las condiciones establecidas.
- Rechazado: presenta errores o incumplimientos.
- Bloqueado: depende de otra funcionalidad o recurso.
- No aplica: se encuentra fuera del alcance aprobado.

## 4. Criterios de aceptación funcionales

### 4.1. Autenticación y autorización

Requisitos asociados: RF-01 al RF-05.
Casos de uso: CU-01 al CU-04.

| Código | Criterio de aceptación |
|---|---|
| CA-01 | El sistema permite registrar clientes con datos válidos. |
| CA-02 | El sistema rechaza correos electrónicos duplicados. |
| CA-03 | La contraseña contiene al menos ocho caracteres, una letra y un número. |
| CA-04 | El registro público asigna automáticamente el rol CLIENTE. |
| CA-05 | El usuario puede iniciar sesión con credenciales válidas. |
| CA-06 | El sistema rechaza credenciales incorrectas y usuarios inactivos. |
| CA-07 | El cierre de sesión invalida el token correspondiente. |
| CA-08 | Las rutas protegidas rechazan solicitudes sin autenticación válida. |
| CA-09 | Los usuarios únicamente acceden a operaciones autorizadas. |
| CA-10 | El administrador puede gestionar usuarios, roles y estados según sus permisos. |

### 4.2. Clientes y direcciones

Requisitos asociados: RF-06 al RF-08.
Casos de uso: CU-05 al CU-07.

| Código | Criterio de aceptación |
|---|---|
| CA-11 | El cliente puede consultar y actualizar su perfil. |
| CA-12 | El cliente puede registrar y consultar sus direcciones. |
| CA-13 | El cliente puede modificar o eliminar sus direcciones cuando las restricciones lo permitan. |
| CA-14 | El sistema impide consultar o modificar direcciones pertenecientes a otros clientes. |
| CA-15 | El personal autorizado puede registrar, consultar y actualizar clientes. |
| CA-16 | El sistema valida los campos requeridos antes de guardar la información. |

### 4.3. Productos y catálogo

Requisitos asociados: RF-09 al RF-14.
Casos de uso: CU-08 y CU-09.

| Código | Criterio de aceptación |
|---|---|
| CA-17 | El catálogo público muestra únicamente productos activos. |
| CA-18 | El usuario puede consultar los detalles de una prenda. |
| CA-19 | El catálogo permite filtrar productos por categoría. |
| CA-20 | El sistema muestra las variantes activas de talla y color. |
| CA-21 | El personal autorizado puede registrar y actualizar productos. |
| CA-22 | El sistema valida las categorías y marcas asociadas. |
| CA-23 | El sistema rechaza códigos SKU duplicados y precios negativos. |
| CA-24 | Los productos inactivos no aparecen en el catálogo público. |

### 4.4. Reservas

Requisitos asociados: RF-15 al RF-20.
Casos de uso: CU-10 al CU-12.

| Código | Criterio de aceptación |
|---|---|
| CA-25 | El personal autorizado puede registrar reservas de prendas. |
| CA-26 | El sistema verifica las existencias disponibles antes de registrar una reserva que comprometa stock. |
| CA-27 | El sistema rechaza cantidades iguales o inferiores a cero. |
| CA-28 | La fecha de vencimiento es posterior a la fecha de reserva. |
| CA-29 | El sistema obtiene el precio de la variante desde el backend. |
| CA-30 | El personal autorizado puede consultar y actualizar las reservas. |
| CA-31 | El cliente puede solicitar una reserva desde el catálogo. |
| CA-32 | El cliente únicamente puede consultar sus propias reservas. |
| CA-33 | Una reserva válida puede convertirse en una venta compatible. |

Observación:

Los criterios CA-31 y CA-32 ya cuentan con endpoints específicos para clientes (`/api/clientes/mis-reservas`) y pruebas unitarias automatizadas que verifican propiedad y stock libre. Su verificación integral en Supabase con usuarios de prueba queda registrada en [matriz_pruebas_finales.md](matriz_pruebas_finales.md).

No se asignan permisos generales de ventas a los clientes para habilitar estas funcionalidades; adicionalmente, el filtro `RequierePermisoAttribute` bloquea el rol `CLIENTE` en rutas operativas y administrativas.

### 4.5. Ventas y pagos

Requisitos asociados: RF-21 al RF-25.
Casos de uso: CU-13 y CU-14.

| Código | Criterio de aceptación |
|---|---|
| CA-34 | El sistema registra ventas con sus respectivos detalles. |
| CA-35 | El importe de la venta corresponde a los productos, cantidades y descuentos aplicables. |
| CA-36 | El sistema registra el método de pago seleccionado. |
| CA-37 | El sistema actualiza las existencias después de una venta exitosa. |
| CA-38 | El sistema rechaza ventas con existencias insuficientes. |
| CA-39 | El personal autorizado puede consultar ventas y pagos. |
| CA-40 | El sistema permite actualizar los campos autorizados de los pagos. |
| CA-41 | Una transacción fallida no deja registros parciales inconsistentes. |

### 4.6. Inventario

Requisitos asociados: RF-26 al RF-30.
Caso de uso: CU-15.

| Código | Criterio de aceptación |
|---|---|
| CA-42 | El sistema permite consultar existencias por variante y ubicación. |
| CA-43 | El sistema registra entradas y salidas autorizadas. |
| CA-44 | Las ventas y compras actualizan las existencias correspondientes. |
| CA-45 | El sistema impide generar existencias negativas. |
| CA-46 | Los movimientos pueden consultarse mediante su historial. |
| CA-47 | Los movimientos automáticos no se registran de manera duplicada. |

### 4.7. Reportes operativos

Requisitos asociados: RF-31 al RF-36.
Caso de uso: CU-16.

| Código | Criterio de aceptación |
|---|---|
| CA-48 | El sistema genera consultas de ventas. |
| CA-49 | El sistema genera consultas de pagos. |
| CA-50 | El sistema genera consultas de reservas. |
| CA-51 | El sistema permite consultar movimientos de inventario. |
| CA-52 | El sistema permite consultar compras. |
| CA-53 | Los filtros por fechas y estados funcionan según el reporte seleccionado. |
| CA-54 | El sistema rechaza intervalos de fechas inválidos. |
| CA-55 | Los resultados coinciden con la información registrada en PostgreSQL. |

### 4.8. Confección y arreglos

Requisitos asociados: RF-37 al RF-40.
Casos de uso: CU-17 y CU-18.

| Código | Criterio de aceptación |
|---|---|
| CA-56 | El sistema presenta información clara sobre el servicio de confección. |
| CA-57 | El sistema presenta información clara sobre el servicio de arreglos. |
| CA-58 | Las interfaces demostrativas se encuentran identificadas como tales. |
| CA-59 | El sistema no informa que una solicitud fue registrada si no existe persistencia en la base de datos. |
| CA-60 | Las interfaces respetan el alcance aprobado y no requieren nuevas tablas sin autorización. |

Observación:

La gestión completa de órdenes de trabajo, medidas,
materiales y seguimiento de confección permanece
fuera del alcance funcional confirmado.

El alcance demostrativo deberá ser aprobado por
el equipo antes de cerrar la tarea correspondiente.

## 5. Criterios de aceptación no funcionales

| Código | Requisito | Criterio de aceptación |
|---|---|---|
| CANF-01 | RNF-01 | Las contraseñas no se almacenan en texto plano. |
| CANF-02 | RNF-02 | Las rutas protegidas validan los tokens JWT. |
| CANF-03 | RNF-03 | Los permisos se verifican desde el backend. |
| CANF-04 | RNF-04 | Las pruebas de acceso a información ajena son rechazadas. |
| CANF-05 | RNF-05 | La interfaz presenta navegación comprensible y controles identificables. |
| CANF-06 | RNF-06 | Las pantallas se visualizan correctamente en los tamaños de pantalla definidos. |
| CANF-07 | RNF-07 | Las relaciones, restricciones y transacciones mantienen la integridad de los datos. |
| CANF-08 | RNF-08 | Las consultas habituales cumplen el objetivo de respuesta acordado para el entorno de pruebas. |
| CANF-09 | RNF-09 | El código presenta una estructura organizada y mantenible. |
| CANF-10 | RNF-10 | La aplicación funciona en los navegadores seleccionados para las pruebas. |
| CANF-11 | RNF-11 | Los errores generan mensajes comprensibles para el usuario. |
| CANF-12 | RNF-12 | Los endpoints se encuentran documentados mediante Swagger y Markdown. |
| CANF-13 | RNF-13 | El repositorio no contiene credenciales reales ni claves privadas. |
| CANF-14 | RNF-14 | Existe un procedimiento documentado y probado de respaldo y restauración. |
| CANF-15 | RNF-15 | Los cambios se registran mediante Git, commits y pull requests. |
| CANF-16 | RNF-16 | Las funcionalidades cuentan con evidencia de pruebas y revisión. |

## 6. Escenarios de prueba

### CP-01 – Registro correcto

Dado que un visitante no tiene una cuenta registrada,
cuando introduce datos válidos,
entonces el sistema crea una cuenta con rol CLIENTE.

Resultado esperado: HTTP 200 y token de autenticación.

### CP-02 – Correo duplicado

Dado que existe un usuario registrado,
cuando otro visitante intenta utilizar el mismo correo,
entonces el sistema rechaza el registro.

Resultado esperado: HTTP 409.

### CP-03 – Inicio de sesión incorrecto

Dado que existe una cuenta registrada,
cuando el usuario introduce una contraseña incorrecta,
entonces el sistema rechaza la autenticación.

Resultado esperado: HTTP 401.

### CP-04 – Acceso sin permisos

Dado que un cliente está autenticado,
cuando intenta acceder a una operación administrativa
para la cual no tiene permisos,
entonces el sistema rechaza la operación.

Resultado esperado: HTTP 403.

### CP-05 – Reserva con existencias insuficientes

Dado que una variante tiene existencias limitadas,
cuando un usuario autorizado intenta reservar una
cantidad superior a la disponible en estado PENDIENTE,
entonces el sistema rechaza la operación.

Resultado esperado: HTTP 409.

### CP-06 – Consulta de una reserva ajena

Dado que existen dos clientes autenticados,
cuando uno intenta consultar una reserva del otro,
entonces el backend impide el acceso.

Resultado esperado: rechazo de la solicitud sin
exponer información privada.

Estado de cierre: endpoints por propietario implementados y pruebas de código reportadas; verificar con dos clientes ficticios en Supabase.

### CP-07 – Registro de venta

Dado que existen productos con stock suficiente,
cuando el personal autorizado registra una venta válida,
entonces el sistema guarda la operación y actualiza
las existencias correspondientes.

Resultado esperado: venta registrada y stock actualizado.

### CP-08 – Inventario negativo

Dado que una variante tiene existencias limitadas,
cuando se intenta registrar una salida superior al stock,
entonces el sistema rechaza la operación.

Resultado esperado: existencias sin modificaciones.

### CP-09 – Reporte por fechas

Dado que existen operaciones registradas,
cuando el usuario autorizado selecciona un intervalo,
entonces el sistema muestra los registros correspondientes.

Resultado esperado: información consistente con PostgreSQL.

### CP-10 – Servicios demostrativos

Dado que no existen servicios backend para confección,
cuando un usuario consulta la interfaz correspondiente,
entonces el sistema informa su carácter demostrativo.

Resultado esperado: no se generan solicitudes ficticias.

## 7. Responsables de verificación

| Responsable | Área de verificación |
|---|---|
| Gloria | Requisitos, criterios de aceptación y coordinación. |
| Alex | Diseño, usabilidad y adaptación de interfaces. |
| Ángel | Frontend, navegación y formularios. |
| Julieth | Autenticación, autorización, usuarios y catálogo. |
| Neysa | Reservas, ventas, pagos, inventario y reportes. |
| Ryan | Integridad, consultas y funcionamiento de PostgreSQL. |

## 8. Matriz de seguimiento de pruebas

| Prueba | Responsable de área | Estado inicial | Evidencia |
|---|---|---|---|
| CP-01 | Ángel / Julieth | Pendiente | Por adjuntar |
| CP-02 | Julieth | Pendiente | Por adjuntar |
| CP-03 | Ángel / Julieth | Pendiente | Por adjuntar |
| CP-04 | Julieth | Pendiente | Por adjuntar |
| CP-05 | Neysa | Pendiente | Por adjuntar |
| CP-06 | Ángel / Neysa | Implementado; E2E pendiente | PF-10 en matriz de pruebas finales |
| CP-07 | Neysa / Ryan | Pendiente | Por adjuntar |
| CP-08 | Neysa / Ryan | Pendiente | Por adjuntar |
| CP-09 | Neysa / Ryan | Pendiente | Por adjuntar |
| CP-10 | Ángel / Gloria | Pendiente | Por adjuntar |

Los demás estados conservan la planificación inicial de la aceptación manual. Consultar la [matriz de pruebas finales](matriz_pruebas_finales.md) para evidencias automatizadas; no equivalen a aprobación E2E.

## 9. Definición de terminado (Definition of Done)

Una tarea se considerará terminada cuando:

- Cumpla los requisitos funcionales asociados.
- Cumpla los criterios de aceptación aplicables.
- El código se encuentre publicado en GitHub.
- La funcionalidad haya sido revisada.
- Las pruebas correspondientes hayan sido ejecutadas.
- No existan errores críticos pendientes.
- La documentación se encuentre actualizada.
- El pull request haya sido aprobado e integrado.
- Se disponga de evidencia verificable.
- El estado de la tarea esté actualizado.

El cierre de un issue no sustituye la comprobación
del funcionamiento técnico de su entregable.

## 10. Evidencias de cumplimiento

Se podrán utilizar las siguientes evidencias:

- Capturas de pantalla.
- Resultados de pruebas automatizadas.
- Pruebas realizadas mediante Swagger.
- Consultas y resultados de PostgreSQL.
- Commits y pull requests.
- Registros de pruebas de integración.
- Documentación técnica.
- Observaciones de revisión.

## 11. Condiciones para la aceptación final

La aceptación del sistema requerirá verificar:

1. Integración entre frontend, backend y PostgreSQL.
2. Cumplimiento del alcance aprobado.
3. Funcionamiento de los módulos prioritarios.
4. Protección de los datos de los usuarios.
5. Ausencia de errores críticos.
6. Disponibilidad de documentación técnica.
7. Registro de funcionalidades pendientes y limitaciones.
8. Validación de los responsables del proyecto.

## 12. Documentación relacionada

- [Requisitos del sistema](requisitos.md)
- [Casos de uso](casos_de_uso.md)
- [Procesos del negocio](flujos_procesos.md)
- [Resumen del backend](RESUMEN_BACKEND.md)
- [Operaciones del backend](backend_operaciones.md)
- [Modelo de base de datos](modelo_base_datos.md)

## 13. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Elaboración inicial de criterios de aceptación. |
| 1.1 | 20/12/2026 | Coordinación | CP-06 implementado, evidencias de aceptación pendientes. |
