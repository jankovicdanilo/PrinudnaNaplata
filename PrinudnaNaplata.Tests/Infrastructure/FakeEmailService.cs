using PrinudnaNaplata.Services.Interfaces;

namespace PrinudnaNaplata.Tests.Infrastructure;

public record SentEmail(string To, string Subject, string HtmlBody);

/// <summary>Replaces the real SMTP service in tests: records emails instead of sending them.</summary>
public class FakeEmailService : IEmailService
{
    private readonly List<SentEmail> sent = new();
    private readonly object gate = new();

    public IReadOnlyList<SentEmail> Sent
    {
        get { lock (gate) return sent.ToList(); }
    }

    public Task SendAsync(string to, string subject, string htmlBody)
    {
        lock (gate) sent.Add(new SentEmail(to, subject, htmlBody));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        lock (gate) sent.Clear();
    }
}