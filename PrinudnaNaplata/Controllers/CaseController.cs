using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Models.Dtos.Debtor;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : ControllerBase
    {
        private readonly ICaseService caseService;
        private readonly ICasePrintService casePrintService;
        private readonly IPrintTemplateProvider printTemplateProvider;

        public CaseController(ICaseService caseService, ICasePrintService casePrintService,
            IPrintTemplateProvider printTemplateProvider)
        {
            this.caseService = caseService;
            this.casePrintService = casePrintService;
            this.printTemplateProvider = printTemplateProvider;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var result = await caseService.GetByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(new { result.Message, result.ErrorCode });
            }

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] CaseFilterDto filter)
        {
            var result = await caseService.GetAllAsync(filter);

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromBody] CaseUpdateRequestDto request)
        {
            var result = await caseService.UpdateAsync(request);

            if (!result.Success)
            {
                return BadRequest(new { result.Message, result.ErrorCode });
            }

            return Ok(result);
        }

        [HttpPatch]
        public async Task<IActionResult> QuickUpdateAsync([FromBody] CaseQuickUpdateRequestDto request)
        {
            var result = await caseService.QuickUpdateAsync(request);

            if (!result.Success)
            {
                return NotFound(new { result.Message, result.ErrorCode });
            }

            return Ok(result);
        }

        [HttpGet("{id}/print")]
        [AllowAnonymous]
        public async Task<IActionResult> Print(long id, [FromQuery] int clientId, [FromQuery] string template)
        {
            var result = await casePrintService.GeneratePrintDocument(id, clientId, template);
            if (!result.Success)
            {
                return NotFound(new { result.Message, result.ErrorCode });
            }

            var (content, fileName) = result.Data;

            return File(content, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }

        [HttpGet("{id}/print-templates")]
        public async Task<IActionResult> GetPrintTemplates(long id, [FromQuery] int clientId)
        {
            var templates = printTemplateProvider.GetAvailableTemplates(clientId);

            return Ok(new { data = templates });
        }
    }
}
