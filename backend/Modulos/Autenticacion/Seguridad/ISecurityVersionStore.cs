namespace CampusParticular.Modulos.Autenticacion.Seguridad;

public interface ISecurityVersionStore
{
    Task<int?> ObtenerAsync(
        Guid usuarioId,
        CancellationToken ct);

    Task GuardarAsync(
        Guid usuarioId,
        int version,
        CancellationToken ct);
}