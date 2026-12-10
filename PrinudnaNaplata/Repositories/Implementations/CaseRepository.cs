using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Data;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Printing.Implementations;
using System.Diagnostics;

namespace PrinudnaNaplata.Repositories.Implementations
{
    public class CaseRepository : ICaseRepository
    {
        private readonly string? connectionString;
        private readonly AppDbContext dbContext;
        private const string GetCaseForPrintSql = @"
        SELECT 
            p.PartijaID, p.DuznikID, p.BrojPartije, p.ResenjeBroj,
            p.DugOd, p.DugDo, p.IznosDuga, p.AdvTarifa, p.SudskeTakse,
            p.TrenutniDug, p.PlatioIznos, p.IznosPoPrigovoru, p.ATPoPrigovoru,
            p.TaksaPoPrigovoru, p.PredatoDana, p.DonetoDana, p.PrimioDana,
            p.OdlaganjeDo, p.Napomena, p.SpojenUIBroj, p.IVb, p.Pb, p.MalBroj,
            d.Ime, d.JMBG, d.RegBr, d.Adresa, d.Prebivaliste, d.Mjesto,
            d.ZavedenKodPov, d.LicniBroj, d.Nekretnina, d.Vozila, d.BrojeviRacuna,
            d.PreduzeceID,
            k.Naziv AS KlijentNaziv, k.Racun, k.Dokaz, k.PozvatiSeNa,
            k.PDVStopa, k.DodajPDVNaAdvTarifu,
            s.Naziv AS SudNaziv,
            pr.Naziv AS PreduzeceNaziv, pr.Adresa AS PreduzeceAdresa, pr.PIB AS PreduzecePIB
        FROM Partije p
        INNER JOIN Duznici d ON p.DuznikID = d.DuznikID
        INNER JOIN Klijenti k ON p.KlijentID = k.KlijentID
        LEFT JOIN Sudovi s ON p.SudID = s.SudID
        LEFT JOIN Preduzeca pr ON d.PreduzeceID = pr.PreduzeceID
        WHERE p.PartijaID = @PartijaID";

        public CaseRepository(IConfiguration configuration, AppDbContext dbContext)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            this.dbContext = dbContext;
        }
        public async Task<Partija?> GetByIdAsync(int id)
        {
            return await dbContext.Partije.FirstOrDefaultAsync(x => x.PartijaID == id);
        }

