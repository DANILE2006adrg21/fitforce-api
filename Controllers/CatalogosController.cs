using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitForceAPI.Data;
using FitForceAPI.DTOs;

namespace FitForceAPI.Controllers
{
    /// <summary>
    /// Controlador para acceder a los catálogos del sistema.
    /// Actualmente expone el catálogo de niveles de rutina.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogosController : ControllerBase
    {
        private readonly FitForceDbContext _context;

        /// <summary>
        /// Constructor del controlador de catálogos.
        /// </summary>
        /// <param name="context">Contexto de base de datos inyectado.</param>
        public CatalogosController(FitForceDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los niveles de rutina disponibles.
        /// Estos valores se usan para llenar combos de selección en la app móvil.
        /// </summary>
        /// <returns>Lista de niveles de rutina (Básico, Intermedio, Avanzado).</returns>
        [HttpGet("niveles-rutina")]
        public async Task<ActionResult<IEnumerable<NivelRutinaDto>>> GetNivelesRutina()
        {
            // Obtener todos los niveles del catálogo ordenados por ID
            var niveles = await _context.CatNivelesRutina
                .OrderBy(n => n.IdNivel)
                .Select(n => new NivelRutinaDto
                {
                    IdNivel = n.IdNivel,
                    NombreNivel = n.NombreNivel
                })
                .ToListAsync();

            return Ok(niveles);
        }
    }
}
