using AwesomeAssertions;
using Markdown.Abstractions;
using Markdown.Infrastructure;
using Markdown.Infrastructure.Handlers.Inline;
using Markdown.Infrastructure.Parsers;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Tests;

public class InlineParserTests
{
    private InlineParser parser;
    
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
        parser = new InlineParser(tokenizer, matcher, handlers);
    }
    
    [Test]
    public void Parse_TextWithEmphasis_ReturnsTextAndEmphasisNodes()
    {
        const string markdown = "Привет, _мир_!";

        IReadOnlyList<InlineNode> expected =
        [
            new TextNode("Привет, "),
            new EmphasisNode(
            [
                new TextNode("мир")
            ]),
            new TextNode("!")
        ];

        var actual = parser.Parse(markdown);

        actual.Should().BeEquivalentTo(expected, options => options
            .PreferringRuntimeMemberTypes()
            .WithStrictOrdering());
    }

    [Test]
    public void Parse_EmphasisInsideStrong_ReturnsEmphasisAndStrongNodes()
    {
        const string markdown = "__a_bc_d__";
        IReadOnlyList<InlineNode> expected =
        [
            new StrongNode([
                new TextNode("a"),
                new EmphasisNode([
                    new TextNode("bc")
                ]),
                new TextNode("d")
            ])
        ];
        
        var actual = parser.Parse(markdown);

        actual.Should().BeEquivalentTo(expected, options => options
            .PreferringRuntimeMemberTypes()
            .WithStrictOrdering());
    }
    
    [Test]
    public void Parse_StrongInsideEmphasis_ReturnsEmphasisAndTextNodes()
    {
        const string markdown = "_a__bc__d_";
        IReadOnlyList<InlineNode> expected =
        [
            new EmphasisNode([
                new TextNode("a__bc__d")
            ])
        ];
        
        var actual = parser.Parse(markdown);

        actual.Should().BeEquivalentTo(expected, options => options
            .PreferringRuntimeMemberTypes()
            .WithStrictOrdering());
    }
    
    [TestCase(@"\_текст\_", "_текст_")]
    [TestCase(@"сим\вол", @"сим\вол")]
    [TestCase(@"\\", @"\")]
    [TestCase(@"текст\", @"текст\")]
    [TestCase(@"\ ", @"\ ")]
    public void Parse_EscapedCharacters_ReturnsCorrectText(
        string markdown,
        string expectedText)
    {
        IReadOnlyList<InlineNode> expected =
        [
            new TextNode(expectedText)
        ];

        var actual = parser.Parse(markdown);

        actual.Should().BeEquivalentTo(expected, options => options
            .PreferringRuntimeMemberTypes()
            .WithStrictOrdering());
    }
    
    [Test]
    public void Parse_EscapedBackslashBeforeEmphasis_ReturnsTextAndEmphasis()
    {
        const string markdown = @"\\_текст_";

        IReadOnlyList<InlineNode> expected =
        [
            new TextNode(@"\"),
            new EmphasisNode(
            [
                new TextNode("текст")
            ])
        ];

        var actual = parser.Parse(markdown);

        actual.Should().BeEquivalentTo(expected, options => options
            .PreferringRuntimeMemberTypes()
            .WithStrictOrdering());
    }
}