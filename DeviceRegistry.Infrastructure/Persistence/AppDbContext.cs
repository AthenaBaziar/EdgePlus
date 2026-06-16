using DeviceRegistry.Domain.Aggregates;
using EdgePulse.SharedKernel.Primitives;
using Microsoft.EntityFrameworkCore;

namespace DeviceRegistry.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Device> Devices { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Ignore<DomainEvent>();
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}