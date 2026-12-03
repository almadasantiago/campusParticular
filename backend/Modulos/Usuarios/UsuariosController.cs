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
}




}
