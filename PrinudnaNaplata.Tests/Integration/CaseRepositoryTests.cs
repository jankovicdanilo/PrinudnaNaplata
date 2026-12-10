using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Tests.Infrastructure;

namespace PrinudnaNaplata.Tests.Integration;

public class CaseRepositoryTests : IntegrationTestBase
{
    public CaseRepositoryTests(ApiFactory factory) : base(factory) { }

    private Task<T> WithRepoAsync<T>(Func<ICaseRepository, Task<T>> action)
        => WithServiceAsync<T, ICaseRepository>(action);

    private async Task SeedCaseForDebtorAsync(Action<PrinudnaNaplata.Domain.Duznik> customizeDebtor, int clientId = 1)
    {
        await WithDbAsync(async db =>
        {
            if (!db.Klijenti.Any(k => k.KlijentID == clientId))
                await TestData.AddClientAsync(db, clientId, $"Klijent {clientId}");
            var court = db.Sudovi.FirstOrDefault() ?? await TestData.AddCourtAsync(db);
            var debtor = await TestData.AddDebtorAsync(db, customizeDebtor);
            await TestData.AddCaseAsync(db, debtor.DuznikID, clientId, court.SudID);
        });
    }

    // ---------- Nekretnina / Vozila filters (bool filter vs text column) ----------

    [Theory]
    [InlineData(true, 1)]   // only the debtor with text
    [InlineData(false, 2)]  // empty string + null
    public async Task Filter_ByNekretnina_TreatsEmptyAndNullAsNoProperty(bool filterValue, int expected)
    {
        await SeedCaseForDebtorAsync(d => d.Nekretnina = "Stan u Kotoru");
        await SeedCaseForDebtorAsync(d => d.Nekretnina = "");
        await SeedCaseForDebtorAsync(d => d.Nekretnina = null);

        var result = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(nekretnina: filterValue)));

        Assert.Equal(expected, result.TotalCount);
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    public async Task Filter_ByVozila_TreatsEmptyAndNullAsNoVehicle(bool filterValue, int expected)
    {
        await SeedCaseForDebtorAsync(d => d.Vozila = "Golf 4");
        await SeedCaseForDebtorAsync(d => d.Vozila = "");
        await SeedCaseForDebtorAsync(d => d.Vozila = null);

        var result = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(vozila: filterValue)));

        Assert.Equal(expected, result.TotalCount);
    }

    [Fact]
    public async Task NoFilter_ReturnsEveryCase()
    {
        await SeedCaseForDebtorAsync(d => d.Vozila = "Golf 4");
        await SeedCaseForDebtorAsync(d => d.Vozila = null);

        var result = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create()));

        Assert.Equal(2, result.TotalCount);
    }

    // ---------- collation (Serbian characters) ----------

    [Fact]
    public async Task Search_ByDebtorName_IgnoresSerbianDiacritics()
    {
        await SeedCaseForDebtorAsync(d => d.Ime = "Ćirković Marko");
        await SeedCaseForDebtorAsync(d => d.Ime = "Jovanović Ana");

        var result = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(imeDuznika: "cirkovic")));

        Assert.Equal(1, result.TotalCount);
    }

    // ---------- paging ----------

    [Fact]
    public async Task Paging_SecondPage_ReturnsRemainingRows_AndFullTotalCount()
    {
        for (var i = 0; i < 5; i++)
            await SeedCaseForDebtorAsync(d => d.Ime = $"Duznik {i}");

        var page2 = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(pageNumber: 2, pageSize: 2)));
        var page3 = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(pageNumber: 3, pageSize: 2)));

        Assert.Equal(5, page2.TotalCount);
        Assert.Equal(2, page2.Items.Count());
        Assert.Single(page3.Items);
    }

    [Fact]
    public async Task Filter_ByClient_ReturnsOnlyThatClientsCases()
    {
        await SeedCaseForDebtorAsync(d => d.Ime = "A", clientId: 1);
        await SeedCaseForDebtorAsync(d => d.Ime = "B", clientId: 2);
        await SeedCaseForDebtorAsync(d => d.Ime = "C", clientId: 2);

        var result = await WithRepoAsync(r => r.GetAllAsync(CaseFilters.Create(klijentId: 2)));

        Assert.Equal(2, result.TotalCount);
    }
}