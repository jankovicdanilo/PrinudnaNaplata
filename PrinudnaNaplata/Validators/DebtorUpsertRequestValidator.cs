using FluentValidation;
using PrinudnaNaplata.Models.Dtos.Debtor;

namespace PrinudnaNaplata.Validators
{
    public class DebtorUpsertRequestValidator : AbstractValidator<DebtorUpsertRequestDto>
    {
        public DebtorUpsertRequestValidator()
        {
            RuleFor(x => x.ZavedenKodPov)
                .NotEmpty().WithMessage("Zaveden kod pov. je obavezno polje.")
                .MaximumLength(100).WithMessage("Zaveden kod pov. može imati najviše 100 karaktera.");
            RuleFor(x => x.Ime)
                .NotEmpty().WithMessage("Ime je obavezno polje.")
                .MaximumLength(200).WithMessage("Ime može imati najviše 200 karaktera.");

            RuleFor(x => x.JMBG)
                .Matches(@"^\d{13}$").WithMessage("JMBG mora imati tačno 13 cifara.")
                .When(x => !string.IsNullOrWhiteSpace(x.JMBG));

            RuleFor(x => x.PreduzeceId)
                .GreaterThanOrEqualTo(0).WithMessage("Nevažeći identifikator preduzeća.")
                .When(x => x.PreduzeceId.HasValue);
        }
    }
}
