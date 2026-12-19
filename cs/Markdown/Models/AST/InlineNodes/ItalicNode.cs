namespace Markdown.Models.AST.InlineNodes;

public record ItalicNode(
    IReadOnlyList<InlineNode> Children
) : InlineNode;