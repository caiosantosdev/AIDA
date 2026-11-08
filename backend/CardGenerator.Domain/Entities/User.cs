using System.Text.RegularExpressions;
using CardGenerator.Domain.Common;
using CardGenerator.Domain.Exceptions;

namespace CardGenerator.Domain.Entities;

public class User : Entity
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    public User(string email, string passwordHash) : base()
    {
        Email = NormalizeAndValidateEmail(email);
        SetPasswordHash(passwordHash);
    }

    protected User() : base()
    {
    }

    public static string NormalizeAndValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ValidationException("O e-mail é obrigatório.");

        var normalized = email.Trim().ToLowerInvariant();

        if (!EmailRegex.IsMatch(normalized) || normalized.StartsWith('@') || normalized.Contains("@."))
            throw new ValidationException("O formato do e-mail é inválido.");

        return normalized;
    }

    public static void ValidatePassword(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            throw new ValidationException("A senha deve ter no mínimo 8 caracteres.");

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw new ValidationException("A senha deve conter ao menos uma letra e um número.");
    }

    private void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ValidationException("O hash da senha é obrigatório.");

        PasswordHash = passwordHash;
    }
}

