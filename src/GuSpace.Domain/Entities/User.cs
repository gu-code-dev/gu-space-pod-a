using GuSpace.Domain.Enums;
using GuSpace.Domain.ValueObjects;

namespace GuSpace.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public UniversityEmail Email { get; private set; } = null!;
    public string Username { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public Role Role { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public int? Year { get; private set; }
    public string? Section { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private User()
    {
    }

    private User(
        Guid id,
        UniversityEmail email,
        string username,
        string fullName,
        Role role,
        Guid? departmentId,
        int? year,
        string? section,
        DateTimeOffset createdAt)
    {
        Id = id;
        Email = email;
        Username = username;
        FullName = fullName;
        Role = role;
        DepartmentId = departmentId;
        Year = year;
        Section = section;
        IsActive = true;
        CreatedAt = createdAt;
    }

    public static User Create(
        UniversityEmail email,
        string fullName,
        Role role,
        string? username = null,
        Guid? departmentId = null,
        int? year = null,
        string? section = null,
        DateTimeOffset? utcNow = null)
    {
        ArgumentNullException.ThrowIfNull(email);

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name is required.", nameof(fullName));
        }

        string resolvedUsername = string.IsNullOrWhiteSpace(username)
            ? email.LocalPart
            : username.Trim().ToLowerInvariant();

        return new User(
            Guid.NewGuid(),
            email,
            resolvedUsername,
            fullName.Trim(),
            role,
            departmentId,
            year,
            string.IsNullOrWhiteSpace(section) ? null : section.Trim().ToUpperInvariant(),
            utcNow ?? DateTimeOffset.UtcNow);
    }

    public bool IsFacultyOrAdmin() => Role is Role.Faculty or Role.DeptAdmin or Role.Admin;

    public void Deactivate() => IsActive = false;
}