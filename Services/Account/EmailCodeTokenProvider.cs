using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using StartupLab.Models.Entities;

namespace StartupLab.Services.Account;

/// <summary>
/// Makes the 6-digit login codes sent by email. A code works for 5 minutes and only once, and a new code replaces the old one.
/// Only a hash of the code is stored, in Identity's user token table.
/// </summary>
public class EmailCodeTokenProvider(TimeProvider timeProvider) : IUserTwoFactorTokenProvider<User>
{
    public const string ProviderName = "EmailCode";

    public static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);

    private const string LoginProvider = "StartupLab";
    private const string TokenName = "EmailLoginCode";

    public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<User> manager, User user) => manager.IsEmailConfirmedAsync(user);

    public async Task<string> GenerateAsync(string purpose, UserManager<User> manager, User user)
    {
        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        var expires = timeProvider.GetUtcNow().Add(CodeLifetime).ToUnixTimeSeconds();
        await manager.SetAuthenticationTokenAsync(user, LoginProvider, TokenName, $"{expires}|{purpose}|{Hash(code)}");
        return code;
    }

    public async Task<bool> ValidateAsync(string purpose, string token, UserManager<User> manager, User user)
    {
        var stored = await manager.GetAuthenticationTokenAsync(user, LoginProvider, TokenName);
        var parts = stored?.Split('|');
        if (parts is not { Length: 3 } || !long.TryParse(parts[0], out var expires))
        {
            return false;
        }

        if (timeProvider.GetUtcNow().ToUnixTimeSeconds() > expires)
        {
            await manager.RemoveAuthenticationTokenAsync(user, LoginProvider, TokenName);
            return false;
        }

        var matches = parts[1] == purpose && CryptographicOperations.FixedTimeEquals(
            Encoding.ASCII.GetBytes(Hash(token.Trim())),
            Encoding.ASCII.GetBytes(parts[2]));
        if (matches)
        {
            await manager.RemoveAuthenticationTokenAsync(user, LoginProvider, TokenName);
        }

        return matches;
    }

    private static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
