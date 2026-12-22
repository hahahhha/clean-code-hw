using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Models.AST;

/// <summary>
/// Корневая нода
/// </summary>
/// <param name="Children"></param>
public record DocumentNode(
    IReadOnlyList<BlockNode> Children
) : MarkdownNode;