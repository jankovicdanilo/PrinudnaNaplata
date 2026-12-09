using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;
using static Dapper.SqlMapper;

namespace PrinudnaNaplata.Services.Implementations
{
    public class CaseService : ICaseService
    {
        private readonly ICaseRepository caseRepository;
        private readonly CaseMapper caseMapper;

        public CaseService(ICaseRepository caseRepository, CaseMapper caseMapper)
        {
            this.caseRepository = caseRepository;
            this.caseMapper = caseMapper;
        }

        public async Task<Result<PagedResult<CaseListItemDto>>> GetAllAsync(CaseFilterDto filter)
        {
            var pagedResult = await caseRepository.GetAllAsync(filter);

            return Result<PagedResult<CaseListItemDto>>.Ok(pagedResult);
        }

        public async Task<Result<CaseResponseDto?>> GetByIdAsync(int id)
        {
            var caseDomain = await caseRepository.GetByIdAsync(id);

            if(caseDomain == null)
            {
                return Result<CaseResponseDto?>.Fail($"Case with id {id} doesn't exist", "INVALID_ID");
            }

            var result = caseMapper.ToResponseDto(caseDomain);

            if (!result.TrenutniDug.HasValue)
            {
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

            if(caseDomain == null)
            {
                return Result.Fail($"Case with id {request.PartijaID} not found", "INVALID_ID");
            }

            caseDomain.ResenjeBroj = request.ResenjeBroj;
            caseDomain.IVb = request.IVb;
            caseDomain.PredatoDana = request.PredatoDana;
            caseDomain.DonetoDana = request.DonetoDana;
            caseDomain.SudskeTakse = request.SudskeTakse;

            await caseRepository.UpdateAsync(caseDomain);

            return Result.Ok();
        }

        public async Task<Result<CaseUpdateResponseDto>> UpdateAsync(CaseUpdateRequestDto request)
        {
            var caseDomain = caseMapper.ToDomain(request);

            var updated = await caseRepository.UpdateAsync(caseDomain);
            if(updated == null)
            {
                return Result<CaseUpdateResponseDto>.Fail($"Case with id {request.PartijaID} not found", "INVALID_ID");
            }

            var result = caseMapper.ToUpdateResponseDto(caseDomain);

            return Result<CaseUpdateResponseDto>.Ok(result);
        }
    }
}
