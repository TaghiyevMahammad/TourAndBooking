using System.Security.Cryptography;

namespace Service.Helpers.Security
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string passwordHash)
        {
            string[] parts = passwordHash.Split(':');

            if (parts.Length != 2)
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] savedHash = Convert.FromBase64String(parts[1]);
                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, savedHash.Length);

                return CryptographicOperations.FixedTimeEquals(newHash, savedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
