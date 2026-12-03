using System;

namespace CampusParticular.Modulos.Usuarios.DTOs;

public sealed record CrearUsuarioRequest(
    string CorreoElectronico,
    string Password,
    string Nombre,
    string Apellido);