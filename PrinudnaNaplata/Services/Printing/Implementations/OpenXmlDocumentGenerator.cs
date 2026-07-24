using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PrinudnaNaplata.Services.Printing.Interfaces;

namespace PrinudnaNaplata.Services.Printing.Implementations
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
                foreach (var paragraph in body.Descendants<Paragraph>())
                {
                    ReplaceTagsInParagraph(paragraph, tagValues);
                }
                doc.MainDocumentPart.Document.Save();
            }

            return memoryStream.ToArray();
        }

        private void ReplaceTagsInParagraph(Paragraph paragraph, Dictionary<string, string> tagValues)
        {
            var runs = paragraph.Descendants<Text>().ToList();
            if (runs.Count == 0) return;

            // Combine all text in the paragraph
            var fullText = string.Concat(runs.Select(t => t.Text));
            if (!tagValues.Keys.Any(tag => fullText.Contains(tag))) return;

            foreach (var (tag, value) in tagValues)
            {
                fullText = fullText.Replace(tag, value);
            }

            // Put all combined/replaced text into the first run, clear the rest
            runs[0].Text = fullText;

            for (int i = 1; i < runs.Count; i++)
            {
                runs[i].Text = "";
            }
        }
    }
}
