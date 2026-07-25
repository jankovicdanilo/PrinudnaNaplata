using PrinudnaNaplata.Models.Dtos.Case;

namespace PrinudnaNaplata.Services.Printing.Implementations
{
    public class CaseForPrintMapper
    {
        public static CaseForPrintDto Map(CaseForPrintRaw r)
        {
            var iznosDuga = r.IznosPoPrigovoru ?? r.IznosDuga;
            var advTarifa = r.ATPoPrigovoru ?? r.AdvTarifa;
            var sudskeTakse = r.TaksaPoPrigovoru ?? r.SudskeTakse;
            var pdvStopa = r.PDVStopa ?? 0m;

            decimal? advTarifaBezPdv = advTarifa.HasValue
                ? Math.Round(advTarifa.Value / (1 + pdvStopa), 2)
                : null;
            decimal? advTarifaPdv = advTarifa.HasValue
                ? Math.Round(advTarifa.Value / (1 + pdvStopa) * pdvStopa, 2)
                : null;

            var ukupanDug = Math.Round((sudskeTakse ?? 0) + (advTarifa ?? 0) + (iznosDuga ?? 0), 2);

            return new CaseForPrintDto
            {
                PartijaID = r.PartijaID,
                DuznikID = r.DuznikID,
                BrojPartije = r.BrojPartije ?? "",
                ResenjeBroj = r.ResenjeBroj ?? "",
                DugOd = FormatDate(r.DugOd),
                DugDo = FormatDate(r.DugDo),
                IznosDuga = iznosDuga?.ToString() ?? "",
                AdvTarifaBezPdv = advTarifaBezPdv?.ToString() ?? "",
                AdvTarifaPdv = advTarifaPdv?.ToString() ?? "",
                AdvTarifaSaPdv = advTarifa?.ToString() ?? "",
                SudskeTakse = sudskeTakse?.ToString() ?? "",
                TrenutniDug = r.TrenutniDug?.ToString() ?? "",
                PlatioIznos = r.PlatioIznos?.ToString() ?? "",
                PredatoDana = FormatDate(r.PredatoDana),
                DonetoDana = FormatDate(r.DonetoDana),
                PrimioDana = FormatDate(r.PrimioDana),
                Napomena = r.Napomena ?? "",
                SpojenUIBroj = r.SpojenUIBroj ?? "",
                IVb = r.IVb ?? "",
                Pb = r.Pb ?? "",
                Ime = r.Ime ?? "",
                UkupanDug = ukupanDug.ToString(),
                DugAdv = Math.Round(advTarifa ?? 0, 2).ToString(),
                DugPov = Math.Round(iznosDuga ?? 0, 2).ToString(),
                SudNaziv = r.SudNaziv ?? "",
                JMBG = r.JMBG ?? "",
                RegBr = r.RegBr ?? "",
                Adresa = r.Adresa ?? "",
                Prebivaliste = string.IsNullOrEmpty(r.Prebivaliste)
                ? ""
                : $", sa prebivalištem {r.Prebivaliste}",
                Mjesto = r.Mjesto ?? "",
                JMBGRegBr = !string.IsNullOrEmpty(r.JMBG) ? r.JMBG : (r.RegBr ?? ""),
                KlijentNaziv = r.KlijentNaziv ?? "",
                Racun = r.Racun ?? "",
                ZavedenKodPov = r.ZavedenKodPov ?? "",
                OsnovniDug = iznosDuga.HasValue ? Math.Round(iznosDuga.Value, 2).ToString() : "",
                AdvTarifaPredlog = r.AdvTarifa.HasValue ? Math.Round(r.AdvTarifa.Value, 2).ToString() : "",
                LicniBroj = r.LicniBroj ?? "",
                Nekretnina = r.Nekretnina ?? "",
                PreduzeceNaziv = r.PreduzeceNaziv ?? "",
                PreduzeceAdresa = r.PreduzeceAdresa ?? "",
                PreduzecePIB = r.PreduzecePIB ?? "",
                Vozila = r.Vozila ?? "",
                Dokaz = BuildDokaz(r),
                PozvatiSeNa = r.PozvatiSeNa ?? "",
                SpisakFirmi = BuildSpisakFirmi(r),
                OdlaganjeDo = FormatDate(r.OdlaganjeDo),
                I_Iv_br = FirstNonEmpty(r.Pb, r.MalBroj, r.ResenjeBroj, r.IVb)
            };
        }

        private static string FormatDate(DateTime? d) => 
            (d.HasValue ? $"{d.Value:dd.MM.yyyy}." : "");

        private static string BuildDokaz(CaseForPrintRaw r)
        {
            var dokaz = string.IsNullOrEmpty(r.Dokaz) ? "Kartica br." : r.Dokaz;
            var suffix = dokaz.StartsWith("Ra", StringComparison.OrdinalIgnoreCase)
                ? r.BrojeviRacuna
                : r.ZavedenKodPov;
            return $"{dokaz} {suffix}".Trim();
        }

        private static string BuildSpisakFirmi(CaseForPrintRaw r)
        {
            if (string.IsNullOrEmpty(r.PreduzeceNaziv))
            {
                return "";
            }

            return $"{r.PreduzeceNaziv}, {r.PreduzeceAdresa}, {r.PreduzecePIB}";
        }

        private static string FirstNonEmpty(params string?[] values) =>
            (values.FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? "");
    }
}
