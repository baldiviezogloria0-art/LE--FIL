using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LEFil.Api.Servicios;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequierePermisoAttribute : Attribute, IAsyncAuthorizationFilter
{
    private readonly string _codigoPermiso;

    public RequierePermisoAttribute(string codigoPermiso)
    {
        _codigoPermiso = codigoPermiso;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "Debe iniciar sesión para acceder a esta ruta." });
            return;
        }

        var seguridadService = context.HttpContext.RequestServices.GetRequiredService<SeguridadService>();
        var cancellationToken = context.HttpContext.RequestAborted;

        var idUsuario = SeguridadService.ObtenerIdUsuario(context.HttpContext.User);
        var jti = SeguridadService.ObtenerJti(context.HttpContext.User);

        if (idUsuario == null || string.IsNullOrWhiteSpace(jti))
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "El token no es válido." });
            return;
        }

        var usuario = await seguridadService.ObtenerUsuarioActivoAsync(idUsuario.Value, cancellationToken);
        if (usuario == null)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "La sesión ya no es válida. Inicie sesión nuevamente." });
            return;
        }

        var tokenRevocado = await seguridadService.TokenRevocadoAsync(jti, cancellationToken);
        if (tokenRevocado)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "La sesión fue cerrada. Inicie sesión nuevamente." });
            return;
        }

        var esPersonal = await seguridadService.EsRolPersonalAutorizadoAsync(idUsuario.Value, cancellationToken);
        if (!esPersonal)
        {
            context.Result = new ObjectResult(new { mensaje = "No tiene permisos para realizar esta acción." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
            return;
        }

        var tienePermiso = await seguridadService.TienePermisoAsync(idUsuario.Value, _codigoPermiso, cancellationToken);
        if (!tienePermiso)
        {
            context.Result = new ObjectResult(new { mensaje = "No tiene permisos para realizar esta acción." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
