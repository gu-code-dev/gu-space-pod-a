namespace GuSpace.Domain.Entities;

public sealed class Department
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    private Department()
    {
    }

    private Department(Guid id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
    }

    public static Department Create(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Department code is required.", nameof(code));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Department name is required.", nameof(name));
        }

        return new Department(Guid.NewGuid(), code.Trim().ToUpperInvariant(), name.Trim());
    }
}