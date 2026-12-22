using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure.Handlers.Block;

public class HeadingHandler : IBlockMarkerHandler
{
    /// <summary>
    /// Проверяет, является ли маркер заголовком в начале абзаца.
    /// </summary>
    public bool CanHandle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        var span = markdown.Span;
        var index = markerModel.StartIndex;
        var isTwoEscapesAbove = index >= 2 &&
                                span[index - 2] == '\n' &&
                                span[index - 1] == '\n';
        return markerModel.Type == BlockMarkerType.Heading && (isTwoEscapesAbove || index == 0);
    }

    /// <summary>
    /// Создает модель заголовка без открывающего маркера.
    /// </summary>
    public BlockMarkdownModel Handle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        var span = markdown.Span;
        var content = markdown[markerModel.Length..];

        return new BlockMarkdownModel(BlockMarkerType.Heading, content);
    }
}