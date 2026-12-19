using Markdown.Models.AST.InlineNodes;

namespace Markdown.Models.AST.BlockNodes;

public record ParagraphNode(
    IReadOnlyList<InlineNode> Children
) : BlockNode;