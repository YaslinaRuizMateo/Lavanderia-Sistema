namespace Lavanderia.Data;

using Lavanderia.Modules.Lavanderia.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
 {
    public DbSet<OrdenLavanderia> OrdenesLavanderia => Set<OrdenLavanderia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
    }
}