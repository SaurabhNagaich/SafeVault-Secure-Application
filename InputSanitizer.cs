using System.Text.RegularExpressions;

// Generated with assistance from Microsoft Copilot
public static class InputSanitizer
{
    public static string Sanitize(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        string sanitized = Regex.Replace(input, "<.*?>", string.Empty);
        sanitized = Regex.Replace(sanitized, @"[;'""--]", string.Empty);

        return sanitized.Trim();
    }
}
