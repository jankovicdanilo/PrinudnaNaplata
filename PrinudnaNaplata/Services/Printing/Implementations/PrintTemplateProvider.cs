using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Services.Printing.Implementations
{
    public class PrintTemplateProvider : IPrintTemplateProvider
    {
        private readonly string basePath;
        private readonly ILogger<PrintTemplateProvider> logger;

        public PrintTemplateProvider(IWebHostEnvironment env, ILogger<PrintTemplateProvider> logger)
        {
            basePath = Path.Combine(env.ContentRootPath, "Assets", "PrintTemplates");
            this.logger = logger;
        }

        public List<string?> GetAvailableTemplates(int clientId)
        {
            var dir = Path.Combine(basePath, clientId.ToString());
            if (!Directory.Exists(dir))
            {
                logger.LogWarning("Template folder for client {ClientId} does not exist", clientId);
                return new List<string?>();
            }

            return Directory.GetFiles(dir, "*docx")
                .Select(Path.GetFileName)
                .ToList();
        }

        public Result<string> GetTemplatePath(int clientId, string templateName)
        {
            var safeName = Path.GetFileName(templateName);
            var fullPath = Path.Combine(basePath, clientId.ToString(), safeName);

            if (!File.Exists(fullPath))
            {
                logger.LogWarning("Template {TemplateName} not found for client {ClientId}", safeName, clientId);
                return Result<string>.Fail($"Template not found: {safeName}", "FILE_NOT_FOUND", ErrorType.NotFound);
            }

            return Result<string>.Ok(fullPath);
        }
    }
}