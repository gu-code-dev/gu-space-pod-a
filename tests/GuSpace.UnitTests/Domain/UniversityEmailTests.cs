using GuSpace.Domain.ValueObjects;

namespace GuSpace.UnitTests.Domain;

public class UniversityEmailTests
{
    [Theory]
    [InlineData("riya@university.edu.in", "riya@university.edu.in")]
    [InlineData("  ARJUN@UNIVERSITY.EDU.IN  ", "arjun@university.edu.in")]
    [InlineData("faculty.user@demo.local", "faculty.user@demo.local")]
    public void Create_WhenValidUniversityEmail_NormalizesAndSucceeds(string input, string expected)
    {
        UniversityEmail email = UniversityEmail.Create(input);

        Assert.Equal(expected, email.Value);
    }

    [Theory]
    [InlineData("riya@gmail.com")]
    [InlineData("student@yahoo.com")]
    [InlineData("not-an-email")]
    [InlineData("missingdomain@")]
    [InlineData("@university.edu.in")]
    [InlineData("user name@university.edu.in")]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenWrongDomainOrBadFormat_ThrowsArgumentException(string invalidEmail)
    {
        Assert.Throws<ArgumentException>(() => UniversityEmail.Create(invalidEmail));
    }
}