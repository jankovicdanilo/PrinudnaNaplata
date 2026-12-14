using PrinudnaNaplata.Data;
using PrinudnaNaplata.Domain;

namespace PrinudnaNaplata.Tests.Infrastructure;

/// <summary>Small helpers that insert fake rows. Never copy production data into tests (personal data).</summary>
public static class TestData
{
    // KlijentID is not an identity column, so the ID is always explicit
    public static async Task<Klijent> AddClientAsync(AppDbContext db, int id = 1, string naziv = "Klijent 1")
    {
        var client = new Klijent { KlijentID = id, Naziv = naziv, Valuta = "EUR", PDVStopa = 0.21m };
        db.Klijenti.Add(client);
        await db.SaveChangesAsync();
        return client;
    }

    public static async Task<Sud> AddCourtAsync(AppDbContext db, string naziv = "Osnovni sud Kotor")
    {
        var court = new Sud { Naziv = naziv, Mjesto = "Kotor", KratakNaziv = "OS KO", KratakPuniNaziv = naziv };
        db.Sudovi.Add(court);
        await db.SaveChangesAsync();
        return court;
    }

    public static async Task<Duznik> AddDebtorAsync(AppDbContext db, Action<Duznik>? customize = null)
    {
        var debtor = new Duznik
        {
            ZavedenKodPov = "ZK-" + Guid.NewGuid().ToString("N")[..12],
            Ime = "Test Duznik"
        };
        customize?.Invoke(debtor);
        db.Duznici.Add(debtor);
        await db.SaveChangesAsync();
        return debtor;
    }

    public static async Task<Partija> AddCaseAsync(
        AppDbContext db, int debtorId, int clientId, long courtId, Action<Partija>? customize = null)
    {
        var partija = new Partija
        {
            DuznikID = debtorId,
            KlijentID = clientId,
            SudID = courtId,
            BrojPartije = Guid.NewGuid().ToString("N")[..6]
        };
        customize?.Invoke(partija);
        db.Partije.Add(partija);
        await db.SaveChangesAsync();
        return partija;
    }
}