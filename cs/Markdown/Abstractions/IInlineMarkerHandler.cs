using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Abstractions;

public interface IInlineMarkerHandler
{
    public bool CanHandle(string markdown, MarkerModel<InlineMarkerType> markerModel);
    
    public InlineMarkdownModel Handle(string markdown, MarkerModel<InlineMarkerType> markerModel);
}