using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public static class MarkdownSyntax
{
    // сортировка необходима для корректного определения типа маркера
    // (подумал, что если другой разработчик придет, то может добавить маркер, не соблюдая это условие)
    private static readonly (string Value, MarkerType Type)[] Markers =
        new (string Value, MarkerType Type)[]
            {
                ("_", MarkerType.SingleUnderscore),
                ("__", MarkerType.DoubleUnderscore),
                ("# ", MarkerType.Heading)
            }
            .OrderByDescending(marker => marker.Value.Length)
            .ToArray();
    
    private static readonly Dictionary<string, MarkerType> MarkersByValue =
        Markers.ToDictionary(
            marker => marker.Value,
            marker => marker.Type,
            StringComparer.Ordinal);
    
    public const char Escape = '\\';

    public static MarkerType GetMarkerType(string value)
    {
        return MarkersByValue.GetValueOrDefault(value, MarkerType.Unknown);
    }

    public static bool TryGetMarker(
        string markdown,
        int startIndex,
        out MarkerModel? markerModel)
    {
        markerModel = null;

        if (startIndex < 0 || startIndex >= markdown.Length)
            return false;

        var remaining = markdown.AsSpan(startIndex);

        foreach (var (value, type) in Markers)
        {
            if (!remaining.StartsWith(value, StringComparison.Ordinal))
                continue;

            markerModel = new MarkerModel(type, value, startIndex);
            return true;
        }

        return false;
    }
}