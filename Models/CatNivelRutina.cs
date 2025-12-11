using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitForceAPI.Models
{
    /// <summary>
    /// Entidad que representa el catálogo de niveles de rutina.
    /// Corresponde a la tabla CatNivelRutina en la base de datos.
    /// Contiene valores como: Básico, Intermedio, Avanzado.
    /// </summary>
    [Table("CatNivelRutina")]
    public class CatNivelRutina
    {
        /// <summary>
        /// Identificador único del nivel (clave primaria).
        /// </summary>
        [Key]
        public int IdNivel { get; set; }

        /// <summary>
        /// Nombre del nivel (ej: Básico, Intermedio, Avanzado).
        /// </summary>
        [Required(ErrorMessage = "El nombre del nivel es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre del nivel no puede exceder 50 caracteres")]
        public string NombreNivel { get; set; } = string.Empty;

        /// <summary>
        /// Colección de rutinas asociadas a este nivel.
        /// </summary>
        public virtual ICollection<FitRutina> Rutinas { get; set; } = new List<FitRutina>();
    }
}
