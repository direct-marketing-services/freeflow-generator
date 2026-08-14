using System.Text.RegularExpressions;

namespace DMS.Api.Configuration;

public static partial class ConnectionStringSecurityValidator
{
    private const string DmsDbConnectionStringName = "DmsDb";

    public static void ValidateConfiguration(IConfiguration configuration)
    {
        var connectionStrings = configuration.GetSection("ConnectionStrings").GetChildren();
        foreach (var connectionString in connectionStrings)
        {
            ValidateConnectionString(connectionString.Key, connectionString.Value);
        }
    }

    public static void ValidateConnectionString(string name, string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        if (ContainsInlinePassword(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{name}' contains an inline password. " +
                "Move credentials to ASP.NET Core user secrets or environment variables.");
        }

        if (name.Equals(DmsDbConnectionStringName, StringComparison.OrdinalIgnoreCase)
            && TrustServerCertificateDisabled(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{name}' sets TrustServerCertificate=True. " +
                "This disables TLS certificate validation and is not allowed. " +
                "Use a valid, trusted certificate instead.");
        }
    }

    private static bool ContainsInlinePassword(string connectionString)
    {
        return InlinePasswordRegex().IsMatch(connectionString);
    }

    private static bool TrustServerCertificateDisabled(string connectionString)
    {
        return TrustServerCertificateRegex().IsMatch(connectionString);
    }

    [GeneratedRegex(@"(?:^|\s|;)(Password|Pwd)\s*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex InlinePasswordRegex();

    [GeneratedRegex(@"Trust\s*Server\s*Certificate\s*=\s*True", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TrustServerCertificateRegex();
}
