using FluentAssertions;
using Markdown.Enums;
using Markdown.Infrastructure;
using Markdown.Models;

namespace Markdown.Tests;

public class MarkdownTokenizerTests
{
    [Test]
    public void Tokenizer_ReturnsCorrectListOfMarkerModels()
    {
        const string markdown = "_a__b_c__d_";
        IReadOnlyList<MarkerModel> expected = new List<MarkerModel>
        {
            new(MarkerType.SingleUnderscore, "_", 0),
            new(MarkerType.DoubleUnderscore, "__", 2),
            new(MarkerType.SingleUnderscore, "_", 5),
            new(MarkerType.DoubleUnderscore, "__", 7),
            new(MarkerType.SingleUnderscore, "_", 10)
        };
        
        var actual = MarkdownTokenizer.Tokenize(markdown);
        actual.Should().Equal(expected);
    }

    [Test]
    public void Tokenizer_DoesNotTakeEscapedMarker()
    {
        const string markdown = @"\_a_b_c";
        IReadOnlyList<MarkerModel> expected = new List<MarkerModel>
        {
            new(MarkerType.SingleUnderscore, "_", 3),
            new(MarkerType.SingleUnderscore, "_", 5)
        };
        
        var actual = MarkdownTokenizer.Tokenize(markdown);
        
        actual.Should().Equal(expected);
    }
}