using FluentValidation;
using PrinudnaNaplata.Models.Dtos.Debtor;

namespace PrinudnaNaplata.Validators
{
    public class DebtorUpsertRequestValidator : AbstractValidator<DebtorUpsertRequestDto>
    {
        public DebtorUpsertRequestValidator()
        {
            RuleFor(x => x.ZavedenKodPov).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Ime).NotEmpty().MaximumLength(200);

            RuleFor(x => x.JMBG)
                .Matches(@"^\d{13}$").WithMessage("JMBG must have exactly 13 digits.")
                .When(x => !string.IsNullOrWhiteSpace(x.JMBG));

            RuleFor(x => x.PreduzeceId)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PreduzeceId.HasValue);
        }
    }
}
