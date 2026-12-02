using System;

namespace CampusParticular.Modulos.Autenticacion.DTOs;

public sealed record LoginRequest(
    string CorreoElectronico,
    string Password);
