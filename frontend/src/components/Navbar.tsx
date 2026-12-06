import { useAppSelector } from '../app/hooks'

function Navbar() {
  const status = useAppSelector((state) => state.auth.status)

  return (
    <nav aria-label="Navegación principal">
      <a href="/">Inicio</a>

      {status === 'checking' && <span>Verificando sesión</span>}

      {status === 'authenticated' && (
        <>
          <a href="/cursos">Mis cursos</a>
          <a href="/miPerfil">Mi perfil</a>
          <button type="button">Cerrar sesión</button>
        </>
      )}

      {status === 'unauthenticated' && (
        <a href="/login">Iniciar sesión</a>
      )}
    </nav>
  )
}

export default Navbar