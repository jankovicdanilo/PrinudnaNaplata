using PrinudnaNaplata.Models.Dtos.Court;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class CourtService : ICourtService
    {
        private readonly ICourtRepository courtRepository;
        private readonly ILogger<CourtService> logger;

        public CourtService(ICourtRepository courtRepository, ILogger<CourtService> logger)
        {
            this.courtRepository = courtRepository;
            this.logger = logger;
        }

        public async Task<Result<List<CourtResponseDto>>> GetAllAsync()
        {
            logger.LogDebug("Loading court list");

            var courtsDomain = await courtRepository.GetAllAsync();

            var result = new List<CourtResponseDto>();

            foreach (var court in courtsDomain)
            {
                result.Add(new CourtResponseDto
                    (
                        court.SudID,
                        court.Naziv,
                        court.Mjesto,
                        court.KratakNaziv,
                        court.KratakPuniNaziv
                    ));
            }

            logger.LogDebug("Loaded {CourtCount} courts", result.Count);

            return Result<List<CourtResponseDto>>.Ok(result);
        }
    }
}