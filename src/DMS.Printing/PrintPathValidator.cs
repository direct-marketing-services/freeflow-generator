namespace DMS.Printing;

public static class PrintPathValidator
{
    private static readonly char[] ShellMetacharacters = { ';', '&', '|', '$', '`', '<', '>', '\n', '\r' };

    public static bool IsValid(string filePath, string allowedDirectory, out string? errorMessage)
    {
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(filePath))
        {
            errorMessage = "File path is required.";
            return false;
        }

        if (filePath.IndexOfAny(ShellMetacharacters) >= 0)
        {
            errorMessage = "File path contains invalid characters.";
            return false;
        }

        if (!Path.IsPathFullyQualified(filePath))
        {
            errorMessage = "File path must be absolute.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(allowedDirectory))
        {
            errorMessage = "No output directory is configured for path validation.";
            return false;
        }

        var fullAllowed = Path.GetFullPath(allowedDirectory);
        var fullPath = Path.GetFullPath(filePath);

        if (!fullPath.StartsWith(fullAllowed, StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "File path is outside the allowed output directory.";
            return false;
        }

        if (!File.Exists(fullPath))
        {
            errorMessage = "File does not exist.";
            return false;
        }

        return true;
    }
}
