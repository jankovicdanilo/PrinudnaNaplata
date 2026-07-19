using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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

        public DebtorController(IDebtorService debtorService, DebtorFilterValidator debtorFilterValidator)
        {
            this.debtorService = debtorService;
            this.debtorFilterValidator = debtorFilterValidator;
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
    }
}
