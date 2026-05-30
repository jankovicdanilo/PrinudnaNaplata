using AutoMapper;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class CaseService : ICaseService
    {
        private readonly ICaseRepository caseRepository;
        private readonly IMapper mapper;

        public CaseService(ICaseRepository caseRepository, IMapper mapper)
        {
            this.caseRepository = caseRepository;
            this.mapper = mapper;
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

            var result = mapper.Map<CaseResponseDto>(caseDomain);

            if (!result.TrenutniDug.HasValue)
            {
                result.TrenutniDug =
                    (result.IznosPoPrigovoru ?? result.IznosDuga ?? 0) +
                    (result.ATPoPrigovoru ?? result.AdvTarifa ?? 0) +
                    (result.TaksaPoPrigovoru ?? result.SudskeTakse ?? 0);
            }

            return Result<CaseResponseDto?>.Ok(result);
        }
    }
}
