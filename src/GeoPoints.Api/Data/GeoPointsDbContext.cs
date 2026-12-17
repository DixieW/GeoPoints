using Microsoft.EntityFrameworkCore;
using GeoPoints.Api.Models;

namespace GeoPoints.Api.Data
{
    public class GeoPointsDbContext : DbContext
    {
        public GeoPointsDbContext(DbContextOptions<GeoPointsDbContext> options) : base(options)
        {
        }

        public DbSet<Location> Locations => Set<Location>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("locations", table => {
                    table.HasCheckConstraint("ck_locations_latitude", "\"Latitude\" BETWEEN -90 AND 90");
                    table.HasCheckConstraint("ck_locations_longitude", "\"Longitude\" BETWEEN -180 AND 180");
                });
                entity.Property(location => location.Name)
                    .HasMaxLength(50)
                    .IsRequired();
            });
        }
    }
}