using CampusParticular.Excepciones;
using CampusParticular.Infraestructura.Autenticacion;
using CampusParticular.Modulos.Autenticacion;
using CampusParticular.Modulos.Autenticacion.Seguridad;
using CampusParticular.Modulos.Usuarios;
using CampusParticular.Modulos.Usuarios.Entidades;
using CampusParticular.Modulos.Usuarios.Persistencia;
using CampusParticular.Modulos.Usuarios.Seguridad;

namespace CampusParticular.Modulos.Usuarios;

public sealed class UsuariosService
{
private readonly IUsuarioRepositorio _repositorio;
private readonly IPasswordHasher _passwordHasher;
private readonly IUserActual _userActual; 
private readonly ISesionRepositorio _sesiones; 
private readonly ISecurityVersionStore _securityVersionStore;
public UsuariosService(IUsuarioRepositorio repositorio, IPasswordHasher passwordHasher, 
  IUserActual usuarioActual, ISesionRepositorio sesiones, 
  ISecurityVersionStore securityVersionStore)
{
  _repositorio = repositorio; 
  _passwordHasher = passwordHasher;
  _userActual = usuarioActual; 
  _sesiones = sesiones; 
  _securityVersionStore = securityVersionStore; 
}
string noExiste = "El usuario no existe"; 

public async Task<Usuario> GetUsuarioAsync(Guid id, CancellationToken ct)
  {
    Usuario? usuario = await _repositorio.BuscarUsuarioPorIdAsync(id,ct); 
    return usuario ?? throw new AplicacionException
      ( TipoError.NoEncontrado,$"El usuario con ID '{id}' no existe ");
  } 

public Task<Usuario?> BuscarPorCorreoAsync (string correoElectronico, CancellationToken ct)
  {
    return _repositorio.BuscarUsuarioPorCorreoAsync(correoElectronico,ct); 
  }

public Task<Usuario?> BuscarPorNombreOApellidoAsync (string Nombre,string Apellido, CancellationToken ct)
  {
    return _repositorio.BuscarUsuarioPorNombreOApellidoAsync(Nombre,Apellido,ct); 
  }

public async Task<Usuario> CrearUsuarioAsync(string correoElectronico,string password,string nombre, string apellido, CancellationToken ct)
  {
    ValidarPassword(password);
    string correo=correoElectronico.Trim().ToLowerInvariant(); 
     Usuario? usuarioExistente = await BuscarPorCorreoAsync(correo, ct);
     
    if (usuarioExistente is not null)
      {
        throw new AplicacionException
          (TipoError.Conflicto," Ya se encuentra registrado un usuario con ese correo "); 
      }
    
    string hashPassword = _passwordHasher.Hashear(password);
    Usuario userNuevo = new Usuario(correo,hashPassword,nombre.Trim(),apellido.Trim(),RolUsuario.Estudiante); 
    _repositorio.AgregarUsuario(userNuevo); 
    await _repositorio.GuardarCambiosAsync(ct);
    return userNuevo; 
  }

  public Task<IReadOnlyList<Usuario>>ListarAsync(bool incluirDesactivados,CancellationToken ct)
  {
    return _repositorio.ListarUsuariosAsync(incluirDesactivados,ct);  
  }

  public async Task RevocarSesionesAsync (Guid usuarioId, string motivo, CancellationToken ct) 
    /// ya se que esto está en AuthService por separación de resp. 
    /// sin embargo queda acá provisoriamente para no inyectar clases  
  {
    IReadOnlyList<UserSesion> sesiones = await _sesiones.BuscarActivasAsync(usuarioId,ct);

    foreach (UserSesion sesion in sesiones)
    {
        sesion.Revocar(motivo); 
    }
  }
  public async Task CambiarPasswordAsync(Guid Id, string PasswordActual, 
      string PasswordNueva, CancellationToken ct)
  {
    Usuario? usuario = await _repositorio.BuscarUsuarioPorIdAsync(Id,ct); 
    if (usuario is null)
    {
      throw new AplicacionException(TipoError.NoEncontrado,noExiste);  
    }

    if (!_passwordHasher.Verificar(PasswordActual, usuario.HashPassword))
    {
      throw new AplicacionException
        (TipoError.Validacion,"La contraseña actual es incorrecta.");
    }

    ValidarPassword(PasswordNueva);
    string nuevoHashPassword = _passwordHasher.Hashear(PasswordNueva);
    usuario.ActualizarPassword(nuevoHashPassword);
    await RevocarSesionesAsync(usuario.Id,"Se cambió la contraseña",ct); 
    await _repositorio.GuardarCambiosAsync(ct);
    await _securityVersionStore.GuardarAsync(usuario.Id,usuario.VersionSeguridad,ct);
  }

private static void ValidarPassword(string password)
{
  if (string.IsNullOrWhiteSpace(password))
  {
    throw new AplicacionException
      (TipoError.Validacion, "La contraseña es obligatoria ");  
  }

  if (password.Length < 6)
  {
    throw new AplicacionException(TipoError.ReglaDeNegocio,
      "La contraseña debe tener al menos 6 caracteres.");
  }

}

public async Task<Usuario> ActualizarPerfilAsync(Guid id, string nombre, string apellido, CancellationToken ct)
{
    Usuario? usuario = await _repositorio.BuscarUsuarioPorIdAsync(id, ct);

    if (usuario is null)
    {
      throw new AplicacionException
        (TipoError.NoEncontrado,noExiste); 
    }

    usuario.ActualizarPerfil(nombre, apellido);
    await _repositorio.GuardarCambiosAsync(ct);

    return usuario;
}

public async Task CambiarRolAsync(Guid usuarioId, RolUsuario nuevoRol, CancellationToken ct)
  {
    if (_userActual.Id == usuarioId)
    {
      throw new AplicacionException
        (TipoError.ReglaDeNegocio," El usuario actual no puede cambiar su propio rol ");
    }

    Usuario usuario= await GetUsuarioAsync(usuarioId, ct);
    usuario.CambiarRol(nuevoRol); 
    await RevocarSesionesAsync(usuario.Id,"Cambio de rol",ct); 
    await _repositorio.GuardarCambiosAsync(ct);  
    await _securityVersionStore.GuardarAsync(usuario.Id,usuario.VersionSeguridad,ct);
  }

  public async Task DesactivarAsync(Guid usuarioId, CancellationToken ct)
  {
    if (_userActual.Id == usuarioId)
    {
      throw new AplicacionException(TipoError.ReglaDeNegocio,"Un usuario no puede desactivarse a si mismo"); 
    }
      Usuario usuario= await GetUsuarioAsync(usuarioId,ct); 
      usuario.Desactivar(); 
      await RevocarSesionesAsync(usuario.Id,"Desactivación de usuario",ct); 
    await _repositorio.GuardarCambiosAsync(ct);
    await _securityVersionStore.GuardarAsync(usuario.Id,usuario.VersionSeguridad,ct); 
  }



}






