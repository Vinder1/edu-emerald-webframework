using System.Text.RegularExpressions;
using Amber.Dto;
using FluentValidation;

namespace Amber.Validation;

public class FileCreateValidator : AbstractValidator<CreateFileDto>, Emerald.Validation.IValidator<CreateFileDto>
{
    public FileCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя файла не может быть пустым.")
            .Length(1, 255).WithMessage("Имя файла должно быть от 1 до 255 символов.")
            .MustNotContainInvalidFileNameChars().WithMessage("Имя файла не может содержать символы: / \\ : * ? \" < > |")
            .MustNotBeSpecialNames().WithMessage("Имя файла не может быть '.' или '..'.")
            .MustNotStartOrEndWithWhitespace().WithMessage("Имя файла не должно начинаться или заканчиваться пробелом.")
            .MustNotContainMultipleSpaces().WithMessage("Имя файла не должно содержать несколько пробелов подряд.")
            .MustNotStartOrEndWithDot().WithMessage("Имя файла не должно начинаться или заканчиваться точкой.");
    }
}

public static partial class RepositoryContentNameValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustNotContainInvalidFileNameChars<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name => string.IsNullOrEmpty(name) || !System.IO.Path.GetInvalidFileNameChars().Any(c => name.Contains(c)));
        // Или через Regex: return ruleBuilder.Must(name => !System.Text.RegularExpressions.Regex.IsMatch(name, @"[/\\:*?""<>|]"));
    }

    public static IRuleBuilderOptions<T, string> MustNotBeSpecialNames<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name => name != "." && name != "..");
    }

    public static IRuleBuilderOptions<T, string> MustNotStartOrEndWithWhitespace<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name => string.IsNullOrEmpty(name) || name.Trim() == name);
    }

    public static IRuleBuilderOptions<T, string> MustNotContainMultipleSpaces<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name => string.IsNullOrEmpty(name) || !MyRegex().IsMatch(name));
    }

    public static IRuleBuilderOptions<T, string> MustNotStartOrEndWithDot<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name =>
        {
            if (string.IsNullOrEmpty(name)) return true;
            var trimmed = name.Trim();
            return !trimmed.StartsWith('.') && !trimmed.EndsWith('.');
        });
    }

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex MyRegex();
}