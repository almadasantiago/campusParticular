using System.Security.Claims;
using CampusParticular.Modulos.Autenticacion.Seguridad;
using CampusParticular.Modulos.Usuarios.Entidades;
using CampusParticular.Modulos.Usuarios.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CampusParticular.Infraestructura.Autenticacion;

public sealed class SecurityVersionTokenValidator(
    ISecurityVersionStore store,
    IUsuarioRepositorio usuarios)
{
    public const string ClaimName =
        "security_version";

    public async Task ValidarAsync(TokenValidatedContext context)
    {
        string? usuarioClaim = context.Principal?
        .FindFirstValue(ClaimTypes.NameIdentifier);

        string? versionClaim = context.Principal?
            .FindFirstValue(ClaimName);

        if (!Guid.TryParse(
                usuarioClaim,
                out Guid usuarioId) ||
            !int.TryParse(
                versionClaim,
                out int versionToken))
        {
            context.Fail("Token inválido.");
            return;
        }

        int? versionActual =
            await store.ObtenerAsync(
                usuarioId,
                context.HttpContext.RequestAborted);

        if (versionActual is null)
        {
            Usuario? usuario =
                await usuarios.BuscarUsuarioPorIdAsync(
                    usuarioId,
                    context.HttpContext.RequestAborted);

            if (usuario is null || !usuario.Activo)
            {
                context.Fail(
                    "La sesión ya no es válida.");
                return;
            }

            versionActual =
                usuario.VersionSeguridad;

            await store.GuardarAsync(
                usuarioId,
                versionActual.Value,
                context.HttpContext.RequestAborted);
        }

        if (versionActual.Value != versionToken)
        {
            context.Fail(
                "La sesión ya no es válida.");
        }
    }
}