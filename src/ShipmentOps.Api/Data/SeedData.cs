using Microsoft.EntityFrameworkCore;
using ShipmentOps.Api.Domain;

namespace ShipmentOps.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(ShipmentOpsDbContext db)
    {
        if (await db.Locations.AnyAsync()) return;   // already seeded: do nothing

        var countries = new (string Name, string Code, (string City, string PortCode)[] Cities)[]
        {
            ("India", "IN", new[] { ("Mumbai", "PORT-MUM"), ("Chennai", "PORT-MAA") }),
            ("Netherlands", "NL", new[] { ("Rotterdam", "PORT-RTM") }),
            ("Singapore", "SG", new[] { ("Singapore", "PORT-SIN") }),
            ("Germany", "DE", new[] { ("Hamburg", "PORT-HAM") }),
            ("United States", "US", new[] { ("Los Angeles", "PORT-LAX"), ("New York", "PORT-NYC") }),
        };

        var ports = new List<Location>();
        foreach (var (name, code, cities) in countries)
        {
            var country = new Location { Type = LocationType.Country, Name = name, Code = code };
            db.Locations.Add(country);
            foreach (var (city, portCode) in cities)
            {
                var cityLoc = new Location
                {
                    Type = LocationType.City,
                    Name = city,
                    Code = portCode.Replace("PORT-", "CITY-"),
                    Parent = country
                };
                var port = new Location
                {
                    Type = LocationType.Port,
                    Name = $"{city} Port",
                    Code = portCode,
                    Parent = cityLoc
                };
                db.Locations.AddRange(cityLoc, port);
                ports.Add(port);
            }
        }

        var rnd = new Random(42);
        var statuses = Enum.GetValues<ShipmentStatus>();
        var now = DateTimeOffset.UtcNow;

        for (var i = 1; i <= 300; i++)
        {
            var origin = ports[rnd.Next(ports.Count)];
            Location dest;
            do { dest = ports[rnd.Next(ports.Count)]; } while (dest == origin);

            var created = now.AddDays(-rnd.Next(1, 60));
            var departed = created.AddDays(rnd.Next(1, 4));
            var eta = departed.AddDays(rnd.Next(5, 25));
            var status = statuses[rnd.Next(statuses.Length)];

            var shipment = new Shipment
            {
                Reference = $"SHP-{i:D6}",
                Status = status,
                Origin = origin,
                Destination = dest,
                DepartedAt = status == ShipmentStatus.Booked ? null : departed,
                Eta = eta,
                CreatedAt = created,
            };

            if (status != ShipmentStatus.Booked && status != ShipmentStatus.Cancelled)
                shipment.TrackingEvents.Add(NewEvent(TrackingEventType.Departed, origin, departed));
            if (status is ShipmentStatus.Arrived or ShipmentStatus.Delivered)
                shipment.TrackingEvents.Add(NewEvent(TrackingEventType.Arrived, dest, eta));
            if (status == ShipmentStatus.Delivered)
                shipment.TrackingEvents.Add(NewEvent(TrackingEventType.Delivered, dest, eta.AddDays(1)));

            db.Shipments.Add(shipment);
        }

        await db.SaveChangesAsync();
    }

    private static TrackingEvent NewEvent(TrackingEventType type, Location location, DateTimeOffset at) => new()
    {
        EventType = type,
        Location = location,
        OccurredAt = at,
        MessageId = Guid.NewGuid().ToString("N"),
    };
}