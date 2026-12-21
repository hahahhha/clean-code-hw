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
    public void ParseToAst_ParagraphWithStrong_ReturnsParagraphWithStrongNode()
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
    
    [Test]
    public void ParseToAst_HeadingWithNestedFormatting_ReturnsHeadingWithNestedNodes()
    {
        const string markdown = "# Заголовок __с _разными_ символами__";

        var expected = new DocumentNode(
        [
            new HeadingNode(
            [
                new TextNode("Заголовок "),
                new StrongNode(
                [
                    new TextNode("с "),
                    new EmphasisNode(
                    [
                        new TextNode("разными")
                    ]),
                    new TextNode(" символами")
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
    
    [Test]
    public void ParseToAst_MultipleBlocks_ReturnsNodesInCorrectOrder()
    {
        const string markdown = "# Заголовок\n\nОбычный _текст_.\n\n__Конец__";

        var expected = new DocumentNode(
        [
            new HeadingNode(
            [
                new TextNode("Заголовок")
            ]),
            new ParagraphNode(
            [
                new TextNode("Обычный "),
                new EmphasisNode(
                [
                    new TextNode("текст")
                ]),
                new TextNode(".")
            ]),
            new ParagraphNode(
            [
                new StrongNode(
                [
                    new TextNode("Конец")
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