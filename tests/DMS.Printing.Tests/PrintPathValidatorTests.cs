using DMS.Printing;

namespace DMS.Printing.Tests;

public class PrintPathValidatorTests
{
    [Fact]
    public void IsValid_AllowsFileInsideOutputDirectory()
    {
        var tempDir = Path.GetTempPath();
        var tempFile = Path.Combine(tempDir, $"dms-valid-{Guid.NewGuid()}.txt");
        File.WriteAllText(tempFile, "content");

        try
        {
            var result = PrintPathValidator.IsValid(tempFile, tempDir, out var error);

            Assert.True(result);
            Assert.Null(error);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void IsValid_RejectsRelativePath()
    {
        var result = PrintPathValidator.IsValid("documents/invoice.txt", "/tmp", out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void IsValid_RejectsTraversalOutsideOutputDirectory()
    {
        var result = PrintPathValidator.IsValid("/tmp/allowed/../secret.txt", "/tmp/allowed", out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData("/tmp/allowed/file;rm -rf /txt")]
    [InlineData("/tmp/allowed/file|cat /etc/passwd")]
    [InlineData("/tmp/allowed/file&reboot")]
    [InlineData("/tmp/allowed/file`whoami`")]
    public void IsValid_RejectsShellMetacharacters(string path)
    {
        var result = PrintPathValidator.IsValid(path, "/tmp/allowed", out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }

    [Fact]
    public void IsValid_RejectsMissingFile()
    {
        var result = PrintPathValidator.IsValid("/tmp/allowed/does-not-exist.txt", "/tmp/allowed", out var error);

        Assert.False(result);
        Assert.NotNull(error);
    }
}
