using CampusParticular.Modulos.Autenticacion.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CampusParticular.Modulos.Autenticacion
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class AuthController(AuthService authService): ControllerBase
    {
    private const string RefreshCookie="campus_refresh_token";
    private void EscribirRefreshCookie(
        LoginResult resultado)
    {
        Response.Cookies.Append(RefreshCookie,resultado.RefreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires =
                    resultado.RefreshTokenExpiraEn,
                Path = "/api/auth"
            });
    }
    private void EliminarRefreshCookie()
    {
        Response.Cookies.Delete(RefreshCookie,
            new CookieOptions
            {
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api/auth"
            });
    }

    [AllowAnonymous]
    [EnableRateLimiting("Login")]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>>Login(LoginRequest request, CancellationToken ct)
    {
        LoginResult resultado= await authService.LoginAsync(request,ct);
        EscribirRefreshCookie(resultado); 
        return Ok(new TokenResponse(resultado.AccessToken,resultado.AccessTokenExpiraEn));
    }


    [AllowAnonymous]
    [HttpPost("renovar")]
    public async Task<ActionResult<TokenResponse>> Renovar(
        CancellationToken ct)
    {
        string? refreshToken =
            Request.Cookies[RefreshCookie];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return Unauthorized();
        }

        LoginResult resultado =
            await authService.RenovarAsync(
                refreshToken,
                ct);

        EscribirRefreshCookie(resultado);

        return Ok(new TokenResponse(
            resultado.AccessToken,
            resultado.AccessTokenExpiraEn));
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken ct)
    {
        string? refreshToken =
            Request.Cookies[RefreshCookie];

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await authService.CerrarSesionAsync(
                refreshToken,
                ct);
        }

        EliminarRefreshCookie();

        return NoContent();
    }

    
    
    }
}
