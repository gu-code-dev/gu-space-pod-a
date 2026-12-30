using GuSpace.Domain.Enums;
using GuSpace.Domain.Parsers;

namespace GuSpace.UnitTests.Domain;

public sealed class MentionParserTests
{
    [Fact]
    public void Parse_TextWithUserChannelAndHereMentions_FindsAllDistinctKinds()
    {
        string text = "Hey @arjun and @priya.sharma, please check @channel and @here!";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Equal(4, mentions.Count);
        Assert.Contains(mentions, m => m.Kind == MentionKind.User && m.Token == "arjun");
        Assert.Contains(mentions, m => m.Kind == MentionKind.User && m.Token == "priya.sharma");
        Assert.Contains(mentions, m => m.Kind == MentionKind.Channel && m.Token == "channel");
        Assert.Contains(mentions, m => m.Kind == MentionKind.Here && m.Token == "here");
    }

    [Fact]
    public void Parse_TextContainingEmailAddress_DoesNotTreatEmailDomainAsMention()
    {
        string text = "Mail riya@university.edu.in or ping @arjun for notes.";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        ParsedMention single = Assert.Single(mentions);
        Assert.Equal(MentionKind.User, single.Kind);
        Assert.Equal("arjun", single.Token);
    }

    [Fact]
    public void Parse_DuplicateMentionsIgnoringCase_DeduplicatesResults()
    {
        string text = "@Arjun please reply, @arjun!";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Single(mentions);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_EmptyOrWhitespace_ReturnsEmpty(string? text)
    {
        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Empty(mentions);
    }
}