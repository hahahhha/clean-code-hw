using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Infrastructure.Handlers.Inline;

public class StrongHandler :UnderscoreMarkerHandler, IInlineMarkerHandler
{
    public InlineMarkerType MarkerType { get; } = InlineMarkerType.Strong;
    
    public bool CanOpen(
        ReadOnlyMemory<char> markdown, 
        MarkerModel<InlineMarkerType> marker,
        WordDigitMap wordDigitMap)
    {
        var span = markdown.Span;
        if (marker.Type != InlineMarkerType.Strong)
            return false;

        var after = marker.StartIndex + marker.Value.Length;

        return after < markdown.Length &&
               !char.IsWhiteSpace(span[after]) &&
               !IsInsideWordWithDigits(markdown, marker, wordDigitMap);
    }

    public bool CanClose(
        ReadOnlyMemory<char> markdown, 
        MarkerModel<InlineMarkerType> marker,
        WordDigitMap wordDigitMap)
    {
        var span = markdown.Span;
        if (marker.Type != InlineMarkerType.Strong)
            return false;

        var before = marker.StartIndex - 1;

        return before >= 0 &&
               !char.IsWhiteSpace(span[before]) &&
               !IsInsideWordWithDigits(markdown, marker, wordDigitMap);
    }
    
    public bool CanFormPair(
        ReadOnlyMemory<char> markdown, 
        InlineMarkerPair pair,
        WordDigitMap wordDigitMap)
    {
        var span = markdown.Span;
        var opening = pair.Opening;
        var closing = pair.Closing;

        if (opening.Type != InlineMarkerType.Strong)
            return false;

        if (opening.Type != closing.Type || opening.Value != closing.Value)
            return false;

        var contentStart = opening.StartIndex + opening.Value.Length;
        var contentEnd = closing.StartIndex;

        if (contentStart >= contentEnd)
            return false;

        if (char.IsWhiteSpace(span[contentStart]) ||
            char.IsWhiteSpace(span[contentEnd - 1]))
            return false;

        if (IsInsideWordWithDigits(markdown, opening, wordDigitMap) ||
            IsInsideWordWithDigits(markdown, closing, wordDigitMap))
            return false;

        if (IsInsideDifferentWords(markdown, pair))
            return false;

        return true;
    }

    public InlineNode CreateNode(IReadOnlyList<InlineNode> children)
    {
        return new StrongNode(children);
    }

    public bool CanContain(InlineMarkerType markerType)
    {
        // на данный момент по конфигурации нет запрещенных для вложения тегов
        return markerType != InlineMarkerType.Unknown;
    }
}