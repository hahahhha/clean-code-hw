using Markdown.Enums;
using Markdown.Infrastructure;
using Markdown.Models;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Abstractions;

public interface IInlineMarkerHandler
{
    public InlineMarkerType MarkerType { get; }
    public bool CanOpen(string markdown, MarkerModel<InlineMarkerType> marker);

    public bool CanClose(string markdown, MarkerModel<InlineMarkerType> marker);
    
    public bool CanFormPair(string markdown, InlineMarkerPair pair);
    
    public InlineNode CreateNode(IReadOnlyList<InlineNode> children);

    public bool CanContain(InlineMarkerType markerType);
}