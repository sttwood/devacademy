using DevAcademy.Api;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DevAcademy.Tests;

public sealed class ConfigurationTests
{
    [Theory]
    [InlineData("../outside")]
    [InlineData("data/../../outside")]
    [InlineData("C:/outside")]
    public void Should_reject_data_directory_when_it_escapes_owned_root(string value)
    {
        var settings = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["DEVACADEMY_DATA_DIRECTORY"] = value, ["DEVACADEMY_PAIRING_CODE"] = TestApplication.PairCode }).Build();
        var root = TestApplication.CreateOptions().WorkspaceRoot;
        var error = Assert.Throws<InvalidOperationException>(() => FoundationOptions.FromConfiguration(settings, Path.Combine(root, "src", "DevAcademy.Api")));
        Assert.Contains("Data directory", error.Message);
    }

    [Fact]
    public void Should_reject_configuration_when_pairing_code_is_missing()
    {
        var settings = new ConfigurationBuilder().Build();
        var root = TestApplication.CreateOptions().WorkspaceRoot;
        var error = Assert.Throws<InvalidOperationException>(() => FoundationOptions.FromConfiguration(settings, root));
        Assert.Contains("DEVACADEMY_PAIRING_CODE", error.Message);
    }

    [Fact]
    public void Should_resolve_owned_data_directory_when_started_from_repository_root()
    {
        var root = TestApplication.CreateOptions().WorkspaceRoot;
        var settings = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["DEVACADEMY_PAIRING_CODE"] = TestApplication.PairCode }).Build();
        var options = FoundationOptions.FromConfiguration(settings, root);
        Assert.Equal(root, options.WorkspaceRoot);
        Assert.Equal(Path.Combine(root, "data", "application"), options.DataDirectory);
    }
}
