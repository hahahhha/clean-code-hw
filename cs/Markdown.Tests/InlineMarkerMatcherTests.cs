using AwesomeAssertions;
using Markdown.Infrastructure;
using Markdown.Infrastructure.Handlers.Inline;

namespace Markdown.Tests;

public class InlineMarkerMatcherTests
{
    private InlineMarkerMatcher matcher;

    [SetUp]
    public void Setup()
    {
        matcher = new InlineMarkerMatcher(
        [
            new EmphasisHandler(),
            new StrongHandler()
        ]);
    }

    [Test]
    public void Match_NestedMarkers_ReturnsBothPairs()
    {
        var markdown = "__текст _курсив_ текст__".AsMemory();
        var wordDigitMap = new WordDigitMap(markdown);
        var markers = InlineTokenizer.Tokenize(markdown);

        IReadOnlyList<InlineMarkerPair> expected =
        [
            new(markers[1], markers[2]),
            new(markers[0], markers[3])
        ];

        var actual = matcher.Match(markdown, markers, wordDigitMap);

        AssertPairsEqual(expected, actual);
    }

    [Test]
    public void Match_IntersectingMarkers_ReturnsEmptyCollection()
    {
        var markdown = "__текст _курсив__ текст_".AsMemory();
        var wordDigitMap = new WordDigitMap(markdown);
        var markers = InlineTokenizer.Tokenize(markdown);

        var actual = matcher.Match(markdown, markers, wordDigitMap);

        actual.Should().BeEmpty();
    }
    
    [Test]
    public void Match_ProhibitedNestedMarkers_ReturnsBothPairs()
    {
        var markdown = "_текст __strong__ текст_".AsMemory();
        var wordDigitMap = new WordDigitMap(markdown);
        var markers = InlineTokenizer.Tokenize(markdown);

        IReadOnlyList<InlineMarkerPair> expected =
        [
            new(markers[1], markers[2]),
            new(markers[0], markers[3])
        ];

        var actual = matcher.Match(markdown, markers, wordDigitMap);

        AssertPairsEqual(expected, actual);
    }
    
    private static void AssertPairsEqual(
        IEnumerable<InlineMarkerPair> expected,
        IEnumerable<InlineMarkerPair> actual)
    {
        actual.Should().BeEquivalentTo(expected, options => options
            .ComparingRecordsByMembers()
            .Using<ReadOnlyMemory<char>>(context =>
                context.Subject.ToString().Should()
                    .Be(context.Expectation.ToString()))
            .WhenTypeIs<ReadOnlyMemory<char>>());
    }
}