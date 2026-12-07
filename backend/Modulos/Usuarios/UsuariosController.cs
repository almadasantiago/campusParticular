using CampusParticular.Modulos.Autenticacion;
using CampusParticular.Modulos.Usuarios.DTOs;
using CampusParticular.Modulos.Usuarios.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CampusParticular.Modulos.Usuarios
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class UsuariosController(UsuariosService usuariosService,IUserActual usuarioActual) : ControllerBase
    {
        
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioResponse>> ObtenerActual(CancellationToken ct)
    {
    Usuario? usuario = await usuariosService.GetUsuarioAsync(usuarioActual.Id,ct);
    if (usuario is null) 
    {
    return NotFound();
    }
    
    return Ok(UsuarioResponse.Desde(usuario));
    }

    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioResponse>>Registrar(CrearUsuarioRequest request, CancellationToken ct)
    {
        Usuario usuario = await usuariosService.CrearUsuarioAsync(
            request.CorreoElectronico, 
            request.Password,
            request.Nombre,
            request.Apellido,ct); 

        return Created($"/api/usuarios/{usuario.Id}", UsuarioResponse.Desde(usuario));
    }

    [HttpPatch("me/perfil")]
    public async Task<ActionResult<UsuarioResponse>> ActualizarPerfil(
        ActualizarPerfilRequest request,
        CancellationToken ct)
    {
    Usuario usuario =
        await usuariosService.ActualizarPerfilAsync(
            usuarioActual.Id,
            request.Nombre,
            request.Apellido,
            ct);

    return Ok(UsuarioResponse.Desde(usuario));
    }

    [HttpPatch("me/password")]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordRequest request, CancellationToken ct)
    {
        await usuariosService.CambiarPasswordAsync(usuarioActual.Id,
        request.PasswordActual,request.PasswordNueva,ct);

        return NoContent();         
    }


}




}
