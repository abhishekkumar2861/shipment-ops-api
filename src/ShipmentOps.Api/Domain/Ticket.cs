namespace ShipmentOps.Api.Domain;

public enum TicketStatus { Open = 1, InProgress = 2, Resolved = 3 }

public class Ticket
{
    public long Id { get; set; }

    public long ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TicketStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}