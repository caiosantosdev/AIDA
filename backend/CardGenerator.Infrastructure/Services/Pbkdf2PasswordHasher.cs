using CardGenerator.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CardGenerator.Infrastructure.Services;

public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();
    private static readonly object DummyUser = new();
    private static readonly string DummyHash = new PasswordHasher<object>().HashPassword(DummyUser, "dummy-timing-mitigation-password");

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(DummyUser, password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var result = _hasher.VerifyHashedPassword(DummyUser, passwordHash, password);
        return result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded;
    }

    public void VerifyDummyPassword(string password)
    {
        _hasher.VerifyHashedPassword(DummyUser, DummyHash, password);
    }
}

