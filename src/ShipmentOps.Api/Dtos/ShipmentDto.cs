using ShipmentOps.Api.Domain;

namespace ShipmentOps.Api.Dtos;

public record ShipmentDto(
    long Id,
    string Reference,
    ShipmentStatus Status,
    string Origin,
    string Destination,
    DateTimeOffset? DepartedAt,
    DateTimeOffset? Eta);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);