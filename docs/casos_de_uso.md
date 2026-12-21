
# Especificación de casos de uso – LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable | Gloria |
| Área | Análisis y coordinación |
| Tarea | LF-02 |
| Issue | #4 |
| Fecha | 15/12/2026 |
| Versión | 1.0 |
| Estado | Pendiente de validación |

## 2. Objetivo

Identificar y describir las interacciones entre los
usuarios y el sistema LE-FIL, estableciendo los flujos
principales, condiciones y resultados esperados de
cada funcionalidad.

## 3. Actores del sistema

| Código | Actor | Descripción |
|---|---|---|
| AC-01 | Visitante | Consulta información pública y productos. |
| AC-02 | Cliente | Usuario registrado que administra su perfil y solicita reservas. |
| AC-03 | Personal autorizado | Gestiona las operaciones comerciales según sus permisos. |
| AC-04 | Administrador | Gestiona usuarios, roles y demás funciones autorizadas. |

## 4. Catálogo de casos de uso

| Código | Caso de uso | Actor principal | Requisitos asociados |
|---|---|---|---|
| CU-01 | Registrarse | Visitante | RF-01 |
| CU-02 | Iniciar sesión | Usuario registrado | RF-02 |
| CU-03 | Cerrar sesión | Usuario autenticado | RF-03 |
| CU-04 | Gestionar usuarios y roles | Administrador | RF-04, RF-05 |
| CU-05 | Gestionar perfil | Cliente | RF-06 |
| CU-06 | Gestionar direcciones | Cliente | RF-07 |
| CU-07 | Administrar clientes | Personal autorizado | RF-08 |
| CU-08 | Consultar catálogo | Visitante y cliente | RF-09, RF-10, RF-11, RF-12 |
| CU-09 | Gestionar productos | Personal autorizado | RF-13, RF-14 |
| CU-10 | Solicitar reserva | Cliente | RF-15, RF-16, RF-18 |
| CU-11 | Consultar mis reservas | Cliente | RF-19 |
| CU-12 | Administrar reservas | Personal autorizado | RF-17, RF-20 |
| CU-13 | Registrar venta | Personal autorizado | RF-21, RF-22 |
| CU-14 | Gestionar pagos | Personal autorizado | RF-23, RF-24, RF-25 |
| CU-15 | Gestionar inventario | Personal autorizado | RF-26 al RF-30 |
| CU-16 | Consultar reportes | Personal autorizado | RF-31 al RF-36 |
| CU-17 | Consultar servicio de confección | Visitante y cliente | RF-37, RF-39 |
| CU-18 | Consultar servicio de arreglos | Visitante y cliente | RF-38, RF-40 |

## 5. Especificación de casos de uso

### CU-01 – Registrarse

- Actor: Visitante.
- Precondición: No tener una cuenta registrada con el mismo correo.

Flujo principal:

1. El visitante accede al formulario de registro.
2. Introduce nombres, apellidos, correo y contraseña.
3. Introduce su teléfono de manera opcional.
4. El sistema valida los datos.
5. El sistema registra al usuario con el rol CLIENTE.
6. El sistema genera un token de autenticación.

Flujo alternativo:

- Si el correo ya existe, se informa al usuario.
- Si los datos son inválidos, se solicita su corrección.

Postcondición: Cliente registrado y autenticado.

### CU-02 – Iniciar sesión

- Actor: Usuario registrado.
- Precondición: Contar con una cuenta activa.

Flujo principal:

1. El usuario introduce su correo y contraseña.
2. El sistema valida las credenciales.
3. El sistema verifica el estado del usuario y su rol.
4. El sistema genera un token JWT.
5. El usuario accede a las funciones autorizadas.

Flujo alternativo:

- Credenciales incorrectas.
- Usuario inactivo.
- Rol no activo.

Postcondición: Sesión autenticada.

### CU-03 – Cerrar sesión

- Actor: Usuario autenticado.
- Precondición: Contar con un token válido.

Flujo principal:

1. El usuario selecciona cerrar sesión.
2. El frontend solicita el cierre de sesión al backend.
3. El backend revoca el token.
4. El frontend elimina los datos locales de sesión.
5. El usuario retorna a una pantalla pública.

Flujo alternativo:

- Si la sesión ya no es válida, el frontend elimina
  los datos locales e informa al usuario.

Postcondición: Sesión finalizada.

### CU-04 – Gestionar usuarios y roles

- Actor: Administrador.
- Precondición: Contar con permisos de gestión de usuarios.

Flujo principal:

1. El administrador consulta los usuarios registrados.
2. Selecciona una operación de registro o modificación.
3. Introduce o actualiza los datos.
4. Asigna un rol o modifica el estado del usuario.
5. El sistema valida y guarda los cambios.

