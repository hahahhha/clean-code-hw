using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure.Handlers.Block;

public class UnorderedListHandler : IBlockMarkerHandler
{
    public bool CanHandle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        return markerModel is
        {
            Type: BlockMarkerType.ListItem,
            StartIndex: 0
        };
    }

    public BlockMarkdownModel Handle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType> markerModel)
    {
        var content = markdown[markerModel.Length..];

        return new BlockMarkdownModel(BlockMarkerType.ListItem, content);
    }
}