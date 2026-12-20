namespace Markdown.Models.AST.InlineNodes;

public record EmphasisNode(
    IReadOnlyList<InlineNode> Children
) : InlineNode;