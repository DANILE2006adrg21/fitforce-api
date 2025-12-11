using System.ComponentModel.DataAnnotations;

namespace FitForceAPI.DTOs
{
    /// <summary>
    /// DTO para la solicitud de registro de un nuevo usuario.
    /// Contiene todos los campos necesarios para crear una cuenta.
    /// </summary>
    public class RegisterRequestDto
    {
        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido")]
        [StringLength(255, ErrorMessage = "El correo no puede exceder 255 caracteres")]
        public string Correo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre de usuario para login.
        /// </summary>
        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50, ErrorMessage = "El usuario no puede exceder 50 caracteres")]
        public string Usuario { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña del usuario (mínimo 6 caracteres).
        /// </summary>
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [StringLength(255)]
        public string Contrasena { get; set; } = string.Empty;

        /// <summary>
        /// Confirmación de la contraseña (debe coincidir con Contrasena).
        /// </summary>
        [Required(ErrorMessage = "La confirmación de contraseña es obligatoria")]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmarContrasena { get; set; } = string.Empty;

        /// <summary>
        /// Edad del usuario (opcional).
        /// </summary>
        [Range(1, 150, ErrorMessage = "La edad debe estar entre 1 y 150 años")]
        public int? Edad { get; set; }

        /// <summary>
        /// Altura del usuario en centímetros (opcional).
        /// </summary>
        [Range(30, 300, ErrorMessage = "La altura debe estar entre 30 y 300 cm")]
        public int? AlturaCm { get; set; }

        /// <summary>
        /// Peso del usuario en kilogramos (opcional).
        /// </summary>
        [Range(1, 500, ErrorMessage = "El peso debe estar entre 1 y 500 kg")]
        public decimal? PesoKg { get; set; }
    }

    /// <summary>
    /// DTO para la solicitud de inicio de sesión.
    /// </summary>
    public class LoginRequestDto
    {
        /// <summary>
        /// Usuario o correo electrónico para iniciar sesión.
        /// </summary>
        [Required(ErrorMessage = "El usuario o correo es obligatorio")]
        public string UsuarioOCorreo { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña del usuario.
        /// </summary>
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Contrasena { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO de respuesta para operaciones de autenticación exitosas.
    /// Devuelve información básica del usuario sin datos sensibles.
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>
        /// Indica si la operación fue exitosa.
        /// </summary>
        public bool Exito { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado.
        /// </summary>
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>
        /// ID del usuario (solo si la operación fue exitosa).
        /// </summary>
        public int? IdUsuario { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public string? NombreCompleto { get; set; }

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string? Correo { get; set; }

        /// <summary>
        /// Nombre de usuario.
        /// </summary>
        public string? Usuario { get; set; }

        /// <summary>
        /// Token de autenticación (JWT o placeholder para proyecto escolar).
        /// </summary>
        public string? Token { get; set; }
    }

    /// <summary>
    /// DTO para respuestas de error con lista de errores.
    /// </summary>
    public class ErrorResponseDto
    {
        /// <summary>
        /// Indica si la operación fue exitosa (siempre false para errores).
        /// </summary>
        public bool Exito { get; set; } = false;

        /// <summary>
        /// Mensaje general del error.
        /// </summary>
        public string Mensaje { get; set; } = "Error de validación";

        /// <summary>
        /// Lista de errores específicos.
        /// </summary>
        public List<string> Errores { get; set; } = new List<string>();
    }

    /// <summary>
    /// DTO para mostrar información de usuario sin datos sensibles.
    /// Usado en los endpoints GET para listar usuarios.
    /// </summary>
    public class UsuarioResponseDto
    {
        /// <summary>
        /// ID del usuario.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        public string NombreCompleto { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico del usuario.
        /// </summary>
        public string Correo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre de usuario para login.
        /// </summary>
        public string Usuario { get; set; } = string.Empty;

        /// <summary>
        /// Edad del usuario (opcional).
        /// </summary>
        public int? Edad { get; set; }

        /// <summary>
        /// Altura del usuario en centímetros (opcional).
        /// </summary>
        public int? AlturaCm { get; set; }

        /// <summary>
        /// Peso del usuario en kilogramos (opcional).
        /// </summary>
        public decimal? PesoKg { get; set; }

        /// <summary>
        /// Fecha y hora de registro del usuario.
        /// </summary>
        public DateTime FechaRegistro { get; set; }

        /// <summary>
        /// Cantidad de rutinas creadas por el usuario.
        /// </summary>
        public int CantidadRutinas { get; set; }
    }
}
