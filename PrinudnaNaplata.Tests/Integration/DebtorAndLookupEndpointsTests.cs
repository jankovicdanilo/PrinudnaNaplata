using PrinudnaNaplata.Tests.Infrastructure;
using System.Net;

namespace PrinudnaNaplata.Tests.Integration;

public class DebtorAndLookupEndpointsTests : IntegrationTestBase
{
    public DebtorAndLookupEndpointsTests(ApiFactory factory) : base(factory) { }

    [Fact]
    public async Task GetDebtor_ReturnsStoredFields()
    {
        var debtor = await WithDbAsync(db => TestData.AddDebtorAsync(db, d =>
        {
            d.Ime = "Petar Petrovic";
            d.Mjesto = "Kotor";
            d.JMBG = "0101990000000";
            d.Umro = true;
        }));
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync($"/api/debtor/{debtor.DuznikID}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await ReadJsonAsync(response)).GetProperty("data");
        Assert.Equal("Petar Petrovic", data.GetProperty("ime").GetString());
        Assert.Equal("Kotor", data.GetProperty("mjesto").GetString());
        Assert.True(data.GetProperty("umro").GetBoolean());
    }

    [Fact]
    public async Task GetDebtor_WithUnknownId_ReturnsFailure()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/debtor/999999");

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetCourts_ReturnsAllCourts()
    {
        await WithDbAsync(async db =>
        {
            await TestData.AddCourtAsync(db, "Osnovni sud Kotor");
            await TestData.AddCourtAsync(db, "Osnovni sud Budva");
        });
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/court");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await ReadJsonAsync(response)).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        var names = items.Select(i => i.GetProperty("naziv").GetString()).ToList();
        Assert.Contains("Osnovni sud Kotor", names);
        Assert.Contains("Osnovni sud Budva", names);
    }

    [Fact]
    public async Task GetClients_ReturnsAllClients()
    {
        await WithDbAsync(async db =>
        {
            await TestData.AddClientAsync(db, 1, "Klijent A");
            await TestData.AddClientAsync(db, 2, "Klijent B");
        });
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/client");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = (await ReadJsonAsync(response)).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        Assert.Contains("Klijent A", items.Select(i => i.GetProperty("naziv").GetString()));
    }

    [Fact]
    public async Task Lookups_WithoutToken_Return401()
    {
        var anonymous = Factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/court")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/client")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/debtor/1")).StatusCode);
    }
}