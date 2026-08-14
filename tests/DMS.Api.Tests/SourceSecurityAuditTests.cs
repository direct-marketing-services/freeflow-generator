using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DMS.Api.Tests;

public class SourceSecurityAuditTests
{
    private static readonly string RepositoryRoot = GetRepositoryRoot();

    [Fact]
    public void AllProjectsInSolution_TargetNet8()
    {
        var csprojPaths = Directory.EnumerateFiles(RepositoryRoot, "*.csproj", SearchOption.AllDirectories)
            .Where(p => !p.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.NotEmpty(csprojPaths);

        foreach (var csprojPath in csprojPaths)
        {
            var targetFramework = ResolveTargetFramework(csprojPath);
            Assert.Equal("net8.0", targetFramework);
        }
    }

    [Fact]
    public void ModernSource_DoesNotContainHardcodedInternalIpAddresses()
    {
        var files = GetScannableSourceFiles();
        var ipPattern = new Regex(@"(?<!\d)(?!127\.0\.0\.1|0\.0\.0\.0|255\.255\.255\.255|\d+\.\d+\.\d+\.\d+\.\d+\b)\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}(?!\d)(?!\.\d+)", RegexOptions.Compiled);
        var uncPattern = new Regex(@"\\\\[A-Za-z0-9\-_]+", RegexOptions.Compiled);

        var offendingLines = new List<string>();
        foreach (var file in files)
        {
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (ipPattern.IsMatch(line) || uncPattern.IsMatch(line))
                {
                    offendingLines.Add($"{file}:{i + 1}: {line.Trim()}");
                }
            }
        }

        Assert.Empty(offendingLines);
    }

    [Fact]
    public void ModernSource_DoesNotContainDefaultSmtpPasswordLiterals()
    {
        var files = GetScannableSourceFiles()
            .Where(f => !f.Contains("Tests", StringComparison.OrdinalIgnoreCase));

        var patterns = new[]
        {
            new Regex(@"SenderEmailPassword\s*=\s""[^""]+""", RegexOptions.Compiled | RegexOptions.IgnoreCase),
            new Regex(@"Password\s*=\s""[^""]+""", RegexOptions.Compiled | RegexOptions.IgnoreCase)
        };

        var offendingLines = new List<string>();
        foreach (var file in files)
        {
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (patterns.Any(p => p.IsMatch(line)))
                {
                    offendingLines.Add($"{file}:{i + 1}: {line.Trim()}");
                }
            }
        }

        Assert.Empty(offendingLines);
    }

    private static IEnumerable<string> GetScannableSourceFiles()
    {
        var excludeDirectories = new[] { "bin", "obj", "node_modules", ".git" };
        var includeExtensions = new[] { ".cs", ".csproj", ".json", ".config", ".props" };

        return Directory.EnumerateFiles(RepositoryRoot, "*.*", SearchOption.AllDirectories)
            .Where(f => includeExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Where(f => !excludeDirectories.Any(dir => f.Contains($"{Path.DirectorySeparatorChar}{dir}{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)));
    }

    private static string ResolveTargetFramework(string csprojPath)
    {
        var document = XDocument.Load(csprojPath);
        var ns = document.Root?.GetDefaultNamespace() ?? XNamespace.None;
        var targetFramework = document.Descendants(ns + "TargetFramework").FirstOrDefault()?.Value;

        if (!string.IsNullOrWhiteSpace(targetFramework))
        {
            return targetFramework;
        }

        var importsDirectoryBuildProps = document.Descendants(ns + "Import")
            .Any(e => string.Equals((string?)e.Attribute("Project"), "$(MSBuildThisFileDirectory)Directory.Build.props", StringComparison.OrdinalIgnoreCase));

        if (importsDirectoryBuildProps)
        {
            var directoryBuildProps = Path.Combine(Path.GetDirectoryName(csprojPath)!, "Directory.Build.props");
            if (File.Exists(directoryBuildProps))
            {
                var propsDocument = XDocument.Load(directoryBuildProps);
                var propsNs = propsDocument.Root?.GetDefaultNamespace() ?? XNamespace.None;
                return propsDocument.Descendants(propsNs + "TargetFramework").FirstOrDefault()?.Value ?? string.Empty;
            }
        }

        var parentDirectoryBuildProps = Path.Combine(RepositoryRoot, "Directory.Build.props");
        if (File.Exists(parentDirectoryBuildProps))
        {
            var propsDocument = XDocument.Load(parentDirectoryBuildProps);
            var propsNs = propsDocument.Root?.GetDefaultNamespace() ?? XNamespace.None;
            return propsDocument.Descendants(propsNs + "TargetFramework").FirstOrDefault()?.Value ?? string.Empty;
        }

        return string.Empty;
    }

    private static IEnumerable<string> ExtractProjectPaths(string solutionPath, string solutionDirectory)
    {
        var content = File.ReadAllText(solutionPath);
        var pattern = new Regex(@"Project\(""[^""]+""\)\s*=\s*""[^""]+""\s*,\s*""([^""]+\.csproj)""\s*,", RegexOptions.Compiled);
        return pattern.Matches(content)
            .Select(m => Path.GetFullPath(Path.Combine(solutionDirectory, m.Groups[1].Value)))
            .Where(File.Exists);
    }

    private static string GetRepositoryRoot()
    {
        var current = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(current) && !File.Exists(Path.Combine(current, "dms.sln")))
        {
            current = Directory.GetParent(current)?.FullName;
        }

        if (string.IsNullOrEmpty(current))
        {
            throw new InvalidOperationException("Could not locate repository root (dms.sln).");
        }

        return current;
    }
}
