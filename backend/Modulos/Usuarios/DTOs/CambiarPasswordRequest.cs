using System;
namespace CampusParticular.Modulos.Usuarios.DTOs;
public sealed record CambiarPasswordRequest(
    string PasswordActual,
    string PasswordNueva);