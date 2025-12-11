namespace FitForceAPI.DTOs
{
    /// <summary>
    /// DTO de respuesta para un nivel del catálogo.
    /// </summary>
    public class NivelRutinaDto
    {
        /// <summary>
        /// ID del nivel.
        /// </summary>
        public int IdNivel { get; set; }

        /// <summary>
        /// Nombre del nivel (ej: Básico, Intermedio, Avanzado).
        /// </summary>
        public string NombreNivel { get; set; } = string.Empty;
    }
}
