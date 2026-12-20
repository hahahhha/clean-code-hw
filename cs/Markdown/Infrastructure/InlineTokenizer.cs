using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public class InlineTokenizer
{
    /// <summary>
    /// Создает readonly список inline маркеров без учета порядка, ограничений, но с учетом экранирования
    /// </summary>
    /// <param name="markdown">Текст для токенизации</param>
    /// <returns></returns>
    public IReadOnlyList<MarkerModel<InlineMarkerType>> Tokenize(
        string markdown)
    {
        var result = new List<MarkerModel<InlineMarkerType>>();

        for (var i = 0; i < markdown.Length; i++)
        {
            if (IsEscapeSequence(markdown, i))
            {
                i++;
                continue;
            }

            if (MarkdownSyntax.TryGetInlineMarker(markdown, i, out var marker))
            {
                result.Add(marker);
                i += marker.Value.Length - 1;
            }
        }

        return result;
    }

    private static bool IsEscapeSequence(string markdown, int index)
    {
        if (markdown[index] != MarkdownSyntax.Escape)
            return false;

        if (index + 1 >= markdown.Length)
            return false;

        return markdown[index + 1] == MarkdownSyntax.Escape
               || MarkdownSyntax.TryGetInlineMarker(markdown, index + 1, out _);
    }
}