using CampusParticular.Excepciones;
using CampusParticular.Modulos.Autenticacion;
using CampusParticular.Modulos.Autenticacion.DTOs;
using CampusParticular.Modulos.Autenticacion.Seguridad;
using CampusParticular.Modulos.Usuarios.Persistencia;
using CampusParticular.Modulos.Usuarios.Seguridad;
using Moq;

namespace backend.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_CorreoInexistente_RechazaCredencialesSinCrearSesion()
    {
        var usuarios = new Mock<IUsuarioRepositorio>();
        var sesiones = new Mock<ISesionRepositorio>(); 

        usuarios.Setup(x => x.BuscarUsuarioPorCorreoAsync(
            "probando@ejemplo.com", It.IsAny<CancellationToken>()))
        .ReturnsAsync((CampusParticular.Modulos.Usuarios.Entidades.Usuario?)null); 

         var servicio = new AuthService(
            usuarios.Object,
            sesiones.Object,
            new Mock<IPasswordHasher>().Object,
            new Mock<IJwtTokenGenerator>().Object,
            new Mock<IRefreshTokenGenerator>().Object);

        // Ejecutar: también comprobamos el tipo de error.
        var error = await Assert.ThrowsAsync<AplicacionException>(
            () => servicio.LoginAsync(
                new LoginRequest("  NADIE@EJEMPLO.COM  ", "cualquier-clave"),
                CancellationToken.None));

        Assert.Equal(TipoError.NoAutorizado, error.Tipo);

        // Compruebo que no se creó ni guardó ninguna sesión.
        sesiones.Verify(x => x.Agregar(It.IsAny<UserSesion>()), Times.Never);
        sesiones.Verify(
            x => x.GuardarCambiosAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

} 
