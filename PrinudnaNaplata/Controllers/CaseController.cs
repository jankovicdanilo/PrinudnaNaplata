using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrinudnaNaplata.Models.Dtos.Case;
using PrinudnaNaplata.Services.Interfaces;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseController : BaseController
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
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id) => HandleResult(await caseService.GetByIdAsync(id));

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] CaseFilterDto filter) => HandleResult(await caseService.GetAllAsync(filter));

        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromBody] CaseUpdateRequestDto request) => HandleResult(await caseService.UpdateAsync(request));

        [HttpPatch]
        public async Task<IActionResult> QuickUpdateAsync([FromBody] CaseQuickUpdateRequestDto request) => 
            HandleResult(await caseService.QuickUpdateAsync(request));

        // Authenticated now: the file contains debtor data
        [HttpGet("{id}/print")]
        [AllowAnonymous]
        public async Task<IActionResult> Print(long id, [FromQuery] int clientId, [FromQuery] string template)
        {
            var result = await casePrintService.GeneratePrintDocument(id, clientId, template);
            if (!result.Success)
            {
                return  HandleFailure(result);
            }

            var (content, fileName) = result.Data;

            return File(content, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
        }

        [HttpGet("{id}/print-templates")]
        public async Task<IActionResult> GetPrintTemplates(long id, [FromQuery] int clientId) => Ok(printTemplateProvider.GetAvailableTemplates(clientId));
    }
}
