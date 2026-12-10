### SISTEMA CAMPUS VIRTUAL

## STACK

- **Backend:** ASP.NET Core sobre .NET 10
- **Frontend:** React + Vite + TypeScript + Redux Toolkit
- **Base de Datos** En primera instancia SQLite, luego se pasará a Azuré SQLSERVER
- **Mobile:** a definir más adelante (probablemente React Native, reutilizando tipos con el frontend web)


## Arquitectura

Docker y CI/CD quedan pospuestos hasta después del MVP funcional.

### Arquitectura del frontend

El frontend se organizará por funcionalidad, separando la presentación, el
estado compartido y la comunicación con la API. Esta estructura es el objetivo:
las carpetas y archivos se crearán a medida que sean necesarios.

```text
src/
├── app/                 # Configuración de la aplicación, rutas y store
├── features/
│   └── auth/            # Funcionalidad y comunicación de autenticación
├── pages/               # Páginas, como inicio y login
├── components/          # Componentes compartidos entre funcionalidades
├── styles/              # Variables y estilos globales compartidos
└── main.tsx             # Punto de entrada
```

Las páginas componen la interfaz; cada funcionalidad agrupa su lógica, tipos y
acceso a la API según sea necesario. Los componentes compartidos no deben
concentrar lógica específica de una funcionalidad. No se crearán capas vacías
ni abstracciones anticipadas sin una necesidad concreta.

#### Estado

Se utilizará **Redux Toolkit**, junto con React Redux, para el estado compartido
de la aplicación, por ejemplo el estado de la sesión. El estado que solo usa un
componente, como los campos del formulario de login, permanecerá local. Redux
Toolkit y React Redux ya están instalados.

#### Estilos y colores

Se centralizarán los colores de la aplicación en un archivo de variables CSS
compartido dentro de `src/styles/`, con nombres semánticos según su uso (por
ejemplo, fondo, texto y color principal). Los estilos de páginas y componentes
utilizarán esas variables mediante `var(...)` en lugar de repetir valores de
color. La paleta y el archivo compartido quedan pendientes de definición e
implementación; los estilos iniciales de Vite no constituyen la paleta final.

#### Estado actual y próximos pasos del frontend

La base de Redux está configurada, pero todavía no existe un flujo de
autenticación conectado al backend:

- `src/app/store.ts` registra el reducer `auth`; `src/app/hooks.ts` expone
  `useAppSelector` y `useAppDispatch` tipados. `src/main.tsx` proporciona el
  store a la aplicación mediante `Provider`.
- `src/features/auth/authSlice.ts` define los estados `checking`,
  `authenticated` y `unauthenticated`, además de las acciones para cambiar
  entre ellos. El estado inicial es `checking`.
- `Header` incluye `Navbar`. Este último consulta el estado de autenticación y
  define qué enlaces mostrar; el botón de cierre de sesión aún no tiene acción.
- `App.tsx` todavía muestra la plantilla de Vite. `HomePage` está vacía y
  `LoginPage` aún no tiene interfaz; estas páginas y el encabezado no están
  conectados a la aplicación visible.

Pendiente:

- [ ] Crear las interfaces de bienvenida y login, configurar las rutas e
      integrar el encabezado y la navegación.
- [ ] Conectar el formulario de login al backend, gestionar carga y errores,
      y actualizar Redux solo tras una respuesta válida.
- [ ] Comprobar la sesión al iniciar la aplicación mediante renovación y
      resolver el estado `checking`; contemplar cookies, credenciales y la
      configuración necesaria entre frontend y backend.
- [ ] Conectar el cierre de sesión al backend y actualizar el estado; definir
      cómo manejar el access token sin guardar contraseñas en Redux.
- [ ] Restringir las rutas que lo requieran y mantener la autorización en el
      backend: ocultar enlaces no protege los recursos.
- [ ] Definir la paleta y crear el archivo compartido de variables CSS.
- [ ] Agregar pruebas de los estados de sesión, navegación y flujos de
      autenticación.

## Decisiones técnicas relevantes

- **UUID como PK** en vez de autoincrement, pensando en una futura separación
  en microservicios (evita colisión de IDs entre servicios).
- **Borrado lógico (soft-delete)** en Usuario, Curso, Contenido y Entrega
  (campo `eliminadoEn: DateTime?`, null = activo). Borrado físico en entidades
  sin valor histórico (Mensaje, ForoRespuesta, Notificacion, DifusionLectura).

## Modelo de datos

Entidades principales:

