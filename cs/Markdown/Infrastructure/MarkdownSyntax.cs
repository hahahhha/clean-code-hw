using System.Diagnostics.CodeAnalysis;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public static class MarkdownSyntax
{
    public const char Escape = '\\';
    public static ReadOnlySpan<char> ParagraphSeparator => "\n\n";
    
    // сортировка необходима для корректного определения типа маркера
    // (подумал, что если другой разработчик придет, то может добавить маркер, не соблюдая это условие)
    private static readonly (string Value, InlineMarkerType Type)[] InlineMarkers =
        new (string Value, InlineMarkerType Type)[]
            {
                ("_", InlineMarkerType.Emphasis),
                ("__", InlineMarkerType.Strong)
            }
            .OrderByDescending(marker => marker.Value.Length)
            .ToArray();

    private static readonly (string Value, BlockMarkerType Type)[] BlockMarkers =
        new (string Value, BlockMarkerType Type)[]
            {
                ("# ", BlockMarkerType.Heading),
                ("- ", BlockMarkerType.ListItem)
            }
            .OrderByDescending(marker => marker.Value.Length)
            .ToArray();

    public static bool TryGetInlineMarker(ReadOnlyMemory<char> markdown, int startIndex,
        out MarkerModel<InlineMarkerType>? markerModel)
    {
        return TryGetMarker(markdown, startIndex, InlineMarkers, out markerModel);
    }
    
    public static bool TryGetBlockMarker(ReadOnlyMemory<char> markdown, int startIndex,
        [NotNullWhen(true)] out MarkerModel<BlockMarkerType>? markerModel)
    {
        return TryGetMarker(markdown, startIndex, BlockMarkers, out markerModel);
    }
    
    /// <summary>
    /// Ищет наиболее длинный маркер, начинающийся с указанной позиции
    /// </summary>
    /// <param name="markdown">Исходный текст разметки</param>
    /// <param name="startIndex">Индекс начала проверки</param>
    /// <param name="markerModel">
    /// Найденный маркер или null, если маркер не обнаружен
    /// </param>
    /// <returns>
    /// true, если маркер найден, иначе - false
    /// </returns>
    private static bool TryGetMarker<TMarkerType>(
        ReadOnlyMemory<char> markdown,
        int startIndex,
        (string Value, TMarkerType Type)[] markers,
        out MarkerModel<TMarkerType>? markerModel)
        where TMarkerType : struct, Enum
    {
        markerModel = null;

        if (startIndex < 0 || startIndex >= markdown.Length)
            return false;

        var remaining = markdown.Span[startIndex..];

        foreach (var (value, type) in markers)
        {
            if (!remaining.StartsWith(value, StringComparison.Ordinal))
                continue;

            markerModel = new MarkerModel<TMarkerType>(type, value, startIndex);
            return true;
        }

        return false;
    }
}