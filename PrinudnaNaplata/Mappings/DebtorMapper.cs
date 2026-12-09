using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;
using Riok.Mapperly.Abstractions;

namespace PrinudnaNaplata.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DebtorMapper
{
    public partial DebtorResponseDto ToResponseDto(Duznik source);
}