using Markdown.Enums;
using Markdown.Models.AST;
using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Infrastructure.Parsers;

/// <summary>
/// Парсер маркеров в AST
/// </summary>
public class MarkdownParser(
    BlockParser blockParser,
    InlineParser inlineParser)
{
    public DocumentNode ParseToAst(string markdown)
    {
        var blocks = blockParser.Parse(markdown);
        var nodes = new List<BlockNode>();

        List<ListItemNode>? currentList = null;

        foreach (var block in blocks)
        {
            var children = inlineParser.Parse(block.Inner);

            if (block.Type == BlockMarkerType.ListItem)
            {
                if (currentList is null)
                {
                    currentList = new List<ListItemNode>();
                    nodes.Add(new UnorderedListNode(currentList));
                }

                currentList.Add(new ListItemNode(children));
                continue;
            }

            currentList = null;
            nodes.Add(CreateBlockNode(block.Type, children));
        }

        return new DocumentNode(nodes);
    }

    private static BlockNode CreateBlockNode(
        BlockMarkerType type,
        IReadOnlyList<InlineNode> children)
    {
        return type switch
        {
            BlockMarkerType.Heading => new HeadingNode(children),
            BlockMarkerType.Paragraph => new ParagraphNode(children),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}