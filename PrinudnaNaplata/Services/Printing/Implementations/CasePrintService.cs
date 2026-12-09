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

        public CasePrintService(ICaseRepository caseRepository, IPrintTemplateProvider printTemplateProvider,
            IDocumentGenerator documentGenerator)
        {
            this.caseRepository = caseRepository;
            this.printTemplateProvider = printTemplateProvider;
            this.documentGenerator = documentGenerator;
        }

        public async Task<Result<(byte[] Content, string FileName)>> GeneratePrintDocument(
        long partijaId, int clientId, string templateName)
        {
            var caseData = await caseRepository.GetCaseForPrint(partijaId);
            if (caseData is null)
                return Result<(byte[] Content, string FileName)>.Fail(
                    "Case not found", "CASE_NOT_FOUND");

            var templateResult = printTemplateProvider.GetTemplatePath(clientId, templateName);
            if (!templateResult.Success)
                return Result<(byte[] Content, string FileName)>.Fail(
                    templateResult.Message ?? "Template not found", "TEMPLATE_NOT_FOUND");

            var tagValues = CasePrintTagMapper.ToTagDictionary(caseData);
            var content = documentGenerator.GenerateDocument(templateResult.Data!, tagValues);

            var templateDisplayName = Path.GetFileNameWithoutExtension(templateName);
            var fileName = $"{templateDisplayName} - {caseData.Ime} - {caseData.BrojPartije} - {DateTime.Today:dd.MM.yyyy}.docx";

            return Result<(byte[] Content, string FileName)>.Ok((content, fileName));
        }
    }
}
