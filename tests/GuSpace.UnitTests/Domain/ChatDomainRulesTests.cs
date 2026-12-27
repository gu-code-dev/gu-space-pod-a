using GuSpace.Domain.Entities;
using GuSpace.Domain.Enums;
using GuSpace.Domain.Events;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.ValueObjects;

namespace GuSpace.UnitTests.Domain;

public class ChatDomainRulesTests
{
    private static readonly Guid DeptId = Guid.NewGuid();

    private static User CreateUser(string name, string email, Role role)
    {
        return new User(
            Guid.NewGuid(),
            name,
            UniversityEmail.Create(email),
            role,
            DeptId);
    }

    [Fact]
    public void Join_WhenUserBelongsToDifferentSpace_ThrowsNotAMemberException()
    {
        var cseSpace = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Auto);
        var eceSpace = new Space(Guid.NewGuid(), "ECE 2026", JoinRule.Auto);
        Channel eceChannel = eceSpace.CreateChannel("ece-general", ChannelType.Open);

        User student = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        cseSpace.AddMember(student, SpaceRole.Member);

        Assert.Throws<NotAMemberException>(() => eceChannel.Join(eceSpace, student));
    }

    [Fact]
    public void PostMessage_WhenUserIsNotChannelMember_ThrowsNotAMemberException()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User student = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(student, SpaceRole.Member);

        Assert.Throws<NotAMemberException>(() =>
            channel.PostMessage(space, student, "Hello without joining channel"));
    }

    [Fact]
    public void PostMessage_WhenMemberIsReadOnly_ThrowsDomainRuleException()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User student = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(student, SpaceRole.ReadOnly);
        channel.Join(space, student);

        Assert.Throws<DomainRuleException>(() =>
            channel.PostMessage(space, student, "Trying to post as read-only"));
    }

    [Fact]
    public void PostMessage_WhenStudentPostsInAnnouncementChannel_ThrowsDomainRuleException()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel announcements = space.CreateChannel("exam-notices", ChannelType.Announcement);
        User student = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(student, SpaceRole.Member);
        announcements.Join(space, student);

        Assert.Throws<DomainRuleException>(() =>
            announcements.PostMessage(space, student, "Exam postponed?"));
    }

    [Fact]
    public void PostMessage_WhenFacultyPostsInAnnouncementChannel_Succeeds()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel announcements = space.CreateChannel("exam-notices", ChannelType.Announcement);
        User faculty = CreateUser("Prof. Sharma", "sharma@university.edu.in", Role.Faculty);
        space.AddMember(faculty, SpaceRole.Member);
        announcements.Join(space, faculty);

        Message posted = announcements.PostMessage(space, faculty, "Midterm starts Monday.");

        Assert.Equal("Midterm starts Monday.", posted.Content);
        Assert.Single(announcements.Messages);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(900, true)]
    [InlineData(901, false)]
    [InlineData(1200, false)]
    public void EditMessage_EnforcesFifteenMinuteWindow(int secondsAfterPost, bool shouldSucceed)
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User student = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(student, SpaceRole.Member);
        channel.Join(space, student);

        DateTimeOffset postedAt = new(2026, 12, 28, 10, 0, 0, TimeSpan.Zero);
        Message message = channel.PostMessage(space, student, "Original text", postedAt);
        DateTimeOffset editedAt = postedAt.AddSeconds(secondsAfterPost);

        if (shouldSucceed)
        {
            channel.EditMessage(message.Id, student.Id, "Updated text", editedAt);
            Assert.Equal("Updated text", message.Content);
            Assert.Equal(MessageStatus.Edited, message.Status);
        }
        else
        {
            Assert.Throws<EditWindowClosedException>(() =>
                channel.EditMessage(message.Id, student.Id, "Late edit", editedAt));
        }
    }

    [Fact]
    public void EditMessage_WhenDifferentUserEdits_ThrowsDomainRuleException()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User author = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        User other = CreateUser("Arjun", "arjun@university.edu.in", Role.Student);
        space.AddMember(author, SpaceRole.Member);
        space.AddMember(other, SpaceRole.Member);
        channel.Join(space, author);
        channel.Join(space, other);

        DateTimeOffset postedAt = DateTimeOffset.UtcNow;
        Message message = channel.PostMessage(space, author, "My note", postedAt);

        Assert.Throws<DomainRuleException>(() =>
            channel.EditMessage(message.Id, other.Id, "Hijacked note", postedAt.AddMinutes(1)));
    }

    [Fact]
    public void PostMessage_WhenStudentUsesAtChannelOver50Members_ThrowsDomainRuleException()
    {
        var space = new Space(Guid.NewGuid(), "All Students", JoinRule.Auto);
        Channel channel = space.CreateChannel("announcements-chat", ChannelType.Open);

        for (int i = 1; i <= 51; i++)
        {
            User member = CreateUser($"Student {i}", $"student{i}@university.edu.in", Role.Student);
            space.AddMember(member, SpaceRole.Member);
            channel.Join(space, member);
        }

        User poster = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(poster, SpaceRole.Member);
        channel.Join(space, poster);

        Assert.Throws<DomainRuleException>(() =>
            channel.PostMessage(space, poster, "Hey @channel check this out!"));
    }

    [Fact]
    public void PostMessage_WhenFacultyUsesAtChannelOver50Members_Succeeds()
    {
        var space = new Space(Guid.NewGuid(), "All Students", JoinRule.Auto);
        Channel channel = space.CreateChannel("general", ChannelType.Open);

        for (int i = 1; i <= 51; i++)
        {
            User member = CreateUser($"Student {i}", $"student{i}@university.edu.in", Role.Student);
            space.AddMember(member, SpaceRole.Member);
            channel.Join(space, member);
        }

        User faculty = CreateUser("Prof. Rao", "rao@university.edu.in", Role.Faculty);
        space.AddMember(faculty, SpaceRole.Member);
        channel.Join(space, faculty);

        Message posted = channel.PostMessage(space, faculty, "Important @channel update");

        Assert.Single(posted.Mentions);
    }

    [Fact]
    public void PostMessage_WhenTextHasMention_RaisesMessagePostedAndUserMentionedEvents()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User riya = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(riya, SpaceRole.Member);
        channel.Join(space, riya);

        Message posted = channel.PostMessage(space, riya, "Hi @arjun, please review.");

        Assert.Contains(channel.DomainEvents, e => e is MessagePosted mp && mp.MessageId == posted.Id);
        Assert.Contains(channel.DomainEvents, e => e is UserMentioned um && um.TargetName == "arjun");
        Assert.Single(posted.Mentions);
    }

    [Fact]
    public void AddReaction_WhenValidEmoji_AddsReactionToMessage()
    {
        var space = new Space(Guid.NewGuid(), "CSE 2026", JoinRule.Open);
        Channel channel = space.CreateChannel("general", ChannelType.Open);
        User riya = CreateUser("Riya", "riya@university.edu.in", Role.Student);
        space.AddMember(riya, SpaceRole.Member);
        channel.Join(space, riya);

        Message posted = channel.PostMessage(space, riya, "Done!");
        Reaction reaction = posted.AddReaction(riya.Id, "+1");

        Assert.Single(posted.Reactions);
        Assert.Equal("+1", reaction.Emoji);
    }
}