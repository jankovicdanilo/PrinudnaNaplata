using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Services.Debtors
{
    public class DebtorUniquenessChecker
    {
        private readonly IDebtorRepository debtorRepository;
        private readonly ILogger<DebtorUniquenessChecker> logger;

        public DebtorUniquenessChecker(IDebtorRepository debtorRepository, ILogger<DebtorUniquenessChecker> logger)
        {
            this.debtorRepository = debtorRepository;
            this.logger = logger;
        }

        // Returns a failure when the code or JMBG is taken by another debtor, otherwise null.
        // excludeId is the debtor being edited, so it does not clash with itself.
        public async Task<Result<DebtorResponseDto>?> CheckAsync(DebtorUpsertRequestDto clean, int? excludeId)
        {
            if (await debtorRepository.CodeExistsAsync(clean.ZavedenKodPov, excludeId))
            {
                logger.LogWarning("Debtor save rejected: code already exists (debtor {DebtorId})", excludeId);
                return DuplicateCode();
            }

            if (clean.JMBG is not null && await debtorRepository.JmbgExistsAsync(clean.JMBG, excludeId))
            {
                logger.LogWarning("Debtor save rejected: JMBG already exists (debtor {DebtorId})", excludeId);
                return DuplicateJmbg();
            }

            return null;
        }

        // 2601 = duplicate key in a unique index, 2627 = unique constraint violation
        public static bool IsUniqueViolation(DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 2601 or 2627 };

        // The index name is in the SQL error text, so we can tell which rule was broken
        public static Result<DebtorResponseDto> FromUniqueViolation(DbUpdateException ex) =>
            ex.InnerException!.Message.Contains("IX_Duznici_JMBG") ? DuplicateJmbg() : DuplicateCode();

        private static Result<DebtorResponseDto> DuplicateCode() =>
            Result<DebtorResponseDto>.Fail(DebtorMessages.DuplicateCode, "DUPLICATE_CODE", ErrorType.Conflict);

        private static Result<DebtorResponseDto> DuplicateJmbg() =>
            Result<DebtorResponseDto>.Fail(DebtorMessages.DuplicateJmbg, "DUPLICATE_JMBG", ErrorType.Conflict);
    }
}
