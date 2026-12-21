# Guía de configuración y conexión a Supabase – LE-FIL

## 1. Información general

| Campo | Detalle |
|---|---|
| Proyecto | LE-FIL |
| Responsable de coordinación | Gloria |
| Fecha | 16/12/2026 |
| Versión | 1.2 |
| Base de datos | PostgreSQL – Supabase |
| Entorno | Desarrollo compartido |

## 2. Objetivo

Establecer un procedimiento uniforme para que todos
los integrantes del equipo puedan ejecutar el sistema
LE-FIL desde sus computadoras, utilizando una base
de datos PostgreSQL compartida en Supabase.

No es necesario instalar PostgreSQL localmente.

## 3. Arquitectura de trabajo

```mermaid
flowchart TD
    G[GitHub - LE-FIL] --> F[Frontend Vue.js local]
    G --> B[Backend ASP.NET Core local]
    F -->|API REST| B
    B -->|Npgsql / EF Core| D[(Supabase PostgreSQL)]
```

Cada integrante ejecutará su propia instancia
del frontend y backend.

Todos se conectarán a la misma base de datos.

Por el momento no se utilizarán Vercel ni Render.

## 4. Requisitos previos

Cada integrante deberá tener instalado:

- Visual Studio Code.
- Git.
- Node.js compatible con package.json.
- npm.
- .NET SDK 10.
- Conexión a Internet.

No se requiere:

- PostgreSQL local.
- pgAdmin.
- Docker.
- Supabase CLI.
- Supabase Auth.
- Vercel.
- Render.

## 5. Verificar las herramientas

Abrir la terminal de Visual Studio Code y ejecutar:

```powershell
git --version
node --version
npm --version
dotnet --version
```

Si PowerShell bloquea npm, utilizar:

```powershell
npm.cmd --version
```

También es posible configurar la política de ejecución
para el usuario actual, cuando esté permitido:

```powershell
Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
```

## 6. Obtener el repositorio

Si todavía no se tiene el proyecto:

```powershell
git clone https://github.com/baldiviezogloria0-art/LE--FIL.git
cd LE--FIL
code .
```

Si el repositorio ya está clonado:

```powershell
git status
```

Si se trabaja en main y no existen cambios locales
que interfieran con la actualización:

```powershell
git pull --ff-only origin main
```

No clonar nuevamente el repositorio dentro
de una carpeta LE--FIL existente.

## 7. Parámetros de conexión a Supabase

| Parámetro | Valor |
|---|---|
| Host | aws-1-us-west-2.pooler.supabase.com |
| Puerto | 5432 |
| Base de datos | postgres |
| Usuario | lefil_app.hnmxsobyvdryhqvtidai |
| Método | Session pooler |
| SSL Mode | Require |
| Maximum Pool Size | 5 |

La contraseña será proporcionada de forma privada
por la responsable del proyecto.

No se debe utilizar la contraseña del administrador
principal de PostgreSQL.

## 8. Configurar el backend

Desde la raíz del repositorio:

```powershell
cd backend/LEFil.Api
```

La conexión será almacenada mediante .NET User Secrets.

Ejecutar el siguiente comando, sustituyendo
TU_CONTRASENA por la contraseña correspondiente:

```powershell
dotnet user-secrets set "ConnectionStrings:LeFil" "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=lefil_app.hnmxsobyvdryhqvtidai;Password=TU_CONTRASENA;SSL Mode=Require;Maximum Pool Size=5"
```

El resultado esperado es:

Successfully saved ConnectionStrings:LeFil to the secret store.

La configuración se almacena fuera del repositorio.

User Secrets es una herramienta para desarrollo local.
No constituye un almacén cifrado de producción.

## 9. Configurar la clave JWT

Ejecutar este bloque en PowerShell:

```powershell
$bytes = New-Object byte[] 48
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$jwtKey = [Convert]::ToBase64String($bytes)
$rng.Dispose()

dotnet user-secrets set "Jwt:Key" $jwtKey
```

Cada integrante puede utilizar su propia clave JWT
para su instancia local del backend.

