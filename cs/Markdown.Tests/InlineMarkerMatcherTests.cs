using AwesomeAssertions;
using Markdown.Infrastructure;
using Markdown.Infrastructure.Handlers.Inline;

namespace Markdown.Tests;

public class InlineMarkerMatcherTests
{
    private InlineMarkerMatcher matcher;
    private InlineTokenizer tokenizer;

    [SetUp]
    public void Setup()
    {
        matcher = new InlineMarkerMatcher(
        [
            new EmphasisHandler(),
            new StrongHandler()
        ]);

        tokenizer = new InlineTokenizer();
    }

    [Test]
    public void Match_NestedMarkers_ReturnsBothPairs()
    {
        const string markdown = "__текст _курсив_ текст__";

        var markers = tokenizer.Tokenize(markdown);

        IReadOnlyList<InlineMarkerPair> expected =
        [
            new(markers[1], markers[2]),
            new(markers[0], markers[3])
        ];

        var actual = matcher.Match(markdown, markers);

        actual.Should().BeEquivalentTo(expected);
    }

    [Test]
    public void Match_IntersectingMarkers_ReturnsEmptyCollection()
    {
        const string markdown = "__текст _курсив__ текст_";

        var markers = tokenizer.Tokenize(markdown);

        var actual = matcher.Match(markdown, markers);

        actual.Should().BeEmpty();
    }
    
    [Test]
    public void Match_ProhibitedNestedMarkers_ReturnsBothPairs()
    {
        const string markdown = "_текст __strong__ текст_";

        var markers = tokenizer.Tokenize(markdown);

        IReadOnlyList<InlineMarkerPair> expected =
        [
            new(markers[1], markers[2]),
            new(markers[0], markers[3])
        ];

        var actual = matcher.Match(markdown, markers);

        actual.Should().BeEquivalentTo(expected);
    }
}