using CampusParticular.Infraestructura.Autorizacion;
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
        Usuario usuario = await usuariosService.GetUsuarioAsync(usuarioActual.Id,ct);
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

    [Authorize(Policy = Politicas.GestionarUsuarios)]
    [HttpGet("{usuarioId:guid}")]
    public async Task<ActionResult<UsuarioResponse>>
        ObtenerPorId(Guid usuarioId, CancellationToken ct)
    {
        Usuario usuario =
            await usuariosService.GetUsuarioAsync(usuarioId,ct);

        return Ok(UsuarioResponse.Desde(usuario));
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

    [Authorize(Policy = Politicas.GestionarUsuarios)]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsuarioResponse>>> Listar(
        [FromQuery] bool incluirDesactivados, CancellationToken ct)
        {
            IReadOnlyList<Usuario> usuarios = await usuariosService.ListarAsync(incluirDesactivados,ct); 
            IReadOnlyList<UsuarioResponse> respuesta = 
            usuarios.
                Select(UsuarioResponse.Desde).
                ToList();
            return Ok(respuesta); 
        }
    
    [Authorize(Policy = Politicas.GestionarUsuarios)]
    [HttpPatch("{usuarioId:guid}/rol")]
    public async Task<IActionResult> CambiarRol(Guid usuarioId,
        CambiarRolRequest request, CancellationToken ct)
    {   
        await usuariosService.CambiarRolAsync(usuarioId,request.NuevoRol,ct); 

        return NoContent(); 
    }

    [Authorize(Policy = Politicas.GestionarUsuarios)]
    [HttpPatch("{usuarioId:guid}/desactivar")]
    public async Task<IActionResult> Desactivar(Guid usuarioId,CancellationToken ct)
    {
        await usuariosService.DesactivarAsync(usuarioId,ct);

        return NoContent();
    }
        
//    [Authorize(Policy = Politicas.GestionarUsuarios)]
//    [HttpPatch("{usuarioId:guid}/reactivar")]
//    public async Task<IActionResult> Reactivar(Guid usuarioId, CancellationToken ct)
//    {
//        await usuariosService.ReactivarAsync(usuarioId,ct);
//        return NoContent();
//   }


}




}
