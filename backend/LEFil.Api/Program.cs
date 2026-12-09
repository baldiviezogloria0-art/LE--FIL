using System.Text;
using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql.NameTranslation;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("LeFil");
var jwtKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(connection) || string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("Falta configurar la conexión de PostgreSQL o la clave JWT.");
}

builder.Services.AddDbContext<LeFilDbContext>(options => options.UseNpgsql(connection, postgres => postgres
    .MapEnum<EstadoRegistro>("estado_registro_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<PublicoObjetivo>("publico_objetivo_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<PaisOrigen>("pais_origen_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<Procedencia>("procedencia_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<TipoUbicacion>("tipo_ubicacion_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoReserva>("estado_reserva_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoVenta>("estado_venta_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<MetodoPago>("metodo_pago_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoPago>("estado_pago_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<TipoMovimiento>("tipo_movimiento_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoCompra>("estado_compra_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoEnvio>("estado_envio_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<TipoDescuento>("tipo_descuento_enum", nameTranslator: new NpgsqlNullNameTranslator())
    .MapEnum<EstadoResena>("estado_resena_enum", nameTranslator: new NpgsqlNullNameTranslator())));

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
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
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { estado = "disponible", servicio = "LE-FIL API" }));
app.Run();

public partial class Program;
