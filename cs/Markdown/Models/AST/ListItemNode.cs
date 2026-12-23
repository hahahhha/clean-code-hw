using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Models.AST;

public record ListItemNode(
    IReadOnlyList<InlineNode> Children
    ): MarkdownNode;