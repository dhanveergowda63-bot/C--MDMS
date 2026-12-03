
using MDMS.Application.Interfaces.Security;
using MDMS.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MDMS.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly IPasswordHasher<User> _passwordHasher;

    public PasswordService(
        IPasswordHasher<User> passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public string HashPassword(
        User user,
        string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            password);

        return _passwordHasher.HashPassword(
            user,
            password);
    }

    public bool VerifyPassword(
        User user,
        string password)
    {
        if (string.IsNullOrWhiteSpace(
            user.PasswordHash))
        {
            return false;
        }

        if (string.IsNullOrEmpty(password))
        {
            return false;
        }

        var result =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

        return result ==
            PasswordVerificationResult.Success
            ||
            result ==
            PasswordVerificationResult.SuccessRehashNeeded;
    }

    public bool NeedsRehash(
        User user,
        string password)
    {
        if (string.IsNullOrWhiteSpace(
            user.PasswordHash))
        {
            return false;
        }

        var result =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

        return result ==
            PasswordVerificationResult.SuccessRehashNeeded;
    }
}
