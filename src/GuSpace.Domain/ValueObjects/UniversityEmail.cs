using System.Net.Mail;

namespace GuSpace.Domain.ValueObjects;

public sealed record UniversityEmail
{
    public static readonly IReadOnlyList<string> DefaultAllowedDomains =
    [
        "university.edu.in",
        "demo.local"
    ];

    public string Value { get; }
    public string LocalPart { get; }
    public string Domain { get; }

    private UniversityEmail(string value, string localPart, string domain)
    {
        Value = value;
        LocalPart = localPart;
        Domain = domain;
    }

    public static UniversityEmail Create(string email, IReadOnlyCollection<string>? allowedDomains = null)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email address is required.", nameof(email));
        }

        string trimmed = email.Trim();
        if (trimmed.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException("Email address cannot contain whitespace.", nameof(email));
        }

        if (!MailAddress.TryCreate(trimmed, out MailAddress? parsed) ||
            !string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));
        }

        string localPart = parsed.User.ToLowerInvariant();
        string domain = parsed.Host.ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(localPart) || !domain.Contains('.'))
        {
            throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));
        }

        IReadOnlyCollection<string> domains = allowedDomains is { Count: > 0 }
            ? allowedDomains
            : DefaultAllowedDomains;

        bool isAllowed = domains.Any(d =>
            string.Equals(d.Trim(), domain, StringComparison.OrdinalIgnoreCase));

        if (!isAllowed)
        {
            throw new ArgumentException($"Email domain '{domain}' is not an allowed university domain.", nameof(email));
        }

        return new UniversityEmail($"{localPart}@{domain}", localPart, domain);
    }

    public override string ToString() => Value;
}