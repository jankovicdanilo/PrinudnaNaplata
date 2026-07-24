using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Services.Printing.Interfaces
{
    public interface ICasePrintService
    {
        Task<Result<(byte[] Content, string FileName)>> GeneratePrintDocument
            (long partijaId, int clientId, string templateName);
    }
}
