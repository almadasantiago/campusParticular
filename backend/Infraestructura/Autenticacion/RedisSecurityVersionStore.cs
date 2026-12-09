using CampusParticular.Modulos.Autenticacion.Seguridad;
using Microsoft.Extensions.Caching.Distributed;

namespace CampusParticular.Infraestructura.Autenticacion;

public sealed class RedisSecurityVersionStore(IDistributedCache cache): ISecurityVersionStore
{
    public async Task<int?> ObtenerAsync(Guid usuarioId,CancellationToken ct)
    {
        string? valor = await cache.GetStringAsync(
            CrearClave(usuarioId),ct);

        return int.TryParse(valor, out int version)? version: null;
    }

    public Task GuardarAsync(Guid usuarioId,int version,CancellationToken ct)
    {
        return cache.SetStringAsync(
            CrearClave(usuarioId),
            version.ToString(),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromHours(24)
            },
            ct);
    }

    private static string CrearClave(Guid usuarioId)
    {
        return $"security-version:{usuarioId}";
    }
}