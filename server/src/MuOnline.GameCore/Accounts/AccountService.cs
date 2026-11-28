using Microsoft.AspNetCore.Identity;

namespace MuOnline.GameCore.Accounts;

/// <summary>
/// Account registration and password verification. Network throttling, lockout,
/// and session-token issuance must be added at the API boundary before public release.
/// </summary>
public sealed class AccountService(
    AccountRepository repository,
    PasswordHasher<AccountIdentity> passwordHasher)
{
    public async Task<Account> RegisterAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = NormalizeUsername(username);
        ValidatePassword(password);

        var identity = new AccountIdentity(Guid.NewGuid(), normalizedUsername);
        var passwordHash = passwordHasher.HashPassword(identity, password);

        return await repository.CreateAsync(
            identity.AccountId, identity.Username, passwordHash, cancellationToken);
    }

    public async Task<Account?> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = NormalizeUsername(username);
        if (string.IsNullOrEmpty(password))
            return null;

        var stored = await repository.FindByUsernameAsync(normalizedUsername, cancellationToken);
        if (stored is null)
            return null;

        var identity = new AccountIdentity(stored.AccountId, stored.Username);
        var verification = passwordHasher.VerifyHashedPassword(
            identity, stored.PasswordHash, password);

        return verification == PasswordVerificationResult.Failed
            ? null
            : new Account(stored.AccountId, stored.Username, stored.CreatedAt);
    }

    private static string NormalizeUsername(string? username)
    {
        var value = username?.Trim().ToLowerInvariant() ?? string.Empty;
        if (value.Length is < 3 or > 16 ||
            value.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '_'))
        {
            throw new ArgumentException(
                "Username must contain 3 to 16 ASCII letters, digits, or underscores.",
                nameof(username));
        }

        return value;
    }

    private static void ValidatePassword(string? password)
    {
        if (password is null || password.Length is < 8 or > 128)
        {
            throw new ArgumentException(
                "Password must contain between 8 and 128 characters.", nameof(password));
        }
    }
}
