namespace Markdown.Infrastructure;

public class WordDigitMap
{
    private readonly Dictionary<int, bool> isSymbolInWordWithDigitsByIndex;
    
    private static readonly HashSet<char> WordBoundaries =
    [
        ' ', '\t', '\n', '\r',
        '.', ',', '!', '?', ':', ';',
        '-', '—', '–',
        '(', ')', '[', ']', '{', '}',
        '"'
    ];

    public WordDigitMap(ReadOnlyMemory<char> markdown)
    {
        isSymbolInWordWithDigitsByIndex = DefineWordsIndexesWithDigits(markdown);
    }
    
    public bool IsSymbolInWordWithDigits(int index)
    {
        return isSymbolInWordWithDigitsByIndex.GetValueOrDefault(index, false);
    }

    private Dictionary<int, bool> DefineWordsIndexesWithDigits(ReadOnlyMemory<char> markdown)
    {
        var span = markdown.Span;
        var result = new Dictionary<int, bool>();
        var startIndex = 0;
        var hasDigits = false;

        for (var i = 0; i <= markdown.Length; i++)
        {
            if (i < markdown.Length && !WordBoundaries.Contains(span[i]))
            {
                if (char.IsDigit(span[i]))
                    hasDigits = true;

                continue;
            }

            if (hasDigits)
            {
                for (var j = startIndex; j < i; j++)
                    result.Add(j, true);
            }

            startIndex = i + 1;
            hasDigits = false;
        }

        return result;
    }
}