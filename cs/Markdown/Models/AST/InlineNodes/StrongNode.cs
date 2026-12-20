namespace Markdown.Models.AST.InlineNodes;

public record StrongNode(
    IReadOnlyList<InlineNode> Children
) : InlineNode;