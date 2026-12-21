using AwesomeAssertions;
using Markdown.Infrastructure;
using Markdown.Models.AST;
using Markdown.Models.AST.BlockNodes;
using Markdown.Models.AST.InlineNodes;

namespace Markdown.Tests;

public class HtmlRendererTests
{
    private HtmlRenderer renderer;

    [SetUp]
    public void Setup()
    {
        renderer = new HtmlRenderer();
    }

    [Test]
    public void Render_HeadingWithNestedFormatting_ReturnsCorrectHtml()
    {
        var document = new DocumentNode(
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

        const string expected =
            "<h1>Заголовок <strong>с <em>разными</em> символами</strong></h1>";

        var actual = renderer.Render(document);

        actual.Should().Be(expected);
    }
}