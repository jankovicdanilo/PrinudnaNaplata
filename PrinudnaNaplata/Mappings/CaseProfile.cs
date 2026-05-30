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
        }
    }
}
