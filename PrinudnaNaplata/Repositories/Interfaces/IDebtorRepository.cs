using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Repositories.Interfaces
{
    public interface IDebtorRepository
    {
        Task<PagedResult<DebtorListItemDto>> GetAllAsync(DebtorFilterDto filter);
        Task<Duznik?> GetByIdAsync(int id);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<Duznik> CreateAsync(Duznik debtor);
        Task<Duznik?> UpdateAsync(Duznik debtor);
        Task<bool> JmbgExistsAsync(string jmbg, int? exludeId);
    }
}
