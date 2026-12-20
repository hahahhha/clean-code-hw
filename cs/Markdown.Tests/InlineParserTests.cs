using AwesomeAssertions;
using Markdown.Infrastructure.Parsers;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Tests;
//
// public class InlineParserTests
// {
//     private InlineParser parser;
//     
//     [SetUp]
//     public void Setup()
//     {
//         parser = new InlineParser();
//     }
//     
//     [Test]
//     public void Parse_TextWithEmphasis_ReturnsTextAndEmphasisNodes()
//     {
//         const string markdown = "Привет, _мир_!";
//
//         IReadOnlyList<InlineNode> expected =
//         [
//             new TextNode("Привет, "),
//             new EmphasisNode(
//             [
//                 new TextNode("мир")
//             ]),
//             new TextNode("!")
//         ];
//
//         var actual = parser.Parse(markdown);
//
//         actual.Should().BeEquivalentTo(expected, options => options
//             .PreferringRuntimeMemberTypes()
//             .WithStrictOrdering());
//     }
// }