- **Usuario** (rol fijo: ADMIN / PROFESOR / ESTUDIANTE). ADMIN es superusuario,
  puede operar como si fuera profesor en cualquier curso.
- **Curso** (ex-"Materia"): tiene `fechaInicio`/`fechaFin` en vez de período
  académico fijo, `cupoMaximo` opcional, admite co-dictado (varios profesores
  vía `CursoProfesor`).
- **Inscripcion**: flujo con estado `PENDIENTE` (solicitud) → `ACTIVA`
  (aprobada por profesor/admin) → `FINALIZADA`/`BAJA`/`RECHAZADA`.
- **Contenido** (material / video / lectura / tarea / documento de notas
  autogenerado).
- **Entrega**: versionada — cada nueva subida crea una fila (`version`,
  `esVigente`), preservando el historial completo. El profesor puede corregir
  la nota las veces que quiera.
- **ForoTema / ForoRespuesta**: por curso (sin foro global por ahora).
- **Mensaje**: 1 a 1.
- **Difusion / DifusionLectura**: comunicado de un profesor/admin a todo un
  curso, con tracking de lectura por destinatario (distinto de Mensaje 1 a 1).
- **Notificacion**: generada automáticamente por eventos del sistema, con
  campo `canal` (IN_APP ahora; preparado para EMAIL/PUSH a futuro).
- **Anuncio**: por curso o global (`cursoId` nullable).
- **Evento**: puntual o recurrente (regla de recurrencia calculada al vuelo,
  sin generar una fila por ocurrencia), con flag `esEvaluable` para habilitar
  la generación de documento de notas.
- **CalificacionEvento**: nota + observaciones por estudiante, asociada a un
  Evento evaluable (independiente de Entrega, para evaluaciones sin entrega
  digital, ej. examen presencial).

## Reglas de negocio

### Transversales

- Borrado lógico en Usuario, Curso, Contenido y Entrega (ver Decisiones técnicas).
- Borrado físico permitido en Mensaje, ForoRespuesta, Notificacion y DifusionLectura.
- Toda entidad con borrado lógico se excluye por defecto de los listados; un
  ADMIN puede consultar el historial completo.
- El ADMIN puede operar sobre cualquier curso como si fuera uno de sus
  profesores (crear/editar/eliminar contenido, aprobar inscripciones, corregir
  entregas).

### Usuario

- Un usuario no puede auto-eliminarse ni cambiarse el propio rol.
- Solo ADMIN puede cambiar el rol de un usuario o desactivarlo (`activo: false`).
- Un usuario desactivado no puede iniciar sesión, pero su historial
  (entregas, mensajes, foros) permanece visible para quienes ya interactuaron con él.
- Un PROFESOR no puede eliminar su propia cuenta si tiene
  cursos activos a su cargo sin otro co-profesor asignado.

### Curso

- Solo ADMIN o un PROFESOR asignado al curso pueden editarlo o eliminarlo.
- Un curso no puede eliminarse si tiene inscripciones `ACTIVA` sin antes
  finalizarlas o reasignarlas _(a confirmar: ¿se bloquea, o se permite con aviso?)_.
- El `cupoMaximo` no puede reducirse por debajo de la cantidad de inscripciones
  `ACTIVA` actuales.
- Eliminar un curso (soft-delete) no elimina su Contenido/Entregas/Foro: quedan
  accesibles en modo lectura para quienes ya participaron.

### Inscripcion

- Un estudiante solicita inscripción → queda en `PENDIENTE`.
- Solo un PROFESOR del curso o ADMIN puede aprobar (`ACTIVA`) o rechazar (`RECHAZADA`).
- No se puede aprobar una solicitud si ya se alcanzó el `cupoMaximo` del curso.
- Si un estudiante se da de baja y quiere re-inscribirse, se reutiliza la misma
  fila cambiando el estado (no se crea una nueva, por el `@@unique`).

### Contenido

- Solo PROFESOR del curso o ADMIN pueden crear/editar/eliminar contenido.
- Un Contenido de tipo TAREA no puede eliminarse si ya tiene Entregas asociadas (El unico caso en el que no exista mas es si se elimina el curso)
- La `fechaEntrega` de una tarea no puede modificarse a una fecha pasada si ya
  hay entregas realizadas antes del cambio.
- Un Contenido de tipo `DOCUMENTO_NOTAS` no puede crearse ni editarse
  manualmente — solo se genera a través del flujo de documento de notas (ver abajo).

### Entrega

