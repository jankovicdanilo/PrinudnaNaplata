namespace PrinudnaNaplata.Services.Debtors
{
    public static class DebtorMessages
    {
        public static string NotFound(int id) => $"Dužnik sa ID-jem {id} nije pronađen.";

        public const string DuplicateCode = "Zaveden kod pov. već postoji.";
        public const string DuplicateJmbg = "Dužnik sa ovim JMBG-om već postoji.";
    }
}
