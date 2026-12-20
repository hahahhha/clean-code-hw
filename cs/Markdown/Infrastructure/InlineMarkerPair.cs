using Markdown.Enums;
using Markdown.Models;

namespace Markdown.Infrastructure;

public record InlineMarkerPair(
    MarkerModel<InlineMarkerType> Opening,
    MarkerModel<InlineMarkerType> Closing
);