Flujo alternativo:

- Correo duplicado.
- Rol inexistente o inactivo.
- Operación no autorizada.

Postcondición: Información de usuarios actualizada.

### CU-05 – Gestionar perfil

- Actor: Cliente.
- Precondición: Tener una sesión válida.

Flujo principal:

1. El cliente ingresa a su perfil.
2. El sistema presenta sus datos personales.
3. El cliente modifica la información permitida.
4. El sistema valida los datos.
5. El sistema guarda los cambios.

Flujo alternativo:

- Información inválida.
- Sesión expirada.

Postcondición: Perfil actualizado.

### CU-06 – Gestionar direcciones

- Actor: Cliente.
- Precondición: Tener una sesión válida.

Flujo principal:

1. El cliente consulta sus direcciones.
2. Selecciona registrar, editar o eliminar una dirección.
3. Introduce los datos correspondientes.
4. El sistema valida la información y su pertenencia.
5. El sistema ejecuta la operación.

Flujo alternativo:

- Dirección inválida.
- Ciudad inexistente.
- Dirección vinculada a un envío que impide eliminarla.
- Intento de acceder a una dirección de otro cliente.

Postcondición: Direcciones actualizadas.

### CU-07 – Administrar clientes

- Actor: Personal autorizado.
- Precondición: Contar con permisos correspondientes.

Flujo principal:

1. El usuario consulta los clientes registrados.
2. Selecciona registrar o modificar un cliente.
3. Introduce los datos requeridos.
4. El sistema valida la información.
5. El sistema guarda los cambios.

Flujo alternativo:

- Datos inválidos o duplicados.
- Permisos insuficientes.

Postcondición: Información del cliente actualizada.

### CU-08 – Consultar catálogo

- Actor: Visitante o cliente.
- Precondición: Existencia de productos registrados.

Flujo principal:

1. El usuario ingresa al catálogo.
2. El sistema muestra los productos activos.
3. El usuario puede filtrar por categoría.
4. Selecciona una prenda.
5. El sistema muestra sus detalles y variantes activas.

Flujo alternativo:

- No existen productos disponibles.
- La búsqueda no devuelve resultados.
- El producto seleccionado no existe o está inactivo.

Postcondición: Información del producto consultada.

### CU-09 – Gestionar productos

- Actor: Personal autorizado.
- Precondición: Contar con permisos de administración.

Flujo principal:

1. El usuario ingresa al módulo de productos.
2. Selecciona registrar o actualizar un producto.
3. Introduce los datos y variantes correspondientes.
4. El sistema valida las relaciones y los precios.
5. El sistema guarda los cambios.

Flujo alternativo:

- Datos inválidos.
- SKU duplicado.
- Precio o costo negativo.
- Categoría o marca inexistente.

Postcondición: Catálogo actualizado.

### CU-10 – Solicitar reserva

- Actor: Cliente.
- Precondición: Estar autenticado y seleccionar una prenda disponible.
- Estado: Implementado en backend y frontend (`POST /api/clientes/mis-reservas`); pendiente de evidencia de prueba integral con datos reales.

Flujo principal:

1. El cliente ingresa al catálogo.
2. Selecciona una prenda y su variante.
3. Indica la cantidad que desea reservar.
4. El backend identifica al cliente mediante su sesión.
5. El sistema verifica las existencias disponibles.
6. El sistema registra la reserva con estado PENDIENTE.
7. El sistema informa el resultado.

Flujo alternativo:

- Existencias insuficientes.
- Variante inactiva.
- Sesión inválida.
- Error de conexión.

Postcondición: Reserva registrada y asociada al cliente.

### CU-11 – Consultar mis reservas

- Actor: Cliente.
- Precondición: Tener una sesión válida.
- Estado: Implementado en backend y frontend (`GET /api/clientes/mis-reservas`, `GET /api/clientes/mis-reservas/{id}` y `PUT /api/clientes/mis-reservas/{id}/cancelar`); pendiente de evidencia visual con datos reales.

Flujo principal:

1. El cliente ingresa a la sección Mis reservas.
2. El backend identifica al cliente autenticado.
3. El sistema consulta únicamente sus reservas.
4. El cliente selecciona una reserva.
5. El sistema muestra sus detalles y estado.

Flujo alternativo:

- El cliente no tiene reservas.
- Se intenta acceder a una reserva ajena.
- La sesión ha expirado.

Postcondición: Información propia consultada.

### CU-12 – Administrar reservas

- Actor: Personal autorizado.
- Precondición: Contar con permisos de ventas.

