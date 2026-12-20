using Markdown.Models.AST;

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
        throw new NotImplementedException();
    }
}