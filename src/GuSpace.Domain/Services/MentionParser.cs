using System.Text.RegularExpressions;

namespace GuSpace.Domain.Services;

public sealed record ParsedMention(
    string Target,
    bool IsChannelMention,
    bool IsHereMention);

public static class MentionParser
{
    private static readonly Regex MentionRegex = new(
        @"(?<!\w)@([a-zA-Z0-9._-]+)",
        RegexOptions.Compiled);

    public static IReadOnlyList<ParsedMention> Parse(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Array.Empty<ParsedMention>();
        }

        var results = new List<ParsedMention>();
        var seenTargets = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        MatchCollection matches = MentionRegex.Matches(content);
        foreach (Match match in matches)
        {
            string target = match.Groups[1].Value;
            if (!seenTargets.Add(target))
            {
                continue;
            }

            bool isChannel = string.Equals(target, "channel", StringComparison.OrdinalIgnoreCase);
            bool isHere = string.Equals(target, "here", StringComparison.OrdinalIgnoreCase);
            results.Add(new ParsedMention(target, isChannel, isHere));
        }

        return results;
    }
}