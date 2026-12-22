using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public static class InlineTokenizer
{
    /// <summary>
    /// Создает readonly список inline маркеров без учета порядка, ограничений, но с учетом экранирования
    /// </summary>
    /// <param name="markdown">Текст для токенизации</param>
    /// <returns></returns>
    public static IReadOnlyList<MarkerModel<InlineMarkerType>> Tokenize(
        ReadOnlyMemory<char> markdown)
    {
        var result = new List<MarkerModel<InlineMarkerType>>();

        for (var i = 0; i < markdown.Length; i++)
        {
            if (MarkdownEscaping.IsEscapeSequence(markdown, i))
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
}