        public async Task<PagedResult<CaseListItemDto>> GetAllAsync(CaseFilterDto filter)
        {
            using var connection = new SqlConnection(connectionString);

            var offset = (filter.PageNumber - 1) * filter.PageSize;

            var sql = @"WITH Dugovanja AS(
                            SELECT 
                                DuznikID,
                                SUM(Coalesce(IznosPoPrigovoru, IznosDuga, 0))
                                + SUM(Coalesce(ATPoPrigovoru,AdvTarifa, 0))
                                + SUM(Coalesce(TaksaPoPrigovoru, SudskeTakse, 0)) as UkupnoDugovanje,
                                MIN(DugOd) as DugOd,
                                MAX(DugDo) as DugDo
                            FROM Partije
                            WHERE (@klijentID IS NULL OR @klijentID = 0 OR KlijentID = @klijentID)
                            GROUP BY DuznikID
                            ),
                            Filtered AS(
                                SELECT
                                    partije.PartijaID,
                                    partije.BrojPartije,
                                    partije.DuznikID,
                                    sud.SudID as SudID,
                                    sud1.SudID as Sud1ID,
                                    preduzeca.PreduzeceID,
                                    duznik.Ime as DuznikIme,
                                    partije.ResenjeBroj,
                                    partije.IVb,
                                    partije.PredatoDana,
                                    partije.DonetoDana,
                                    partije.SudskeTakse
                                FROM Partije partije JOIN Duznici duznik ON partije.DuznikID = duznik.DuznikID
                                JOIN Sudovi sud ON sud.SudID = partije.SudID
                                LEFT JOIN Sudovi sud1 ON sud1.SudID = partije.Sud1ID
                                LEFT JOIN Dugovanja dugovanja on dugovanja.DuznikID = duznik.DuznikID
                                LEFT JOIN Preduzeca preduzeca ON preduzeca.PreduzeceID = duznik.PreduzeceID 
                                WHERE
                                    (@Sve IS NULL OR @Sve = '' OR
                                        partije.BrojPartije LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        duznik.Ime LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.ResenjeBroj LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.IVb LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.Pb LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.MalBroj LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.IpvBroj LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        partije.RBroj LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        duznik.ZavedenKodPov LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI OR
                                        sud.Naziv LIKE '%' + @Sve + '%' COLLATE Latin1_General_CI_AI
                                    ) AND
                                    (@BrojPartije IS NULL OR @BrojPartije = '' OR partije.BrojPartije LIKE '%' + @BrojPartije + '%' COLLATE Latin1_General_CI_AI) AND
                                    (
                                    @ResenjeBroj IS NULL OR @ResenjeBroj = '' OR
                                    Partije.ResenjeBroj LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI OR
                                    Partije.IVb LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI OR
                                    Partije.Pb LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI OR
                                    Partije.MalBroj LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI OR
                                    Partije.IpvBroj LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI OR
                                    Partije.RBroj LIKE '%' + @ResenjeBroj + '%' COLLATE Latin1_General_CI_AI
                                    ) AND
                                    (@Ime IS NULL OR @Ime = '' OR duznik.Ime LIKE '%' + @Ime + '%' COLLATE Latin1_General_CI_AI) AND
                                    (@Zaposlen IS NULL OR @Zaposlen = '' OR preduzeca.Naziv LIKE '%' + @Zaposlen + 
                                    '%' COLLATE Latin1_General_CI_AI) AND
                                    (@SudID IS NULL OR partije.SudID = @SudID OR partije.Sud1ID = @SudID) AND
                                    (@PredatoDanaOd IS NULL OR partije.PredatoDana >= @PredatoDanaOd) AND
                                    (@PredatoDanaDo IS NULL OR partije.PredatoDana <= @PredatoDanaDo) AND
                                    (@DonetoDanaOd IS NULL OR partije.DonetoDana >= @DonetoDanaOd) AND
                                    (@DonetoDanaDo IS NULL OR partije.DonetoDana <= @DonetoDanaDo) AND
                                    (@zavedenkodpov IS NULL OR @zavedenkodpov = '' OR duznik.ZavedenKodPov LIKE '%' + @zavedenkodpov + '%' COLLATE Latin1_General_CI_AI) AND
                                    (@pravnoLice IS NULL OR @pravnoLice = duznik.PravnoLice) AND
                                    (@JavnaObjava IS NULL OR @JavnaObjava = partije.JavnaObjava) AND
                                    (@Odlaganje IS NULL OR @Odlaganje = partije.Odlaganje) AND
                                    (@OdlaganjeDo IS NULL OR partije.OdlaganjeDo <= @OdlaganjeDo) AND
                                    (@Odbacen IS NULL OR @Odbacen = partije.Odbacen) AND
                                    (@Prekinut IS NULL OR @Prekinut = partije.Prekinut) AND
                                    (@Odbijen IS NULL OR @Odbijen = partije.Odbijen) AND
                                    (@Obustavljen IS NULL OR @Obustavljen = partije.Obustavljen) AND
                                    (@PrigovorUsvojen IS NULL OR @PrigovorUsvojen = partije.PrigovorUsvojen) AND
                                    (@PrigovorOdbijen IS NULL OR @PrigovorOdbijen = partije.PrigovorOdbijen) AND
                                    (@PrigovorOdbacen IS NULL OR @PrigovorOdbacen = partije.PrigovorOdbacen) AND
                                    (@Fakturisano IS NULL OR @Fakturisano = partije.Fakturisano) AND
                                    (@FakturisanoProcenat IS NULL OR @FakturisanoProcenat = partije.FakturisanoProcenat) AND
                                    (@Prigovor IS NULL OR @Prigovor = partije.Prigovor) AND
                                    (@Popis IS NULL OR @Popis = partije.Popis) AND
                                    (@Procena IS NULL OR @Procena = partije.Procena) AND
                                    (@Prodaja IS NULL OR @Prodaja = partije.Prodaja) AND
                                    (@NemaPokretneImovine IS NULL OR @NemaPokretneImovine = partije.NemaPokretneImovine) AND
                                    (@Zakljucena IS NULL OR @Zakljucena = partije.Zakljucena) AND
                                    (@Mrtav IS NULL OR @Mrtav = partije.Mrtav) AND
                                    (@Poravnanje IS NULL OR @Poravnanje = partije.Poravnanje) AND
                                    (@IzvrsnoResenjeSuda IS NULL OR @IzvrsnoResenjeSuda = partije.IzvrsnoResenjeSuda) AND
                                    (@PrvostepenaPresuda IS NULL OR @PrvostepenaPresuda = partije.PrvostepenaPresuda) AND
                                    (@Zalba IS NULL OR @Zalba = partije.Zalba) AND
                                    (@DrugostepenaPresuda IS NULL OR @DrugostepenaPresuda = partije.DrugostepenaPresuda) AND
                                    (@IzvrsnoDanaOd IS NULL OR partije.IzvrsnoDana >= @IzvrsnoDanaOd) AND
                                    (@IzvrsnoDanaDo IS NULL OR partije.IzvrsnoDana <= @IzvrsnoDanaDo) AND
                                    (@ZakljucakNalog IS NULL OR @ZakljucakNalog = partije.ZakljucakNalog) AND
                                    (@ZakljucakNalogNisuPostupili IS NULL OR @ZakljucakNalogNisuPostupili = partije.ZakljucakNalogNisuPostupili) AND
                                    (@IzvrsenjePoPresudi IS NULL OR @IzvrsenjePoPresudi = partije.IzvrsenjePoPresudi) AND
                                    (@PlatioIznos IS NULL OR partije.PlatioIznos >= @PlatioIznos) AND
                                    (@Fakturisati IS NULL OR @Fakturisati = partije.Fakturisati) AND
                                    (@NeFakturisati IS NULL OR @NeFakturisati = partije.NeFakturisati) AND
                                    (@PredlPokrImovina IS NULL OR @PredlPokrImovina = partije.PredlPokrImovina) AND
                                    (@PredlNepokImovina IS NULL OR @PredlNepokImovina = partije.PredlNepokImovina) AND
                                    (@Hipoteka IS NULL OR @Hipoteka = partije.Hipoteka) AND
                                    (@Nekretnina IS NULL
                                        OR (@Nekretnina = 1 AND duznik.Nekretnina IS NOT NULL AND duznik.Nekretnina <> '')
                                        OR (@Nekretnina = 0 AND (duznik.Nekretnina IS NULL OR duznik.Nekretnina = ''))) AND
                                    (@Vozila IS NULL
                                        OR (@Vozila = 1 AND duznik.Vozila IS NOT NULL AND duznik.Vozila <> '')
                                        OR (@Vozila = 0 AND (duznik.Vozila IS NULL OR duznik.Vozila = ''))) AND
                                    (@Penzioner IS NULL OR @Penzioner = duznik.Penzioner) AND
                                    (@UkupanDug IS NULL OR  dugovanja.UkupnoDugovanje >= @UkupanDug) AND
                                    (@KlijentID IS NULL OR @KlijentID = 0 OR partije.KlijentID = @KlijentID) AND
                                    (@DuznikID IS NULL OR @DuznikID = 0 OR partije.DuznikID = @DuznikID)
                                )
                                SELECT 
                                    COUNT(*) OVER() as TotalCount,
                                    PartijaID,
                                    BrojPartije,
                                    DuznikID,
                                    DuznikIme,
                                    ResenjeBroj,
                                    IVb,
                                    PredatoDana,
                                    DonetoDana,
                                    SudskeTakse
                                    FROM Filtered
                                    Order By PartijaID
                                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

