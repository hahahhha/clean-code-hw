using System.Text;

namespace Markdown.Infrastructure;

public static class MarkdownEscaping
{
    public static bool IsEscapeSequence(string markdown, int index)
    {
        if (markdown[index] != MarkdownSyntax.Escape)
            return false;

        if (index + 1 >= markdown.Length)
            return false;

        return markdown[index + 1] == MarkdownSyntax.Escape
               || MarkdownSyntax.TryGetInlineMarker(markdown, index + 1, out _);
    }
    
    /// <summary>
    /// Удаляет символы экранирования у специальных символов
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static string Unescape(string text)
    {
        var result = new StringBuilder(text.Length);

        for (var i = 0; i < text.Length; i++)
        {
            if (IsEscapeSequence(text, i))
                i++;

            result.Append(text[i]);
        }

        return result.ToString();
    }
}