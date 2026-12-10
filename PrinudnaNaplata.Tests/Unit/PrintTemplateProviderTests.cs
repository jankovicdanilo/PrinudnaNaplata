using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using PrinudnaNaplata.Services.Printing.Implementations;

namespace PrinudnaNaplata.Tests.Unit;

public sealed class PrintTemplateProviderTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "pn-tests-" + Guid.NewGuid().ToString("N"));
    private readonly string templates;

    public PrintTemplateProviderTests()
    {
        templates = Path.Combine(root, "Assets", "PrintTemplates");
        Directory.CreateDirectory(Path.Combine(templates, "5"));
    }

    public void Dispose() => Directory.Delete(root, recursive: true);

    private PrintTemplateProvider CreateProvider()
        => new(new FakeEnvironment(root), NullLogger<PrintTemplateProvider>.Instance);

    [Fact]
    public void GetTemplatePath_ForExistingTemplate_ReturnsItsPath()
    {
        File.WriteAllText(Path.Combine(templates, "5", "opomena.docx"), "x");

        var result = CreateProvider().GetTemplatePath(5, "opomena.docx");

        Assert.True(result.Success);
        Assert.Equal(Path.Combine(templates, "5", "opomena.docx"), result.Data);
    }

    [Fact]
    public void GetTemplatePath_ForMissingTemplate_Fails()
    {
        var result = CreateProvider().GetTemplatePath(5, "nema.docx");

        Assert.False(result.Success);
    }

    [Theory]
    [InlineData("../secret.docx")]
    [InlineData("..\\secret.docx")]
    [InlineData("../../secret.docx")]
    public void GetTemplatePath_CannotEscapeTheClientFolder(string maliciousName)
    {
        // A file that exists OUTSIDE the client's folder must never be reachable
        File.WriteAllText(Path.Combine(templates, "secret.docx"), "secret");

        var result = CreateProvider().GetTemplatePath(5, maliciousName);

        Assert.False(result.Success);
    }

    [Fact]
    public void GetAvailableTemplates_ListsOnlyDocxFilesOfThatClient()
    {
        File.WriteAllText(Path.Combine(templates, "5", "a.docx"), "x");
        File.WriteAllText(Path.Combine(templates, "5", "b.docx"), "x");
        File.WriteAllText(Path.Combine(templates, "5", "notes.txt"), "x");

        var result = CreateProvider().GetAvailableTemplates(5);

        Assert.Equal(new[] { "a.docx", "b.docx" }, result.OrderBy(x => x).ToArray());
    }

    [Fact]
    public void GetAvailableTemplates_ForClientWithoutFolder_ReturnsEmptyList()
    {
        var result = CreateProvider().GetAvailableTemplates(999);

        Assert.Empty(result);
    }

    private sealed class FakeEnvironment : IWebHostEnvironment
    {
        public FakeEnvironment(string contentRoot) => ContentRootPath = contentRoot;

        public string ContentRootPath { get; set; }
        public string ApplicationName { get; set; } = "Tests";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string EnvironmentName { get; set; } = "Testing";
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}