- El estudiante puede volver a subir una entrega mientras no se haya superado
  la `fechaEntrega` del Contenido asociado; cada subida crea una nueva fila
  (`version` incremental) y marca la anterior `esVigente: false`.
- Una vez superada la `fechaEntrega`, el estudiante ya no puede crear nuevas
  versiones _(a confirmar: ¿excepción puntual tipo "entrega tardía permitida"?)_.
- El profesor puede corregir (nota + feedback) una entrega las veces que
  quiera, incluso después de haberla calificado por primera vez.
- Solo se califica la versión `esVigente: true`; las versiones anteriores
  quedan de solo lectura como historial.

### Foro

- Cualquier inscripto (ACTIVA) o profesor del curso puede crear temas y responder.
- Un usuario puede eliminar sus propias respuestas/temas; un PROFESOR o ADMIN
  puede eliminar cualquier respuesta/tema del curso (moderación).

### Mensajería y Difusión

- Un mensaje 1 a 1 solo puede eliminarlo (de su propia vista) quien lo envió o
  lo recibió _(a confirmar: eliminación "para mí", o para ambos?)_.
- Solo PROFESOR o ADMIN de un curso pueden enviar una Difusión a ese curso.
- Una Difusión ya enviada no puede editarse ni eliminarse (es un comunicado oficial).

### Notificaciones

- Generadas automáticamente por eventos del sistema (nueva tarea, respuesta en
  foro, cambio de estado de inscripción, etc.), nunca creadas manualmente.
- Un usuario solo puede marcar como leídas/eliminar sus propias notificaciones.

### Anuncio

- Solo PROFESOR del curso (si `cursoId` no es null) o ADMIN (si es global)
  pueden crear/eliminar anuncios.

### Evento

- Solo PROFESOR del curso o ADMIN pueden crear/editar/eliminar eventos de ese curso.
- Un evento recurrente, al eliminarse, elimina todas sus ocurrencias futuras
  (no existen como filas separadas, se calculan al vuelo).

### Generador de documento de notas (Evento)

- Solo un Evento con `esEvaluable: true` habilita la carga de `CalificacionEvento`
  y la generación del documento.
- Solo PROFESOR del curso o ADMIN pueden cargar/editar calificaciones y
  generar/regenerar el documento.
- El documento se puede generar en cuanto exista **al menos una**
  `CalificacionEvento` cargada para ese evento (no hace falta que estén
  completas todas las del curso; por ejemplo, si solo un estudiante rindió,
  se puede generar igual). No se puede generar si no hay ninguna nota cargada.
- Los estudiantes inscriptos sin nota cargada figuran como "pendiente" en la
  planilla del PDF.
- El documento generado es un `Contenido` de tipo `DOCUMENTO_NOTAS`,
  `generadoAutomaticamente: true`, visible para todos los inscriptos del curso
  igual que cualquier otro material. Formato: un único PDF con la planilla de
  notas de todo el curso (no uno individual por estudiante).
- Regenerar el documento (tras corregir o agregar una nota) es una acción
  manual (botón "Regenerar"), no automática: no se edita el PDF existente, se
  soft-elimina el `Contenido` anterior y se crea uno nuevo, preservando el
  historial de versiones generadas.
- Plantilla del PDF: fija/hardcodeada para el MVP (sin selección ni carga de
  plantillas personalizadas por ahora).

## Implementación actual

## Backend

El backend está organizado por módulos funcionales. `Modulos/Usuarios` y
`Modulos/Autenticacion` contienen los casos de uso, DTOs, entidades e
interfaces propias de cada módulo. `Infraestructura` contiene las
implementaciones dependientes de ASP.NET Core, Entity Framework Core, Redis y
el protocolo HTTP.

Esta separación permite que las reglas de negocio no dependan directamente de
detalles como `HttpContext`, cookies o el cliente de Redis. El proyecto todavía
se ejecuta como un único servicio y un único ensamblado; la división es lógica,
no implica microservicios.

### Responsabilidades por capa

- Los **controllers** traducen HTTP a llamadas de aplicación: rutas,
  autorización, lectura de cookies, DTOs y códigos de respuesta.
- Los **services** coordinan los casos de uso y sus dependencias.
- Las **entidades** conservan estado y protegen invariantes del dominio.
- Los **repositorios** encapsulan el acceso y la persistencia con EF Core.
- `Infraestructura` implementa cuestiones técnicas como JWT, Redis, hashing,
  usuario actual y respuestas de error.

