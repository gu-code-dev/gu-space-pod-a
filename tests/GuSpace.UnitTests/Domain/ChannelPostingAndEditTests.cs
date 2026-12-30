using GuSpace.Domain.Entities;
using GuSpace.Domain.Enums;
using GuSpace.Domain.Events;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.ValueObjects;

namespace GuSpace.UnitTests.Domain;

public sealed class ChannelPostingAndEditTests
{
    private static readonly DateTimeOffset BaseTime = new(2026, 12, 30, 10, 0, 0, TimeSpan.Zero);

    private static User CreateUser(string localPart, Role role) =>
        User.Create(UniversityEmail.Create($"{localPart}@university.edu.in"), localPart, role);

    [Fact]
    public void PostMessage_NonChannelMember_ThrowsNotAMemberException()
    {
        User admin = CreateUser("admin", Role.Admin);
        User outsider = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, admin);
        space.Join(outsider);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, admin);

        Assert.Throws<NotAMemberException>(() =>
            channel.PostMessage(outsider, space, "Hello everyone", BaseTime));
    }

    [Fact]
    public void PostMessage_ReadOnlySpaceMember_ThrowsDomainRuleException()
    {
        User admin = CreateUser("admin", Role.Admin);
        User visitor = CreateUser("visitor", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Invite, admin);
        space.AddMember(admin, visitor, SpaceRole.ReadOnly);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, admin);
        channel.AddMember(visitor, space);

        Assert.Throws<DomainRuleException>(() =>
            channel.PostMessage(visitor, space, "Can I post?", BaseTime));
    }

    [Fact]
    public void PostMessage_StudentInAnnouncementChannel_ThrowsDomainRuleException()
    {
        User faculty = CreateUser("prof.sharma", Role.Faculty);
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, faculty);
        space.Join(student);
        Channel notices = space.CreateChannel("exam-notices", ChannelType.Announcement, faculty);
        notices.AddMember(student, space);

        Assert.Throws<DomainRuleException>(() =>
            notices.PostMessage(student, space, "When is the exam?", BaseTime));
    }

    [Fact]
    public void PostMessage_FacultyInAnnouncementChannel_SucceedsAndRaisesMessagePosted()
    {
        User faculty = CreateUser("prof.sharma", Role.Faculty);
        Space space = Space.Create("CSE", JoinRule.Open, faculty);
        Channel notices = space.CreateChannel("exam-notices", ChannelType.Announcement, faculty);

        Message message = notices.PostMessage(faculty, space, "Lab viva on Friday.", BaseTime);

        Assert.Equal("Lab viva on Friday.", message.Content);
        MessagePosted postedEvent = Assert.Single(notices.DomainEvents.OfType<MessagePosted>());
        Assert.Equal(message.Id, postedEvent.MessageId);
        Assert.Equal(faculty.Id, postedEvent.AuthorId);
    }

    [Fact]
    public void PostMessage_WithMentionInText_CreatesMentionAndRaisesUserMentioned()
    {
        User riya = CreateUser("riya", Role.Student);
        User arjun = CreateUser("arjun", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, riya);
        space.Join(arjun);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, riya);
        channel.AddMember(arjun, space);

        Dictionary<string, Guid> memberLookup = new(StringComparer.OrdinalIgnoreCase)
        {
            [riya.Username] = riya.Id,
            [arjun.Username] = arjun.Id
        };

        Message message = channel.PostMessage(
            riya,
            space,
            "Hi @arjun please check the lab sheet",
            BaseTime,
            memberLookup);

        Mention mention = Assert.Single(message.Mentions);
        Assert.Equal(MentionKind.User, mention.Kind);
        Assert.Equal(arjun.Id, mention.MentionedUserId);

        UserMentioned mentionedEvent = Assert.Single(channel.DomainEvents.OfType<UserMentioned>());
        Assert.Equal(arjun.Id, mentionedEvent.MentionedUserId);
        Assert.Equal(riya.Id, mentionedEvent.MentionedByUserId);
    }

    [Fact]
    public void PostMessage_AtChannelOver50MembersByStudent_ThrowsDomainRuleException()
    {
        User faculty = CreateUser("faculty", Role.Faculty);
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("Batch 2026", JoinRule.Open, faculty);
        space.Join(student);
        Channel channel = space.CreateChannel("general", ChannelType.Open, faculty);
        channel.AddMember(student, space);

        for (int i = 1; i <= 49; i++)
        {
            User classmate = CreateUser($"student{i}", Role.Student);
            space.Join(classmate);
            channel.AddMember(classmate, space);
        }

        Assert.Equal(51, channel.Memberships.Count);

        Assert.Throws<DomainRuleException>(() =>
            channel.PostMessage(student, space, "@channel read this!", BaseTime));

        Message facultyMessage = channel.PostMessage(faculty, space, "@channel official update", BaseTime);
        Assert.Contains(facultyMessage.Mentions, m => m.Kind == MentionKind.Channel);
    }

    [Fact]
    public void PostMessage_AtChannelWith50OrFewerMembersByStudent_Succeeds()
    {
        User faculty = CreateUser("faculty", Role.Faculty);
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("Small Club", JoinRule.Open, faculty);
        space.Join(student);
        Channel channel = space.CreateChannel("club-chat", ChannelType.Open, faculty);
        channel.AddMember(student, space);

        Message message = channel.PostMessage(student, space, "@channel meeting at 4 PM", BaseTime);

        Assert.Contains(message.Mentions, m => m.Kind == MentionKind.Channel);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(10, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    [InlineData(20, false)]
    public void Edit_Respects15MinuteWindowIncludingBoundary(int minutesLater, bool shouldSucceed)
    {
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, student);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, student);
        Message message = channel.PostMessage(student, space, "Original text", BaseTime);

        DateTimeOffset editTime = BaseTime.AddMinutes(minutesLater);

        if (shouldSucceed)
        {
            channel.EditMessage(message.Id, student, space, "Updated text", editTime);
            Assert.Equal("Updated text", message.Content);
            Assert.Equal(MessageStatus.Edited, message.Status);
            Assert.Equal(editTime, message.EditedAt);
        }
        else
        {
            Assert.Throws<EditWindowClosedException>(() =>
                channel.EditMessage(message.Id, student, space, "Updated text", editTime));
        }
    }

    [Fact]
    public void Edit_JustPast15MinutesBySeconds_ThrowsEditWindowClosedException()
    {
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, student);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, student);
        Message message = channel.PostMessage(student, space, "Original text", BaseTime);

        DateTimeOffset pastWindow = BaseTime.AddMinutes(15).AddSeconds(1);

        Assert.Throws<EditWindowClosedException>(() =>
            channel.EditMessage(message.Id, student, space, "Too late", pastWindow));
    }

    [Fact]
    public void Edit_ByNonAuthor_ThrowsDomainRuleException()
    {
        User author = CreateUser("riya", Role.Student);
        User otherStudent = CreateUser("arjun", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, author);
        space.Join(otherStudent);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, author);
        channel.AddMember(otherStudent, space);
        Message message = channel.PostMessage(author, space, "Riya's message", BaseTime);

        Assert.Throws<DomainRuleException>(() =>
            channel.EditMessage(message.Id, otherStudent, space, "Hacked edit", BaseTime.AddMinutes(2)));
    }

    [Fact]
    public void AddReaction_ValidEmoji_AddsOncePerUserAndEmoji()
    {
        User riya = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, riya);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, riya);
        Message message = channel.PostMessage(riya, space, "Great session!", BaseTime);

        message.AddReaction(riya.Id, "👍", BaseTime);
        message.AddReaction(riya.Id, "👍", BaseTime.AddSeconds(5));

        Reaction reaction = Assert.Single(message.Reactions);
        Assert.Equal("👍", reaction.Emoji);
    }
}