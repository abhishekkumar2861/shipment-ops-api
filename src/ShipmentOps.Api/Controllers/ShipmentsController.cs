using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShipmentOps.Api.Data;
using ShipmentOps.Api.Domain;
using ShipmentOps.Api.Dtos;

namespace ShipmentOps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipmentsController(ShipmentOpsDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ShipmentDto>>> Search(
        [FromQuery] ShipmentStatus? status,
        [FromQuery] string? destination,
        [FromQuery] DateTimeOffset? etaFrom,
        [FromQuery] DateTimeOffset? etaTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Shipments.AsNoTracking().AsQueryable();

        if (status.HasValue) query = query.Where(s => s.Status == status);
        if (!string.IsNullOrWhiteSpace(destination)) query = query.Where(s => s.Destination.Code == destination);
        if (etaFrom.HasValue) query = query.Where(s => s.Eta >= etaFrom);
        if (etaTo.HasValue) query = query.Where(s => s.Eta <= etaTo);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(s => s.Eta).ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ShipmentDto(
                s.Id, s.Reference, s.Status,
                s.Origin.Name, s.Destination.Name,
                s.DepartedAt, s.Eta))
            .ToListAsync(ct);

        return new PagedResult<ShipmentDto>(items, page, pageSize, total);
    }
}