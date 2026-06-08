namespace PrinudnaNaplata.Models.Dtos.Case
{
    public class CaseQuickUpdateRequestDto
    {
        public int PartijaID { get; set; }
        public string? ResenjeBroj { get; set; }
        public string? IVb { get; set; }
        public DateTime? PredatoDana { get; set; }
        public DateTime? DonetoDana { get; set; }
        public decimal? SudskeTakse { get; set; }
    }
}
