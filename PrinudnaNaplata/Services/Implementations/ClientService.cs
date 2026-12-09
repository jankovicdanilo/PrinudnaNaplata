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

        public ClientService(IClientRepository clientRepository, ClientMapper clientMapper)
        {
            this.clientRepository = clientRepository;
            this.clientMapper = clientMapper;
        }

        public async Task<Result<List<ClientListResponseDto>>> GetAllAsync()
        {
            var clientsDomain = await clientRepository.GetAllAsync();

            var result = clientMapper.ToDtoList(clientsDomain);

            return Result<List<ClientListResponseDto>>.Ok(result);
        }
    }
}
