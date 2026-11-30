using System.Globalization;
using System.Text;

public static class Names
{
    public static string Normalize(string name) => RemoveAccents(name.Trim()).ToLowerInvariant();

    static string RemoveAccents(string text)
    {
        var lettersSplitFromTheirAccents = text.Normalize(NormalizationForm.FormD);
        var withoutAccents = new StringBuilder(lettersSplitFromTheirAccents.Length);
        foreach (var ch in lettersSplitFromTheirAccents)
            if (!IsAccent(ch))
                withoutAccents.Append(ch);
        return withoutAccents.ToString().Normalize(NormalizationForm.FormC);
    }

    static bool IsAccent(char ch) => CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark;
}
