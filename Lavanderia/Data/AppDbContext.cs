namespace Lavanderia.Data;

using Lavanderia.Modules.Clientes.Entities;
using Lavanderia.Modules.Servicios.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
  public DbSet<Cliente> Clientes => Set<Cliente>();
  public DbSet<Servicio> Servicios => Set<Servicio>();

  protected override void OnModelCreating(ModelBuilder modelBuilder) {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Cliente>()
    .Property(x => x.Uuid)
    .HasDefaultValueSql("gen_random_uuid()");

    modelBuilder.Entity<Servicio>()
    .Property(x => x.Uuid)
    .HasDefaultValueSql("gen_random_uuid()");

    modelBuilder.Entity<Servicio>()
    .HasOne(x => x.Cliente)
    .WithMany(x => x.Servicios)
    .HasForeignKey(x => x.ClienteId);
  }
}