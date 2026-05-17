using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using NevanaGear.Application.Interfaces;

namespace NevanaGear.Infrastructure.Auth;

public sealed class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 3;
    private const int MemorySize = 65536;
    private const int DegreeOfParallelism = 4;

    public string Hash(string value)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = ComputeHash(value, salt);

        return $"argon2id$v=1${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool Verify(string hash, string value)
    {
        var parts = hash.Split('$');
        if (parts.Length != 4 || parts[0] != "argon2id" || parts[1] != "v=1")
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[2]);
        var expected = Convert.FromBase64String(parts[3]);
        var actual = ComputeHash(value, salt);

        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static byte[] ComputeHash(string value, byte[] salt)
    {
        var argon2 = new Argon2id(Encoding.UTF8.GetBytes(value))
        {
            Salt = salt,
            DegreeOfParallelism = DegreeOfParallelism,
            Iterations = Iterations,
            MemorySize = MemorySize
        };

        return argon2.GetBytes(HashSize);
    }
}
