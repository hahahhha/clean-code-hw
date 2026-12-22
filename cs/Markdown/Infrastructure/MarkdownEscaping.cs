using System.Text;

namespace Markdown.Infrastructure;

public static class MarkdownEscaping
{
    public static bool IsEscapeSequence(ReadOnlyMemory<char> markdown, int index)
    {
        var span = markdown.Span;
        if (span[index] != MarkdownSyntax.Escape)
            return false;

        if (index + 1 >= markdown.Length)
            return false;

        return span[index + 1] == MarkdownSyntax.Escape
               || MarkdownSyntax.TryGetInlineMarker(markdown, index + 1, out _);
    }
    
    /// <summary>
    /// Удаляет символы экранирования у специальных символов
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static string Unescape(ReadOnlyMemory<char> text)
    {
        var span = text.Span;
        var result = new StringBuilder(text.Length);

        for (var i = 0; i < text.Length; i++)
        {
            if (IsEscapeSequence(text, i))
                i++;

            result.Append(span[i]);
        }

        return result.ToString();
    }
}