Los controllers no consultan directamente la base de datos ni contienen reglas
de negocio. Los services tampoco reciben `HttpContext`: cuando necesitan saber
quién ejecuta la acción utilizan `IUserActual`.

### Persistencia

La persistencia actual utiliza SQLite mediante `CampusDbContext`. Al iniciar,
la aplicación ejecuta `EnsureCreatedAsync()`. Esto simplifica el desarrollo
inicial, pero no reemplaza una estrategia de migraciones y no es apropiado para
evolucionar el esquema de una base de producción.

Los repositorios distinguen entre consultas de solo lectura, que pueden usar
`AsNoTracking`, y búsquedas destinadas a modificar entidades, que deben quedar
trackeadas por EF Core hasta `GuardarCambiosAsync`. El repositorio es responsable
de construir la consulta; el service decide qué operación necesita el caso de
uso.

## Módulo de usuarios

### Entidad y service

`Usuario` concentra los datos de cuenta y las operaciones de dominio:

- actualización de perfil y contraseña;
- cambio de rol;
- activación y desactivación;
- estado activo y fechas asociadas;
- incremento de `VersionSeguridad` ante cambios sensibles.

`UsuariosService` implementa actualmente:

- obtención por identificador;
- búsquedas auxiliares por correo y por nombre/apellido;
- registro de estudiantes;
- listado de usuarios activos o inclusión opcional de desactivados;
- actualización del perfil propio;
- cambio de contraseña verificando primero la contraseña actual;
- cambio de rol por un administrador;
- desactivación por un administrador;
- revocación de sesiones asociada a cambios sensibles.

Las contraseñas nunca se guardan en texto plano. `IPasswordHasher` abstrae el
hashing para que el service no dependa de un algoritmo concreto. El registro
público crea solamente usuarios con rol `Estudiante`; elevar permisos es una
operación administrativa independiente.

El cambio de contraseña, el cambio de rol y la desactivación realizan tres
acciones relacionadas:

1. modifican el usuario e incrementan su versión de seguridad;
2. revocan sus refresh tokens activos;
3. guardan primero la base y luego publican la versión nueva en Redis.

Se guarda primero la fuente de verdad persistente para evitar que Redis anuncie
una versión que la base todavía no confirmó. No existe una transacción
distribuida entre SQLite y Redis, por lo que esta coordinación debe revisarse
si el sistema requiere garantías más estrictas.

Las restricciones que dependen del actor, como impedir que un administrador se
cambie su propio rol o se desactive a sí mismo, se validan en el service. Una
política confirma que el actor sea administrador; el service confirma que la
acción concreta sea válida para ese recurso.

### UsuariosController

`UsuariosController` usa la ruta base `/api/usuarios` y exige autenticación por
defecto. Sus endpoints actuales son:

| Método y ruta | Acceso | Función |
| --- | --- | --- |
| `POST /api/usuarios/registro` | Anónimo | Registra un estudiante. |
| `GET /api/usuarios/me` | Autenticado | Devuelve el usuario actual. |
| `PATCH /api/usuarios/me/perfil` | Autenticado | Actualiza nombre y apellido propios. |
| `PATCH /api/usuarios/me/password` | Autenticado | Cambia la contraseña propia. |
| `GET /api/usuarios/{usuarioId}` | Política `GestionarUsuarios` | Obtiene un usuario por ID. |
| `GET /api/usuarios?incluirDesactivados=true|false` | Política `GestionarUsuarios` | Lista usuarios. |
| `PATCH /api/usuarios/{usuarioId}/rol` | Política `GestionarUsuarios` | Cambia el rol. |
| `PATCH /api/usuarios/{usuarioId}/desactivar` | Política `GestionarUsuarios` | Desactiva la cuenta. |

`UsuarioResponse` evita exponer el hash de contraseña y desacopla el contrato
HTTP de la entidad persistida. La reactivación está contemplada en el dominio,
pero su caso de uso y endpoint todavía no están habilitados. El listado tampoco
está paginado todavía.

## Autenticación y autorización

### JWT y políticas

La API utiliza JWT Bearer para los access tokens. Un token emitido contiene,
entre otros datos, el identificador del usuario, correo, rol, `jti` y el claim
`security_version`. ASP.NET Core valida:

- firma;
- emisor (`Issuer`);
- destinatario (`Audience`);
- vencimiento, con una tolerancia de reloj de 30 segundos;
- versión de seguridad mediante `SecurityVersionTokenValidator`.

Después de autenticar, ASP.NET Core construye `HttpContext.User`. La
autorización se expresa con políticas en lugar de comparar IDs o roles en cada
controller:

