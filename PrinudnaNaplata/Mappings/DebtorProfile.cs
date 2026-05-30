using AutoMapper;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;

namespace PrinudnaNaplata.Mappings
{
    public class DebtorProfile : Profile
    {
        public DebtorProfile()
        {
            CreateMap<Duznik, DebtorResponseDto>().ReverseMap();
        }
    }
}
