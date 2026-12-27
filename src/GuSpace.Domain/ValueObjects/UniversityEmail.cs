using System.Net.Mail;

namespace GuSpace.Domain.ValueObjects;

public sealed record UniversityEmail
{
    private static readonly string[] DefaultAllowedDomains =
    [
        "university.edu.in",
        "demo.local"
    ];

    public string Value { get; }

    private UniversityEmail(string value)
    {
        Value = value;
    }

    public static UniversityEmail Create(
        string? email,
        IReadOnlyCollection<string>? allowedDomains = null)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email address cannot be empty.", nameof(email));
        }

        string trimmed = email.Trim().ToLowerInvariant();
        if (trimmed.Contains(' '))
        {
            throw new ArgumentException("Email address cannot contain spaces.", nameof(email));
        }

        MailAddress parsed;
        try
        {
            parsed = new MailAddress(trimmed);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Email address format is invalid.", nameof(email), ex);
        }

        if (!string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Email address format is invalid.", nameof(email));
        }

        int atIndex = trimmed.IndexOf('@');
        if (atIndex <= 0 || atIndex == trimmed.Length - 1)
        {
            throw new ArgumentException("Email address format is invalid.", nameof(email));
        }

        string domain = trimmed[(atIndex + 1)..];
        if (!domain.Contains('.'))
        {
            throw new ArgumentException("Email domain must contain a dot.", nameof(email));
        }

        IReadOnlyCollection<string> domainsToCheck = allowedDomains ?? DefaultAllowedDomains;
        bool isAllowed = false;
        foreach (string allowed in domainsToCheck)
        {
            if (string.Equals(domain, allowed.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                isAllowed = true;
                break;
            }
        }

        if (!isAllowed)
        {
            throw new ArgumentException(
                $"Email domain '{domain}' is not an allowed university domain.",
                nameof(email));
        }

        return new UniversityEmail(trimmed);
    }

    public override string ToString() => Value;
}