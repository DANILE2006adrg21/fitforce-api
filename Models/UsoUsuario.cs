using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitForceAPI.Models
{
    /// <summary>
    /// Entidad que representa un usuario registrado en el sistema FitForce.
    /// Corresponde a la tabla UsoUsuario en la base de datos.
    /// </summary>
    [Table("UsoUsuario")]
    public class UsoUsuario
    {
        /// <summary>
        /// Identificador único del usuario (clave primaria).
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nombre completo del usuario.
        /// </summary>
        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
        public string StrNombreCompleto { get; set; } = string.Empty;

        /// <summary>
        /// Correo electrónico del usuario (debe ser único).
        /// </summary>
        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(255, ErrorMessage = "El correo no puede exceder 255 caracteres")]
        public string StrCorreo { get; set; } = string.Empty;

        /// <summary>
        /// Nombre de usuario para login (debe ser único).
        /// </summary>
        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50, ErrorMessage = "El usuario no puede exceder 50 caracteres")]
        public string StrUsuario { get; set; } = string.Empty;

        /// <summary>
        /// Contraseña encriptada del usuario (nunca se almacena en texto plano).
        /// </summary>
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(255)]
        public string StrContrasena { get; set; } = string.Empty;

        /// <summary>
        /// Edad del usuario (opcional).
        /// </summary>
        public int? IntEdad { get; set; }

        /// <summary>
        /// Altura del usuario en centímetros (opcional).
        /// </summary>
        public int? IntAlturaCm { get; set; }

        /// <summary>
        /// Peso del usuario en kilogramos (opcional).
        /// </summary>
        [Column(TypeName = "decimal(10,2)")]
        public decimal? DecPesoKg { get; set; }

        /// <summary>
        /// Fecha y hora de registro del usuario en UTC.
        /// </summary>
        public DateTime DteFechaRegistro { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Colección de rutinas creadas por el usuario.
        /// </summary>
        public virtual ICollection<FitRutina> Rutinas { get; set; } = new List<FitRutina>();
    }
}