- `GestionarUsuarios`: requiere rol `Admin`;
- `DictarCursos`: requiere rol `Admin` o `Profesor`.

La política responde si el actor tiene permiso general. Las reglas que dependen
del recurso permanecen en los services. Esta combinación evita duplicar
autorización técnica y conserva las reglas del dominio cerca del caso de uso.

El orden relevante del pipeline es: manejo global de excepciones,
autenticación, autorización, rate limiting y mapeo de controllers.

### Configuración y secretos

`JwtOptions` toma `Issuer`, `Audience`, `SigningKey` y `DuracionMinutos` de la
sección `Jwt`. `AuthOptions` toma la duración del refresh token y conserva las
opciones previstas para bloqueo de login. Ambas configuraciones se validan al
iniciar la aplicación.

Los valores públicos y no sensibles están en `backend/appsettings.json`. Estos
valores deben mantenerse fuera del repositorio:

- `Jwt:SigningKey`;
- `ConnectionStrings:Redis` cuando contiene datos de acceso.

En desarrollo se cargan con .NET User Secrets asociados al `UserSecretsId` del
proyecto. Los secrets son locales a cada computadora: al cambiar de equipo se
deben volver a configurar por un canal seguro. En producción deben suministrarse
como variables de entorno o desde un gestor de secretos; un archivo `.env` es
solo una posible herramienta local y no debe versionarse.

Las variables de entorno equivalentes utilizan doble guion bajo, por ejemplo
`Jwt__SigningKey` y `ConnectionStrings__Redis`.

### Flujo de login

`POST /api/auth/login` es anónimo y tiene un limitador de ventana fija de 10
solicitudes por minuto. `AuthService.LoginAsync`:

1. normaliza el correo;
2. busca al usuario y verifica la contraseña hasheada;
3. devuelve el mismo error genérico para contraseña incorrecta, cuenta
   inexistente o usuario desactivado, evitando revelar cuentas válidas;
4. genera un access token JWT de corta duración;
5. genera criptográficamente un refresh token;
6. guarda solamente su hash SHA-256 dentro de una `UserSesion`;
7. persiste la sesión y devuelve ambos tokens al controller.

El access token se devuelve en el cuerpo mediante `TokenResponse`. El refresh
token se escribe en la cookie `campus_refresh_token` con `HttpOnly`, `Secure`,
`SameSite=Lax`, vencimiento explícito y alcance `/api/auth`. JavaScript no puede
leer una cookie `HttpOnly`, lo que reduce su exposición ante XSS. `Secure`
requiere HTTPS, también durante las pruebas reales del flujo.

La vigencia del access token proviene de `Jwt:DuracionMinutos`; la del refresh
token proviene de `Autenticacion:RefreshTokenDuracionDias`. No hay duraciones
de sesión fijas duplicadas dentro de los generadores.

### Sesiones, familias y rotación

`UserSesion` representa un refresh token persistido y contiene usuario,
`FamiliaId`, hash, creación, expiración, revocación, reemplazo y motivo. Cada
login crea una familia nueva. Las renovaciones de ese login conservan el mismo
`FamiliaId`, mientras que otro dispositivo o navegador puede tener otra familia.

`POST /api/auth/renovar` lee la cookie y `AuthService.RenovarAsync`:

1. calcula el hash y busca la sesión;
2. confirma que la sesión esté activa y el usuario habilitado;
3. genera un access token y un refresh token nuevos;
4. revoca el refresh token anterior y registra cuál lo reemplazó;
5. persiste la nueva sesión dentro de la misma familia;
6. reemplaza la cookie.

Cada refresh token se usa una sola vez. Si llega un token ya revocado por
rotación, se interpreta como posible reutilización de un token robado y se
revoca la familia completa. Las otras familias del usuario no se afectan.

La rotación todavía necesita protección explícita frente a dos renovaciones
simultáneas del mismo token. Sin control de concurrencia, ambas peticiones
podrían observarlo activo antes de guardar. Antes de producción debe resolverse
con una transacción, un token de concurrencia o una actualización atómica.

### Cierre y revocación

`POST /api/auth/logout` lee el refresh token, revoca la sesión si existe y
elimina la cookie. Es intencionalmente idempotente: repetir el cierre no produce
un error ni revela si la sesión existía.

Los cambios de contraseña, rol y estado revocan todos los refresh tokens
activos del usuario. Esto impide seguir renovando una sesión después de un
cambio sensible. Además actualizan `VersionSeguridad`, lo que invalida los
access tokens ya emitidos sin esperar a que venzan.

