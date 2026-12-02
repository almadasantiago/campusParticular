using System;
using CampusParticular.Excepciones;
using CampusParticular.Modulos.Autenticacion.DTOs;
using CampusParticular.Modulos.Autenticacion.Seguridad;
using CampusParticular.Modulos.Usuarios.Entidades;
using CampusParticular.Modulos.Usuarios.Persistencia;
using CampusParticular.Modulos.Usuarios.Seguridad;

namespace CampusParticular.Modulos.Autenticacion;

public sealed class AuthService(
    IUsuarioRepositorio usuarios,
    ISesionRepositorio sesiones, 
    IPasswordHasher passwordHasher, 
    IJwtTokenGenerator jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator)
{
    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        string correo= request.CorreoElectronico
        .Trim().ToLowerInvariant();    

        Usuario? usuario = await usuarios.BuscarUsuarioPorCorreoAsync(correo,ct); 
        bool credencialesValidas = usuario is not null &&
            passwordHasher.Verificar
            (request.Password,usuario.HashPassword); 
        
        if ((!credencialesValidas) || (!usuario!.Activo))
        {
            throw AplicacionException.CredencialesInvalidas();
        }
        
        TokenGenerado accessToken = jwtTokenGenerator.Generar(usuario); 
        RefreshTokenGenerado refreshToken = refreshTokenGenerator.Generar();  

        var sesion = new UserSesion(usuario.Id,Guid.NewGuid(),refreshToken.Hash,refreshToken.ExpiraEn); 
        sesiones.Agregar(sesion); 
        await sesiones.GuardarCambiosAsync(ct); 

        return new LoginResult(accessToken.AccessToken,
             accessToken.ExpiraEn, refreshToken.Valor, refreshToken.ExpiraEn);
    }
    private async Task RevocarFamiliaAsync(Guid familiaId,string motivo,CancellationToken ct)
{
    IReadOnlyList<UserSesion> familia =await sesiones.BuscarFamiliaAsync(familiaId,ct);

    foreach (UserSesion sesion in familia)
    {
        sesion.Revocar(motivo);
    }
    await sesiones.GuardarCambiosAsync(ct);
}
   public async Task<LoginResult> RenovarAsync(
    string refreshTokenActual,
    CancellationToken ct)
{
    string hash =
        refreshTokenGenerator.CalcularHash(refreshTokenActual);

    UserSesion? sesion =
        await sesiones.BuscarPorHashAsync(hash, ct);

    if (sesion is null)
    {
        throw AplicacionException.CredencialesInvalidas();
    }

    if (sesion.RevocadaEn is not null)
    {
        await RevocarFamiliaAsync(sesion.FamiliaId,"Reutilización de refresh token",ct);
        throw AplicacionException.CredencialesInvalidas();
    }

    if (!sesion.EstaActiva || !sesion.Usuario.Activo)
    {
        throw AplicacionException.CredencialesInvalidas();
    }

    RefreshTokenGenerado nuevoRefresh =
        refreshTokenGenerator.Generar();

    var nuevaSesion = new UserSesion(sesion.UsuarioId,sesion.FamiliaId,
        nuevoRefresh.Hash,nuevoRefresh.ExpiraEn);
        
    sesion.Revocar("Rotación de refresh token",nuevaSesion.Id);
    sesiones.Agregar(nuevaSesion);

    TokenGenerado nuevoAccessToken =
        jwtTokenGenerator.Generar(sesion.Usuario);
    await sesiones.GuardarCambiosAsync(ct);

    return new LoginResult(nuevoAccessToken.AccessToken,nuevoAccessToken.ExpiraEn,
        nuevoRefresh.Valor,nuevoRefresh.ExpiraEn);
 }

 public async Task CerrarSesionAsync(string refreshToken,CancellationToken ct)
{
    string hash =refreshTokenGenerator.CalcularHash(refreshToken);
    UserSesion? sesion = await sesiones.BuscarPorHashAsync(hash, ct);

    if (sesion is not null)
    {
    sesion.Revocar("Cierre de sesión");
    await sesiones.GuardarCambiosAsync(ct);
    } 
}
 public async Task RevocarTodasAsync(Guid usuarioId, string motivo, CancellationToken ct)
{
    IReadOnlyList<UserSesion> sesionesActivas = await sesiones.BuscarActivasAsync(usuarioId,ct); 
    
    foreach(UserSesion sesion in sesionesActivas)
    {
        sesion.Revocar(motivo);         
    }
    await sesiones.GuardarCambiosAsync(ct);
}

}

