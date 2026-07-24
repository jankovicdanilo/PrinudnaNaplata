using AutoMapper;
using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Case;

namespace PrinudnaNaplata.Mappings
{
    public class CaseProfile : Profile
    {
        public CaseProfile()
        {
            CreateMap<Partija, CaseResponseDto>().ReverseMap();
            CreateMap<Partija, CaseUpdateRequestDto>().ReverseMap();
            CreateMap<Partija, CaseUpdateResponseDto>().ReverseMap();
        }
    }
}
