using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure.Handlers.Inline;

public abstract class UnderscoreMarkerHandler
{
    protected static bool IsInsideWordWithDigits(
        string markdown,
        MarkerModel<InlineMarkerType> marker)
    {
        var start = marker.StartIndex;
        var end = start + marker.Value.Length;

        while (start > 0 && !char.IsWhiteSpace(markdown[start - 1]))
            start--;

        while (end < markdown.Length && !char.IsWhiteSpace(markdown[end]))
            end++;

        for (var i = start; i < end; i++)
        {
            if (char.IsDigit(markdown[i]))
                return true;
        }

        return false;
    }
    
    /// <summary>
    /// Проверяет, находятся ли маркеры в разных словах
    /// </summary>
    protected static bool IsInsideDifferentWords(
        string markdown,
        InlineMarkerPair pair)
    {
        var opening = pair.Opening;
        var closing = pair.Closing;

        var beforeOpening = opening.StartIndex - 1;
        var afterClosing = closing.StartIndex + closing.Value.Length;

        if (beforeOpening < 0 || afterClosing >= markdown.Length)
            return false;

        if (!char.IsLetterOrDigit(markdown[beforeOpening]) ||
            !char.IsLetterOrDigit(markdown[afterClosing]))
            return false;

        for (var i = opening.StartIndex + opening.Value.Length;
             i < closing.StartIndex;
             i++)
        {
            if (char.IsWhiteSpace(markdown[i]))
                return true;
        }

        return false;
    }
}