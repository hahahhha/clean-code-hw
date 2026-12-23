namespace Markdown.Models.AST.BlockNodes;

public record UnorderedListNode(
    IReadOnlyList<ListItemNode> Children
    ) : BlockNode;