namespace ShipmentOps.Api.Domain;

public enum LocationType { Country = 1, City = 2, Port = 3 }

public class Location
{
    public long Id { get; set; }
    public LocationType Type { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";

    public long? ParentId { get; set; }
    public Location? Parent { get; set; }
    public List<Location> Children { get; set; } = new();
}