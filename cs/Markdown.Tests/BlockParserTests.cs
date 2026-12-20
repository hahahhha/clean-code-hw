using AwesomeAssertions;
using Markdown.Enums;
using Markdown.Infrastructure.Parsers;
using Markdown.Models;

namespace Markdown.Tests;

public class BlockParserTests
{
    private BlockParser parser;
    
    [SetUp]
    public void Setup()
    {
        parser = new BlockParser();
    }
    
    [Test]
    public void BlockParser_ParsingCorrectly()
    {
        const string markdown = "# _заголовок_\n\nтекст";
        var expected = new BlockMarkdownModel[]
        {
            new (BlockMarkerType.Heading, "_заголовок_"),
            new (BlockMarkerType.Paragraph, "текст")
        };

        var actual = parser.Parse(markdown);
        actual.Should().BeEquivalentTo(expected);
    }
    
    [Test]
    public void BlockParser_HandlesMultipleNewLinesBetweenParagraphs()
    {
        const string markdown = "abc\n\n\n\ndef\n\nxyz";

        var expected = new BlockMarkdownModel[]
        {
            new(BlockMarkerType.Paragraph, "abc"),
            new(BlockMarkerType.Paragraph, "def"),
            new(BlockMarkerType.Paragraph, "xyz")
        };

        var actual = parser.Parse(markdown);

        actual.Should().Equal(expected);
    }
    
    [Test]
    public void BlockParser_RecognizesHeadingOnlyAtParagraphStart()
    {
        const string markdown = "abc # def\n\n#abc\n\n# abc\ndef";

        var expected = new BlockMarkdownModel[]
        {
            new(BlockMarkerType.Paragraph, "abc # def"),
            new(BlockMarkerType.Paragraph, "#abc"),
            new(BlockMarkerType.Heading, "abc\ndef")
        };

        var actual = parser.Parse(markdown);

        actual.Should().Equal(expected);
    }
}