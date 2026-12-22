using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Infrastructure.Parsers;

public class InlineParser
{
    private readonly InlineMarkerMatcher matcher;
    private readonly Dictionary<InlineMarkerType, IInlineMarkerHandler> handlerByType;

    public InlineParser(
        InlineMarkerMatcher matcher,
        IEnumerable<IInlineMarkerHandler> handlers)
    {
        this.matcher = matcher;

        handlerByType = handlers.ToDictionary(handler => handler.MarkerType);
    }
    
    public IReadOnlyList<InlineNode> Parse(string markdown)
    {
        return Parse(markdown.AsMemory());
    }

    public IReadOnlyList<InlineNode> Parse(ReadOnlyMemory<char> markdownMemory)
    {
        var wordDigitMap = new WordDigitMap(markdownMemory);
        var inlineMarkers = InlineTokenizer.Tokenize(markdownMemory);
        var existingPairs = matcher.Match(markdownMemory, inlineMarkers, wordDigitMap);
        
        var pairByOpeningIndex = existingPairs.ToDictionary(
            pair => pair.Opening.StartIndex);

        return BuildNodes(markdownMemory, pairByOpeningIndex, 0, markdownMemory.Span.Length, null);
    }
    
    private IReadOnlyList<InlineNode> BuildNodes(
        ReadOnlyMemory<char> markdown,
        IReadOnlyDictionary<int, InlineMarkerPair> pairByOpeningIndex,
        int start,
        int end,
        IInlineMarkerHandler? parentHandler)
    {
        var nodes = new List<InlineNode>();
        var span = markdown.Span;

        var textStart = start;
        var index = start;

        while (index < end)
        {
            if (!pairByOpeningIndex.TryGetValue(index, out var pair))
            {
                index++;
                continue;
            }

            var markerType = pair.Opening.Type;

            if (parentHandler != null && !parentHandler.CanContain(markerType))
            {
                index = pair.Closing.StartIndex + pair.Closing.Length;
                continue;
            }

            if (textStart < index)
            {
                // nodes.Add(CreateTextNode(markdown[textStart..index]));
                nodes.Add(CreateTextNode(markdown[textStart..index]));
            }

            var handler = handlerByType[markerType];

            var contentStart = pair.Opening.StartIndex + pair.Opening.Length;
            var contentEnd = pair.Closing.StartIndex;

            var children = BuildNodes(
                markdown,
                pairByOpeningIndex,
                contentStart,
                contentEnd,
                handler);

            nodes.Add(handler.CreateNode(children));

            index = contentEnd + pair.Closing.Length;
            textStart = index;
        }

        if (textStart < end)
        {
            nodes.Add(CreateTextNode(markdown[textStart..end]));
        }

        return nodes;
    }
    
    private static TextNode CreateTextNode(ReadOnlyMemory<char> text)
    {
        return new TextNode(MarkdownEscaping.Unescape(text));
    }
}