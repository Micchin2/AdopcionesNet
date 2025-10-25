using AdopcionesLima.Domain;
using Microsoft.EntityFrameworkCore;

namespace AdopcionesLima.Persistemce
{
    public class AdopcionesDbContext : DbContext
    {

        public AdopcionesDbContext(DbContextOptions<AdopcionesDbContext> options) : base(options) { }
        
        public DbSet<Fundacion> Fundaciones { get; set; }
        public DbSet<Tipo> Tipos { get; set; }
        public DbSet<Imagen> Imagenes { get; set; }
        public DbSet<Animal> Animales { get; set; }
        public DbSet<UsuarioRol> UsuarioRoles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Animal>()
                .HasMany(m => m.Imagenes)
                .WithOne(a => a.Animal)
                .HasForeignKey(an => an.AnimalId);

            modelBuilder.Entity<Tipo>()
                .HasMany(a => a.Animales)
                .WithOne(t => t.Tipo)
                .HasForeignKey(t => t.TipoId);

            modelBuilder.Entity<Fundacion>()
                .HasMany(a => a.Animales)
                .WithOne(f => f.Fundacion)
                .HasForeignKey(f => f.FundacionId);

            modelBuilder.Entity<Fundacion>()
                .HasMany(u => u.Usuarios)
                .WithOne(f => f.Fundacion)
                .HasForeignKey(f => f.FundacionId);

            modelBuilder.Entity<Usuario>()
                .HasOne(r => r.UsuarioRol)
                .WithMany(u => u.Usuarios)
                .HasForeignKey(u => u.RolId);

        }

    }
}