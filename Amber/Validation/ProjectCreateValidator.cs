namespace Amber.Validation;

using Amber.Dto;
using FluentValidation;

public class ProjectCreateValidator : AbstractValidator<NewProjectDto>, Emerald.Validation.IValidator<NewProjectDto>
{
    private static readonly HashSet<string> CSharpKeywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked", "class", "const", "continue",
        "decimal", "default", "delegate", "do", "double", "else", "enum", "event", "explicit", "extern", "false", "finally",
        "fixed", "float", "for", "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
        "long", "namespace", "new", "null", "object", "operator", "out", "override", "params", "private", "protected",
        "public", "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string",
        "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort",
        "using", "virtual", "void", "volatile", "while", "add", "alias", "ascending", "async", "await", "by", "descending",
        "dynamic", "equals", "from", "get", "global", "group", "init", "into", "join", "let", "nameof", "notnull", "on",
        "orderby", "partial", "remove", "select", "set", "unmanaged", "value", "var", "when", "where", "with", "yield"
    };

    public ProjectCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя проекта не может быть пустым.")
            .Length(1, 100).WithMessage("Имя проекта должно быть от 1 до 100 символов.")
            .Must(BeAValidIdentifierWithHyphens).WithMessage("Имя проекта может содержать только латинские буквы, цифры, '_' и '-' и должно начинаться не с цифры.")
            .Must(name => !name.Contains('.')).WithMessage("Имя проекта не может содержать точки.")
            .Must(name => !CSharpKeywords.Contains(name, StringComparer.OrdinalIgnoreCase)).WithMessage("Имя проекта не может быть ключевым словом C#.");
    }

    private bool BeAValidIdentifierWithHyphens(string name)
    {
        if (string.IsNullOrEmpty(name)) return true;
        // Проверяем регулярным выражением: латиница, цифры, _, -, не начинается с цифры
        return System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z_][a-zA-Z0-9_-]*$");
    }
}