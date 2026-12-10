using System.Security.Cryptography;
using System.Text;
using CampusParticular.Modulos.Autenticacion;
using CampusParticular.Modulos.Autenticacion.Seguridad;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CampusParticular.Infraestructura.Autenticacion;

public sealed class RefreshTokenGenerator(
    IOptions<AuthOptions> options)
    : IRefreshTokenGenerator
{
    private readonly AuthOptions _options =
        options.Value;

    public RefreshTokenGenerado Generar()
    {
        byte[] bytes =RandomNumberGenerator.GetBytes(64);

        string valor =Base64UrlEncoder.Encode(bytes);

        string hash =CalcularHash(valor);

        DateTimeOffset expiracion =DateTimeOffset.UtcNow.AddDays(_options.RefreshTokenDuracionDias);

        return new RefreshTokenGenerado(valor,hash,expiracion);
    }

    public string CalcularHash(
        string refreshToken)
    {
        byte[] bytes =
            Encoding.UTF8.GetBytes(refreshToken);

        byte[] hash =
            SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}