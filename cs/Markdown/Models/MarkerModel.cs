using Markdown.Enums;

namespace Markdown.Models;

/// <summary>
/// Класс для описания существующего md тега в markdown тексте
/// </summary>
/// <param name="Type">Тип маркера</param>
/// <param name="Value">Значение, например _ или __</param>
/// <param name="StartIndex">Индекс первого символа тега в тексте</param>
public record MarkerModel<TMarker>(
    TMarker Type,
    string Value,
    int StartIndex) where TMarker : struct, Enum
{
    public int Length =>  Value.Length;
}