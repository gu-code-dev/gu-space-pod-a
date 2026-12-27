namespace GuSpace.Domain.Entities;

public sealed class Department
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }

    public Department(Guid id, string name, string code)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Department id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Department name cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Department code cannot be empty.", nameof(code));
        }

        Id = id;
        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
    }
}