using Markdown.Abstractions;
using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public class InlineMarkerMatcher
{
    private readonly IReadOnlyList<IInlineMarkerHandler> handlers;

    public InlineMarkerMatcher(IEnumerable<IInlineMarkerHandler> handlers)
    {
        this.handlers = handlers.ToArray();
    }

    public IReadOnlyList<InlineMarkerPair> Match(
        string markdown,
        IReadOnlyList<MarkerModel<InlineMarkerType>> markers)
    {
        return null;
    }
}