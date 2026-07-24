namespace PrinudnaNaplata.Models.Dtos.Case
{
    internal class CaseForPrintRaw
    {
        public long PartijaID { get; set; }
        public int DuznikID { get; set; }
        public string? BrojPartije { get; set; }
        public string? ResenjeBroj { get; set; }
        public DateTime? DugOd { get; set; }
        public DateTime? DugDo { get; set; }
        public decimal? IznosDuga { get; set; }
        public decimal? AdvTarifa { get; set; }
        public decimal? SudskeTakse { get; set; }
        public decimal? TrenutniDug { get; set; }
        public decimal? PlatioIznos { get; set; }
        public decimal? IznosPoPrigovoru { get; set; }
        public decimal? ATPoPrigovoru { get; set; }
        public decimal? TaksaPoPrigovoru { get; set; }
        public DateTime? PredatoDana { get; set; }
        public DateTime? DonetoDana { get; set; }
        public DateTime? PrimioDana { get; set; }
        public DateTime? OdlaganjeDo { get; set; }
        public string? Napomena { get; set; }
        public string? SpojenUIBroj { get; set; }
        public string? IVb { get; set; }
        public string? Pb { get; set; }
        public string? MalBroj { get; set; }

        public string? Ime { get; set; }
        public string? JMBG { get; set; }
        public string? RegBr { get; set; }
        public string? Adresa { get; set; }
        public string? Prebivaliste { get; set; }
        public string? Mjesto { get; set; }
        public string? ZavedenKodPov { get; set; }
        public string? LicniBroj { get; set; }
        public string? Nekretnina { get; set; }
        public string? Vozila { get; set; }
        public string? BrojeviRacuna { get; set; }
        public int? PreduzeceID { get; set; }

        public string? KlijentNaziv { get; set; }
        public string? Racun { get; set; }
        public string? Dokaz { get; set; }
        public string? PozvatiSeNa { get; set; }
        public decimal? PDVStopa { get; set; }
        public bool DodajPDVNaAdvTarifu { get; set; }

        public string? SudNaziv { get; set; }

        public string? PreduzeceNaziv { get; set; }
        public string? PreduzeceAdresa { get; set; }
        public string? PreduzecePIB { get; set; }
    }
}
