using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PrinudnaNaplata.Services.Printing.Interfaces;
using System.Text.RegularExpressions;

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

                foreach(var headerPart in doc.MainDocumentPart.HeaderParts)
                {
                    foreach(var paragraph in headerPart.Header.Descendants<Paragraph>())
                    {
                        ReplaceTagsInParagraph(paragraph, tagValues);
                    }
                }

                foreach(var footerPart in doc.MainDocumentPart.FooterParts)
                {
                    foreach(var paragraph in footerPart.Footer.Descendants<Paragraph>())
                    {
                        ReplaceTagsInParagraph(paragraph, tagValues);
                    }
                }

                doc.MainDocumentPart.Document.Save();

                foreach(var headerPart in doc.MainDocumentPart.HeaderParts)
                {
                    headerPart.Header.Save();
                }

                foreach(var footerPart in doc.MainDocumentPart.FooterParts)
                {
                    footerPart.Footer.Save();
                }
            }

            return memoryStream.ToArray();
        }

        private void ReplaceTagsInParagraph(Paragraph paragraph, Dictionary<string, string> tagValues)
        {
            var elements = paragraph.Descendants()
        .Where(e => e is Text || e is TabChar)
        .ToList();

            if (elements.Count == 0) return;

            var fullText = string.Concat(elements.Select(e => e is TabChar ? "\t" : ((Text)e).Text));

            var hasTag = tagValues.Keys.Any(tag =>
                fullText.Contains(tag, StringComparison.OrdinalIgnoreCase));
            if (!hasTag) return;

            foreach (var (tag, value) in tagValues)
            {
                fullText = Regex.Replace(
                    fullText,
                    Regex.Escape(tag),
                    value.Replace("$", "$$"),
                    RegexOptions.IgnoreCase);
            }

            // Clear all original text/tab elements
            foreach (var el in elements)
            {
                el.Remove();
            }

            // Rebuild into the first run, splitting on \t back into Text + TabChar
            var firstRun = paragraph.Descendants<Run>().FirstOrDefault();
            if (firstRun is null) return;

            var segments = fullText.Split('\t');
            for (int i = 0; i < segments.Length; i++)
            {
                firstRun.AppendChild(new Text(segments[i]) { Space = SpaceProcessingModeValues.Preserve });
                if (i < segments.Length - 1)
                {
                    firstRun.AppendChild(new TabChar());
                }
            }
        }
    }
}
