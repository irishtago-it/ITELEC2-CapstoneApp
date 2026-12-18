using System.Security.Cryptography;

namespace CapstoneApp
{
    // ONE helper used for BOTH creating and checking passwords, so the settings can never differ.
    // PBKDF2-HMAC-SHA256, 600,000 iterations, 16-byte random salt, 32-byte hash.
    public static class PasswordHasher
    {
        public const int SaltSize = 16;
        public const int HashSize = 32;
        public const int Iterations = 600000;

        public static byte[] NewSalt()
        {
            return RandomNumberGenerator.GetBytes(SaltSize);
        }

        public static byte[] Hash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        }

        public static bool Verify(string password, byte[] salt, byte[] expectedHash)
        {
            byte[] actual = Hash(password, salt);
            return CryptographicOperations.FixedTimeEquals(actual, expectedHash);
        }
    }
}
