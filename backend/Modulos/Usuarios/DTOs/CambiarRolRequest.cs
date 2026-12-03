using System;
using CampusParticular.Modulos.Usuarios.Entidades;

namespace CampusParticular.Modulos.Usuarios.DTOs;

public sealed record CambiarRolRequest(
    RolUsuario NuevoRol);