Los tokens generados por una instancia no serán
válidos en otra si utilizan claves diferentes.

No regenerar la clave cada vez que se inicia
el backend, porque invalidaría los tokens anteriores.

## 10. Ejecutar el backend

Desde backend/LEFil.Api:

```powershell
dotnet restore
```

```powershell
dotnet build
```

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --no-launch-profile --urls "http://localhost:5000"
```

Resultado esperado:

```text
Now listening on: http://localhost:5000
Application started.
Hosting environment: Development
```

Mantener esta terminal abierta.

## 11. Acceder a Swagger

Abrir el navegador en:

http://localhost:5000/swagger

Swagger permite probar los endpoints del backend
sin depender de las interfaces del frontend.

## 12. Verificar la conexión con Supabase

Buscar el endpoint:

GET /api/catalogo/productos

Presionar:

1. Try it out.
2. Execute.

Resultado esperado:

HTTP 200 OK.

La respuesta deberá contener los productos
disponibles en la base de datos.

## 13. Probar el registro de usuarios

Seleccionar:

POST /api/auth/registro

Utilizar datos ficticios y un correo diferente
para cada integrante.

Ejemplo:

```json
{
  "nombres": "Usuario",
  "apellidos": "Prueba",
  "correo": "integrante.prueba@example.com",
  "contrasena": "LeFilPrueba2026",
  "telefono": "70000000"
}
```

Resultado esperado:

- HTTP 200.
- Usuario registrado.
- Rol CLIENTE.
- Token JWT generado.

Si el correo ya existe, se debe utilizar otro
correo de prueba.

## 14. Probar inicio de sesión

Seleccionar:

POST /api/auth/login

Ejemplo:

```json
{
  "correo": "integrante.prueba@example.com",
  "contrasena": "LeFilPrueba2026"
}
```

Resultado esperado:

```json
{
  "idUsuario": 1,
  "nombre": "Usuario Prueba",
  "rol": "CLIENTE",
  "token": "TOKEN_GENERADO"
}
```

El identificador de usuario será asignado
automáticamente por la base de datos.

## 15. Utilizar rutas protegidas

Para probar endpoints que requieren autenticación:

1. Iniciar sesión mediante Swagger.
2. Copiar el token JWT.
3. Presionar Authorize.
4. Introducir el token según el formato solicitado.
5. Confirmar la autorización.
6. Ejecutar el endpoint correspondiente.

Los permisos dependerán del rol asignado al usuario.

Un cliente no debe recibir permisos administrativos
para facilitar las pruebas.

## 16. Ejecutar el frontend

Abrir una segunda terminal en Visual Studio Code.

Desde la raíz del repositorio:

```powershell
cd frontend
npm install
npm run dev
```

Abrir:

http://localhost:5173

Si Vite utiliza otro puerto, abrir la dirección
indicada en la terminal y revisar la configuración
CORS del backend.

Mantener ambas terminales ejecutándose.

## 17. Direcciones locales

| Servicio | Dirección |
|---|---|
| Frontend | http://localhost:5173 |
| Backend | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| PostgreSQL | Supabase remoto |

El frontend deberá consumir la API del backend.

No debe conectarse directamente a PostgreSQL
ni contener sus credenciales.

## 18. Actualización diaria del proyecto

Antes de comenzar a trabajar:

1. Verificar los cambios locales.
2. Revisar la rama actual.
3. Descargar los cambios correspondientes.
4. Actualizar dependencias si fuera necesario.
5. Ejecutar las pruebas del módulo asignado.

Para actualizar main cuando corresponda:

```powershell
git status
git pull --ff-only origin main
```

No eliminar cambios locales ni utilizar comandos
de actualización forzada sin revisión previa.

## 19. Solución de errores frecuentes

| Error | Posible causa | Solución |
|---|---|---|
| npm.ps1 bloqueado | Política PowerShell | Utilizar npm.cmd |
| dotnet no reconocido | SDK no instalado | Instalar .NET SDK 10 |
| Puerto ocupado | Otra instancia ejecutándose | Detener la instancia anterior |
| Error 401 | Token ausente o inválido | Iniciar sesión y autorizar |
| Error 403 | Permisos insuficientes | Revisar rol y permisos |
| Error 409 | Conflicto de datos | Revisar correo, stock u operación |
| Error 500 | Error interno o conexión | Revisar terminal del backend |
| Password authentication failed | Credenciales incorrectas | Revisar User Secrets |
| Permission denied | Permisos SQL insuficientes | Coordinar con Ryan |
| Error CORS | Origen frontend no permitido | Revisar configuración del backend |
| Connection timeout | Problema de red o conexión | Verificar Internet y estado Supabase |

## 20. Seguridad del entorno compartido

- No publicar contraseñas en GitHub.
- No compartir tokens JWT.
- No guardar credenciales dentro del frontend.
- No publicar claves secretas de Supabase.
- Utilizar exclusivamente datos ficticios.
- No eliminar tablas ni modificar el esquema
  sin autorización.
- No ejecutar nuevamente los scripts consolidados
  sobre la base compartida sin coordinación.
- Registrar cambios de estructura mediante scripts SQL.
- Mantener las políticas RLS y permisos configurados.
- Mantener deshabilitada la Data API si no se utiliza.
- No compartir cuentas administrativas.
- Cerrar las conexiones cuando no se esté trabajando.

## 21. Base de datos compartida

La base de datos incorpora:

- 33 tablas del modelo original.
- 1 tabla incremental de sesiones revocadas.
- 2 vistas de totales.
- Roles y permisos.
- Datos iniciales y de prueba.
- Usuario técnico lefil_app.

El acceso mediante el usuario técnico permite
operaciones amplias de desarrollo sobre los datos.

La autorización de los usuarios finales debe seguir
siendo controlada por el backend.

Esta configuración es para un entorno académico
y no constituye una configuración de producción.

## 22. Responsabilidades del equipo

| Integrante | Responsabilidad |
|---|---|
| Gloria | Coordinación, accesos y pruebas de aceptación |
| Ryan | Administración y verificación de PostgreSQL |
| Julieth | Autenticación, usuarios, clientes y catálogo |
| Neysa | Reservas, ventas, pagos e inventario |
| Ángel | Integración frontend y API |
| Alex | Diseño, interfaces y responsive |

## 23. Evidencias de verificación inicial

Pruebas reportadas por Gloria:

| Prueba | Resultado |
|---|---|
| Inicio del backend | Correcto |
| Swagger | Correcto |
| Consulta del catálogo | Correcto |
| Registro de usuario | Correcto |
| Inicio de sesión | HTTP 200 |
| Generación de JWT | Correcto |

Pendientes de verificación:

- Cierre de sesión y revocación del token.
- Pruebas E2E de formularios Vue.js integrados con la API.
- Pruebas de reservas y ventas.
- Pruebas de pagos e inventario.
- Pruebas de reportes.
- Verificación individual de cada integrante.
- Pruebas integrales de aceptación.

## 24. Control de versiones

| Versión | Fecha | Responsable | Descripción |
|---|---|---|---|
| 1.0 | 16/12/2026 | Gloria | Configuración inicial de Supabase compartido |
| 1.1 | 20/12/2026 | Integración final | Verificación de conectividad (`/api/health` y catálogo público: 7 categorías, 6 productos). No se publican credenciales. |
```
| 1.2 | 20/12/2026 | Coordinación | Arranque independiente del nombre del perfil y diagnóstico de conexión. |

### Diagnóstico de conexión

Abrir `http://localhost:5000/api/health`. Si `baseDatos` es `no disponible`, revisar localmente `ConnectionStrings:LeFil` (host, usuario y contraseña reales; no valores de plantilla). No imprimir ni compartir User Secrets. Reiniciar la API tras corregir. Si health está disponible pero catálogo responde 500, revisar la excepción del backend y confirmar que `main` contiene el PR #42. Mantener la terminal de la API abierta mientras se prueba Swagger o Vue.
