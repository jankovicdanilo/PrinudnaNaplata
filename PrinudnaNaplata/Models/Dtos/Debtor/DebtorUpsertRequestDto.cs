using DocumentFormat.OpenXml.Bibliography;

namespace PrinudnaNaplata.Models.Dtos.Debtor
{
    public record DebtorUpsertRequestDto
    {
        public string ZavedenKodPov { get; init; } = string.Empty;
        public string Ime { get; init; } = string.Empty;
        public string? Mjesto { get; init; }
        public string? Adresa { get; init; }
        public string? Prebivaliste { get; init; }
        public string? JMBG { get; init; }
        public string? RegBroj { get; init; }
        public string? LicniBroj { get; init; }
        public int? PreduzeceId { get; init; }
        public string? Reon { get; init; }
        public string? Nekretnina { get; init; }
        public string? Vozila { get; init; }
        public string? BrojeviRacuna { get; init; }
        public bool Nepoznat { get; init; }
        public bool Umro { get; init; }
        public bool Penzioner { get; init; }
        public bool? PravnoLice { get; init;  }
    }
}
