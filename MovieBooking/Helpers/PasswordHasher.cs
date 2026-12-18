using System;
using System.Security.Cryptography;

namespace MovieBooking.Helpers
{
    /// <summary>
    /// Salted PBKDF2-SHA256 password hashing.
    /// Stored format: pbkdf2-sha256$iterations$saltBase64$hashBase64
    /// </summary>
    public static class PasswordHasher
    {
        private const string Scheme = "pbkdf2-sha256";
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] key = kdf.GetBytes(KeySize);
                return string.Join("$", Scheme, Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(key));
            }
        }

        public static bool Verify(string password, string stored)
        {
            if (password == null || string.IsNullOrEmpty(stored)) return false;

            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != Scheme) return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations) || iterations < 10000) return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }
            if (expected.Length != KeySize) return false;

            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return FixedTimeEquals(kdf.GetBytes(KeySize), expected);
            }
        }

        /// <summary>Hashes a throwaway value so a login for an unknown email takes as long as a real one.</summary>
        public static void BurnTime(string password)
        {
            Verify(password ?? string.Empty, DummyHash);
        }

        private static readonly string DummyHash = Hash("not-a-real-password");

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
