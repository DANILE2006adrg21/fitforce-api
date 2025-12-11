using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitForceAPI.Data;
using FitForceAPI.Models;
using FitForceAPI.DTOs;

namespace FitForceAPI.Controllers
{
    /// <summary>
    /// Controlador para operaciones CRUD de rutinas de ejercicio.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class RutinasController : ControllerBase
    {
        private readonly FitForceDbContext _context;

        /// <summary>
        /// Constructor del controlador de rutinas.
        /// </summary>
        /// <param name="context">Contexto de base de datos inyectado.</param>
        public RutinasController(FitForceDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todas las rutinas de un usuario específico.
        /// </summary>
        /// <param name="idUsoUsuario">ID del usuario propietario de las rutinas.</param>
        /// <returns>Lista de rutinas del usuario.</returns>
        [HttpGet("usuario/{idUsoUsuario}")]
        public async Task<ActionResult<IEnumerable<RutinaResponseDto>>> GetRutinasPorUsuario(int idUsoUsuario)
        {
            // Verificar si el usuario existe
            var usuarioExiste = await _context.UsoUsuarios.AnyAsync(u => u.Id == idUsoUsuario);
            if (!usuarioExiste)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró el usuario con ID {idUsoUsuario}" 
                });
            }

            // Obtener las rutinas del usuario con navegación incluida
            var rutinas = await _context.FitRutinas
                .Include(r => r.UsoUsuario)
                .Include(r => r.NivelRutina)
                .Where(r => r.idUsoUsuario == idUsoUsuario)
                .Select(r => new RutinaResponseDto
                {
                    Id = r.Id,
                    StrTitulo = r.StrTitulo,
                    StrDescripcion = r.StrDescripcion,
                    StrNivel = r.StrNivel,
                    IntDuracionMin = r.IntDuracionMin,
                    IdUsoUsuario = r.idUsoUsuario,
                    NombreUsuario = r.UsoUsuario != null ? r.UsoUsuario.StrNombreCompleto : null,
                    IdNivelRutina = r.IdNivelRutina,
                    NombreNivelRutina = r.NivelRutina != null ? r.NivelRutina.NombreNivel : null
                })
                .ToListAsync();

