using DevAcademy.Domain;
using Xunit;

namespace DevAcademy.Tests;

public sealed class DomainTests
{
    [Theory]
    [InlineData("dark")]
    [InlineData("light")]
    [InlineData("system")]
    public void Should_accept_theme_when_value_is_supported(string value)
    {
        Assert.True(ThemePreference.IsValid(value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("DARK")]
    [InlineData("")]
    [InlineData("../dark")]
    public void Should_reject_theme_when_value_is_not_supported(string? value)
    {
        Assert.False(ThemePreference.IsValid(value));
    }
}
