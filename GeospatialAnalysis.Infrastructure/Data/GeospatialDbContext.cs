using GeospatialAnalysis.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeospatialAnalysis.Infrastructure.Data;

public class GeospatialDbContext : DbContext
{
    public GeospatialDbContext(DbContextOptions<GeospatialDbContext> options) : base(options) { }

    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Region> Regions => Set<Region>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("postgis");

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Geometry).HasColumnType("geometry(Point, 4326)");
            entity.HasIndex(e => e.Geometry).HasMethod("GIST");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Boundary).HasColumnType("geometry(Geometry, 4326)");
            entity.HasIndex(e => e.Boundary).HasMethod("GIST");
        });
    }
}
