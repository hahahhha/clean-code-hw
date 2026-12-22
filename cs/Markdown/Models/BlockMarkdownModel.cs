using Markdown.Enums;

namespace Markdown.Models;

/// <summary>
/// Модель блочного маркера
/// </summary>
/// <param name="Type">Тип маркера</param>
/// <param name="Value">Содержимое маркера</param>
    public record BlockMarkdownModel(
        BlockMarkerType Type,
        ReadOnlyMemory<char> Inner = default
        );