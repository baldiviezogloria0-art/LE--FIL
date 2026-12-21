# Corrección del registro de usuarios LE-FIL

Esta copia conserva los cambios de Antigravity que venían en LE--FIL-.zip. No modifica el esquema, los datos ni las credenciales de Supabase. No se cambió la rama remota.

## Archivos modificados en esta corrección

- frontend/src/services/api.js
- frontend/src/views/Registro.vue
- frontend/.env.example
- frontend/tests/registroApi.test.js (nuevo)
- backend/LEFil.Api/Controllers/AuthController.cs
- backend/LEFil.Api/Program.cs
- backend/LEFil.Api.Tests/AuthAndReservasClienteTests.cs
- docs/correccion_registro.md (este documento)

Antes de copiar, guarda una copia de tus cambios locales. Si ya tienes el proyecto abierto en VS Code, copia estos archivos a sus rutas correspondientes; no borres .git, no borres tus archivos .env ni tus User Secrets, y no reemplaces trabajo más reciente sin revisarlo.

## Probar en Windows

Desde la raíz del repositorio, abrir dos terminales de PowerShell.

Terminal 1:
    cd backend/LEFil.Api
    dotnet build
    dotnet run --launch-profile LEFil.Api

Terminal 2:
    cd frontend
    npm ci
    npm test
    npm run dev

El .NET UserSecretsId se conserva. Debes tener configuradas localmente ConnectionStrings:LeFil y Jwt:Key; no las compartas ni publiques. Si frontend/.env existe y contiene VITE_API_URL=http://localhost:5000, puedes dejar la variable VITE_API_URL vacía y reiniciar Vite para que use el proxy local sin depender de CORS. No borres otras variables del archivo.

Abrir http://localhost:5000/api/health y verificar baseDatos: disponible.
Abrir la dirección frontend que indica Vite (habitualmente http://localhost:5173/registro).
Registrar un usuario ficticio con correo nuevo y contraseña de al menos 8 caracteres, una letra y un número. Si hay timeout, probar login antes de repetir.
Si aparece error, revisar el mensaje en la pantalla y la terminal del backend. SQLSTATE 42501 indica falta de permisos en PostgreSQL; coordinar con Ryan, sin conceder permisos administrativos al cliente. Si la API no arranca, revisar User Secrets.

## Cambios técnicos

- Registro y login no envían tokens antiguos; el middleware ignora el JWT previo en los endpoints anónimos.
- Proxy de Vite por defecto en desarrollo, con URL externa opcional por entorno.
- Interpretación de JSON y application/problem+json, mensajes de errores y validación de la respuesta de sesión.
- Timeout de 45 segundos; no se reintenta automáticamente una escritura.
- Mensajes de correo duplicado exclusivamente para conflicto de correo; diagnóstico SQLSTATE de otros errores de inserción sin datos personales.
- Rol CLIENTE debe existir y estar activo; se emite el JWT antes de confirmar la transacción del registro.
- Validación de longitudes y prevención de doble envío de formulario.

## Resultados de verificación

- 41/41 pruebas frontend ejecutadas y aprobadas (incluyen 5 nuevas para registro/API).
- 17 componentes Vue analizados y compilados individualmente sin errores.
- Se agregó una prueba de backend para rechazar el rol CLIENTE inactivo. No se ejecutó .NET en el entorno de revisión porque el SDK no estaba instalado.
- No se comprobó el registro integral en Supabase: no se cuenta con la conexión local de Gloria. La corrección no certifica todavía una creación real de cuenta.
- Compilación completa Vite pendiente de ejecutar en Windows (dependencias nativas del ZIP anterior son de Windows).
