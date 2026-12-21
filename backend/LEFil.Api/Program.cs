using System.Text;
using System.Text.Json.Serialization;
using LEFil.Api.Data;
using LEFil.Api.Models;
using LEFil.Api.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Npgsql.NameTranslation;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("LeFil");
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
// Keep the enum name translator stable across DbContext option builds so EF Core
// can reuse its internal service provider instead of creating one per context.
var enumNameTranslator = new NpgsqlNullNameTranslator();

if (string.IsNullOrWhiteSpace(connection) || connection.Contains("CAMBIAR_", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("Falta configurar una cadena de conexión válida para PostgreSQL en variables de entorno o .NET User Secrets.");
}

if (string.IsNullOrWhiteSpace(jwtKey)
    || jwtKey.Contains("CAMBIAR_", StringComparison.OrdinalIgnoreCase)
    || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Falta configurar una clave JWT segura de al menos 32 bytes (no se permiten valores de ejemplo).");
}

if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException("Falta configurar Jwt:Issuer o Jwt:Audience.");
}

builder.Services.AddDbContext<LeFilDbContext>(options => options.UseNpgsql(connection, postgres => postgres
    .MapEnum<EstadoRegistro>("estado_registro_enum", nameTranslator: enumNameTranslator)
    .MapEnum<PublicoObjetivo>("publico_objetivo_enum", nameTranslator: enumNameTranslator)
    .MapEnum<PaisOrigen>("pais_origen_enum", nameTranslator: enumNameTranslator)
    .MapEnum<Procedencia>("procedencia_enum", nameTranslator: enumNameTranslator)
    .MapEnum<TipoUbicacion>("tipo_ubicacion_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoReserva>("estado_reserva_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoVenta>("estado_venta_enum", nameTranslator: enumNameTranslator)
    .MapEnum<MetodoPago>("metodo_pago_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoPago>("estado_pago_enum", nameTranslator: enumNameTranslator)
    .MapEnum<TipoMovimiento>("tipo_movimiento_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoCompra>("estado_compra_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoEnvio>("estado_envio_enum", nameTranslator: enumNameTranslator)
    .MapEnum<TipoDescuento>("tipo_descuento_enum", nameTranslator: enumNameTranslator)
    .MapEnum<EstadoResena>("estado_resena_enum", nameTranslator: enumNameTranslator)));

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<SeguridadService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "LE-FIL API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Ingrese el token JWT así: Bearer {token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

builder.Services.AddCors(options => options.AddPolicy("Frontend", policy => policy
    .WithOrigins(builder.Configuration.GetSection("Frontend:AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = key,
        RoleClaimType = System.Security.Claims.ClaimTypes.Role
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

// Manejo global de errores: no expone detalles internos en producción.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { mensaje = "Ocurrió un error interno en el servidor." });
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();

// Revisa que el token no esté revocado y que el usuario siga activo.
app.Use(async (context, next) =>
{
    // Registro y login no dependen de un JWT anterior, aunque el navegador lo envíe.
    if (context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() != null)
    {
        await next();
        return;
    }

    if (context.User?.Identity?.IsAuthenticated == true)
    {
        var seguridadService = context.RequestServices.GetRequiredService<SeguridadService>();
        var idUsuario = SeguridadService.ObtenerIdUsuario(context.User);
        var jti = SeguridadService.ObtenerJti(context.User);

        if (idUsuario == null || string.IsNullOrWhiteSpace(jti))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { mensaje = "El token no es válido." });
            return;
        }

        var usuario = await seguridadService.ObtenerUsuarioActivoAsync(idUsuario.Value, context.RequestAborted);
        if (usuario == null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { mensaje = "La sesión ya no es válida. Inicie sesión nuevamente." });
            return;
        }

        var tokenRevocado = await seguridadService.TokenRevocadoAsync(jti, context.RequestAborted);
        if (tokenRevocado)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { mensaje = "La sesión fue cerrada. Inicie sesión nuevamente." });
            return;
        }
    }

    await next();
});

app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/health", async (LeFilDbContext db, CancellationToken cancellationToken) =>
{
    var bdDisponible = false;
    try
    {
        bdDisponible = await db.Database.CanConnectAsync(cancellationToken);
    }
    catch
    {
        bdDisponible = false;
    }

    return Results.Ok(new
    {
        estado = "disponible",
        servicio = "LE-FIL API",
        baseDatos = bdDisponible ? "disponible" : "no disponible"
    });
});
app.Run();

public partial class Program;
