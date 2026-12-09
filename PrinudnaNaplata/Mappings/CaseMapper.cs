using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Case;
using Riok.Mapperly.Abstractions;

namespace PrinudnaNaplata.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class CaseMapper
{
    public partial CaseResponseDto ToResponseDto(Partija source);
    public partial CaseUpdateResponseDto ToUpdateResponseDto(Partija source);

    [MapperIgnoreTarget(nameof(Partija.DuznikIme))]
    public partial Partija ToDomain(CaseUpdateRequestDto source);
}