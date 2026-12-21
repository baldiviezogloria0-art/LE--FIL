# Documentación de procesos del negocio – LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-03 – Issue #5 |
| Versión | 1.0 |
| Fecha | 15/12/2026 |
| Estado | Pendiente de validación |

## 2. Objetivo

Describir los procesos de venta de prendas, confección a medida y arreglos, identificando actividades, decisiones, participantes y resultados esperados. Se distingue el alcance operativo actual del proceso comercial futuro.

## 3. Proceso DF-01 – Venta de prendas

- **Participantes:** cliente y personal con permisos de ventas.
- **Entradas:** cliente, ubicación de stock, variantes, cantidades y método de pago.
- **Precondiciones:** usuario autorizado, cliente identificado y variantes disponibles.
- **Caso de uso:** CU-13; relacionado con CU-14 y CU-15.
- **Requisitos:** RF-21 a RF-30.

### Flujo principal

1. Identificar cliente y ubicación de stock.
2. Seleccionar variantes y cantidades.
3. Verificar disponibilidad, considerando reservas que comprometen existencias.
4. Calcular importe y seleccionar método de pago.
5. Registrar venta, detalles, pago y salida de stock mediante una transacción.
6. Confirmar la operación únicamente cuando el backend confirme su éxito.

### Flujos alternativos

- Stock insuficiente: informar y permitir modificar la selección.
- Datos inválidos o fallo de transacción: informar el error, sin confirmar la venta; revisar antes de reintentar.
- Si se convierte una reserva en venta, verificar que coincidan cliente, variantes y cantidades; cambiar su estado a CONVERTIDA_VENTA.

**Resultado esperado:** venta y pago registrados, existencias actualizadas sin duplicar movimientos.

**Soporte técnico:** `POST /api/ventas`, permiso `ventas.crear`. Backend implementado según la documentación revisada; integración y pruebas con PostgreSQL pendientes de verificación.

![Flujo de venta](diagrmas/flujo_venta.png)

## 4. Proceso DF-02 – Confección a medida

- **Participantes propuestos:** cliente, encargado de atención y personal de costura.
- **Entradas:** características de prenda, medidas, materiales, costo estimado y plazo.
- **Caso de uso actual relacionado:** CU-17.
- **Requisitos actuales:** RF-37 y RF-39 (información y demostración).

### Flujo de negocio futuro

1. Recibir la solicitud y definir la prenda.
2. Tomar medidas y definir materiales.
3. Estimar costo y plazo.
4. Consultar aceptación del cliente.
5. Si acepta, planificar y realizar la confección.
6. Realizar pruebas y control de calidad.
7. Si requiere ajustes, corregir y verificar nuevamente.
8. Entregar la prenda y cerrar el trabajo.

### Flujos alternativos

- Si el cliente no acepta la propuesta, cerrar sin iniciar el trabajo.
- Si la prenda no cumple lo acordado, realizar ajustes antes de entregar.

**Resultado esperado futuro:** prenda confeccionada y entregada conforme a lo acordado.

**Restricción actual:** no existen estructuras específicas para órdenes de confección, medidas y materiales en el modelo revisado. No se registrarán solicitudes ficticias. La interfaz actual será informativa o demostrativa, sujeta a aprobación del equipo.

![Flujo de confección](diagrmas/flujo_confeccion.png)

## 5. Proceso DF-03 – Arreglos y modificaciones

- **Participantes propuestos:** cliente, encargado de atención y personal de costura.
- **Entradas:** prenda recibida, descripción del arreglo, costo estimado y plazo.
- **Caso de uso actual relacionado:** CU-18.
- **Requisitos actuales:** RF-38 y RF-40 (información y demostración).

### Flujo de negocio futuro

1. Recibir la prenda e identificar el arreglo solicitado.
2. Evaluar la viabilidad del trabajo.
3. Estimar costo y plazo.
4. Consultar aceptación del cliente.
5. Realizar el arreglo aceptado.
6. Verificar acabado y medidas.
7. Si no cumple lo acordado, corregir y verificar nuevamente.
8. Entregar la prenda y cerrar el trabajo.

### Flujos alternativos

- Arreglo inviable: informar al cliente y finalizar sin ejecutar el servicio.
- Presupuesto rechazado: finalizar sin iniciar el trabajo.
- Resultado no conforme: corregir antes de entregar.

**Resultado esperado futuro:** prenda modificada y entregada conforme a lo acordado.

**Restricción actual:** no existe soporte específico para persistir órdenes de arreglos. La interfaz no debe comunicar un registro exitoso cuando no existe una operación real en el backend.

![Flujo de arreglos](diagrmas/flujo_arreglos.png)

## 6. Trazabilidad y alcance

| Diagrama | Caso de uso | Alcance actual |
|---|---|---|
| DF-01 | CU-13, CU-14, CU-15 | Backend operativo; integración y pruebas pendientes de verificación |
| DF-02 | CU-17 | Información/demostración propuesta; proceso completo futuro |
| DF-03 | CU-18 | Información/demostración propuesta; proceso completo futuro |

## 7. Reglas y restricciones

- No incorporar tablas nuevas sin aprobación del equipo.
- Verificar permisos y datos desde el backend.
- Impedir ventas que excedan existencias disponibles.
- No duplicar movimientos de inventario.
- Identificar explícitamente las funcionalidades demostrativas.
- Validar los procesos futuros de confección y arreglos con el negocio antes de implementarlos.

## 8. Referencias internas

- [Requisitos](requisitos.md)
- [Casos de uso](casos_de_uso.md)
- [Operaciones del backend](backend_operaciones.md)
- [Modelo de datos](modelo_base_datos.md)

## 9. Control de versiones

| Versión | Fecha | Responsable | Cambio |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Documentación inicial de los tres procesos |
| 1.1 | 20/12/2026 | Integración final | Corrección de enlaces a `diagrmas/*.png` y alineación con el alcance implementado |
