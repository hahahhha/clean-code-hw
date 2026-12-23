using System.Net;
using System.Text;
using Markdown.Models.AST;
using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Infrastructure;

/// <summary>
/// Преобразует AST в HTML
/// </summary>
public class HtmlRenderer
{
    public string Render(DocumentNode document)
    {
        var builder = new StringBuilder();

        for (var i = 0; i < document.Children.Count; i++)
        {
            if (i > 0)
                builder.Append("\n\n");

            RenderBlock(document.Children[i], builder);
        }

        return builder.ToString();
    }

    private static void RenderBlock(BlockNode node, StringBuilder builder)
    {
        switch (node)
        {
            case HeadingNode heading:
                builder.Append("<h1>");
                RenderInlineNodes(heading.Children, builder);
                builder.Append("</h1>");
                break;

            case ParagraphNode paragraph:
                RenderInlineNodes(paragraph.Children, builder);
                break;
                
            case UnorderedListNode list:
                RenderUnorderedList(list, builder);
                break;

            default:
                throw new NotSupportedException();
        }
    }

    private static void RenderInlineNodes(
        IReadOnlyList<InlineNode> nodes,
        StringBuilder builder)
    {
        foreach (var node in nodes)
        {
            switch (node)
            {
                case TextNode text:
                    builder.Append(WebUtility.HtmlEncode(text.Value));
                    break;

                case EmphasisNode emphasis:
                    builder.Append("<em>");
                    RenderInlineNodes(emphasis.Children, builder);
                    builder.Append("</em>");
                    break;

                case StrongNode strong:
                    builder.Append("<strong>");
                    RenderInlineNodes(strong.Children, builder);
                    builder.Append("</strong>");
                    break;

                default:
                    throw new NotSupportedException();
            }
        }
    }
    
    private static void RenderUnorderedList(
        UnorderedListNode node,
        StringBuilder builder)
    {
        builder.Append("<ul>");

        foreach (var item in node.Children)
        {
            builder.Append("<li>");
            RenderInlineNodes(item.Children, builder);
            builder.Append("</li>");
        }

        builder.Append("</ul>");
    }
}