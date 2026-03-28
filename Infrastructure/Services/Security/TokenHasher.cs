using System.Text;
using System.Security.Cryptography;
using Application.Services.Security;

namespace Infrastructure.Services.Security
{
    public sealed class TokenHasher : ITokenHasher
    {
        public string Hash(string token)
        {
            using var sha256 = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public bool Verify(string token, string storedHash)
        {
            var hash = Hash(token);

            var storedBytes = Convert.FromBase64String(storedHash);
            var tokenBytes = Convert.FromBase64String(hash);

            return CryptographicOperations.FixedTimeEquals(tokenBytes, storedBytes);
        }
    }
}