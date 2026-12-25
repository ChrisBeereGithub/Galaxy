using System.Security.Cryptography;

namespace Galaxy.BookingApi.Services;

internal static class BookingReferenceGenerator
{
    private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    public static string Generate()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);
        Span<char> reference = stackalloc char[8];
        for (var i = 0; i < reference.Length; i++)
            reference[i] = Alphabet[bytes[i] & 31];
        return new string($"BK-{reference.ToString().Substring(0,4)}-{reference.ToString().Substring(4,4)}");
    }
}
