using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Debtors;

namespace PrinudnaNaplata.Services.Implementations
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository debtorRepository;
        private readonly DebtorMapper debtorMapper;
        private readonly DebtorUniquenessChecker uniquenessChecker;
        private readonly ILogger<DebtorService> logger;

        public DebtorService(
            IDebtorRepository debtorRepository,
            DebtorMapper debtorMapper,
            DebtorUniquenessChecker uniquenessChecker,
            ILogger<DebtorService> logger)
        {
            this.debtorRepository = debtorRepository;
            this.debtorMapper = debtorMapper;
            this.uniquenessChecker = uniquenessChecker;
            this.logger = logger;
        }

        public async Task<Result<DebtorResponseDto>> GetByIdAsync(int id)
        {
            logger.LogDebug("Loading debtor {DebtorId}", id);

            var debtor = await debtorRepository.GetByIdAsync(id);
            if (debtor == null)
            {
                logger.LogWarning("Debtor {DebtorId} not found", id);
                return NotFound(id);
            }

            return Result<DebtorResponseDto>.Ok(debtorMapper.ToResponseDto(debtor));
        }

        public async Task<Result<PagedResult<DebtorListItemDto>>> GetAllAsync(DebtorFilterDto filter)
        {
            logger.LogDebug("Loading debtor list");

            var pagedResult = await debtorRepository.GetAllAsync(filter);

            return Result<PagedResult<DebtorListItemDto>>.Ok(pagedResult);
        }

        public async Task<Result<DebtorResponseDto>> CreateAsync(DebtorUpsertRequestDto request)
        {
            var clean = DebtorRequestNormalizer.Normalize(request);

            var conflict = await uniquenessChecker.CheckAsync(clean, excludeId: null);
            if (conflict is not null)
                return conflict;

            var debtor = debtorMapper.ToDomain(clean);

            try
            {
                await debtorRepository.CreateAsync(debtor);
            }
            catch (DbUpdateException ex) when (DebtorUniquenessChecker.IsUniqueViolation(ex))
            {
                logger.LogWarning("Debtor create rejected by a unique index");
                return DebtorUniquenessChecker.FromUniqueViolation(ex);
            }

            logger.LogInformation("Debtor {DebtorId} created", debtor.DuznikID);

            return Result<DebtorResponseDto>.Ok(debtorMapper.ToResponseDto(debtor));
        }

        public async Task<Result<DebtorResponseDto>> UpdateAsync(int id, DebtorUpsertRequestDto request)
        {
            var clean = DebtorRequestNormalizer.Normalize(request);

            var conflict = await uniquenessChecker.CheckAsync(clean, excludeId: id);
            if (conflict is not null)
                return conflict;

            var debtor = debtorMapper.ToDomain(clean);
            debtor.DuznikID = id;

            try
            {
                var updated = await debtorRepository.UpdateAsync(debtor);
                if (updated == null)
                {
                    logger.LogWarning("Debtor update failed: debtor {DebtorId} not found", id);
                    return NotFound(id);
                }

                logger.LogInformation("Debtor {DebtorId} updated", id);

                return Result<DebtorResponseDto>.Ok(debtorMapper.ToResponseDto(updated));
            }
            catch (DbUpdateException ex) when (DebtorUniquenessChecker.IsUniqueViolation(ex))
            {
                logger.LogWarning("Debtor {DebtorId} update rejected by a unique index", id);
                return DebtorUniquenessChecker.FromUniqueViolation(ex);
            }
        }

        private static Result<DebtorResponseDto> NotFound(int id) =>
            Result<DebtorResponseDto>.Fail(DebtorMessages.NotFound(id), "INVALID_ID", ErrorType.NotFound);
    }
}