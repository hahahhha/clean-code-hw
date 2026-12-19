namespace Markdown.Models.AST.InlineNodes;

public record BoldNode(
    IReadOnlyList<InlineNode> Children
) : InlineNode;