Flujo principal:

1. El usuario consulta las reservas registradas.
2. Selecciona una reserva.
3. Consulta o modifica sus datos y estado.
4. El sistema valida la información y disponibilidad.
5. El sistema guarda la actualización.

Flujo alternativo:

- Reserva inexistente.
- Estado inválido.
- Existencias insuficientes.

Postcondición: Reserva actualizada.

### CU-13 – Registrar venta

- Actor: Personal autorizado.
- Precondición: Contar con permisos de ventas.

Flujo principal:

1. El usuario identifica al cliente.
2. Selecciona los productos y cantidades.
3. El sistema verifica las existencias.
4. El sistema calcula los importes.
5. El usuario selecciona el método de pago.
6. El sistema registra la venta y el pago.
7. El sistema actualiza el inventario.

Flujo alternativo:

- Existencias insuficientes.
- Datos incorrectos.
- Reserva incompatible con la venta.
- Error durante la transacción.

Postcondición: Venta registrada e inventario actualizado.

### CU-14 – Gestionar pagos

- Actor: Personal autorizado.
- Precondición: Contar con permisos correspondientes.

Flujo principal:

1. El usuario consulta un pago registrado.
2. Verifica los datos de la operación.
3. Actualiza el método, estado o referencia permitidos.
4. El sistema valida los datos.
5. El sistema guarda los cambios.

Flujo alternativo:

- Pago inexistente.
- Método o estado inválido.
- Operación no autorizada.

Postcondición: Información del pago actualizada.

### CU-15 – Gestionar inventario

- Actor: Personal autorizado.
- Precondición: Contar con permisos de inventario.

Flujo principal:

1. El usuario consulta las existencias.
2. Selecciona una variante y ubicación.
3. Registra un movimiento o ajuste permitido.
4. El sistema valida la cantidad.
5. El sistema actualiza las existencias.
6. El sistema registra el movimiento correspondiente.

Flujo alternativo:

- Cantidad inválida.
- Existencias insuficientes.
- Variante o ubicación inexistente.

Postcondición: Inventario actualizado.

### CU-16 – Consultar reportes

- Actor: Personal autorizado.
- Precondición: Contar con permisos de consulta.

Flujo principal:

1. El usuario selecciona un tipo de reporte.
2. Introduce los filtros disponibles.
3. El sistema valida los parámetros.
4. El sistema consulta la información.
5. El sistema presenta los resultados.

Flujo alternativo:

- No existen resultados.
- Intervalo de fechas inválido.
- Permisos insuficientes.

Postcondición: Reporte consultado.

### CU-17 – Consultar servicio de confección

- Actor: Visitante o cliente.
- Estado: Alcance informativo o demostrativo propuesto.

Flujo principal:

1. El usuario ingresa a la sección de confección.
2. El sistema muestra información del servicio.
3. El usuario consulta los datos de la interfaz demostrativa.
4. El sistema informa que la gestión de solicitudes
   todavía no se encuentra habilitada.

Postcondición: Información del servicio consultada.

Restricción: No se registran órdenes de confección,
medidas ni materiales en la base de datos actual.

### CU-18 – Consultar servicio de arreglos

- Actor: Visitante o cliente.
- Estado: Alcance informativo o demostrativo propuesto.

Flujo principal:

1. El usuario ingresa a la sección de arreglos.
2. El sistema muestra información sobre los servicios.
3. El usuario consulta la interfaz demostrativa.
4. El sistema informa que la gestión de solicitudes
   todavía no se encuentra habilitada.

Postcondición: Información del servicio consultada.

Restricción: No se registran órdenes de arreglos
en la base de datos actual.

## 6. Restricciones generales

- Los usuarios solo podrán acceder a funciones autorizadas.
- Los clientes solo podrán consultar sus propios datos.
- Las operaciones deberán validar los datos ingresados.
- No se incorporarán nuevas tablas sin aprobación.
- Las funciones demostrativas deberán identificarse como tales.
- La implementación deberá verificarse mediante pruebas.

## 7. Diagrama de casos de uso

El diagrama UML representa los actores y las funcionalidades principales del sistema LE-FIL.

![Diagrama de casos de uso LE-FIL](diagrmas/casos_de_uso.png)

[Descargar archivo editable Draw.io](diagrmas/casos_de_uso.drawio)

## 8. Documentación relacionada

- [Requisitos del sistema](requisitos.md)
- [Resumen del backend](RESUMEN_BACKEND.md)
- [Operaciones del backend](backend_operaciones.md)
- [Modelo de base de datos](modelo_base_datos.md)

## 9. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 15/12/2026 | Gloria | Elaboración inicial de casos de uso. |
