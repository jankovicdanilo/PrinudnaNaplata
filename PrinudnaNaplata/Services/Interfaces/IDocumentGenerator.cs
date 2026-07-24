namespace PrinudnaNaplata.Services.Interfaces
{
    public interface IDocumentGenerator
    {
        byte[] GenerateDocument(string templatePath, Dictionary<string, string> tagValues);
    }
}
