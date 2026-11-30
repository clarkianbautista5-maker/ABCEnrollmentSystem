using System;
using System.Security.Cryptography;

namespace ABCEnrollmentSystem
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;
        private const string Prefix = "PBKDF2";

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] key = Derive(password, salt, Iterations, KeySize);
            return Prefix + "$" + Iterations + "$" +
                   Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(key);
        }

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix + "$");
        }

        public static bool Verify(string password, string stored)
        {
            if (!IsHashed(stored)) return false;

            try
            {
                string[] parts = stored.Split('$');
                if (parts.Length != 4) return false;

                int iterations = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Derive(password, salt, iterations, expected.Length);

                return ConstantTimeEquals(expected, actual);
            }
            catch
            {
                return false;
            }
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(length);
            }
        }
        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}