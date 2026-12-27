namespace GuSpace.Domain.Enums;

public enum Role
{
    Student = 0,
    Faculty = 1,
    Admin = 2
}

public enum ChannelType
{
    Open = 0,
    Private = 1,
    Announcement = 2
}

public enum MessageStatus
{
    Active = 0,
    Edited = 1,
    Deleted = 2
}

public enum SpaceRole
{
    Admin = 0,
    Member = 1,
    ReadOnly = 2
}

public enum JoinRule
{
    Auto = 0,
    Invite = 1,
    Open = 2
}