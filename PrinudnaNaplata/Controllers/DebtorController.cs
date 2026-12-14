using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Validators;

namespace PrinudnaNaplata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebtorController : ControllerBase
    {
        private readonly IDebtorService debtorService;
        private readonly DebtorFilterValidator debtorFilterValidator;
        private readonly DebtorUpsertRequestValidator debtorUpsertRequestValidator;

        public DebtorController(IDebtorService debtorService, DebtorFilterValidator debtorFilterValidator, DebtorUpsertRequestValidator debtorUpsertRequestValidator)
        {
            this.debtorService = debtorService;
            this.debtorFilterValidator = debtorFilterValidator;
            this.debtorUpsertRequestValidator = debtorUpsertRequestValidator;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var result = await debtorService.GetByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { result.Message, result.ErrorCode });
            }

            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllAsync([FromQuery] DebtorFilterDto filter)
        {
            var validationResult = await debtorFilterValidator.ValidateAsync(filter);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var result = await debtorService.GetAllAsync(filter);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] DebtorUpsertRequestDto request)
        {
            var validation = await debtorUpsertRequestValidator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                return BadRequest(ValidationBody(validation));
            }

            var result = await debtorService.CreateAsync(request);
            if (!result.Success)
            { 
                return Failure(result.ErrorCode, result); 
            }

            return Created($"/api/debtor/{result.Data!.DuznikID}", result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DebtorUpsertRequestDto request)
        {
            var validation = await debtorUpsertRequestValidator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                return BadRequest(ValidationBody(validation));
            }
                
            var result = await debtorService.UpdateAsync(id, request);
            if (!result.Success)
            {
                return Failure(result.ErrorCode, result);
            }
                
            return Ok(result);
        }

        private IActionResult Failure(string? errorCode, object body) => errorCode switch
        {
            "INVALID_ID" => NotFound(body),
            "DUPLICATE_CODE" => Conflict(body),
            _ => BadRequest(body)
        };

        // Same envelope as the other responses
        private static object ValidationBody(FluentValidation.Results.ValidationResult validation) => new
        {
            data = (object?)null,
            success = false,
            message = "Validation failed",
            errorCode = "VALIDATION_ERROR",
            errors = validation.Errors.Select(e => e.ErrorMessage).ToList()
        };
    }
}
