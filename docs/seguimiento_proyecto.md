# Informe de seguimiento del proyecto LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-05 |
| Issue | #7 |
| Fecha de corte | 20/12/2026 |
| Fecha de entrega | 18/12/2026 |
| Versión | 1.2 |

## 2. Objetivo

Realizar el seguimiento de las actividades del
equipo de desarrollo, identificando avances,
entregables, riesgos, dependencias y actividades
pendientes para la integración del sistema.

## 3. Organización del equipo

| Integrante | Usuario GitHub | Área |
|---|---|---|
| Gloria | @baldiviezogloria0-art | Análisis y coordinación |
| Alex | @alexjerezdev | Diseño |
| Ángel | @angelromero4646 | Frontend |
| Julieth | @juliethmely19-rgb | Backend |
| Neysa | @neysagutierrez130-cloud | Backend y operaciones |
| Ryan | @rynrizn | Base de datos |

## 4. Seguimiento general

| Indicador | Cantidad |
|---|---:|
| Tareas principales | 30 |
| Issues cerrados | 21 |
| Issues abiertos | 9 |
| Avance administrativo | 70% |

Los indicadores excluyen los issues adicionales
#1 y #2.

El cierre de una tarea no implica necesariamente
que la funcionalidad esté integrada y validada.

## 5. Seguimiento por integrante

### 5.1. Gloria – Análisis y coordinación

| Código | Actividad | Issue | Estado |
|---|---|---|---|
| LF-01 | Requisitos funcionales y no funcionales | #3 | Cerrado |
| LF-02 | Casos de uso | #4 | Documento publicado; issue abierto |
| LF-03 | Procesos del negocio | #5 | Documento publicado; issue abierto |
| LF-04 | Criterios de aceptación | #6 | Documento publicado; issue abierto |
| LF-05 | Documentación y seguimiento | #7 | Documentación publicada; issue abierto |

### 5.2. Alex – Diseño

| Código | Actividad | Issue | Estado |
|---|---|---|---|
| LF-06 | Identidad visual | #8 | Cerrado |
| LF-07 | Página principal | #9 | Cerrado |
| LF-08 | Catálogo de productos | #10 | Cerrado |
| LF-09 | Detalle de productos | #11 | Cerrado |
| LF-10 | Adaptación a dispositivos móviles | #12 | Cerrado |

### 5.3. Ángel – Frontend

| Código | Actividad | Issue | Entrega | Estado |
|---|---|---|---|---|
| LF-11 | Estructura Vue.js | #13 | 09/12/2026 | Abierto |
| LF-12 | Navegación y rutas | #14 | 10/12/2026 | Abierto |
| LF-13 | Registro e inicio de sesión | #15 | 14/12/2026 | Abierto |
| LF-14 | Clientes y direcciones | #16 | 16/12/2026 | Abierto |
| LF-15 | Reservas y solicitudes | #17 | 18/12/2026 | Abierto |

Frontend Vue y rutas integrados en main mediante PR #42, incluidos registro, perfil, direcciones y reservas. Los cinco issues siguen administrativamente abiertos; validar evidencias y actualizar el tablero.

### 5.4. Julieth – Backend

| Código | Actividad | Issue | Estado |
|---|---|---|---|
| LF-16 | Estructura de la API | #18 | Cerrado |
| LF-17 | Autenticación y autorización | #19 | Cerrado |
| LF-18 | Usuarios y roles | #20 | Cerrado |
| LF-19 | Clientes y direcciones | #21 | Cerrado |
| LF-20 | Productos y categorías | #22 | Cerrado |

### 5.5. Neysa – Backend y operaciones

| Código | Actividad | Issue | Estado |
|---|---|---|---|
| LF-21 | Servicios de reservas | #23 | Cerrado |
| LF-22 | Ventas y pagos | #24 | Cerrado |
| LF-23 | Servicios de control de inventario | #25 | Cerrado |
| LF-24 | Operaciones de inventario | #26 | Cerrado |
| LF-25 | Reportes operativos | #27 | Cerrado |

El PR #39 fue integrado a la rama principal.

Se reportaron 25 pruebas automatizadas superadas.

Se encuentra pendiente la validación integral
con una instancia PostgreSQL de desarrollo.

### 5.6. Ryan – Base de datos

| Código | Actividad | Issue | Estado |
|---|---|---|---|
| LF-26 | Revisión del modelo de datos | #28 | Cerrado |
| LF-27 | Scripts PostgreSQL | #29 | Cerrado |
| LF-28 | Claves primarias y relaciones | #30 | Cerrado |
| LF-29 | Datos iniciales y de prueba | #31 | Cerrado |
| LF-30 | Consultas e integridad | #32 | Cerrado |

Esquema versionado: 33 tablas base, una incremental, 2 vistas y 14 enums.

## 6. Matriz de avances

| Integrante | Asignadas | Cerradas | Abiertas | Avance |
|---|---:|---:|---:|---:|
| Gloria | 5 | 1 | 4 | 20% |
| Alex | 5 | 5 | 0 | 100% |
| Ángel | 5 | 0 | 5 | 0% |
| Julieth | 5 | 5 | 0 | 100% |
| Neysa | 5 | 5 | 0 | 100% |
| Ryan | 5 | 5 | 0 | 100% |
| TOTAL | 30 | 21 | 9 | 70% |

