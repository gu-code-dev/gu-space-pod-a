using GuSpace.Domain.Entities;
using GuSpace.Domain.Enums;
using GuSpace.Domain.Exceptions;
using GuSpace.Domain.ValueObjects;

namespace GuSpace.UnitTests.Domain;

public sealed class SpaceAndChannelMembershipTests
{
    private static User CreateUser(string localPart, Role role) =>
        User.Create(UniversityEmail.Create($"{localPart}@university.edu.in"), localPart, role);

    [Fact]
    public void AddMember_MemberOfDifferentSpace_ThrowsNotAMemberException()
    {
        User faculty = CreateUser("prof.sharma", Role.Faculty);
        User studentInSpaceA = CreateUser("riya", Role.Student);

        Space spaceA = Space.Create("Students 2026", JoinRule.Open, faculty);
        spaceA.Join(studentInSpaceA);

        Space spaceB = Space.Create("Faculty Space", JoinRule.Invite, faculty);
        Channel facultyChannel = spaceB.CreateChannel("faculty-lounge", ChannelType.Private, faculty);

        Assert.Throws<NotAMemberException>(() => facultyChannel.AddMember(studentInSpaceA, spaceB));
        Assert.Throws<NotAMemberException>(() => facultyChannel.AddMember(studentInSpaceA, spaceA));
    }

    [Fact]
    public void AddMember_MemberOfSameSpace_Succeeds()
    {
        User admin = CreateUser("admin", Role.Admin);
        User student = CreateUser("riya", Role.Student);

        Space space = Space.Create("CSE", JoinRule.Open, admin);
        space.Join(student);
        Channel channel = space.CreateChannel("cse-y2", ChannelType.Open, admin);

        Membership membership = channel.AddMember(student, space);

        Assert.True(channel.IsMember(student.Id));
        Assert.Equal(channel.Id, membership.ChannelId);
        Assert.Equal(student.Id, membership.UserId);
    }

    [Fact]
    public void Join_InviteOnlySpace_ThrowsDomainRuleException()
    {
        User faculty = CreateUser("faculty", Role.Faculty);
        User student = CreateUser("riya", Role.Student);
        Space inviteSpace = Space.Create("Faculty Only", JoinRule.Invite, faculty);

        Assert.Throws<DomainRuleException>(() => inviteSpace.Join(student));
    }

    [Fact]
    public void AddMember_DuplicateChannelMember_ThrowsDomainRuleException()
    {
        User admin = CreateUser("admin", Role.Admin);
        User student = CreateUser("riya", Role.Student);
        Space space = Space.Create("CSE", JoinRule.Open, admin);
        space.Join(student);
        Channel channel = space.CreateChannel("general", ChannelType.Open, admin);
        channel.AddMember(student, space);

        Assert.Throws<DomainRuleException>(() => channel.AddMember(student, space));
    }
}