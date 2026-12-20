using CertVerify.DAL.Model;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace CertVerify.BLL.Helpers;

// Shared contract used by Member 1 verification and Member 2 student updates.
public static class SignatureHelper
{
    public static string CreateSignature(Student student, string secretKey)
    {
        var fields = new[]
        {
            Clean(student.name),
            Clean(student.roll_number),
            Clean(student.registration_number),
            Clean(student.institute),
            student.passing_year.ToString(CultureInfo.InvariantCulture),
            CleanResult(student.result)
        };
        var payload = string.Join('|', fields);
        var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secretKey), Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(signature).ToLowerInvariant();
    }

    private static string Clean(string value) =>
        Regex.Replace(value.Trim(), @"\s+", " ").ToUpperInvariant();

    private static string CleanResult(string value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
            ? result.ToString("0.00", CultureInfo.InvariantCulture)
            : Clean(value);
}
