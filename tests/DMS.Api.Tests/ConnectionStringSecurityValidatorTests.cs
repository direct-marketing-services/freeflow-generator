using DMS.Api.Configuration;
using Microsoft.Extensions.Configuration;

namespace DMS.Api.Tests;

public class ConnectionStringSecurityValidatorTests
{
    [Theory]
    [InlineData("Server=db;Database=dms;Trusted_Connection=True;")]
    [InlineData("Server=db;Database=dms;Integrated Security=true;")]
    [InlineData("Server=db;Database=dms;User Id=app_user;")]
    public void ValidateConnectionString_AllowsStringsWithoutInlinePassword(string connectionString)
    {
        var exception = Record.Exception(() =>
            ConnectionStringSecurityValidator.ValidateConnectionString("DmsDb", connectionString));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData("Server=db;Database=dms;User Id=sa;Password=secret;")]
    [InlineData("Server=db;Database=dms;User Id=sa;pwd=secret;")]
    [InlineData("Server=db;Database=dms;User Id=sa;PASSWORD=secret;")]
    public void ValidateConnectionString_RejectsInlinePassword(string connectionString)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            ConnectionStringSecurityValidator.ValidateConnectionString("DmsDb", connectionString));

        Assert.Contains("inline password", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("Server=db;Database=dms;Encrypt=True;TrustServerCertificate=True;")]
    [InlineData("Server=db;Database=dms;Encrypt=True;trustservercertificate=true;")]
    [InlineData("Server=db;Database=dms;Trust Server Certificate=True;")]
    public void ValidateConnectionString_RejectsTrustServerCertificateForDmsDb(string connectionString)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            ConnectionStringSecurityValidator.ValidateConnectionString("DmsDb", connectionString));

        Assert.Contains("TrustServerCertificate", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ValidateConfiguration_ScansAllConnectionStrings()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DmsDb"] = "Server=db;Database=dms;User Id=sa;Password=secret;"
            })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            ConnectionStringSecurityValidator.ValidateConfiguration(configuration));

        Assert.Contains("inline password", exception.Message, StringComparison.OrdinalIgnoreCase);
    }
}
