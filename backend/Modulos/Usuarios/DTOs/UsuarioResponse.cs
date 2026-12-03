using System;
using CampusParticular.Modulos.Usuarios.Entidades;

namespace CampusParticular.Modulos.Usuarios.DTOs;

public sealed record UsuarioResponse(Guid Id, string CorreoElectronico, string Nombre, 
                string Apellido, RolUsuario Rol, bool Activo, DateTimeOffset FechaCreado,
                 DateTimeOffset FechaActualizado)
{
    public static UsuarioResponse Desde(Usuario usuario)
    {
        return new UsuarioResponse(
        usuario.Id,
        usuario.CorreoElectronico,
        usuario.Nombre,
        usuario.Apellido,
        usuario.Rol,
        usuario.Activo,
        usuario.FechaCreado,
        usuario.FechaActualizado);
    }
}
