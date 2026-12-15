using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class CaseService : ICaseService
    {
        private readonly ICaseRepository caseRepository;
        private readonly CaseMapper caseMapper;
        private readonly ILogger<CaseService> logger;

        public CaseService(ICaseRepository caseRepository, CaseMapper caseMapper, ILogger<CaseService> logger)
        {
            this.caseRepository = caseRepository;
            this.caseMapper = caseMapper;
            this.logger = logger;
        }

        public async Task<Result<PagedResult<CaseListItemDto>>> GetAllAsync(CaseFilterDto filter)
        {
            logger.LogDebug("Loading case list");

            var pagedResult = await caseRepository.GetAllAsync(filter);

            return Result<PagedResult<CaseListItemDto>>.Ok(pagedResult);
        }

        public async Task<Result<CaseResponseDto?>> GetByIdAsync(int id)
        {
            logger.LogDebug("Loading case {CaseId}", id);

            var caseDomain = await caseRepository.GetByIdAsync(id);

            if (caseDomain == null)
            {
                logger.LogWarning("Case {CaseId} not found", id);
                return Result<CaseResponseDto?>.Fail($"Case with id {id} doesn't exist", "INVALID_ID", ErrorType.NotFound);
            }

            var result = caseMapper.ToResponseDto(caseDomain);

            if (!result.TrenutniDug.HasValue)
            {
                logger.LogDebug("Case {CaseId} has no stored total debt, calculating it", id);

                result.TrenutniDug =
                    (result.IznosPoPrigovoru ?? result.IznosDuga ?? 0) +
                    (result.ATPoPrigovoru ?? result.AdvTarifa ?? 0) +
                    (result.TaksaPoPrigovoru ?? result.SudskeTakse ?? 0);
            }

            return Result<CaseResponseDto?>.Ok(result);
        }

        public async Task<Result> QuickUpdateAsync(CaseQuickUpdateRequestDto request)
        {
            var caseDomain = await caseRepository.GetByIdAsync(request.PartijaID);

            if (caseDomain == null)
            {
                logger.LogWarning("Quick update failed: case {CaseId} not found", request.PartijaID);
                return Result.Fail($"Case with id {request.PartijaID} not found", "INVALID_ID", ErrorType.NotFound);
            }

            caseDomain.ResenjeBroj = request.ResenjeBroj;
            caseDomain.IVb = request.IVb;
            caseDomain.PredatoDana = request.PredatoDana;
            caseDomain.DonetoDana = request.DonetoDana;
            caseDomain.SudskeTakse = request.SudskeTakse;

            await caseRepository.UpdateAsync(caseDomain);

            logger.LogInformation("Case {CaseId} quick-updated", request.PartijaID);
            return Result.Ok();
        }

        public async Task<Result<CaseUpdateResponseDto>> UpdateAsync(CaseUpdateRequestDto request)
        {
            var caseDomain = caseMapper.ToDomain(request);

            var updated = await caseRepository.UpdateAsync(caseDomain);
            if (updated == null)
            {
                logger.LogWarning("Update failed: case {CaseId} not found", request.PartijaID);
                return Result<CaseUpdateResponseDto>.Fail($"Case with id {request.PartijaID} not found", "INVALID_ID", ErrorType.NotFound);
            }

            var result = caseMapper.ToUpdateResponseDto(updated);

            logger.LogInformation("Case {CaseId} updated", request.PartijaID);
            return Result<CaseUpdateResponseDto>.Ok(result);
        }
    }
}