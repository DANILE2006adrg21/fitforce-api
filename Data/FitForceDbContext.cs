using Microsoft.EntityFrameworkCore;
using FitForceAPI.Models;

namespace FitForceAPI.Data
{
    /// <summary>
    /// Contexto de base de datos para la aplicación FitForce.
    /// Configurado para trabajar con SQL Server y las tablas existentes:
    /// UsoUsuario, FitRutina, CatNivelRutina.
    /// </summary>
    public class FitForceDbContext : DbContext
    {
        /// <summary>
        /// Constructor que recibe las opciones de configuración del contexto.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext.</param>
        public FitForceDbContext(DbContextOptions<FitForceDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Tabla de usuarios registrados en el sistema.
        /// </summary>
        public DbSet<UsoUsuario> UsoUsuarios { get; set; }

        /// <summary>
        /// Tabla de rutinas de ejercicio.
        /// </summary>
        public DbSet<FitRutina> FitRutinas { get; set; }

        /// <summary>
        /// Tabla catálogo de niveles de rutina.
        /// </summary>
        public DbSet<CatNivelRutina> CatNivelesRutina { get; set; }

        /// <summary>
        /// Configuración del modelo de entidades y sus relaciones.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de entidades.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la tabla UsoUsuario
            modelBuilder.Entity<UsoUsuario>(entity =>
            {
                // Nombre de tabla exacto como en la BD
                entity.ToTable("UsoUsuario");

                // Clave primaria
                entity.HasKey(e => e.Id);

                // Campos únicos (restricciones ya existen en la BD)
                entity.HasIndex(e => e.StrCorreo).IsUnique();
                entity.HasIndex(e => e.StrUsuario).IsUnique();

                // Configuración del campo decimal para peso
                entity.Property(e => e.DecPesoKg)
                    .HasColumnType("decimal(10,2)");

                // Fecha de registro con valor por defecto
                entity.Property(e => e.DteFechaRegistro)
                    .HasDefaultValueSql("GETUTCDATE()");
            });

            // Configuración de la tabla CatNivelRutina
            modelBuilder.Entity<CatNivelRutina>(entity =>
            {
                // Nombre de tabla exacto como en la BD
                entity.ToTable("CatNivelRutina");

                // Clave primaria
                entity.HasKey(e => e.IdNivel);

                // Campo único
                entity.HasIndex(e => e.NombreNivel).IsUnique();
            });

            // Configuración de la tabla FitRutina
            modelBuilder.Entity<FitRutina>(entity =>
            {
                // Nombre de tabla exacto como en la BD
                entity.ToTable("FitRutina");

                // Clave primaria
                entity.HasKey(e => e.Id);

                // Relación con UsoUsuario (muchas rutinas -> un usuario)
                entity.HasOne(r => r.UsoUsuario)
                    .WithMany(u => u.Rutinas)
                    .HasForeignKey(r => r.idUsoUsuario)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con CatNivelRutina (muchas rutinas -> un nivel, opcional)
                entity.HasOne(r => r.NivelRutina)
                    .WithMany(n => n.Rutinas)
                    .HasForeignKey(r => r.IdNivelRutina)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
