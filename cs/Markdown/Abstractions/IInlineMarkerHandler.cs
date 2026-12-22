using Markdown.Enums;
using Markdown.Infrastructure;
using Markdown.Models;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Abstractions;

public interface IInlineMarkerHandler
{
    public InlineMarkerType MarkerType { get; }
    public bool CanOpen(ReadOnlyMemory<char> markdown, MarkerModel<InlineMarkerType> marker, WordDigitMap wordDigitMap);

    public bool CanClose(ReadOnlyMemory<char> markdown, MarkerModel<InlineMarkerType> marker, WordDigitMap wordDigitMap);
    
    public bool CanFormPair(ReadOnlyMemory<char> markdown, InlineMarkerPair pair, WordDigitMap wordDigitMap);
    
    public InlineNode CreateNode(IReadOnlyList<InlineNode> children);

    public bool CanContain(InlineMarkerType markerType);
}