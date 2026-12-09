using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Repositories.Interfaces
{
    public interface ICaseRepository
    {
        Task<PagedResult<CaseListItemDto>> GetAllAsync(CaseFilterDto filter);
        Task<Partija?> GetByIdAsync(int id);
        Task<Partija?> UpdateAsync(Partija request);
        Task<CaseForPrintDto?> GetCaseForPrint(long id);
    }
}
