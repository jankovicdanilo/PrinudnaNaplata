using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Client;
using Riok.Mapperly.Abstractions;

namespace PrinudnaNaplata.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ClientMapper
{
    public partial ClientListResponseDto ToDto(Klijent source);
    public partial List<ClientListResponseDto> ToDtoList(List<Klijent> source);
}