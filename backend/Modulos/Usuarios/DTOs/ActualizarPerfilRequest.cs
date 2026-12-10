using System;
namespace CampusParticular.Modulos.Usuarios.DTOs;
public sealed record ActualizarPerfilRequest(
    string Nombre,
    string Apellido);