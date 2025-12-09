namespace Tests.Common.Services;

public class InMemoryEmailSendingService
{
    private readonly List<EmailMessage> _sentEmails = new();

    public IReadOnlyList<EmailMessage> SentEmails => _sentEmails.AsReadOnly();

    public Task SendEmailAsync(string to, string subject, string body)
    {
        _sentEmails.Add(new EmailMessage(to, subject, body));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        _sentEmails.Clear();
    }
}

public record EmailMessage(string To, string Subject, string Body);
