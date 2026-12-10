using Microsoft.EntityFrameworkCore;

namespace DeliveryService.Api.Data;

public class DeliveryDbContext : DbContext
{
    public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options)
        : base(options)
    {
    }

    public DbSet<DeliveryRow> Deliveries => Set<DeliveryRow>();
    public DbSet<ParcelRow> Parcels => Set<ParcelRow>();
}