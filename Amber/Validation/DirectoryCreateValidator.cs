using System.Text.RegularExpressions;
using Amber.Dto;
using FluentValidation;

namespace Amber.Validation;

public class DirectoryCreateValidator : AbstractValidator<CreateDirectoryDto>, Emerald.Validation.IValidator<CreateDirectoryDto>
{
    public DirectoryCreateValidator()
    {
         RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя директории не может быть пустым.")
            .Length(1, 50).WithMessage("Имя директории должно быть от 1 до 50 символов.")
            .Must(ValidationHelper.BeValidDirectoryName).WithMessage("Имя директории может содержать только латинские буквы, кириллицу, цифры, '_', '-' и пробел.")
            .MustNotBeSpecialNames().WithMessage("Имя директории не может быть '.' или '..'.")
            .MustNotStartOrEndWithWhitespace().WithMessage("Имя директории не должно начинаться или заканчиваться пробелом.")
            .MustNotContainMultipleSpaces().WithMessage("Имя директории не должно содержать несколько пробелов подряд.");
    }
}

// --- Метод проверки содержимого ---
public static partial class ValidationHelper
{
    private static readonly Regex DirNameRegex = MyRegex();

    public static bool BeValidDirectoryName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return true; // Пустое имя проверяется отдельно
        return DirNameRegex.IsMatch(name);
    }

    [GeneratedRegex(@"^[a-zA-Zа-яА-ЯёЁ0-9_\-\s]+$")]
    private static partial Regex MyRegex();
}