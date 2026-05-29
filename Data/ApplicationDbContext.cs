using Microsoft.EntityFrameworkCore;
using TransportePublico.Models;

namespace TransportePublico.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bus> Buses => Set<Bus>();
        public DbSet<Conductor> Conductores => Set<Conductor>();
        public DbSet<Ruta> Rutas => Set<Ruta>();
        public DbSet<Falla> Fallas => Set<Falla>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Bus>().HasKey(b => b.IdBus);
            modelBuilder.Entity<Conductor>().HasKey(c => c.IdConductor);
            modelBuilder.Entity<Ruta>().HasKey(r => r.IdRuta);
            modelBuilder.Entity<Falla>().HasKey(f => f.IdFalla);

            modelBuilder.Entity<Ruta>()
                .Property(r => r.Paradas)
                .HasConversion(
                    v => string.Join(';', v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());

            modelBuilder.Entity<Ruta>()
                .Property(r => r.HorariosSalida)
                .HasConversion(
                    v => string.Join(';', v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList());
        }
    }
}
