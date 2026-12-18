using PrinudnaNaplata.Domain;
using PrinudnaNaplata.Models.Dtos.Debtor;
using Riok.Mapperly.Abstractions;

namespace PrinudnaNaplata.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class DebtorMapper
{
    [MapProperty(nameof(Duznik.RegBr), nameof(DebtorResponseDto.RegBroj))]
    public partial DebtorResponseDto ToResponseDto(Duznik source);

    [MapperIgnoreTarget(nameof(Duznik.DuznikID))]
    [MapperIgnoreTarget(nameof(Duznik.Oznacen))]
    [MapperIgnoreTarget(nameof(Duznik.UkupnoDugovanje))]
    [MapperIgnoreTarget(nameof(Duznik.ZaposlenKod))]
    [MapperIgnoreTarget(nameof(Duznik.DugOd))]
    [MapperIgnoreTarget(nameof(Duznik.DugDo))]
    [MapProperty(nameof(DebtorUpsertRequestDto.RegBroj), nameof(Duznik.RegBr))]
    public partial Duznik ToDomain(DebtorUpsertRequestDto request);
}