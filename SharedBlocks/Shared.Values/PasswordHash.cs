using System.Security.Cryptography;

namespace SharedBlocks.Shared.Values
{
    public static class PasswordHash
    {
        public static byte[] Salt()
        {
            var guid = Guid.NewGuid().ToByteArray();
            var salt = RandomNumberGenerator.GetBytes(32);
            return guid.Concat(salt).ToArray();
        }
        public static (string passwordHash, string passwordSalt) Hash(string password)
        {
            var salt = Salt();
            var hashPassword = new Rfc2898DeriveBytes(password, salt: salt, 100000, HashAlgorithmName.SHA512).GetBytes(32);
            return (Convert.ToHexString(hashPassword), Convert.ToHexString(salt));
        }
        public static bool Verify(string password, string passwordHash, string passwordSalt)
        {
            return new Rfc2898DeriveBytes(password, salt: Convert.FromHexString(passwordSalt),
            100000, HashAlgorithmName.SHA512).
            GetBytes(32).
            SequenceEqual(Convert.FromHexString(passwordHash));
        }
    }
}