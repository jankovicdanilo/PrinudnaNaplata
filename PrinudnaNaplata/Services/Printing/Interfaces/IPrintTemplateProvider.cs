using PrinudnaNaplata.Results;

namespace PrinudnaNaplata.Services.Printing.Interfaces
{
    public interface IPrintTemplateProvider
    {
        List<string?> GetAvailableTemplates(int clientId);
        Result<string> GetTemplatePath(int clientId, string templateName);
    }
}
