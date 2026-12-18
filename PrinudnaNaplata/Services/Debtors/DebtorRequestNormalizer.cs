using PrinudnaNaplata.Models.Dtos.Debtor;

namespace PrinudnaNaplata.Services.Debtors
{
    public static class DebtorRequestNormalizer
    {
        public static DebtorUpsertRequestDto Normalize(DebtorUpsertRequestDto r) => r with
        {
            ZavedenKodPov = r.ZavedenKodPov.Trim(),
            Ime = r.Ime.Trim(),
            Mjesto = Clean(r.Mjesto),
            Adresa = Clean(r.Adresa),
            Prebivaliste = Clean(r.Prebivaliste),
            JMBG = Clean(r.JMBG),
            RegBroj = Clean(r.RegBroj),
            LicniBroj = Clean(r.LicniBroj),
            Reon = Clean(r.Reon),
            Nekretnina = Clean(r.Nekretnina),
            Vozila = Clean(r.Vozila),
            BrojeviRacuna = Clean(r.BrojeviRacuna),
            // The old app used 0 for "no employer", but the column is a foreign key
            PreduzeceId = r.PreduzeceId == 0 ? null : r.PreduzeceId
        };

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
