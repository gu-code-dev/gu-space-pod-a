using GuSpace.Domain.Enums;

namespace GuSpace.Domain.Parsers;

public sealed record ParsedMention(MentionKind Kind, string Token, string RawText);