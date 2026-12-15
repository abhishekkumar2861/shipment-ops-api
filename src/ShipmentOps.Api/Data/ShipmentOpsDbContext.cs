using Microsoft.EntityFrameworkCore;
using ShipmentOps.Api.Domain;

namespace ShipmentOps.Api.Data;

public class ShipmentOpsDbContext(DbContextOptions<ShipmentOpsDbContext> options) : DbContext(options)
{
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<TrackingEvent> TrackingEvents => Set<TrackingEvent>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Location>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Code).HasMaxLength(20);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasOne(x => x.Parent).WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Shipment>(e =>
        {
            e.Property(x => x.Reference).HasMaxLength(32);
            e.HasIndex(x => x.Reference).IsUnique();
            e.HasOne(x => x.Origin).WithMany()
                .HasForeignKey(x => x.OriginLocationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Destination).WithMany()
                .HasForeignKey(x => x.DestinationLocationId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.DestinationLocationId, x.Eta });
        });

        b.Entity<TrackingEvent>(e =>
        {
            e.Property(x => x.MessageId).HasMaxLength(100);
            e.HasIndex(x => x.MessageId).IsUnique();
            e.HasIndex(x => new { x.ShipmentId, x.OccurredAt });
            e.HasOne(x => x.Shipment).WithMany(x => x.TrackingEvents)
                .HasForeignKey(x => x.ShipmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Location).WithMany()
                .HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Ticket>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200);
            e.HasIndex(x => x.ShipmentId);
            e.HasOne(x => x.Shipment).WithMany(x => x.Tickets)
                .HasForeignKey(x => x.ShipmentId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}