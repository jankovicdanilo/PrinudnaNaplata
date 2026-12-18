using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Data;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Repositories.Implementations
{
    public class DebtorRepository : IDebtorRepository
    {
        private readonly AppDbContext dbContext;
        private readonly string? connectionString;

        public DebtorRepository(AppDbContext dbContext, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<Duznik?> GetByIdAsync(int id)
        {
            return await dbContext.Duznici.FirstOrDefaultAsync(x => x.DuznikID == id);
        }

        public async Task<PagedResult<DebtorListItemDto>> GetAllAsync(DebtorFilterDto filter)
        {
            using var connection = new SqlConnection(connectionString);

            var offset = (filter.PageNumber - 1) * filter.PageSize;

            var sql = @"WITH Dugovanja AS (
                            SELECT 
                                DuznikID,
                                SUM(COALESCE(IznosPoPrigovoru, IznosDuga, 0))
                                + SUM(COALESCE(ATPoPrigovoru, AdvTarifa, 0))
                                + SUM(COALESCE(TaksaPoPrigovoru, SudskeTakse, 0)) as UkupnoDugovanje,
                                MIN(DugOd) as DugOd,
                                MAX(DugDo) as DugDo
                            FROM Partije
                            WHERE (@klijentID IS NULL OR @klijentID = 0 OR KlijentID = @klijentID)
                            GROUP BY DuznikID
                        ),
                        Filtered AS (
                            SELECT
                                d.DuznikID,
                                d.ZavedenKodPov,
                                d.Ime,
                                d.Mjesto,
                                d.Adresa,
                                d.JMBG,
                                d.RegBr,
                                d.LicniBroj,
                                d.Nepoznat,
                                d.Umro,
                                d.Penzioner,
                                d.Reon,
                                d.Nekretnina,
                                d.PravnoLice,
                                d.Oznacen,
                                d.Vozila,
                                d.BrojeviRacuna,
                                d.Prebivaliste,
                                preduzeca.PreduzeceID,
                                preduzeca.Naziv as ZaposlenKod,
                                dug.DugOd,
                                dug.DugDo,
                                dug.UkupnoDugovanje
                            FROM Duznici d
                            LEFT JOIN Preduzeca preduzeca ON d.PreduzeceID = preduzeca.PreduzeceID
                            LEFT JOIN Dugovanja dug ON dug.DuznikID = d.DuznikID
                            WHERE
                                (@ime IS NULL OR @ime = '' OR d.Ime LIKE '%' + @ime + '%' COLLATE Latin1_General_CI_AI) AND
                                (@mjesto IS NULL OR @mjesto = '' OR d.Mjesto LIKE '%' + @mjesto + '%' COLLATE Latin1_General_CI_AI) AND
                                (@reon IS NULL OR @reon = '' OR d.Reon LIKE '%' + @reon + '%' COLLATE Latin1_General_CI_AI) AND
                                (@adresa IS NULL OR @adresa = '' OR d.Adresa LIKE '%' + @adresa + '%' COLLATE Latin1_General_CI_AI) AND
                                (@jmbg IS NULL OR @jmbg = '' OR d.JMBG LIKE '%' + @jmbg + '%' COLLATE Latin1_General_CI_AI) AND
                                (@licniBroj IS NULL OR @licniBroj = '' OR d.LicniBroj LIKE '%' + @licniBroj + '%' COLLATE Latin1_General_CI_AI) AND
                                (@naziv IS NULL OR @naziv = '' OR preduzeca.Naziv LIKE '%' + @naziv + '%' COLLATE Latin1_General_CI_AI) AND
                                (@zavedenkodpov IS NULL OR @zavedenkodpov = '' OR d.ZavedenKodPov LIKE '%' + @zavedenkodpov + '%' COLLATE Latin1_General_CI_AI) AND
                                (@nepoznat IS NULL OR @nepoznat = d.Nepoznat) AND
                                (@umro IS NULL OR @umro = d.Umro) AND
                                (@penzioner IS NULL OR @penzioner = d.Penzioner) AND
                                (@pravnoLice IS NULL OR @pravnoLice = d.PravnoLice) AND
                                (@ukupanDug IS NULL OR dug.UkupnoDugovanje >= @ukupanDug) AND
                                (@dugOd IS NULL OR dug.DugOd >= @dugOd) AND
                                (@dugDo IS NULL OR dug.DugDo <= @dugDo)
                        )
                        SELECT
                            COUNT(*) OVER() AS TotalCount,
                            DuznikID,
                            ZavedenKodPov,
                            Ime,
                            Mjesto,
                            UkupnoDugovanje
                        FROM Filtered
                        ORDER BY ZavedenKodPov, DuznikID
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

            var result = await connection.QueryAsync<DebtorListItemDto>(sql, new
            {
                ime = filter.Ime,
                mjesto = filter.Mjesto,
                reon = filter.Reon,
                adresa = filter.Adresa,
                jmbg = filter.JMBG,
                licniBroj = filter.LicniBroj,
                zavedenkodpov = filter.ZavedenKodPov,
                naziv = filter.ZaposlenKod,
                nepoznat = filter.Nepoznat,
                umro = filter.Umro,
                penzioner = filter.Penzioner,
                pravnoLice = filter.PravnoLice,
                ukupanDug = filter.UkupanDug,
                dugOd = filter.DugOd,
                dugDo = filter.DugDo,
                klijentID = filter.KlijentID,
                offset,
                pageSize = filter.PageSize
            });

            var items = result.ToList();
            var totalCount = items.FirstOrDefault()?.TotalCount ?? 0;

            return PagedResult<DebtorListItemDto>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await dbContext.Duznici.AnyAsync(d => 
                d.ZavedenKodPov == code && (excludeId == null || d.DuznikID != excludeId));
        }

        public async Task<Duznik> CreateAsync(Duznik debtor)
        {
            dbContext.Duznici.Add(debtor);
            await dbContext.SaveChangesAsync();

            return debtor;
        }

        public async Task<Duznik?> UpdateAsync(Duznik debtor)
        {
            var existing = await dbContext.Duznici.FindAsync(debtor.DuznikID);
            if(existing == null)
            {
                return null;
            }

            var entry = dbContext.Entry(existing);
            entry.CurrentValues.SetValues(debtor);

            foreach (var name in new[]
            {
                nameof(Duznik.Oznacen),
                nameof(Duznik.PreduzeceID),
                nameof(Duznik.Nekretnina),
                nameof(Duznik.Vozila),
                nameof(Duznik.BrojeviRacuna)
            })
            {
                var marked = entry.Property(name);
                marked.CurrentValue = marked.OriginalValue;
            }

            await dbContext.SaveChangesAsync();

            return existing;
        }

        public Task<bool> JmbgExistsAsync(string jmbg, int? exludeId)
        {
            return dbContext.Duznici.AnyAsync(d => d.JMBG  == jmbg && (exludeId == null || d.DuznikID != exludeId));
        }
    }
}
