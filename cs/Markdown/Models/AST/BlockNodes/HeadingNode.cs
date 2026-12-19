using Markdown.Models.AST.InlineNodes;

namespace Markdown.Models.AST.BlockNodes;

public record HeadingNode(
    IReadOnlyList<InlineNode> Children
) : BlockNode;