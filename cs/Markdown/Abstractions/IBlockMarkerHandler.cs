using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Abstractions;

public interface IBlockMarkerHandler
{
    public bool CanHandle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType> markerModel);
    
    public BlockMarkdownModel Handle(ReadOnlyMemory<char> markdown, MarkerModel<BlockMarkerType>  markerModel);
}