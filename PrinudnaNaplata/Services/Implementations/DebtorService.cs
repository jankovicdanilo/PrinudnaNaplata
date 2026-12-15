using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PrinudnaNaplata.Mappings;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class DebtorService : IDebtorService
    {
        private readonly IDebtorRepository debtorRepository;
        private readonly DebtorMapper debtorMapper;
        private readonly ILogger<DebtorService> logger;

        public DebtorService(IDebtorRepository debtorRepository, DebtorMapper debtorMapper, ILogger<DebtorService> logger)
        {
            this.debtorRepository = debtorRepository;
            this.debtorMapper = debtorMapper;
            this.logger = logger;
        }

        public async Task<Result<DebtorResponseDto>> GetByIdAsync(int id)
        {
            logger.LogDebug("Loading debtor {DebtorId}", id);

            var debtorDomain = await debtorRepository.GetByIdAsync(id);

            if (debtorDomain == null)
            {
                logger.LogWarning("Debtor {DebtorId} not found", id);
                return Result<DebtorResponseDto>.Fail($"Debtor with id {id} not found", "INVALID_ID", ErrorType.NotFound);
            }

            var result = debtorMapper.ToResponseDto(debtorDomain);

            return Result<DebtorResponseDto>.Ok(result);
        }

        public async Task<Result<PagedResult<DebtorListItemDto>>> GetAllAsync(DebtorFilterDto filter)
        {
            logger.LogDebug("Loading debtor list");

            var pagedResult = await debtorRepository.GetAllAsync(filter);

            return Result<PagedResult<DebtorListItemDto>>.Ok(pagedResult);
        }

        public async Task<Result<DebtorResponseDto>> CreateAsync(DebtorUpsertRequestDto request)
        {
            var clean = Normalize(request);

            if(await debtorRepository.CodeExistsAsync(clean.ZavedenKodPov))
            {
                logger.LogWarning("Debtor create rejected: code already exists.");
                return DuplicateCode();
            }

            var debtor = debtorMapper.ToDomain(clean);

            try
            {
                await debtorRepository.CreateAsync(debtor);
            }
            catch(DbUpdateException ex) when (IsUnqiueViolation(ex))
            {
                logger.LogWarning("Debtor create rejected by unique index: code already exists");
                return DuplicateCode();
            }

            logger.LogInformation("Debtor {DebtorId} created", debtor.DuznikID);

            var result = debtorMapper.ToResponseDto(debtor);

            return Result<DebtorResponseDto>.Ok(result);
        }

        public async Task<Result<DebtorResponseDto>> UpdateAsync(int id, DebtorUpsertRequestDto request)
        {
            var clean = Normalize(request);
            if(await debtorRepository.CodeExistsAsync(clean.ZavedenKodPov, excludeId: id))
            {
                logger.LogWarning("Debtor {DebtorId} update rejected: code already exists", id);
                return DuplicateCode();
            }

            var debtor = debtorMapper.ToDomain(clean);
            debtor.DuznikID = id;

            try
            {
                var updated = await debtorRepository.UpdateAsync(debtor);
                if(updated == null)
                {
                    logger.LogWarning("Debtor update failed: debtor {DebtorId} not found", id);
                    return Result<DebtorResponseDto>.Fail($"Debtor with id {id} not found", "INVALID_ID", ErrorType.NotFound);
                }

                logger.LogInformation("Debtor {DebtorId} updated", id);

                var result = debtorMapper.ToResponseDto(updated);

                return Result<DebtorResponseDto>.Ok(result);
            }
            catch(DbUpdateException ex) when (IsUnqiueViolation (ex))
            {
                logger.LogWarning("Debtor {DebtorId} update rejected by unique index: code already exists", id);
                return DuplicateCode();
            }
        }

        // 2601 = duplicate key in a unique index, 2627 = unique constraint violation
        private static bool IsUnqiueViolation(DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 2601 or 2627 };

        private static Result<DebtorResponseDto> DuplicateCode() =>
            Result<DebtorResponseDto>.Fail("A debtor with this code already exists", "DUPLICATE_CODE", ErrorType.Conflict);

        private static DebtorUpsertRequestDto Normalize(DebtorUpsertRequestDto r) => r with
        {
            ZavedenKodPov = r.ZavedenKodPov.Trim(),
            Ime = r.Ime.Trim(),
            Mjesto = Clean(r.Mjesto),
            Adresa = Clean(r.Adresa),
            Prebivaliste = Clean(r.Prebivaliste),
            JMBG = Clean(r.JMBG),
            RegBroj = Clean(r.RegBroj),
            LicniBroj = Clean(r.LicniBroj),
            Reon = Clean(r.Reon),
            Nekretnina = Clean(r.Nekretnina),
            Vozila = Clean(r.Vozila),
            BrojeviRacuna = Clean(r.BrojeviRacuna),
            // The old app used 0 for "no employer", but the column is a foreign key
            PreduzeceId = r.PreduzeceId == 0 ? null : r.PreduzeceId
        };

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}