using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public class InlineMarkerMatcher
{
    private readonly IReadOnlyDictionary<InlineMarkerType, IInlineMarkerHandler> handlerByType;

    public InlineMarkerMatcher(IEnumerable<IInlineMarkerHandler> handlers)
    {
        handlerByType = handlers.ToDictionary(
            handler => handler.MarkerType,
            handler => handler);
    }

    /// <summary>
    /// Находит корректные пары маркеров, исключая пересекающиеся
    /// </summary>
    public IReadOnlyList<InlineMarkerPair> Match(
        ReadOnlyMemory<char> markdown,
        IReadOnlyList<MarkerModel<InlineMarkerType>> markers,
        WordDigitMap wordDigitMap)
    {
        var pairs = FindPairs(markdown, markers, wordDigitMap);

        return RemoveIntersectingPairs(pairs, markers);
    }

    private List<InlineMarkerPair> FindPairs(
        ReadOnlyMemory<char> markdown,
        IReadOnlyList<MarkerModel<InlineMarkerType>> markers,
        WordDigitMap wordDigitMap)
    {
        var result = new List<InlineMarkerPair>();

        var openedMarkers =
            new Dictionary<InlineMarkerType, MarkerModel<InlineMarkerType>>();

        foreach (var marker in markers)
        {
            var handler = handlerByType[marker.Type];

            if (openedMarkers.TryGetValue(marker.Type, out var opening) &&
                handler.CanClose(markdown, marker, wordDigitMap))
            {
                var pair = new InlineMarkerPair(opening, marker);

                if (handler.CanFormPair(markdown, pair, wordDigitMap))
                {
                    result.Add(pair);
                    openedMarkers.Remove(marker.Type);
                    continue;
                }
            }

            if (handler.CanOpen(markdown, marker, wordDigitMap))
                openedMarkers.TryAdd(marker.Type, marker);
        }

        return result;
    }

    private static IReadOnlyList<InlineMarkerPair> RemoveIntersectingPairs(
        IReadOnlyList<InlineMarkerPair> pairs,
        IReadOnlyList<MarkerModel<InlineMarkerType>> markers)
    {
        var pairByStartIndex = pairs.ToDictionary(
            pair => pair.Opening.StartIndex);

        var activePairs = new Dictionary<InlineMarkerType, InlineMarkerPair>();
        var invalidPairs = new HashSet<InlineMarkerPair>();

        foreach (var marker in markers)
        {
            if (!pairByStartIndex.TryGetValue(marker.StartIndex, out var pair))
                continue;

            foreach (var activePair in activePairs.Values)
            {
                if (!Intersects(activePair, pair))
                    continue;

                invalidPairs.Add(activePair);
                invalidPairs.Add(pair);
            }

            activePairs[marker.Type] = pair;
        }

        return pairs
            .Where(pair => !invalidPairs.Contains(pair))
            .ToArray();
    }

    private static bool Intersects(
        InlineMarkerPair first,
        InlineMarkerPair second)
    {
        return first.Opening.StartIndex < second.Opening.StartIndex &&
               second.Opening.StartIndex < first.Closing.StartIndex &&
               first.Closing.StartIndex < second.Closing.StartIndex;
    }
}