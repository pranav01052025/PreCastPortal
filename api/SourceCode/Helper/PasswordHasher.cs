using System.Security.Cryptography;

namespace CustDataAPI.Helper
{
    public class PasswordHasher
    {

        private static RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
        private static readonly int SALTSIZE = 16;
        private static readonly int HASHSIZE = 20;
        private static readonly int ITERATIONS = 10000;

        public static string HashPassword(string password)
        {
            byte[] salt;
            rng.GetBytes(salt = new byte[SALTSIZE]);
            var key = new Rfc2898DeriveBytes(password, salt, iterations: ITERATIONS);
            var hash = key.GetBytes(HASHSIZE);

            var hashBytes = new byte[SALTSIZE + HASHSIZE];
            Array.Copy(salt, 0, hashBytes, 0, SALTSIZE);
            Array.Copy(hash, 0, hashBytes, SALTSIZE, HASHSIZE);
            var base64Hash = Convert.ToBase64String(hashBytes);

            return base64Hash;
        }

        public static bool VerifyPassword(string password, string base64Hash)
        {
            var hashBytes = Convert.FromBase64String(base64Hash);
            var salt = new byte[SALTSIZE];
            Array.Copy(hashBytes, 0, salt, 0, SALTSIZE);
            var key = new Rfc2898DeriveBytes(password, salt, iterations: ITERATIONS);
            byte[] hash = key.GetBytes(HASHSIZE);

            for (var i = 0; i < HASHSIZE; i++)
            {
                if (hashBytes[i + SALTSIZE] != hash[i])
                    return false;
            }

            return true;
        }
    }
}
