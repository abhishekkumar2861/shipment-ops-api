using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ShipmentOps.Api.Dtos;

namespace ShipmentOps.Tests;

public class ShipmentsApiTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private readonly HttpClient _client = fixture.Factory.CreateClient();

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private Task<PagedResult<ShipmentDto>?> Get(string url) =>
        _client.GetFromJsonAsync<PagedResult<ShipmentDto>>(url, Json);

    [Fact]
    public async Task Search_returns_first_page_and_total_count()
    {
        var result = await Get("/api/shipments?pageSize=5");

        Assert.NotNull(result);
        Assert.Equal(5, result!.Items.Count);
        Assert.Equal(300, result.TotalCount);
    }

    [Fact]
    public async Task PageSize_is_capped_at_100()
    {
        var result = await Get("/api/shipments?pageSize=1000");

        Assert.Equal(100, result!.Items.Count);
        Assert.Equal(100, result.PageSize);
    }

    [Fact]
    public async Task Filter_by_destination_returns_only_that_port()
    {
        var result = await Get("/api/shipments?destination=PORT-RTM&pageSize=100");

        Assert.True(result!.TotalCount > 0);
        Assert.All(result.Items, s => Assert.Equal("Rotterdam Port", s.Destination));
    }

    [Fact]
    public async Task Consecutive_pages_do_not_overlap()
    {
        var page1 = await Get("/api/shipments?page=1&pageSize=20");
        var page2 = await Get("/api/shipments?page=2&pageSize=20");

        var ids1 = page1!.Items.Select(s => s.Id).ToHashSet();
        Assert.DoesNotContain(page2!.Items, s => ids1.Contains(s.Id));
    }

    [Fact]
    public async Task Ready_health_check_returns_200()
    {
        var response = await _client.GetAsync("/health/ready");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}