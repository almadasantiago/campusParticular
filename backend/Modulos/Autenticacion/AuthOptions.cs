using System;

namespace CampusParticular.Modulos.Autenticacion;

public sealed class AuthOptions
{
    public const string Seccion = "Autenticacion";
    public int RefreshTokenDuracionDias { get; init; } = 30;
    public int MaxIntentosLogin { get; init; } = 8;
    public int BloqueoMinutos { get; init; } = 10;  

}
