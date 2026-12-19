using Markdown.Models;

namespace Markdown.Infrastructure;

public static class MarkdownTokenizer
{
    /// <summary>
    /// Создает readonly список маркеров без учета порядка, ограничений
    /// </summary>
    /// <param name="markdown">Текст для токенизации</param>
    /// <returns></returns>
    public static IReadOnlyList<MarkerModel> Tokenize(string markdown)
    {
        var result = new List<MarkerModel>();
        for (var i = 0; i < markdown.Length; i++)
        {
            if (MarkdownSyntax.TryGetMarker(markdown, i, out var marker))
            {
                result.Add(marker);
                i += marker.Length - 1; // -1, т.к. в цикле i инкрементируется
            }
        }
        
        return result;
    }    
}