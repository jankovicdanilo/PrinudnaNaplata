using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Client;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository clientRepository;
        private readonly ClientMapper clientMapper;
        private readonly ILogger<ClientService> logger;

        public ClientService(IClientRepository clientRepository, ClientMapper clientMapper, ILogger<ClientService> logger)
        {
            this.clientRepository = clientRepository;
            this.clientMapper = clientMapper;
            this.logger = logger;
        }

        public async Task<Result<List<ClientListResponseDto>>> GetAllAsync()
        {
            logger.LogDebug("Loading client list");

            var clientsDomain = await clientRepository.GetAllAsync();

            var result = clientMapper.ToDtoList(clientsDomain);

            logger.LogDebug("Loaded {ClientCount} clients", result.Count);

            return Result<List<ClientListResponseDto>>.Ok(result);
        }
    }
}