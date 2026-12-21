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

        foreach (var block in blocks)
        {
            var children = inlineParser.Parse(block.Inner);

            var node = CreateBlockNode(block.Type, children);

            nodes.Add(node);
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