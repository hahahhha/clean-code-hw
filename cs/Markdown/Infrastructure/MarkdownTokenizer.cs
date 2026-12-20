using Markdown.Models;

namespace Markdown.Infrastructure;

public static class MarkdownTokenizer
{
    /// <summary>
    /// Создает readonly список маркеров без учета порядка, ограничений, но с учетом экранирования
    /// </summary>
    /// <param name="markdown">Текст для токенизации</param>
    /// <returns></returns>
    // public static IReadOnlyList<MarkerModel> Tokenize(string markdown)
    // {
    //     var result = new List<MarkerModel>();
    //     for (var i = 0; i < markdown.Length; i++)
    //     {
    //         if (IsEscapeSequence(markdown, i))
    //         {
    //             i++;
    //             continue;
    //         }
    //         if (MarkdownSyntax.TryGetMarker(markdown, i, out var marker))
    //         {
    //             result.Add(marker);
    //             i += marker.Length - 1; // -1, т.к. в цикле i инкрементируется
    //         }
    //     }
    //     
    //     return result;
    // }    
    //
    // private static bool IsEscapeSequence(string markdown, int index)
    // {
    //     if (markdown[index] != MarkdownSyntax.Escape)
    //         return false;
    //
    //     if (index + 1 >= markdown.Length)
    //         return false;
    //
    //     return markdown[index + 1] == MarkdownSyntax.Escape
    //            || MarkdownSyntax.TryGetMarker(markdown, index + 1, out _);
    // }
}