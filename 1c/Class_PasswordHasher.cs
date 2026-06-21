
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _1c
{
    public class Class_PasswordHasher
    {
        private const int saltSize = 16;
        private const int hashSize = 20;
        private const int Iterations = 10000;

        public static string Hash(string password)
        {
            byte[] salt = new byte[saltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
            byte[] hash = pbkdf2.GetBytes(hashSize);

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }
        
        public static bool Verify(string password, string hashPassword)
        {
            try 
            {
                var parts = hashPassword.Split('.');
                if (parts.Length != 3)
                    return false;
                int iterations = int.Parse(parts[0]);
                byte[] salt = Convert.FromBase64String(parts[1]); 
                byte[] hash = Convert.FromBase64String(parts[2]);

                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations);
                byte[] hashToCompare = pbkdf2.GetBytes(hash.Length);

                return AreHashesEqual(hash,hashToCompare);
            }
            catch
            {
                return false;
            }
        }
        
        private static bool AreHashesEqual(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);

            return diff == 0;  
        }
    }
}
