using Microsoft.EntityFrameworkCore;

namespace PustokApp.Data;

public class PustokDbContext : DbContext
{
    public PustokDbContext(DbContextOptions<PustokDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PustokDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
