using System.Text.RegularExpressions;

using GuSpace.Domain.Enums;

namespace GuSpace.Domain.Parsers;

public static partial class MentionParser
{
    [GeneratedRegex(@"(?<![A-Za-z0-9._-])@([A-Za-z0-9_]+(?:[.-][A-Za-z0-9_]+)*)", RegexOptions.CultureInvariant)]
    private static partial Regex MentionPattern();

    public static IReadOnlyList<ParsedMention> Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        List<ParsedMention> results = [];
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in MentionPattern().Matches(text))
        {
            string token = match.Groups[1].Value;
            string rawText = match.Value;

            MentionKind kind = token.ToLowerInvariant() switch
            {
                "channel" => MentionKind.Channel,
                "here" => MentionKind.Here,
                _ => MentionKind.User
            };

            string key = $"{kind}:{token}";
            if (seen.Add(key))
            {
                results.Add(new ParsedMention(kind, token, rawText));
            }
        }

        return results;
    }
}