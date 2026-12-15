using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Validators;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace PrinudnaNaplata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebtorController : BaseController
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
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id) => HandleResult(await debtorService.GetByIdAsync(id));

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] DebtorFilterDto filter)
        {
            var validation = await debtorFilterValidator.ValidateAsync(filter);
            if (!validation.IsValid)
            {
                return ValidationFailed(validation);
            }

            var result = await debtorService.GetAllAsync(filter);

            return Ok(result.Data); 
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] DebtorUpsertRequestDto request)
        {
            var validation = await debtorUpsertRequestValidator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                return ValidationFailed(validation);
            }

            var result = await debtorService.CreateAsync(request);

            return HandleCreated(await debtorService.CreateAsync(request), d => $"/api/debtor/{d.DuznikID}");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DebtorUpsertRequestDto request)
        {
            var validation = await debtorUpsertRequestValidator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                return ValidationFailed(validation);
            }
                
            var result = await debtorService.UpdateAsync(id, request);

            return HandleResult(result);
        }
    }
}
