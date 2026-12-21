using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LEFil.Api.Data;
using LEFil.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace LEFil.Api.Servicios;

public class SeguridadService
{
    private readonly LeFilDbContext _db;
    private readonly IConfiguration _config;

    public SeguridadService(LeFilDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public static long? ObtenerIdUsuario(ClaimsPrincipal user)
    {
        var valor = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (long.TryParse(valor, out var idUsuario))
        {
            return idUsuario;
        }

        return null;
    }

    public static string? ObtenerJti(ClaimsPrincipal user)
    {
        return user.FindFirst(JwtRegisteredClaimNames.Jti)?.Value
            ?? user.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value;
    }

    public async Task<Usuario?> ObtenerUsuarioActivoAsync(long idUsuario, CancellationToken cancellationToken)
    {
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.IdUsuario == idUsuario, cancellationToken);
        if (usuario == null || usuario.Estado != EstadoRegistro.ACTIVO)
        {
            return null;
        }

        return usuario;
    }

    public async Task<bool> TokenRevocadoAsync(string jti, CancellationToken cancellationToken)
    {
        return await _db.SesionesRevocadas.AnyAsync(x => x.Jti == jti, cancellationToken);
    }

    public async Task<bool> TienePermisoAsync(long idUsuario, string codigoPermiso, CancellationToken cancellationToken)
    {
        var usuario = await ObtenerUsuarioActivoAsync(idUsuario, cancellationToken);
        if (usuario == null)
        {
            return false;
        }

        var rol = await _db.Roles.SingleOrDefaultAsync(x => x.IdRol == usuario.IdRol, cancellationToken);
        if (rol == null || rol.Estado != EstadoRegistro.ACTIVO)
        {
            return false;
        }

        // El administrador conserva acceso total.
        if (rol.Nombre == "ADMINISTRADOR")
        {
            return true;
        }

        var tienePermiso = await (from rp in _db.RolesPermisos
                                  join p in _db.Permisos on rp.IdPermiso equals p.IdPermiso
                                  where rp.IdRol == usuario.IdRol
                                        && p.Codigo == codigoPermiso
                                        && p.Estado == EstadoRegistro.ACTIVO
                                  select rp.IdRolPermiso).AnyAsync(cancellationToken);
        return tienePermiso;
    }

    public async Task<string> ObtenerNombreRolAsync(long idRol, CancellationToken cancellationToken)
    {
        var nombre = await _db.Roles.Where(x => x.IdRol == idRol).Select(x => x.Nombre).SingleOrDefaultAsync(cancellationToken);
        return nombre ?? "";
    }

    public async Task<List<string>> ObtenerPermisosPorRolAsync(long idRol, CancellationToken cancellationToken)
    {
        var rol = await _db.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.IdRol == idRol, cancellationToken);
        if (rol == null || rol.Estado != EstadoRegistro.ACTIVO)
        {
            return [];
        }

        if (rol.Nombre == "ADMINISTRADOR")
        {
            return await _db.Permisos.AsNoTracking()
                .Where(p => p.Estado == EstadoRegistro.ACTIVO)
                .OrderBy(p => p.Codigo)
                .Select(p => p.Codigo)
                .ToListAsync(cancellationToken);
        }

        if (rol.Nombre == "CLIENTE")
        {
            return ["catalogo.ver"];
        }

        return await (from rp in _db.RolesPermisos.AsNoTracking()
                      join p in _db.Permisos.AsNoTracking() on rp.IdPermiso equals p.IdPermiso
                      where rp.IdRol == idRol && p.Estado == EstadoRegistro.ACTIVO
                      orderby p.Codigo
                      select p.Codigo).Distinct().ToListAsync(cancellationToken);
    }

    public async Task<bool> EsRolPersonalAutorizadoAsync(long idUsuario, CancellationToken cancellationToken)
    {
        var usuario = await ObtenerUsuarioActivoAsync(idUsuario, cancellationToken);
        if (usuario == null)
        {
            return false;
        }

        var rol = await _db.Roles.AsNoTracking().SingleOrDefaultAsync(x => x.IdRol == usuario.IdRol, cancellationToken);
        return rol != null && rol.Estado == EstadoRegistro.ACTIVO && rol.Nombre != "CLIENTE";
    }

    public string GenerarToken(Usuario usuario, string rol)
    {
        var jti = Guid.NewGuid().ToString();
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.Correo),
            new Claim(ClaimTypes.Role, rol),
            new Claim(JwtRegisteredClaimNames.Jti, jti)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var horas = _config.GetValue<int?>("Jwt:ExpirationHours") ?? 6;
        var expires = DateTime.UtcNow.AddHours(horas);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static DateTime? ObtenerFechaExpiracionUtc(string token)
    {
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        return jwt.ValidTo;
    }

    public async Task RevocarTokenAsync(string jti, long idUsuario, DateTime fechaExpiracionUtc, CancellationToken cancellationToken)
    {
        var yaExiste = await _db.SesionesRevocadas.AnyAsync(x => x.Jti == jti, cancellationToken);
        if (yaExiste)
        {
            return;
        }

        var sesion = new SesionRevocada
        {
            Jti = jti,
            IdUsuario = idUsuario,
            FechaRevocacion = DateTime.UtcNow,
            FechaExpiracion = fechaExpiracionUtc
        };

        _db.SesionesRevocadas.Add(sesion);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