Los porcentajes representan el estado administrativo
de los issues al momento de la consulta.

## 7. Registro de decisiones técnicas

| Código | Decisión | Estado |
|---|---|---|
| DT-01 | Utilizar Vue.js y Vue Router. | Reflejada en README |
| DT-02 | Utilizar PostgreSQL como motor de datos. | Definida |
| DT-03 | Mantener arquitectura monolítica en backend. | Documentada |
| DT-04 | Evitar nuevas tablas sin aprobación. | Restricción vigente |
| DT-05 | Implementar acceso a reservas por propietario. | Implementado; E2E pendiente de evidencia |
| DT-06 | Limitar confección y arreglos a interfaces demostrativas. | Implementado en el alcance acordado |
| DT-07 | Trabajar mediante ramas y pull requests. | Definida |

## 8. Registro de riesgos

| Código | Riesgo | Impacto | Responsable propuesto |
|---|---|---|---|
| R-01 | Retraso del frontend | Alto | Ángel |
| R-02 | Falta de integración con PostgreSQL | Alto | Ryan / Backend |
| R-03 | Reservas sin acceso específico para clientes | Alto | Neysa |
| R-04 | Falta de pantallas administrativas asignadas | Alto | Gloria |
| R-05 | Limitaciones de confección y arreglos | Alto | Equipo |
| R-06 | Inconsistencias en el número de tablas | Medio | Ryan |
| R-07 | Falta de evidencias de pruebas integrales | Alto | Equipo |
| R-08 | Documentación desactualizada | Medio | Gloria |
| R-09 | Duplicidad de issues | Bajo | Gloria |

## 9. Dependencias entre integrantes

```mermaid
flowchart TD
    G[Gloria - Coordinación] --> A[Alex - Diseño]
    G --> F[Ángel - Frontend]
    G --> J[Julieth - Backend]
    G --> N[Neysa - Operaciones]
    G --> R[Ryan - PostgreSQL]
    A --> F
    J --> F
    N --> F
    R --> J
    R --> N
    F --> I[Integración y pruebas]
    J --> I
    N --> I
    R --> I
    I --> V[Validación de entregables]
```

## 10. Cronograma de integración propuesto

| Actividad | Responsable | Fecha |
|---|---|---|
| Finalizar documentación de análisis | Gloria | 15/12/2026 |
| Revisar estructura y navegación Vue.js | Ángel / Gloria | 15/12/2026 |
| Configurar entorno de pruebas | Backend / Ryan | 16/12/2026 |
| Integrar autenticación y clientes | Ángel / Julieth | 16/12/2026 |
| Revisar reservas específicas de clientes | Ángel / Neysa | 17/12/2026 |
| Validar diseño e integración | Alex / Ángel | 17/12/2026 |
| Ejecutar pruebas integrales | Equipo | 18/12/2026 |
| Revisar entregables y documentación | Gloria | 18/12/2026 |

Las fechas adicionales son propuestas de coordinación
y deben confirmarse con los responsables.

## 11. Actividades prioritarias

- Adjuntar evidencias manuales E2E y repetir pruebas .NET con NuGet.
- Confirmar permisos de cliente en Supabase.
- Revisar entregables LF-02 a LF-05 y LF-11 a LF-15; actualizar sus issues y GitHub Projects tras validar.
- Presentar las limitaciones de confección y arreglos de forma explícita.

## 12. Control de entregables de análisis

| Entregable | Documento |
|---|---|
| LF-01 | requisitos.md |
| LF-02 | casos_de_uso.md |
| LF-03 | flujos_procesos.md |
| LF-04 | criterios_aceptacion.md |
| LF-05 | documentacion_tecnica.md |
| LF-05 | seguimiento_proyecto.md |

## 13. Metodología de seguimiento

Cada integrante deberá actualizar el estado
de sus tareas y comunicar:

- Actividades realizadas.
- Evidencias de cumplimiento.
- Actividades pendientes.
- Problemas técnicos.
- Dependencias con otros integrantes.
- Cambios de alcance.

La coordinadora verificará los entregables
mediante los criterios de aceptación definidos.

## 14. Recursos de seguimiento

- [GitHub Projects](https://github.com/users/baldiviezogloria0-art/projects/5/views/1)
- [Issues](https://github.com/baldiviezogloria0-art/LE--FIL/issues)
- [Pull requests](https://github.com/baldiviezogloria0-art/LE--FIL/pulls)
- [Criterios de aceptación](criterios_aceptacion.md)
- [Documentación técnica](documentacion_tecnica.md)

## 15. Conclusiones

LE-FIL presenta avances en las áreas de diseño,
backend, base de datos y documentación.

La integración funcional está en `main` desde el PR #42. La prioridad es documentar las pruebas de aceptación y completar el seguimiento administrativo; el 70% refleja cierre de issues, no porcentaje técnico de implementación.

La aprobación final dependerá del funcionamiento
comprobado de las funcionalidades y del cumplimiento
del alcance definido.

## 16. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Informe inicial de seguimiento. |
| 1.1 | 20/12/2026 | Integración final | Actualización de estado técnico en `docs/informe_revision_final.md` tras integrar reservas de clientes, panel administrativo, validaciones de seguridad y pruebas automatizadas (33 backend, 19 frontend). |
| 1.2 | 20/12/2026 | Coordinación | Cierre documental posterior a PR #42. |
