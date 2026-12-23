using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Infrastructure.Handlers.Block;
using Markdown.Models;

namespace Markdown.Infrastructure.Parsers;

public class BlockParser
{
    private readonly List<IBlockMarkerHandler> handlers =
    [
        new HeadingHandler(),
        new UnorderedListHandler()
    ];

    /// <summary>
    /// Преобразует Markdown-документ в последовательность блоков
    /// </summary>
    public IEnumerable<BlockMarkdownModel> Parse(string markdown)
    {
        return SplitIntoParagraphs(markdown).Select(ParseParagraph);
    }

    /// <summary>
    /// Определяет тип блока и делегирует его обработку
    /// </summary>
    private BlockMarkdownModel ParseParagraph(ReadOnlyMemory<char> paragraph)
    {
        if (MarkdownSyntax.TryGetBlockMarker(paragraph, 0, out var marker))
        {
            foreach (var handler in handlers)
            {
                if (handler.CanHandle(paragraph, marker))
                    return handler.Handle(paragraph, marker);
            }
        }

        return new BlockMarkdownModel(BlockMarkerType.Paragraph, paragraph);
    }

    /// <summary>
    /// Разделяет текст на непустые абзацы, выделяя каждый пункт списка в отдельный блок
    /// </summary>
    private static IEnumerable<ReadOnlyMemory<char>> SplitIntoParagraphs(string markdown)
    {
        // нормализация переносов
        markdown = markdown.Replace("\r\n", "\n");

        var startIndex = 0;

        for (var i = 0; i < markdown.Length; i++)
        {
            if (markdown[i] != '\n')
                continue;

            if (i > startIndex && i + 1 < markdown.Length &&
                !markdown.AsSpan(i).StartsWith(MarkdownSyntax.ParagraphSeparator) &&
                !IsListItem(markdown, startIndex) && !IsListItem(markdown, i + 1))
                continue;

            if (i > startIndex)
                yield return markdown.AsMemory(startIndex, i - startIndex);

            // пропускаем все последовательные переносы строк
            while (i + 1 < markdown.Length && markdown[i + 1] == '\n')
                i++;

            startIndex = i + 1;
        }

        // последний абзац может не иметь разделителя
        if (startIndex < markdown.Length)
            yield return markdown.AsMemory(startIndex);
    }

    private static bool IsListItem(string markdown, int index)
    {
        return MarkdownSyntax.TryGetBlockMarker(markdown.AsMemory(), index, out var marker)
            && marker.Type == BlockMarkerType.ListItem;
    }
}