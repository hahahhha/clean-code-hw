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
            new (BlockMarkerType.Heading, "_заголовок_".AsMemory()),
            new (BlockMarkerType.Paragraph, "текст".AsMemory())
        };

        var actual = parser.Parse(markdown);
        
        AssertBlocksEqual(expected, actual);
    }
    
    [Test]
    public void BlockParser_HandlesMultipleNewLinesBetweenParagraphs()
    {
        const string markdown = "abc\n\n\n\ndef\n\nxyz";

        var expected = new BlockMarkdownModel[]
        {
            new(BlockMarkerType.Paragraph, "abc".AsMemory()),
            new(BlockMarkerType.Paragraph, "def".AsMemory()),
            new(BlockMarkerType.Paragraph, "xyz".AsMemory())
        };

        var actual = parser.Parse(markdown);
        
        AssertBlocksEqual(expected, actual);
    }
    
    [Test]
    public void BlockParser_RecognizesHeadingOnlyAtParagraphStart()
    {
        const string markdown = "abc # def\n\n#abc\n\n# abc\ndef";

        var expected = new BlockMarkdownModel[]
        {
            new(BlockMarkerType.Paragraph, "abc # def".AsMemory()),
            new(BlockMarkerType.Paragraph, "#abc".AsMemory()),
            new(BlockMarkerType.Heading, "abc\ndef".AsMemory()),
        };

        var actual = parser.Parse(markdown);

        AssertBlocksEqual(expected, actual);
    }
    
    [Test]
    public void BlockParser_PreservesLineBreaksInsideParagraphsAroundList()
    {
        var blocks = parser.Parse("abc\ndef\n- item\nghi\njkl");

        blocks.Select(block => (block.Type, block.Inner.ToString())).Should().Equal(
            (BlockMarkerType.Paragraph, "abc\ndef"),
            (BlockMarkerType.ListItem, "item"),
            (BlockMarkerType.Paragraph, "ghi\njkl"));
    }

    [Test]
    public void BlockParser_RecognizesListItems()
    {
        const string markdown = "- abc\n- _def_";

        var expected = new[]
        {
            (BlockMarkerType.ListItem, "abc"),
            (BlockMarkerType.ListItem, "_def_")
        };

        var actual = parser.Parse(markdown)
            .Select(block => (block.Type, block.Inner.ToString()));

        actual.Should().Equal(expected);
    }
    
    private static void AssertBlocksEqual(
        IEnumerable<BlockMarkdownModel> expected,
        IEnumerable<BlockMarkdownModel> actual)
    {
        actual
            .Select(block => (block.Type, block.Inner.ToString()))
            .Should()
            .Equal(expected.Select(block =>
                (block.Type, block.Inner.ToString())));
    }
}