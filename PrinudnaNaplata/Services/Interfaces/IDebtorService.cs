using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Services.Interfaces
{
    public interface IDebtorService
    {
        Task<Result<PagedResult<DebtorListItemDto>>> GetAllAsync(DebtorFilterDto filter);
        Task<Result<DebtorResponseDto>> GetByIdAsync(int id);
        Task<Result<DebtorResponseDto>> CreateAsync(DebtorUpsertRequestDto request);
        Task<Result<DebtorResponseDto>> UpdateAsync(int id, DebtorUpsertRequestDto request);
    }
}
