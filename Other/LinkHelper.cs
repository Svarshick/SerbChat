using System.Text.RegularExpressions;

namespace SerbChat.Other;

public static class LinkHelper
{
    private static readonly Regex UrlRegex = new(
        @"https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static string ConvertLinks(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return UrlRegex.Replace(input, "[Ссылка]");
    }
}