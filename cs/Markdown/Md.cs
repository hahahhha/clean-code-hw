using Markdown.Abstractions;
using Markdown.Infrastructure;
using Markdown.Infrastructure.Handlers.Inline;
using Markdown.Infrastructure.Parsers;

namespace Markdown;

public static class Md
{
    private static readonly MarkdownParser Parser = CreateParser();
    private static readonly HtmlRenderer Renderer = new();

    /// <summary>
    /// Преобразует Markdown в HTML
    /// </summary>
    public static string Render(string markdown)
    {
        var document = Parser.ParseToAst(markdown);

        return Renderer.Render(document);
    }

    private static MarkdownParser CreateParser()
    {
        IInlineMarkerHandler[] handlers =
        [
            new EmphasisHandler(),
            new StrongHandler()
        ];

        var tokenizer = new InlineTokenizer();
        var matcher = new InlineMarkerMatcher(handlers);
        var inlineParser = new InlineParser(tokenizer, matcher, handlers);
        var blockParser = new BlockParser();

        return new MarkdownParser(blockParser, inlineParser);
    }
}