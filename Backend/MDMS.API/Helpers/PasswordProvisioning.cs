
using System.Text;
using MDMS.Application.Interfaces.Security;
using MDMS.Domain.Enums;
using MDMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MDMS.API.Helpers;

public static class PasswordProvisioning
{
    public static async Task<bool> RunAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var passwordService = scope.ServiceProvider
            .GetRequiredService<IPasswordService>();

        Console.Write("Enter user email: ");

        var email = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Email is required.");
            return false;
        }

        var normalizedEmail = email.ToLowerInvariant();

        var user = await context.Users
            .SingleOrDefaultAsync(u =>
                u.Email.ToLower() == normalizedEmail);

        if (user is null)
        {
            Console.WriteLine("User not found.");
            return false;
        }

        if (user.Status != EntityStatus.Active)
        {
            Console.WriteLine("User is not active.");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(
            user.PasswordHash))
        {
            Console.WriteLine(
                "This user already has a password.");

            return false;
        }

        Console.WriteLine($"User: {user.Name}");
        Console.WriteLine($"Role: {user.Role}");

        Console.Write("Enter initial password: ");

        var password = ReadPassword();

        Console.Write("Confirm initial password: ");

        var confirmation = ReadPassword();

        if (password != confirmation)
        {
            Console.WriteLine(
                "Passwords do not match.");

            return false;
        }

        if (password.Length < 15 ||
            password.Length > 128 ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine(
                "Password must contain 15 to 128 characters.");

            return false;
        }

        user.PasswordHash =
            passwordService.HashPassword(
                user,
                password);

        user.MustChangePassword = true;

        // Verify the generated hash before saving.

        if (!passwordService.VerifyPassword(
            user,
            password))
        {
            Console.WriteLine(
                "Password verification failed.");

            return false;
        }

        await context.SaveChangesAsync();

        Console.WriteLine(
            "Password configured successfully.");

        return true;
    }

    private static string ReadPassword()
    {
        var password = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(
                intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;

                    Console.Write("\b \b");
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);

                Console.Write("*");
            }
        }

        return password.ToString();
    }
}
