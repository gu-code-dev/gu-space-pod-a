using GuSpace.Domain.Enums;
using GuSpace.Domain.ValueObjects;

namespace GuSpace.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public UniversityEmail Email { get; private set; }
    public Role Role { get; private set; }
    public Guid DepartmentId { get; private set; }

    public User(
        Guid id,
        string fullName,
        UniversityEmail email,
        Role role,
        Guid departmentId)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Full name cannot be empty.", nameof(fullName));
        }

        if (departmentId == Guid.Empty)
        {
            throw new ArgumentException("Department id cannot be empty.", nameof(departmentId));
        }

        Id = id;
        FullName = fullName.Trim();
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Role = role;
        DepartmentId = departmentId;
    }

    public bool IsFacultyOrAdmin()
    {
        return Role == Role.Faculty || Role == Role.Admin;
    }
}