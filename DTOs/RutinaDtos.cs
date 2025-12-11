using System.ComponentModel.DataAnnotations;

namespace FitForceAPI.DTOs
{
    /// <summary>
    /// DTO para crear una nueva rutina.
    /// </summary>
    public class CreateRutinaDto
    {
        /// <summary>
        /// Título de la rutina (obligatorio).
        /// </summary>
        [Required(ErrorMessage = "El título de la rutina es obligatorio")]
        [StringLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string StrTitulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la rutina (opcional).
        /// </summary>
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? StrDescripcion { get; set; }

        /// <summary>
        /// Nivel de la rutina como texto (opcional).
        /// </summary>
        [StringLength(50)]
        public string? StrNivel { get; set; }

        /// <summary>
        /// Duración de la rutina en minutos (opcional).
        /// </summary>
        [Range(1, 600, ErrorMessage = "La duración debe estar entre 1 y 600 minutos")]
        public int? IntDuracionMin { get; set; }

        /// <summary>
        /// ID del usuario propietario (obligatorio).
        /// </summary>
        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        public int IdUsoUsuario { get; set; }

        /// <summary>
        /// ID del nivel de rutina del catálogo (opcional).
        /// </summary>
        public int? IdNivelRutina { get; set; }
    }

    /// <summary>
    /// DTO para actualizar una rutina existente.
    /// </summary>
    public class UpdateRutinaDto
    {
        /// <summary>
        /// Título de la rutina (obligatorio).
        /// </summary>
        [Required(ErrorMessage = "El título de la rutina es obligatorio")]
        [StringLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string StrTitulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la rutina (opcional).
        /// </summary>
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? StrDescripcion { get; set; }

        /// <summary>
        /// Nivel de la rutina como texto (opcional).
        /// </summary>
        [StringLength(50)]
        public string? StrNivel { get; set; }

        /// <summary>
        /// Duración de la rutina en minutos (opcional).
        /// </summary>
        [Range(1, 600, ErrorMessage = "La duración debe estar entre 1 y 600 minutos")]
        public int? IntDuracionMin { get; set; }

        /// <summary>
        /// ID del nivel de rutina del catálogo (opcional).
        /// </summary>
        public int? IdNivelRutina { get; set; }
    }

    /// <summary>
    /// DTO de respuesta para una rutina.
    /// </summary>
    public class RutinaResponseDto
    {
        /// <summary>
        /// ID de la rutina.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Título de la rutina.
        /// </summary>
        public string StrTitulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción de la rutina.
        /// </summary>
        public string? StrDescripcion { get; set; }

        /// <summary>
        /// Nivel de la rutina como texto.
        /// </summary>
        public string? StrNivel { get; set; }

        /// <summary>
        /// Duración en minutos.
        /// </summary>
        public int? IntDuracionMin { get; set; }

        /// <summary>
        /// ID del usuario propietario.
        /// </summary>
        public int IdUsoUsuario { get; set; }

        /// <summary>
        /// Nombre del usuario propietario.
        /// </summary>
        public string? NombreUsuario { get; set; }

        /// <summary>
        /// ID del nivel del catálogo.
        /// </summary>
        public int? IdNivelRutina { get; set; }

        /// <summary>
        /// Nombre del nivel del catálogo.
        /// </summary>
        public string? NombreNivelRutina { get; set; }
    }

    /// <summary>
    /// DTO de respuesta para operaciones de rutina.
    /// </summary>
    public class RutinaOperationResponseDto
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
        /// Datos de la rutina (si aplica).
        /// </summary>
        public RutinaResponseDto? Rutina { get; set; }
    }
}
