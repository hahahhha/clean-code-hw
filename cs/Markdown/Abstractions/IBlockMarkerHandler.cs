using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Abstractions;

public interface IBlockMarkerHandler
{
    public bool CanHandle(string markdown, MarkerModel<BlockMarkerType> markerModel);
    
    public BlockMarkdownModel Handle(string markdown, MarkerModel<BlockMarkerType>  markerModel);
}