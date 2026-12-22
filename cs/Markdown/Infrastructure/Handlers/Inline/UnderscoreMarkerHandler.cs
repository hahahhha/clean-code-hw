using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure.Handlers.Inline;

public abstract class UnderscoreMarkerHandler
{
    protected static bool IsInsideWordWithDigits(
        ReadOnlyMemory<char> markdown,
        MarkerModel<InlineMarkerType> marker)
    {
        var span = markdown.Span;
        var start = marker.StartIndex;
        var end = start + marker.Value.Length;

        while (start > 0 && !char.IsWhiteSpace(span[start - 1]))
            start--;

        while (end < markdown.Length && !char.IsWhiteSpace(span[end]))
            end++;

        for (var i = start; i < end; i++)
        {
            if (char.IsDigit(span[i]))
                return true;
        }

        return false;
    }
    
    /// <summary>
    /// Проверяет, находятся ли маркеры в разных словах
    /// </summary>
    protected static bool IsInsideDifferentWords(
        ReadOnlyMemory<char> markdown,
        InlineMarkerPair pair)
    {
        var span = markdown.Span;
        var opening = pair.Opening;
        var closing = pair.Closing;

        var beforeOpening = opening.StartIndex - 1;
        var afterClosing = closing.StartIndex + closing.Value.Length;

        if (beforeOpening < 0 || afterClosing >= markdown.Length)
            return false;

        if (!char.IsLetterOrDigit(span[beforeOpening]) ||
            !char.IsLetterOrDigit(span[afterClosing]))
            return false;

        for (var i = opening.StartIndex + opening.Value.Length;
             i < closing.StartIndex;
             i++)
        {
            if (char.IsWhiteSpace(span[i]))
                return true;
        }

        return false;
    }
}