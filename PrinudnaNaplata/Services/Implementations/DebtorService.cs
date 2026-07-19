using AutoMapper;
using MailKit.Net.Imap;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository debtorRepository;
        private readonly IMapper mapper;

        public DebtorService(IDebtorRepository debtorRepository, IMapper mapper)
        {
            this.debtorRepository = debtorRepository;
            this.mapper = mapper;
        }
        public async Task<Result<DebtorResponseDto>> GetByIdAsync(int id)
        {
            var debtorDomain = await debtorRepository.GetByIdAsync(id);

            if(debtorDomain == null)
            {
                return Result<DebtorResponseDto>.Fail($"Debtor with id {id} not found", "INVALID_ID");
            }

            var result = mapper.Map<DebtorResponseDto>(debtorDomain);

            return Result<DebtorResponseDto>.Ok(result);
        }

        public async Task<Result<PagedResult<DebtorListItemDto>>> GetAllAsync(DebtorFilterDto filter)
        {
            var pagedResult = await debtorRepository.GetAllAsync(filter);

            return Result<PagedResult<DebtorListItemDto>>.Ok(pagedResult);
        }
    }
}
