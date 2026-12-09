using PrinudnaNaplata.Repositories.Implementations;
using PrinudnaNaplata.Repositories.Interfaces;
using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Services.Printing.Implementations
{
    public class CasePrintService : ICasePrintService
    {
        private readonly ICaseRepository caseRepository;
        private readonly IPrintTemplateProvider printTemplateProvider;
        private readonly IDocumentGenerator documentGenerator;
        private readonly ILogger<CasePrintService> logger;

        public CasePrintService(ICaseRepository caseRepository, IPrintTemplateProvider printTemplateProvider,
            IDocumentGenerator documentGenerator, ILogger<CasePrintService> logger)
        {
            this.caseRepository = caseRepository;
            this.printTemplateProvider = printTemplateProvider;
            this.documentGenerator = documentGenerator;
            this.logger = logger;
        }

        public async Task<Result<(byte[] Content, string FileName)>> GeneratePrintDocument(
        long partijaId, int clientId, string templateName)
        {
            logger.LogDebug("Generating print document for case {CaseId}, client {ClientId}, template {TemplateName}",
                partijaId, clientId, templateName);

            var caseData = await caseRepository.GetCaseForPrint(partijaId);
            if (caseData is null)
            {
                logger.LogWarning("Print failed: case {CaseId} not found", partijaId);
                return Result<(byte[] Content, string FileName)>.Fail(
                    "Case not found", "CASE_NOT_FOUND");
            }

            var templateResult = printTemplateProvider.GetTemplatePath(clientId, templateName);
            if (!templateResult.Success)
            {
                logger.LogWarning("Print failed for case {CaseId}: template {TemplateName} not found for client {ClientId}",
                    partijaId, templateName, clientId);
                return Result<(byte[] Content, string FileName)>.Fail(
                    templateResult.Message ?? "Template not found", "TEMPLATE_NOT_FOUND");
            }

            var tagValues = CasePrintTagMapper.ToTagDictionary(caseData);
            var content = documentGenerator.GenerateDocument(templateResult.Data!, tagValues);

            var templateDisplayName = Path.GetFileNameWithoutExtension(templateName);
            var fileName = $"{templateDisplayName} - {caseData.Ime} - {caseData.BrojPartije} - {DateTime.Today:dd.MM.yyyy}.docx";

            logger.LogInformation("Print document generated for case {CaseId} from template {TemplateName} ({Size} bytes)",
                partijaId, templateName, content.Length);

            return Result<(byte[] Content, string FileName)>.Ok((content, fileName));
        }
    }
}