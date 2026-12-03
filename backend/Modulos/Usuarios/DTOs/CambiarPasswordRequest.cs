using System;

public sealed record CambiarPasswordRequest(
    string PasswordActual,
    string PasswordNueva);