using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Tests.Infrastructure;

namespace PrinudnaNaplata.Tests.Integration;

public class DebtorRepositoryTests : IntegrationTestBase
{
    public DebtorRepositoryTests(ApiFactory factory) : base(factory) { }

    private Task<T> WithRepoAsync<T>(Func<IDebtorRepository, Task<T>> action)
        => WithServiceAsync<T, IDebtorRepository>(action);

    // Codes are null on purpose: the unique index forbids equal non-null codes,
    // and null codes still tie on the sort key, so the DuznikID tiebreaker is tested.
    [Fact]
    public async Task Paging_WithIdenticalSortKey_ReturnsEveryDebtorExactlyOnce()
    {
        await WithDbAsync(async db =>
        {
            for (var i = 0; i < 5; i++)
                await TestData.AddDebtorAsync(db, d => { d.ZavedenKodPov = null; d.Ime = $"Duznik {i}"; });
        });

        var seen = new List<int>();
        for (var page = 1; page <= 3; page++)
        {
            var result = await WithRepoAsync(r => r.GetAllAsync(new DebtorFilterDto { PageNumber = page, PageSize = 2 }));
            seen.AddRange(result.Items.Select(i => i.DuznikID));
        }

        Assert.Equal(5, seen.Count);
        Assert.Equal(5, seen.Distinct().Count());
    }

    [Fact]
    public async Task Paging_ReportsFullTotalCount()
    {
        await WithDbAsync(async db =>
        {
            for (var i = 0; i < 5; i++)
                await TestData.AddDebtorAsync(db, d => d.Ime = $"Duznik {i}");
        });

        var page1 = await WithRepoAsync(r => r.GetAllAsync(new DebtorFilterDto { PageNumber = 1, PageSize = 2 }));

        Assert.Equal(5, page1.TotalCount);
        Assert.Equal(2, page1.Items.Count());
    }

    [Fact]
    public async Task Search_ByName_IgnoresSerbianDiacritics()
    {
        await WithDbAsync(async db =>
        {
            await TestData.AddDebtorAsync(db, d => d.Ime = "Ćirković Marko");
            await TestData.AddDebtorAsync(db, d => d.Ime = "Jovanović Ana");
        });

        var result = await WithRepoAsync(r => r.GetAllAsync(new DebtorFilterDto { PageNumber = 1, PageSize = 50, Ime = "cirkovic" }));

        Assert.Equal(1, result.TotalCount);
    }
}