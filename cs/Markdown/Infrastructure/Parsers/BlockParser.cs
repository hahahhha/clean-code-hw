using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Infrastructure.Handlers.Block;
using Markdown.Models;

namespace Markdown.Infrastructure.Parsers;

public class BlockParser
{
    private readonly List<IBlockMarkerHandler> handlers =
    [
        new HeadingHandler()
    ];

    /// <summary>
    /// Преобразует Markdown-документ в последовательность блоков
    /// </summary>
    public List<BlockMarkdownModel> Parse(string markdown)
    {
        var result = new List<BlockMarkdownModel>();

        foreach (var paragraph in SplitIntoParagraphs(markdown))
        {
            result.Add(ParseParagraph(paragraph));
        }

        return result;
    }

    /// <summary>
    /// Определяет тип блока и делегирует его обработку
    /// </summary>
    private BlockMarkdownModel ParseParagraph(string paragraph)
    {
        if (MarkdownSyntax.TryGetBlockMarker(paragraph, 0, out var marker)
            && marker is not null)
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
    /// Разделяет текст на непустые абзацы, сохраняя одиночные переносы строк
    /// </summary>
    private static IEnumerable<string> SplitIntoParagraphs(string markdown)
    {
        // нормализация переносов
        markdown = markdown.Replace("\r\n", "\n");

        var startIndex = 0;

        for (var i = 0; i < markdown.Length; i++)
        {
            if (!markdown.AsSpan(i).StartsWith(
                    MarkdownSyntax.ParagraphSeparator,
                    StringComparison.Ordinal))
            {
                continue;
            }

            if (i > startIndex)
                yield return markdown[startIndex..i];

            // пропускаем все последовательные переносы строк
            while (i + 1 < markdown.Length && markdown[i + 1] == '\n')
                i++;

            startIndex = i + 1;
        }

        // последний абзац может не иметь разделителя
        if (startIndex < markdown.Length)
            yield return markdown[startIndex..];
    }
}