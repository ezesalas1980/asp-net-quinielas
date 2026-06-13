using Microsoft.EntityFrameworkCore;
using QuinielaApp.Models;

namespace QuinielaApp.Data
{
    /// <summary>
    /// Contexto de Entity Framework Core para la aplicación de quinielas
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Quiniela> Quinielas { get; set; }
        public DbSet<Partido> Partidos { get; set; }
        public DbSet<Pronostico> Pronosticos { get; set; }
        public DbSet<QuinielaUsuario> QuinielaUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Usuario
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.Pronosticos)
                .WithOne(p => p.Usuario)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasMany(u => u.QuinielasParticipantes)
                .WithOne(qu => qu.Usuario)
                .HasForeignKey(qu => qu.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Quiniela
            modelBuilder.Entity<Quiniela>()
                .HasKey(q => q.Id);

            modelBuilder.Entity<Quiniela>()
                .Property(q => q.Nombre)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Quiniela>()
                .HasMany(q => q.Partidos)
                .WithOne(p => p.Quiniela)
                .HasForeignKey(p => p.QuinielaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Quiniela>()
                .HasMany(q => q.UsuariosParticipantes)
                .WithOne(qu => qu.Quiniela)
                .HasForeignKey(qu => qu.QuinielaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Partido
            modelBuilder.Entity<Partido>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Partido>()
                .Property(p => p.EquipoLocal)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Partido>()
                .Property(p => p.EquipoVisitante)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Partido>()
                .HasMany(p => p.Pronosticos)
                .WithOne(pr => pr.Partido)
                .HasForeignKey(pr => pr.PartidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Pronostico
            modelBuilder.Entity<Pronostico>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Pronostico>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Pronosticos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pronostico>()
                .HasOne(p => p.Partido)
                .WithMany(pa => pa.Pronosticos)
                .HasForeignKey(p => p.PartidoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices para Pronostico
            modelBuilder.Entity<Pronostico>()
                .HasIndex(p => new { p.UsuarioId, p.PartidoId })
                .IsUnique()
                .HasDatabaseName("IX_Pronostico_UsuarioId_PartidoId");

            // Configuración de QuinielaUsuario
            modelBuilder.Entity<QuinielaUsuario>()
                .HasKey(qu => qu.Id);

            modelBuilder.Entity<QuinielaUsuario>()
                .HasOne(qu => qu.Quiniela)
                .WithMany(q => q.UsuariosParticipantes)
                .HasForeignKey(qu => qu.QuinielaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<QuinielaUsuario>()
                .HasOne(qu => qu.Usuario)
                .WithMany(u => u.QuinielasParticipantes)
                .HasForeignKey(qu => qu.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices para QuinielaUsuario
            modelBuilder.Entity<QuinielaUsuario>()
                .HasIndex(qu => new { qu.QuinielaId, qu.UsuarioId })
                .IsUnique()
                .HasDatabaseName("IX_QuinielaUsuario_QuinielaId_UsuarioId");

            modelBuilder.Entity<QuinielaUsuario>()
                .HasIndex(qu => qu.PuntosTotales)
                .HasDatabaseName("IX_QuinielaUsuario_PuntosTotales");
        }
    }
}