Un logout normal solo revoca el refresh token de esa sesión. El access token
actual puede seguir siendo válido hasta su vencimiento (actualmente corto). Si
se necesita invalidación instantánea también al cerrar sesión, se deberá agregar
una estrategia por sesión o una lista de `jti` revocados; incrementar la versión
global cerraría todas las sesiones del usuario.

## Redis e invalidación inmediata

Redis se usa como almacenamiento rápido de la versión de seguridad actual de
cada usuario; no reemplaza SQLite ni almacena la sesión completa. La interfaz
`ISecurityVersionStore` mantiene el módulo desacoplado y
`RedisSecurityVersionStore` la implementa mediante `IDistributedCache`.

Las claves lógicas tienen la forma `security-version:{usuarioId}`. La
configuración agrega el prefijo `CampusParticular:` y establece una expiración
absoluta de 24 horas. La expiración evita conservar indefinidamente entradas de
usuarios que dejaron de utilizar el sistema.

El flujo en cada request autenticada es:

1. JWT Bearer valida criptográficamente el token.
2. `OnTokenValidated` delega en `SecurityVersionTokenValidator`.
3. El validador compara `security_version` del token con la versión en Redis.
4. Si la clave no está en caché, consulta el usuario en SQLite, verifica que
   siga activo, toma su versión y repuebla Redis.
5. Si las versiones difieren, el usuario no existe o está desactivado, la
   autenticación falla.

Así, Redis evita consultar SQLite para cada request protegida y permite que un
cambio sensible invalide access tokens de forma inmediata. SQLite sigue siendo
la fuente de verdad; un cache miss es normal y se reconstruye desde allí.

Redis debe estar iniciado y accesible en la dirección configurada antes de
levantar el backend. En desarrollo local puede ejecutarse en WSL. Haber iniciado
Redis y confirmado su puerto no sustituye las pruebas de integración del flujo,
que se realizarán cuando exista el frontend.

La implementación actual no captura de forma especial una caída de Redis. Una
indisponibilidad durante la validación puede hacer fallar las requests protegidas
en lugar de consultar automáticamente la base. Es una decisión segura por
defecto (fail closed), pero la política operativa, reintentos y observabilidad
deben definirse antes de producción.

## Manejo global de excepciones

`GlobalExceptionHandler`, ubicado en `backend/Infraestructura/Http`, convierte
las excepciones en respuestas `ProblemDetails`. Los controllers dejan que los
errores se propaguen y no repiten bloques `try/catch`.

El mapeo principal es:

- `NoEncontrado`: HTTP 404;
- `Conflicto`: HTTP 409;
- `Validacion` y `ReglaDeNegocio`: HTTP 400;
- `NoAutorizado`, incluidas credenciales inválidas: HTTP 401;
- `ArgumentException`: HTTP 400;
- error inesperado: HTTP 500 genérico, con el detalle técnico solo en logs.

La responsabilidad queda dividida así: la entidad o el service detecta el
problema, el controller no lo oculta y el handler lo traduce al protocolo HTTP.

## Estado y deudas técnicas

La base de autenticación está implementada: login, JWT, refresh tokens
persistidos, cookies, rotación, detección de reutilización, logout, políticas,
rate limiting básico, revocación por cambios sensibles e invalidación inmediata
mediante Redis. Antes de considerar el sistema listo para producción quedan:

- [ ] proteger la rotación ante renovaciones concurrentes;
- [ ] implementar intentos fallidos y bloqueo temporal por cuenta; las opciones
  existen, pero todavía no se consumen;
- [ ] probar integralmente login, renovación, cookies, logout, reutilización e
  invalidación desde el frontend y agregar pruebas automatizadas;
- [ ] definir CORS y revisar `SameSite` según los dominios reales del frontend y
  backend;
- [ ] definir comportamiento, métricas y alertas ante caídas de Redis;
- [ ] decidir si logout debe invalidar inmediatamente el access token de una
  única sesión;
- [ ] incorporar migraciones de base de datos cuando deje de usarse
  `EnsureCreatedAsync` como estrategia provisional;
- [ ] paginar los listados de usuarios y futuros endpoints de colección;
- [ ] completar la reactivación de usuarios;
- [ ] resolver las decisiones marcadas como "a confirmar" en las reglas de
  negocio;
- [ ] definir almacenamiento de archivos, Docker, CI/CD y despliegue;
- [ ] implementar la aplicación móvil después de estabilizar la web.