            return Ok(rutinas);
        }

        /// <summary>
        /// Obtiene una rutina específica por su ID.
        /// </summary>
        /// <param name="id">ID de la rutina a buscar.</param>
        /// <returns>Datos de la rutina encontrada.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<RutinaResponseDto>> GetRutina(int id)
        {
            // Buscar la rutina con navegación incluida
            var rutina = await _context.FitRutinas
                .Include(r => r.UsoUsuario)
                .Include(r => r.NivelRutina)
                .Where(r => r.Id == id)
                .Select(r => new RutinaResponseDto
                {
                    Id = r.Id,
                    StrTitulo = r.StrTitulo,
                    StrDescripcion = r.StrDescripcion,
                    StrNivel = r.StrNivel,
                    IntDuracionMin = r.IntDuracionMin,
                    IdUsoUsuario = r.idUsoUsuario,
                    NombreUsuario = r.UsoUsuario != null ? r.UsoUsuario.StrNombreCompleto : null,
                    IdNivelRutina = r.IdNivelRutina,
                    NombreNivelRutina = r.NivelRutina != null ? r.NivelRutina.NombreNivel : null
                })
                .FirstOrDefaultAsync();

            if (rutina == null)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró la rutina con ID {id}" 
                });
            }

            return Ok(rutina);
        }

        /// <summary>
        /// Crea una nueva rutina de ejercicio.
        /// </summary>
        /// <param name="dto">Datos de la rutina a crear.</param>
        /// <returns>Rutina creada con código 201.</returns>
        [HttpPost]
        public async Task<ActionResult<RutinaOperationResponseDto>> PostRutina([FromBody] CreateRutinaDto dto)
        {
            var errores = new List<string>();

            // Validación del modelo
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

            // Verificar que el usuario exista
            var usuarioExiste = await _context.UsoUsuarios.AnyAsync(u => u.Id == dto.IdUsoUsuario);
            if (!usuarioExiste)
            {
                return BadRequest(new ErrorResponseDto
                {
                    Mensaje = "Error de validación",
                    Errores = new List<string> { $"El usuario con ID {dto.IdUsoUsuario} no existe" }
                });
            }

            // Verificar que el nivel de rutina exista (si se proporciona)
            if (dto.IdNivelRutina.HasValue)
            {
                var nivelExiste = await _context.CatNivelesRutina.AnyAsync(n => n.IdNivel == dto.IdNivelRutina.Value);
                if (!nivelExiste)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Mensaje = "Error de validación",
                        Errores = new List<string> { $"El nivel de rutina con ID {dto.IdNivelRutina} no existe" }
                    });
                }
            }

            // Crear la nueva rutina
            var rutina = new FitRutina
            {
                StrTitulo = dto.StrTitulo.Trim(),
                StrDescripcion = dto.StrDescripcion?.Trim(),
                StrNivel = dto.StrNivel?.Trim(),
                IntDuracionMin = dto.IntDuracionMin,
                idUsoUsuario = dto.IdUsoUsuario,
                IdNivelRutina = dto.IdNivelRutina
            };

            // Guardar en la base de datos
            _context.FitRutinas.Add(rutina);
            await _context.SaveChangesAsync();

            // Cargar las navegaciones para la respuesta
            await _context.Entry(rutina).Reference(r => r.UsoUsuario).LoadAsync();
            if (rutina.IdNivelRutina.HasValue)
            {
                await _context.Entry(rutina).Reference(r => r.NivelRutina).LoadAsync();
            }

            var response = new RutinaOperationResponseDto
            {
                Exito = true,
                Mensaje = "Rutina creada exitosamente",
                Rutina = new RutinaResponseDto
                {
                    Id = rutina.Id,
                    StrTitulo = rutina.StrTitulo,
                    StrDescripcion = rutina.StrDescripcion,
                    StrNivel = rutina.StrNivel,
                    IntDuracionMin = rutina.IntDuracionMin,
                    IdUsoUsuario = rutina.idUsoUsuario,
                    NombreUsuario = rutina.UsoUsuario?.StrNombreCompleto,
                    IdNivelRutina = rutina.IdNivelRutina,
                    NombreNivelRutina = rutina.NivelRutina?.NombreNivel
                }
            };

            return CreatedAtAction(nameof(GetRutina), new { id = rutina.Id }, response);
        }

        /// <summary>
        /// Actualiza una rutina existente.
        /// </summary>
        /// <param name="id">ID de la rutina a actualizar.</param>
        /// <param name="dto">Nuevos datos de la rutina.</param>
        /// <returns>Resultado de la operación.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRutina(int id, [FromBody] UpdateRutinaDto dto)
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

            // Buscar la rutina existente
            var rutina = await _context.FitRutinas.FindAsync(id);
            if (rutina == null)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró la rutina con ID {id}" 
                });
            }

            // Verificar que el nivel de rutina exista (si se proporciona)
            if (dto.IdNivelRutina.HasValue)
            {
                var nivelExiste = await _context.CatNivelesRutina.AnyAsync(n => n.IdNivel == dto.IdNivelRutina.Value);
                if (!nivelExiste)
                {
                    return BadRequest(new ErrorResponseDto
                    {
                        Mensaje = "Error de validación",
                        Errores = new List<string> { $"El nivel de rutina con ID {dto.IdNivelRutina} no existe" }
                    });
                }
            }

            // Actualizar los campos
            rutina.StrTitulo = dto.StrTitulo.Trim();
            rutina.StrDescripcion = dto.StrDescripcion?.Trim();
            rutina.StrNivel = dto.StrNivel?.Trim();
            rutina.IntDuracionMin = dto.IntDuracionMin;
            rutina.IdNivelRutina = dto.IdNivelRutina;

            // Guardar cambios
            _context.Entry(rutina).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            // Cargar las navegaciones para la respuesta
            await _context.Entry(rutina).Reference(r => r.UsoUsuario).LoadAsync();
            if (rutina.IdNivelRutina.HasValue)
            {
                await _context.Entry(rutina).Reference(r => r.NivelRutina).LoadAsync();
            }

            return Ok(new RutinaOperationResponseDto
            {
                Exito = true,
                Mensaje = "Rutina actualizada exitosamente",
                Rutina = new RutinaResponseDto
                {
                    Id = rutina.Id,
                    StrTitulo = rutina.StrTitulo,
                    StrDescripcion = rutina.StrDescripcion,
                    StrNivel = rutina.StrNivel,
                    IntDuracionMin = rutina.IntDuracionMin,
                    IdUsoUsuario = rutina.idUsoUsuario,
                    NombreUsuario = rutina.UsoUsuario?.StrNombreCompleto,
                    IdNivelRutina = rutina.IdNivelRutina,
                    NombreNivelRutina = rutina.NivelRutina?.NombreNivel
                }
            });
        }

        /// <summary>
        /// Elimina una rutina existente.
        /// </summary>
        /// <param name="id">ID de la rutina a eliminar.</param>
        /// <returns>Resultado de la operación.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRutina(int id)
        {
            // Buscar la rutina
            var rutina = await _context.FitRutinas.FindAsync(id);
            if (rutina == null)
            {
                return NotFound(new { 
                    exito = false, 
                    mensaje = $"No se encontró la rutina con ID {id}" 
                });
            }

            // Eliminar de la base de datos
            _context.FitRutinas.Remove(rutina);
            await _context.SaveChangesAsync();

            return Ok(new { 
                exito = true, 
                mensaje = "Rutina eliminada exitosamente" 
            });
        }
    }
}
