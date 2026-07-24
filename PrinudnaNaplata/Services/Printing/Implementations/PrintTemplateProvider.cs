using PrinudnaNaplata.Results;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Services.Printing.Implementations
{
    public class PrintTemplateProvider : IPrintTemplateProvider
    {
        private readonly string basePath;

        public PrintTemplateProvider(IWebHostEnvironment env)
        {
            basePath = Path.Combine(env.ContentRootPath, "Assets", "PrintTemplates");
        }

        public List<string?> GetAvailableTemplates(int clientId)
        {
            var dir = Path.Combine(basePath, clientId.ToString());
            if(!Directory.Exists(dir))
            {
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
                return Result<string>.Fail($"Template not found: {safeName}", "FILE_NOT_FOUND");
            }

            return Result<string>.Ok(fullPath);
        }
    }
}
