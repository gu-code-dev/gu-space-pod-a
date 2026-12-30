using GuSpace.Domain.ValueObjects;

namespace GuSpace.UnitTests.Domain;

public sealed class UniversityEmailTests
{
    [Theory]
    [InlineData("riya@university.edu.in", "riya@university.edu.in", "riya", "university.edu.in")]
    [InlineData("  RIYA.Sharma@University.Edu.In  ", "riya.sharma@university.edu.in", "riya.sharma", "university.edu.in")]
    [InlineData("prof.arjun@demo.local", "prof.arjun@demo.local", "prof.arjun", "demo.local")]
    public void Create_AllowedUniversityEmail_NormalizesAndSucceeds(
        string rawEmail,
        string expectedValue,
        string expectedLocalPart,
        string expectedDomain)
    {
        UniversityEmail email = UniversityEmail.Create(rawEmail);

        Assert.Equal(expectedValue, email.Value);
        Assert.Equal(expectedLocalPart, email.LocalPart);
        Assert.Equal(expectedDomain, email.Domain);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("riya@")]
    [InlineData("@university.edu.in")]
    [InlineData("riya@localhost")]
    [InlineData("riya smith@university.edu.in")]
    [InlineData("riya@gmail.com")]
    [InlineData("arjun@yahoo.com")]
    public void Create_InvalidFormatOrWrongDomain_ThrowsArgumentException(string rawEmail)
    {
        Assert.Throws<ArgumentException>(() => UniversityEmail.Create(rawEmail));
    }

    [Fact]
    public void Create_CustomAllowedDomains_AcceptsConfiguredDomainOnly()
    {
        string[] customDomains = ["galgotiasuniversity.edu.in"];

        UniversityEmail accepted = UniversityEmail.Create("student@galgotiasuniversity.edu.in", customDomains);

        Assert.Equal("galgotiasuniversity.edu.in", accepted.Domain);
        Assert.Throws<ArgumentException>(() => UniversityEmail.Create("student@university.edu.in", customDomains));
    }
}