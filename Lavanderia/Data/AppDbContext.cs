
namespace Lavanderia.Data;

using Lavanderia.Modules.Lavanderia.Entities;
using Lavanderia.Modules.Servicios.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
    public DbSet<OrdenLavanderia> OrdenesLavanderia => Set<OrdenLavanderia>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<OrdenServicio> OrdenServicios => Set<OrdenServicio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Servicio>()
            .Property(x => x.Uuid)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<OrdenLavanderia>()
            .Property(x => x.Uuid)
            .HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<OrdenServicio>()
            .HasKey((x) => new { x.OrdenLavanderiaId, x.ServicioId });

        modelBuilder.Entity<OrdenServicio>()
            .HasOne(x => x.OrdenLavanderia)
            .WithMany(x => x.OrdenServicios)
            .HasForeignKey(x => x.OrdenLavanderiaId);

        modelBuilder.Entity<OrdenServicio>()
            .HasOne(x => x.Servicio)
            .WithMany(x => x.OrdenServicios)
            .HasForeignKey(x => x.ServicioId);
    }
}
