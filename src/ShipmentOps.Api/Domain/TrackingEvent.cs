namespace ShipmentOps.Api.Domain;

public enum TrackingEventType { Departed = 1, Arrived = 2, Delayed = 3, CustomsCleared = 4, Delivered = 5 }

public class TrackingEvent
{
    public long Id { get; set; }

    public long ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public long? LocationId { get; set; }
    public Location? Location { get; set; }

    public TrackingEventType EventType { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string MessageId { get; set; } = "";
}