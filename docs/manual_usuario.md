# Manual de usuario – LE-FIL

Este manual describe cómo usar la plataforma web LE-FIL como visitante o cliente registrado.

## 1. Navegación principal

Desde el menú superior puedes acceder a:
- **Inicio:** presentación de LE-FIL, servicios principales y prendas destacadas.
- **Colección / Conjuntos / Pijamas:** catálogo con búsqueda y filtros.
- **Confección:** información y formulario de cotización referencial a medida.
- **Arreglos:** lista de arreglos y formulario de cotización referencial.
- **Carrito:** prendas seleccionadas para solicitar una reserva.
- **Iniciar sesión / Crear cuenta** (o **Mi perfil / Cerrar sesión** cuando estás autenticado).

## 2. Explorar el catálogo

1. Ingresa a **Colección**.
2. Utiliza el buscador o los filtros por categoría, género, talla, color, precio y orden.
3. Las prendas **reales** provienen de la base de datos y muestran botón **Elegir opciones** / **Reservar**.
4. Las tarjetas marcadas como **Referencia** son demostraciones visuales y no permiten compra ni reserva.

## 3. Ver detalle y reservar una prenda

1. Abre una prenda real del catálogo.
2. Selecciona **Color** y **Talla**. Verás el precio vigente y las unidades disponibles (descontando reservas activas).
3. Indica la **Cantidad** y, si deseas, una observación (por ejemplo, horario de recojo).
4. Puedes elegir:
   - **Agregar al carrito:** guarda la prenda para reservar varias prendas juntas.
   - **Reservar ahora:** crea una reserva en estado `PENDIENTE` directamente (requiere haber iniciado sesión).

## 4. Usar el carrito

1. Ingresa al ícono de **Carrito**.
2. Ajusta cantidades o elimina prendas.
3. Pulsa **Actualizar precios y stock** para comprobar cambios recientes en el catálogo.
4. Pulsa **Solicitar reserva** para convertir tu selección en una reserva real en estado `PENDIENTE`.
5. No se realizan pagos en línea; la compra y el pago se coordinan y registran en tienda.

## 5. Registro, inicio y cierre de sesión

- **Crear cuenta:** completa nombres, apellidos, correo, teléfono (opcional) y una contraseña de al menos 8 caracteres con letra y número. Toda cuenta pública recibe el rol `CLIENTE`.
- **Iniciar sesión:** ingresa tu correo y contraseña.
- **Cerrar sesión:** invalida tu token actual en el servidor y limpia la sesión del navegador.

## 6. Mi perfil, direcciones y reservas

Al ingresar a **Mi perfil** dispones de tres pestañas:
- **Mis datos:** actualiza nombres, apellidos, teléfono, documento, fecha de nacimiento y observaciones.
- **Mis direcciones:** registra, edita, marca como principal o elimina tus direcciones de entrega.
- **Mis reservas:** consulta todas tus reservas, abre **Ver detalle** para ver prendas/precios/subtotales y pulsa **Cancelar reserva** si el estado es `PENDIENTE` o `CONFIRMADA`.
- **Vencimiento:** cada reserva tiene una fecha límite. Cuando vence, su estado pasa a `VENCIDA`, las prendas vuelven a estar disponibles para otros clientes y ya no puedes cancelarla ni convertirla en venta; para retomar la compra, haz una nueva reserva.

## 7. Confección a medida y arreglos

Ambas secciones son **informativas y demostrativas**:
1. Completa el formulario de cotización referencial.
2. Pulsa **Preparar consulta** para generar el resumen.
3. Puedes **Descargar resumen** o **Copiar texto**.
4. El botón **Enviar por WhatsApp** solo se habilita cuando el negocio configura su número oficial (`VITE_WHATSAPP_NUMBER`).
5. Ninguna consulta se registra automáticamente en la base de datos; precios, materiales y plazos se confirman con el taller.
