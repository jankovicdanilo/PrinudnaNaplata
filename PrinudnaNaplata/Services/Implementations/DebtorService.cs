using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository debtorRepository;
        private readonly DebtorMapper debtorMapper;
        private readonly ILogger<DebtorService> logger;

        public DebtorService(IDebtorRepository debtorRepository, DebtorMapper debtorMapper, ILogger<DebtorService> logger)
        {
            this.debtorRepository = debtorRepository;
            this.debtorMapper = debtorMapper;
            this.logger = logger;
        }

        public async Task<Result<DebtorResponseDto>> GetByIdAsync(int id)
        {
            logger.LogDebug("Loading debtor {DebtorId}", id);

            var debtorDomain = await debtorRepository.GetByIdAsync(id);

            if (debtorDomain == null)
            {
                logger.LogWarning("Debtor {DebtorId} not found", id);
                return Result<DebtorResponseDto>.Fail($"Debtor with id {id} not found", "INVALID_ID");
            }

            var result = debtorMapper.ToResponseDto(debtorDomain);

            return Result<DebtorResponseDto>.Ok(result);
        }

        public async Task<Result<PagedResult<DebtorListItemDto>>> GetAllAsync(DebtorFilterDto filter)
        {
            logger.LogDebug("Loading debtor list");

            var pagedResult = await debtorRepository.GetAllAsync(filter);

            return Result<PagedResult<DebtorListItemDto>>.Ok(pagedResult);
        }
    }
}