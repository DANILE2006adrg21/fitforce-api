using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitForceAPI.Data;
using FitForceAPI.Models;
using FitForceAPI.DTOs;

namespace FitForceAPI.Controllers
{
    /// <summary>
    /// Controlador para operaciones de autenticación: registro y login.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly FitForceDbContext _context;

        /// <summary>
        /// Constructor del controlador de autenticación.
        /// </summary>
        /// <param name="context">Contexto de base de datos inyectado.</param>
        public AuthController(FitForceDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Registra un nuevo usuario en el sistema.
        /// Valida que el correo y usuario no existan previamente.
        /// La contraseña se almacena encriptada con BCrypt.
        /// </summary>
        /// <param name="request">Datos de registro del usuario.</param>
        /// <returns>Respuesta con datos básicos del usuario creado.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            // Lista para acumular errores de validación
            var errores = new List<string>();

            // Validación del modelo (atributos de validación)
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    errores.Add(error.ErrorMessage);
                }
                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Error de validación",
                    Errores = errores
                });
            }

            // Validar que las contraseñas coincidan (doble verificación)
            if (request.Contrasena != request.ConfirmarContrasena)
            {
                errores.Add("Las contraseñas no coinciden");
            }

            // Verificar si el correo ya existe en la base de datos
            var correoExiste = await _context.UsoUsuarios
                .AnyAsync(u => u.StrCorreo.ToLower() == request.Correo.ToLower());
            if (correoExiste)
            {
                errores.Add("El correo electrónico ya está registrado");
            }

            // Verificar si el usuario ya existe en la base de datos
            var usuarioExiste = await _context.UsoUsuarios
                .AnyAsync(u => u.StrUsuario.ToLower() == request.Usuario.ToLower());
            if (usuarioExiste)
            {
                errores.Add("El nombre de usuario ya está en uso");
            }

            // Si hay errores, devolver BadRequest con la lista de errores
            if (errores.Any())
            {
                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Error de validación",
                    Errores = errores
                });
            }

            // Crear el nuevo usuario con la contraseña encriptada
            var nuevoUsuario = new UsoUsuario
            {
                StrNombreCompleto = request.NombreCompleto.Trim(),
                StrCorreo = request.Correo.Trim().ToLower(),
                StrUsuario = request.Usuario.Trim(),
                StrContrasena = BCrypt.Net.BCrypt.HashPassword(request.Contrasena),
                IntEdad = request.Edad,
                IntAlturaCm = request.AlturaCm,
                DecPesoKg = request.PesoKg,
                DteFechaRegistro = DateTime.UtcNow
            };

            // Guardar en la base de datos
            _context.UsoUsuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            // Generar token placeholder (para proyecto escolar)
            var token = GenerarTokenSimple(nuevoUsuario.Id, nuevoUsuario.StrUsuario);

            // Devolver respuesta exitosa con código 201 Created
            return CreatedAtAction(nameof(Register), new AuthResponseDto
            {
                Exito = true,
                Mensaje = "Usuario registrado exitosamente",
                IdUsuario = nuevoUsuario.Id,
                NombreCompleto = nuevoUsuario.StrNombreCompleto,
                Correo = nuevoUsuario.StrCorreo,
                Usuario = nuevoUsuario.StrUsuario,
                Token = token
            });
        }

        /// <summary>
        /// Inicia sesión de un usuario existente.
        /// Permite login con usuario o correo electrónico.
        /// Valida la contraseña contra el hash almacenado.
        /// </summary>
        /// <param name="request">Datos de login (usuario/correo y contraseña).</param>
        /// <returns>Respuesta con datos del usuario y token.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            // Validación del modelo
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Error de validación",
                    Errores = errores
                });
            }

            // Buscar usuario por correo O por nombre de usuario
            var inputLower = request.UsuarioOCorreo.Trim().ToLower();
            var usuario = await _context.UsoUsuarios
                .FirstOrDefaultAsync(u => 
                    u.StrCorreo.ToLower() == inputLower || 
                    u.StrUsuario.ToLower() == inputLower);

            // Verificar si el usuario existe
            if (usuario == null)
            {
                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Credenciales inválidas",
                    Errores = new List<string> { "El usuario o correo no existe" }
                });
            }

            // Verificar la contraseña contra el hash almacenado
            bool contrasenaValida = BCrypt.Net.BCrypt.Verify(request.Contrasena, usuario.StrContrasena);
            if (!contrasenaValida)
            {
                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Credenciales inválidas",
                    Errores = new List<string> { "La contraseña es incorrecta" }
                });
            }

            // Generar token placeholder (para proyecto escolar)
            var token = GenerarTokenSimple(usuario.Id, usuario.StrUsuario);

            // Devolver respuesta exitosa
            return Ok(new AuthResponseDto
            {
                Exito = true,
                Mensaje = "Inicio de sesión exitoso",
                IdUsuario = usuario.Id,
                NombreCompleto = usuario.StrNombreCompleto,
                Correo = usuario.StrCorreo,
                Usuario = usuario.StrUsuario,
                Token = token
            });
        }

        /// <summary>
        /// Genera un token simple para el proyecto escolar.
        /// En producción se debería usar JWT completo.
        /// </summary>
        /// <param name="userId">ID del usuario.</param>
        /// <param name="username">Nombre de usuario.</param>
        /// <returns>Token en formato Base64.</returns>
        private string GenerarTokenSimple(int userId, string username)
        {
            // Token simple: Base64 de "userId:username:timestamp"
            // NOTA: Para un proyecto real, usar JWT con firma y expiración
            var payload = $"{userId}:{username}:{DateTime.UtcNow.Ticks}";
            var bytes = System.Text.Encoding.UTF8.GetBytes(payload);
            return Convert.ToBase64String(bytes);
        }

        // =========================================================================
        // MÉTODOS GET PARA CONSULTAR USUARIOS
        // =========================================================================

        /// <summary>
        /// Obtiene la lista de todos los usuarios registrados.
        /// Por seguridad, NO se devuelve la contraseña.
        /// </summary>
        /// <returns>Lista de usuarios sin datos sensibles.</returns>
        [HttpGet("usuarios")]
        public async Task<ActionResult<IEnumerable<UsuarioResponseDto>>> GetUsuarios()
        {
            var usuarios = await _context.UsoUsuarios
                .Include(u => u.Rutinas)
                .OrderByDescending(u => u.DteFechaRegistro)
                .Select(u => new UsuarioResponseDto
                {
                    Id = u.Id,
                    NombreCompleto = u.StrNombreCompleto,
                    Correo = u.StrCorreo,
                    Usuario = u.StrUsuario,
                    Edad = u.IntEdad,
                    AlturaCm = u.IntAlturaCm,
                    PesoKg = u.DecPesoKg,
                    FechaRegistro = u.DteFechaRegistro,
                    CantidadRutinas = u.Rutinas.Count
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        /// <summary>
        /// Obtiene un usuario específico por su ID.
        /// Por seguridad, NO se devuelve la contraseña.
        /// </summary>
        /// <param name="id">ID del usuario a buscar.</param>
        /// <returns>Datos del usuario encontrado.</returns>
        [HttpGet("usuarios/{id}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetUsuarioPorId(int id)
        {
            var usuario = await _context.UsoUsuarios
                .Include(u => u.Rutinas)
                .Where(u => u.Id == id)
                .Select(u => new UsuarioResponseDto
                {
                    Id = u.Id,
                    NombreCompleto = u.StrNombreCompleto,
                    Correo = u.StrCorreo,
                    Usuario = u.StrUsuario,
                    Edad = u.IntEdad,
                    AlturaCm = u.IntAlturaCm,
                    PesoKg = u.DecPesoKg,
                    FechaRegistro = u.DteFechaRegistro,
                    CantidadRutinas = u.Rutinas.Count
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró el usuario con ID {id}" 
                });
            }

            return Ok(usuario);
        }

        /// <summary>
        /// Busca un usuario por su nombre de usuario.
        /// Por seguridad, NO se devuelve la contraseña.
        /// </summary>
        /// <param name="username">Nombre de usuario a buscar.</param>
        /// <returns>Datos del usuario encontrado.</returns>
        [HttpGet("usuarios/buscar/{username}")]
        public async Task<ActionResult<UsuarioResponseDto>> GetUsuarioPorUsername(string username)
        {
            var usuario = await _context.UsoUsuarios
                .Include(u => u.Rutinas)
                .Where(u => u.StrUsuario.ToLower() == username.ToLower())
                .Select(u => new UsuarioResponseDto
                {
                    Id = u.Id,
                    NombreCompleto = u.StrNombreCompleto,
                    Correo = u.StrCorreo,
                    Usuario = u.StrUsuario,
                    Edad = u.IntEdad,
                    AlturaCm = u.IntAlturaCm,
                    PesoKg = u.DecPesoKg,
                    FechaRegistro = u.DteFechaRegistro,
                    CantidadRutinas = u.Rutinas.Count
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró el usuario '{username}'" 
                });
            }

            return Ok(usuario);
        }
    }
}

