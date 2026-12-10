using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PrinudnaNaplata.Tests.Integration;

public class CaseEndpointsTests : IntegrationTestBase
{
    public CaseEndpointsTests(ApiFactory factory) : base(factory) { }

    private async Task<Partija> SeedCaseAsync(Action<Partija>? customize = null)
    {
        return await WithDbAsync(async db =>
        {
            var client = await TestData.AddClientAsync(db);
            var court = await TestData.AddCourtAsync(db);
            var debtor = await TestData.AddDebtorAsync(db);
            return await TestData.AddCaseAsync(db, debtor.DuznikID, client.KlijentID, court.SudID, customize);
        });
    }

    // ---------- GET ----------

    [Fact]
    public async Task Get_ReturnsStoredFields()
    {
        var seeded = await SeedCaseAsync(c =>
        {
            c.BrojPartije = "25";
            c.ResenjeBroj = "1828/13";
            c.IznosDuga = 563.06m;
            c.AdvTarifa = 75m;
            c.SudskeTakse = 21m;
            c.DugOd = new DateTime(2011, 1, 1);
            c.Obustavljen = true;
            c.Napomena = "Obustavljen. Fakturisati.";
        });
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync($"/api/case/{seeded.PartijaID}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await ReadJsonAsync(response)).GetProperty("data");
        Assert.Equal("25", data.GetProperty("brojPartije").GetString());
        Assert.Equal("1828/13", data.GetProperty("resenjeBroj").GetString());
        Assert.Equal(563.06m, data.GetProperty("iznosDuga").GetDecimal());
        Assert.Equal(75m, data.GetProperty("advTarifa").GetDecimal());
        Assert.True(data.GetProperty("obustavljen").GetBoolean());
        Assert.False(data.GetProperty("storniran").GetBoolean());
        Assert.Equal("Obustavljen. Fakturisati.", data.GetProperty("napomena").GetString());
    }

    [Fact]
    public async Task Get_WhenTrenutniDugIsNull_CalculatesItFromAmounts()
    {
        var seeded = await SeedCaseAsync(c =>
        {
            c.IznosDuga = 563.06m;
            c.AdvTarifa = 75m;
            c.SudskeTakse = 21m;
            c.TrenutniDug = null;
        });
        var client = await CreateAuthenticatedClientAsync();

        var data = (await ReadJsonAsync(await client.GetAsync($"/api/case/{seeded.PartijaID}"))).GetProperty("data");

        Assert.Equal(659.06m, data.GetProperty("trenutniDug").GetDecimal());
    }

    [Fact]
    public async Task Get_WhenObjectionAmountsExist_TheyReplaceTheOriginalAmounts()
    {
        var seeded = await SeedCaseAsync(c =>
        {
            c.IznosDuga = 500m;
            c.AdvTarifa = 50m;
            c.SudskeTakse = 20m;
            c.IznosPoPrigovoru = 100m;
            c.ATPoPrigovoru = 10m;
            c.TaksaPoPrigovoru = 5m;
            c.TrenutniDug = null;
        });
        var client = await CreateAuthenticatedClientAsync();

        var data = (await ReadJsonAsync(await client.GetAsync($"/api/case/{seeded.PartijaID}"))).GetProperty("data");

        Assert.Equal(115m, data.GetProperty("trenutniDug").GetDecimal());
    }

    [Fact]
    public async Task Get_WithUnknownId_ReturnsFailure()
    {
        var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/case/999999");

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithoutToken_Returns401()
    {
        var seeded = await SeedCaseAsync();

        var response = await Factory.CreateClient().GetAsync($"/api/case/{seeded.PartijaID}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- PUT ----------

    [Fact]
    public async Task Put_UpdatesStringDecimalDateAndBool_AndTheyPersist()
    {
        var seeded = await SeedCaseAsync(c => { c.IznosDuga = 100m; c.Napomena = "staro"; });
        var client = await CreateAuthenticatedClientAsync();
        var body = await LoadBodyAsync(client, seeded.PartijaID);

        body["napomena"] = JsonSerializer.SerializeToElement("novo");
        body["iznosDuga"] = JsonSerializer.SerializeToElement(250.5m);
        body["odlaganjeDo"] = JsonSerializer.SerializeToElement(new DateTime(2013, 6, 1));
        body["prekinut"] = JsonSerializer.SerializeToElement(true);

        var put = await client.PutAsJsonAsync("/api/case", body);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        // Reload from the API: proves the data was really saved, not just echoed
        var data = (await ReadJsonAsync(await client.GetAsync($"/api/case/{seeded.PartijaID}"))).GetProperty("data");
        Assert.Equal("novo", data.GetProperty("napomena").GetString());
        Assert.Equal(250.5m, data.GetProperty("iznosDuga").GetDecimal());
        Assert.Equal(new DateTime(2013, 6, 1), data.GetProperty("odlaganjeDo").GetDateTime());
        Assert.True(data.GetProperty("prekinut").GetBoolean());
    }

    [Fact]
    public async Task Put_DoesNotChangeFieldsThatWereNotEdited()
    {
        var seeded = await SeedCaseAsync(c => { c.BrojPartije = "77"; c.Obustavljen = true; c.AdvTarifa = 75m; });
        var client = await CreateAuthenticatedClientAsync();
        var body = await LoadBodyAsync(client, seeded.PartijaID);
        body["napomena"] = JsonSerializer.SerializeToElement("samo ovo");

        await client.PutAsJsonAsync("/api/case", body);

        var data = (await ReadJsonAsync(await client.GetAsync($"/api/case/{seeded.PartijaID}"))).GetProperty("data");
        Assert.Equal("77", data.GetProperty("brojPartije").GetString());
        Assert.True(data.GetProperty("obustavljen").GetBoolean());
        Assert.Equal(75m, data.GetProperty("advTarifa").GetDecimal());
    }

    // EXPECTED RED until the bug is fixed: the page does not send primioDana, so saving can wipe it.
    [Fact]
    public async Task Put_WithPayloadMissingPrimioDana_DoesNotWipeStoredValue()
    {
        var primio = new DateTime(2013, 5, 17);
        var seeded = await SeedCaseAsync(c => c.PrimioDana = primio);
        var client = await CreateAuthenticatedClientAsync();
        var body = await LoadBodyAsync(client, seeded.PartijaID);
        body.Remove("primioDana"); // what the form actually sends
        body["napomena"] = JsonSerializer.SerializeToElement("izmjena");

        var put = await client.PutAsJsonAsync("/api/case", body);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var stored = await WithDbAsync(db => Task.FromResult(db.Partije.AsNoTracking().Single(p => p.PartijaID == seeded.PartijaID)));
        Assert.Equal(primio, stored.PrimioDana);
    }

    [Fact]
    public async Task Put_WithUnknownId_ReturnsFailure()
    {
        var seeded = await SeedCaseAsync();
        var client = await CreateAuthenticatedClientAsync();
        var body = await LoadBodyAsync(client, seeded.PartijaID);
        body["partijaID"] = JsonSerializer.SerializeToElement(999999);

        var response = await client.PutAsJsonAsync("/api/case", body);

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Put_KeepsColumnsTheFormDoesNotSend()
    {
        var primio = new DateTime(2013, 5, 17);
        var poravnanje = new DateTime(2013, 6, 1);
        var presuda = new DateTime(2013, 7, 1);

        var seeded = await SeedCaseAsync(c =>
        {
            c.PrimioDana = primio;
            c.PoravnanjeDatum = poravnanje;
            c.PresudaDatum = presuda;
            c.Platio = true;
            c.Storniran = true;
            c.PoslatNaBlagajnu = true;
        });
        var client = await CreateAuthenticatedClientAsync();
        var body = await LoadBodyAsync(client, seeded.PartijaID);

        // What the form really sends: none of these columns
        foreach (var key in new[] { "primioDana", "poravnanjeDatum", "presudaDatum", "platio", "storniran", "poslatNaBlagajnu" })
            body.Remove(key);
        body["napomena"] = JsonSerializer.SerializeToElement("izmjena");

        var put = await client.PutAsJsonAsync("/api/case", body);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var stored = await WithDbAsync(db => Task.FromResult(
            db.Partije.AsNoTracking().Single(p => p.PartijaID == seeded.PartijaID)));
        Assert.Equal("izmjena", stored.Napomena);   // the edit itself was saved
        Assert.Equal(primio, stored.PrimioDana);
        Assert.Equal(poravnanje, stored.PoravnanjeDatum);
        Assert.Equal(presuda, stored.PresudaDatum);
        Assert.True(stored.Platio);
        Assert.True(stored.Storniran);
        Assert.True(stored.PoslatNaBlagajnu);
    }

    // The GET payload is a valid PUT body, except for the calculated total
    private static async Task<Dictionary<string, JsonElement>> LoadBodyAsync(HttpClient client, long id)
    {
        var data = (await ReadJsonAsync(await client.GetAsync($"/api/case/{id}"))).GetProperty("data");
        var body = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(data.GetRawText())!;
        body["trenutniDug"] = JsonSerializer.SerializeToElement<decimal?>(null);
        return body;
    }
}