            var result = await connection.QueryAsync<CaseListItemDto>(sql,new
            {
                pageSize = filter.PageSize,
                offset,
                Sve = filter.BrzaPretraga,
                BrojPartije = filter.BrojPartije,
                ResenjeBroj = filter.ResenjeBroj,
                Ime = filter.ImeDuznika,
                SudID = filter.SudID,
                PredatoDanaOd = filter.PredatoDanaOd,
                PredatoDanaDo = filter.PredatoDanaDo,
                DonetoDanaOd = filter.DonetoDanaOd,
                DonetoDanaDo = filter.DonetoDanaDo,
                zavedenkodpov = filter.ZavedenKodPov,
                pravnoLice = filter.PravnoLice,
                JavnaObjava = filter.JavnaObjava,
                Odlaganje = filter.Odlaganje,
                OdlaganjeDo = filter.OdlaganjeDo,
                Odbacen = filter.Odbacen,
                Prekinut = filter.Prekinut,
                Odbijen = filter.Odbijen,
                Obustavljen = filter.Obustavljen,
                PrigovorUsvojen = filter.PrigovorUsvojen,
                PrigovorOdbijen = filter.PrigovorOdbijen,
                PrigovorOdbacen = filter.PrigovorOdbacen,
                Fakturisano = filter.FakturisanoPovjeriocu,
                FakturisanoProcenat = filter.FakturisanoPovjeriocuProcenat,
                Prigovor = filter.Prigovor,
                Popis = filter.Popis,
                Procena = filter.Procjena,
                Prodaja = filter.Prodaja,
                NemaPokretneImovine = filter.NemaPokretneImovine,
                Zakljucena = filter.Zakljucena,
                Mrtav = filter.Mrtav,
                Poravnanje = filter.Poravnanje,
                IzvrsnoResenjeSuda = filter.IzvrsnoResenjeSuda,
                PrvostepenaPresuda = filter.PrvostepenaPresuda,
                Zalba = filter.Zalba,
                DrugostepenaPresuda = filter.DrugostepenaPresuda,
                IzvrsnoDanaOd = filter.IzvrsnoDanaOd,
                IzvrsnoDanaDo = filter.IzvrsnoDanaDo,
                ZakljucakNalog = filter.ZakljucakNalog,
                ZakljucakNalogNisuPostupili = filter.ZakljucakNalogNisuPostupili,
                IzvrsenjePoPresudi = filter.IzvrsenjePoPresudiResenju,
                PlatioIznos = filter.Uplatio,
                Fakturisati = filter.Fakturisati,
                NeFakturisati = filter.NeFakturisati,
                PredlPokrImovina = filter.PredlPokrImovina,
                PredlNepokImovina = filter.PredlNepokImovina,
                Hipoteka = filter.HipotekaKodKatastra,
                Nekretnina = filter.Nekretnina,
                Vozila = filter.Vozila,
                Zaposlen = filter.Zaposlen,
                Penzioner = filter.Penzioner,
                UkupanDug = filter.UkupanDug,
                KlijentID = filter.KlijentID,
                DuznikID = filter.DuznikID,
            });

