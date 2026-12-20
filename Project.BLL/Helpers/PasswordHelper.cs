using System.Security.Cryptography;
using System.Text;

namespace CertVerify.BLL.Helpers;

public static class PasswordHelper
{
    public static string Hash(string password) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

    public static bool Verify(string password, string passwordHash)
    {
        try
        {
            var expected = Convert.FromHexString(passwordHash);
            var actual = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return expected.Length == actual.Length && CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
