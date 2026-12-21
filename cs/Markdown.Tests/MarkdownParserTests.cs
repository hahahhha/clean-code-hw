using FluentAssertions;
using Markdown.Abstractions;
using Markdown.Infrastructure;
using Markdown.Infrastructure.Handlers.Inline;
using Markdown.Infrastructure.Parsers;
using Markdown.Models.AST;
using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Tests;

public class MarkdownParserTests
{
    private MarkdownParser markdownParser;
    
    [SetUp]
    public void Setup()
    {
        IInlineMarkerHandler[] handlers =
        [
            new EmphasisHandler(),
            new StrongHandler()
        ];
        var tokenizer = new InlineTokenizer();
        var matcher = new InlineMarkerMatcher(handlers);
        markdownParser = new MarkdownParser(
            new BlockParser(),
            new InlineParser(tokenizer, matcher, handlers));
    }
    
    [Test]
    public void MarkdownParser_ParsingCorrectly()
    {
        const string markdown = "__ab__";
        var expected = new DocumentNode(
        [
            new ParagraphNode(
            [
                new StrongNode(
                [
                    new TextNode("ab")
                ])
            ])
        ]);
        
        var actual = markdownParser.ParseToAst(markdown);
        
        actual.Should().BeEquivalentTo(
            expected,
            options => options
                .ComparingRecordsByMembers()
                .WithStrictOrdering()
                .PreferringRuntimeMemberTypes());
    }
}