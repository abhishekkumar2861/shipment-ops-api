using System.Net.Sockets;

namespace ShipmentOps.Api.Domain;

public enum ShipmentStatus { Booked = 1, InTransit = 2, Arrived = 3, Delivered = 4, Cancelled = 5 }

public class Shipment
{
    public long Id { get; set; }
    public string Reference { get; set; } = "";
    public ShipmentStatus Status { get; set; }

    public long OriginLocationId { get; set; }
    public Location Origin { get; set; } = null!;
    public long DestinationLocationId { get; set; }
    public Location Destination { get; set; } = null!;

    public DateTimeOffset? DepartedAt { get; set; }
    public DateTimeOffset? Eta { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public List<TrackingEvent> TrackingEvents { get; set; } = new();
    public List<Ticket> Tickets { get; set; } = new();
}