            var items = result.ToList();
            var totalCount = items.FirstOrDefault()?.TotalCount ?? 0;

            return PagedResult<CaseListItemDto>.Create(items, totalCount, filter.PageNumber, filter.PageSize);
        }

        public async Task<Partija?> UpdateAsync(Partija request)
        {
            var existing = await dbContext.Partije.FindAsync(request.PartijaID);
            if (existing is null)
                return null;

            var entry = dbContext.Entry(existing);
            entry.CurrentValues.SetValues(request);

            // Columns the case form never sends: keep what is already in the database,
            // otherwise saving from the page would overwrite them with null/false
            foreach (var name in new[]
            {
                nameof(Partija.PrimioDana),
                nameof(Partija.PoravnanjeDatum),
                nameof(Partija.PresudaDatum),
                nameof(Partija.Platio),
                nameof(Partija.Storniran),
                nameof(Partija.PoslatNaBlagajnu)
            })
            {
                var property = entry.Property(name);
                property.CurrentValue = property.OriginalValue;
            }

            await dbContext.SaveChangesAsync();

            return existing;
        }

        public async Task<CaseForPrintDto?> GetCaseForPrint(long id)
        {
            using var connection = new SqlConnection(connectionString);
            var raw = await connection.QuerySingleOrDefaultAsync<CaseForPrintRaw>(
                GetCaseForPrintSql, new { PartijaID = id });

            return raw is null ? null : CaseForPrintMapper.Map(raw);
        }
    }
}
