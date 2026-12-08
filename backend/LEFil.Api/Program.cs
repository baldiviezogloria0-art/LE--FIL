using System.Text;
using System.Text.Json.Serialization;
using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("LeFil")
    ?? throw new InvalidOperationException("Falta ConnectionStrings:LeFil.");
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta Jwt:Key.");
if (jwtKey.Length < 32)
    throw new InvalidOperationException("Jwt:Key debe tener al menos 32 caracteres.");

builder.Services.AddDbContext<LeFilDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "LE-FIL API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Pega el token recibido en /api/auth/login."
    });
});

var origins = builder.Configuration.GetSection("Frontend:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { estado = "disponible", servicio = "LE-FIL API" }))
    .AllowAnonymous();

if (app.Configuration.GetValue<bool>("Database:CreateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<LeFilDbContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedRolesAndOptionalAdmin(scope.ServiceProvider, app.Configuration);
}

app.Run();

static async Task SeedRolesAndOptionalAdmin(IServiceProvider services, IConfiguration config)
{
    var db = services.GetRequiredService<LeFilDbContext>();
    foreach (var name in new[] { "ADMINISTRADOR", "VENDEDOR", "CLIENTE" })
        if (!await db.Rols.AnyAsync(x => x.Nombre == name))
            db.Rols.Add(new Rol { Nombre = name, Descripcion = name switch
            {
                "ADMINISTRADOR" => "Acceso completo al sistema",
                "VENDEDOR" => "Gestiona productos, inventario y ventas",
                _ => "Usuario cliente"
            }});
    await db.SaveChangesAsync();

    var email = config["BootstrapAdmin:Email"];
    var password = config["BootstrapAdmin:Password"];
    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
    if (await db.Usuarios.AnyAsync(x => x.Correo == email.Trim().ToLowerInvariant())) return;
    if (password.Length < 12)
        throw new InvalidOperationException("BootstrapAdmin:Password debe tener al menos 12 caracteres.");
    var adminRole = await db.Rols.SingleAsync(x => x.Nombre == "ADMINISTRADOR");
    var user = new Usuario
    {
        IdRol = adminRole.IdRol,
        Nombres = "Administración",
        Apellidos = "LE-FIL",
        Correo = email.Trim().ToLowerInvariant(),
        Estado = "ACTIVO",
        FechaRegistro = DateTime.UtcNow
    };
    user.PasswordHash = new PasswordHasher<Usuario>().HashPassword(user, password);
    db.Usuarios.Add(user);
    await db.SaveChangesAsync();
}

public partial class Program;
