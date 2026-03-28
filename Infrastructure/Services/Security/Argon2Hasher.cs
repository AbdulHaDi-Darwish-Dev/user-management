using System.Text;
using System.Security.Cryptography;
using Application.Services.Security;
using Konscious.Security.Cryptography;

namespace Infrastructure.Services.Security
{
    public sealed class Argon2Hasher : IPasswordHasher
    {
        private const int SaltSize = 16;   // حجم الـ Salt
        private const int HashSize = 32;   // حجم الـ Hash
        private const int Iterations = 4;  // عدد التكرارات
        private const int MemorySizeKB = 65536; // 64 MB
        private const int DegreeOfParallelism = 2;

        public string Hash(string password)
        {
            // 1️⃣ توليد Salt عشوائي
            var salt = RandomNumberGenerator.GetBytes(SaltSize);

            // 2️⃣ إعداد Argon2id
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                Iterations = Iterations,
                MemorySize = MemorySizeKB,
                DegreeOfParallelism = DegreeOfParallelism
            };

            // 3️⃣ توليد Hash
            var hash = argon2.GetBytes(HashSize);

            // 4️⃣ تخزين Salt + Hash معًا (Base64)
            var result = new byte[SaltSize + HashSize];

            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);

            return Convert.ToBase64String(result);
        }

        public bool Verify(string password, string hashedPassword)
        {
            var decoded = Convert.FromBase64String(hashedPassword);

            // استخراج Salt من Hash
            var salt = new byte[SaltSize];
            Buffer.BlockCopy(decoded, 0, salt, 0, SaltSize);

            var expectedHash = new byte[HashSize];
            Buffer.BlockCopy(decoded, SaltSize, expectedHash, 0, HashSize);

            // إعادة توليد Hash من كلمة المرور المدخلة
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                Iterations = Iterations,
                MemorySize = MemorySizeKB,
                DegreeOfParallelism = DegreeOfParallelism
            };

            var computedHash = argon2.GetBytes(HashSize);

            // مقارنة ثابتة لمنع Timing Attacks
            return CryptographicOperations.FixedTimeEquals(expectedHash, computedHash);
        }
    }
}