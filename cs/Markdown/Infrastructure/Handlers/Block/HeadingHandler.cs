using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure.Handlers.Block;

public class HeadingHandler : IBlockMarkerHandler
{
    /// <summary>
    /// Проверяет, является ли маркер заголовком в начале абзаца.
    /// </summary>
    public bool CanHandle(string markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        return markerModel is { Type: BlockMarkerType.Heading, StartIndex: 0 };
    }

    /// <summary>
    /// Создает модель заголовка без открывающего маркера.
    /// </summary>
    public BlockMarkdownModel Handle(string markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        var content = markdown[markerModel.Length..];

        return new BlockMarkdownModel(BlockMarkerType.Heading, content);
    }
}