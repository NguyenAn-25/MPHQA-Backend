using System.Security.Cryptography;
using System.Text;

namespace DotNetSkeleton.Modules.WalletModule.Helpers;

internal static class PaymentSignature
{
    public static string Sign(string value, string secret, bool sha512)
    {
        var key = Encoding.UTF8.GetBytes(secret);
        var bytes = Encoding.UTF8.GetBytes(value);
        return Convert.ToHexString(sha512 ? HMACSHA512.HashData(key, bytes) : HMACSHA256.HashData(key, bytes)).ToLowerInvariant();
    }

    public static bool EqualsHex(string expected, string supplied)
    {
        try { return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(expected), Convert.FromHexString(supplied)); }
        catch (FormatException) { return false; }
    }

    public static bool ValidHttpsUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}
