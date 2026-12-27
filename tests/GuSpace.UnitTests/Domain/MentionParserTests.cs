using GuSpace.Domain.Services;

namespace GuSpace.UnitTests.Domain;

public class MentionParserTests
{
    [Fact]
    public void Parse_WhenTextContainsUserChannelAndHere_ExtractsAllMentions()
    {
        string text = "Hey @arjun and @riya, please check @channel and @here updates.";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Equal(4, mentions.Count);
        Assert.Contains(mentions, m => m.Target == "arjun" && !m.IsChannelMention && !m.IsHereMention);
        Assert.Contains(mentions, m => m.Target == "riya" && !m.IsChannelMention && !m.IsHereMention);
        Assert.Contains(mentions, m => m.Target == "channel" && m.IsChannelMention);
        Assert.Contains(mentions, m => m.Target == "here" && m.IsHereMention);
    }

    [Fact]
    public void Parse_WhenSameUserMentionedTwice_DeduplicatesCaseInsensitively()
    {
        string text = "Ping @Arjun and @arjun again.";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Single(mentions);
        Assert.Equal("Arjun", mentions[0].Target);
    }

    [Fact]
    public void Parse_WhenNoMentionsOrEmailAddress_IgnoresEmailAtSymbol()
    {
        string text = "Contact support@university.edu.in for help.";

        IReadOnlyList<ParsedMention> mentions = MentionParser.Parse(text);

        Assert.Empty(mentions);
    }
}