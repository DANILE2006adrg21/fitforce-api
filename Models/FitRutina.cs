using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitForceAPI.Models
{
    /// <summary>
    /// Entidad que representa una rutina de ejercicio creada por un usuario.
    /// Corresponde a la tabla FitRutina en la base de datos.
    /// </summary>
    [Table("FitRutina")]
    public class FitRutina
    {
        /// <summary>
        /// Identificador único de la rutina (clave primaria).
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Título de la rutina.
        /// </summary>
        [Required(ErrorMessage = "El título de la rutina es obligatorio")]
        [StringLength(150, ErrorMessage = "El título no puede exceder 150 caracteres")]
        public string StrTitulo { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada de la rutina (opcional).
        /// </summary>
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string? StrDescripcion { get; set; }

        /// <summary>
        /// Nivel de dificultad de la rutina como texto (opcional, para compatibilidad).
        /// </summary>
        [StringLength(50)]
        public string? StrNivel { get; set; }

        /// <summary>
        /// Duración de la rutina en minutos (opcional).
        /// </summary>
        public int? IntDuracionMin { get; set; }

        /// <summary>
        /// ID del usuario propietario de la rutina (clave foránea).
        /// </summary>
        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        public int idUsoUsuario { get; set; }

        /// <summary>
        /// Navegación al usuario propietario.
        /// </summary>
        [ForeignKey("idUsoUsuario")]
        public virtual UsoUsuario? UsoUsuario { get; set; }

        /// <summary>
        /// ID del nivel de rutina del catálogo (clave foránea, opcional).
        /// </summary>
        public int? IdNivelRutina { get; set; }

        /// <summary>
        /// Navegación al nivel de rutina del catálogo.
        /// </summary>
        [ForeignKey("IdNivelRutina")]
        public virtual CatNivelRutina? NivelRutina { get; set; }
    }
}
