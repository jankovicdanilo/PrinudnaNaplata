using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Services.Implementations
{
    public class OpenXmlDocumentGenerator : IDocumentGenerator
    {
        public byte[] GenerateDocument(string templatePath, Dictionary<string, string> tagValues)
        {
            using var memoryStream = new MemoryStream();
            using(var fileStream = File.OpenRead(templatePath))
            {
                fileStream.CopyTo(memoryStream);
            }
            memoryStream.Position = 0;

            using (var doc = WordprocessingDocument.Open(memoryStream, true))
            {
                var body = doc.MainDocumentPart!.Document!.Body!;
                foreach (var text in body.Descendants<Text>())
                {
                    foreach (var (tag, value) in tagValues)
                    {
                        if (text.Text.Contains(tag))
                        {
                            text.Text = text.Text.Replace(tag, value);
                        }
                    }
                }
                doc.MainDocumentPart.Document.Save();
            }

            return memoryStream.ToArray();
        }
    }
}
