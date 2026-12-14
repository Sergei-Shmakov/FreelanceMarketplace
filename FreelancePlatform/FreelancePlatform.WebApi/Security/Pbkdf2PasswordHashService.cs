using System.Security.Cryptography;
using System.Text;

namespace FreelancePlatform.WebApi.Security;

public sealed class Pbkdf2PasswordHashService : IPasswordHashService
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const string Algorithm = "PBKDF2-SHA256";
    private const int MinimumIterations = 100_000;
    private const int MaximumIterations = 2_000_000;

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var derivedKey = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return string.Concat(
            Algorithm,
            "$1$",
            Iterations,
            "$",
            Convert.ToBase64String(salt),
            "$",
            Convert.ToBase64String(derivedKey));
    }

    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(passwordHash))
            return false;

        var parts = passwordHash.Split('$');

        if (parts.Length != 5 ||
            parts[0] != Algorithm ||
            parts[1] != "1" ||
            !int.TryParse(parts[2], out var iterations) ||
            iterations < MinimumIterations ||
            iterations > MaximumIterations)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[3]);
            var expectedHash = Convert.FromBase64String(parts[4]);

            if (salt.Length != SaltSize || expectedHash.Length != HashSize)
                return false;

            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
