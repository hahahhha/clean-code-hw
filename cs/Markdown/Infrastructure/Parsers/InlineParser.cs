using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Infrastructure.Parsers;

public class InlineParser
{
    private readonly InlineTokenizer tokenizer;
    private readonly InlineMarkerMatcher matcher;
    private readonly Dictionary<InlineMarkerType, IInlineMarkerHandler> handlerByType;

    public InlineParser(
        InlineTokenizer tokenizer,
        InlineMarkerMatcher matcher,
        IEnumerable<IInlineMarkerHandler> handlers)
    {
        this.tokenizer = tokenizer;
        this.matcher = matcher;

        handlerByType = handlers.ToDictionary(handler => handler.MarkerType);
    }
    
    public IReadOnlyList<InlineNode> Parse(string markdown)
    {
        var memory = markdown.AsMemory();
        var inlineMarkers = tokenizer.Tokenize(memory);
        var existingPairs = matcher.Match(memory, inlineMarkers);
        
        var pairByOpeningIndex = existingPairs.ToDictionary(
            pair => pair.Opening.StartIndex);

        return BuildNodes(memory, pairByOpeningIndex, 0, markdown.Length, null);
    }

    public IReadOnlyList<InlineNode> Parse(ReadOnlyMemory<char> markdown)
    {
        return Parse(markdown.ToString());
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