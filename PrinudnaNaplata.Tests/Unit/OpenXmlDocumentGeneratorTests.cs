using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PrinudnaNaplata.Services.Printing.Implementations;

namespace PrinudnaNaplata.Tests.Unit;

public sealed class OpenXmlDocumentGeneratorTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "pn-tests-" + Guid.NewGuid().ToString("N"));

    public OpenXmlDocumentGeneratorTests() => Directory.CreateDirectory(folder);

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public void GenerateDocument_ReplacesTagInOneRun()
    {
        var template = CreateTemplate("Dužnik: ##duznik_ime##");

        var text = ReadBodyText(Generate(template, new() { ["##duznik_ime##"] = "Petar Petrovic" }));

        Assert.Equal("Dužnik: Petar Petrovic", text);
    }

    [Fact]
    public void GenerateDocument_ReplacesTagSplitAcrossRuns()
    {
        // Word often splits one typed tag into several runs (spell check, formatting)
        var template = CreateTemplate("Dužnik: ##duznik_", "ime##", " je dužan");

        var text = ReadBodyText(Generate(template, new() { ["##duznik_ime##"] = "Petar" }));

        Assert.Equal("Dužnik: Petar je dužan", text);
    }

    [Fact]
    public void GenerateDocument_MatchesTagsIgnoringCase()
    {
        var template = CreateTemplate("##DUZNIK_IME##");

        var text = ReadBodyText(Generate(template, new() { ["##duznik_ime##"] = "Petar" }));

        Assert.Equal("Petar", text);
    }

    [Fact]
    public void GenerateDocument_KeepsDollarSignsInValues()
    {
        var template = CreateTemplate("Iznos: ##iznos##");

        var text = ReadBodyText(Generate(template, new() { ["##iznos##"] = "100$ i $1" }));

        Assert.Equal("Iznos: 100$ i $1", text);
    }

    [Fact]
    public void GenerateDocument_LeavesParagraphsWithoutTagsUntouched()
    {
        var template = CreateTemplate("Nema oznaka");

        var text = ReadBodyText(Generate(template, new() { ["##x##"] = "Y" }));

        Assert.Equal("Nema oznaka", text);
    }

    [Fact]
    public void GenerateDocument_DoesNotModifyTheTemplateFile()
    {
        var template = CreateTemplate("##duznik_ime##");
        var before = File.ReadAllBytes(template);

        Generate(template, new() { ["##duznik_ime##"] = "Petar" });

        Assert.Equal(before, File.ReadAllBytes(template));
    }

    // ---------- helpers ----------

    private static byte[] Generate(string templatePath, Dictionary<string, string> tags)
        => new OpenXmlDocumentGenerator().GenerateDocument(templatePath, tags);

    private string CreateTemplate(params string[] runs)
    {
        var path = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".docx");
        using var doc = WordprocessingDocument.Create(path, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
        var main = doc.AddMainDocumentPart();
        var paragraph = new Paragraph();
        foreach (var text in runs)
            paragraph.AppendChild(new Run(new Text(text) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve }));
        main.Document = new Document(new Body(paragraph));
        main.Document.Save();
        return path;
    }

    private static string ReadBodyText(byte[] docx)
    {
        using var stream = new MemoryStream(docx);
        using var doc = WordprocessingDocument.Open(stream, false);
        return doc.MainDocumentPart!.Document!.Body!.InnerText;
    }
}