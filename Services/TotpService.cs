using System.Security.Cryptography;

namespace PayrollApi.Services;

/// <summary>
/// Pure .NET RFC 6238 TOTP (Time-based One-Time Password) engine for Google/Microsoft Authenticator.
/// </summary>
public class TotpService
{
    private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public string GenerateSecret(int byteLength = 20)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return ToBase32(bytes);
    }

    public string BuildOtpAuthUri(string email, string secret, string issuer = "ShiftPay")
    {
        var label = Uri.EscapeDataString($"{issuer}:{email}");
        var encIssuer = Uri.EscapeDataString(issuer);
        return $"otpauth://totp/{label}?secret={secret}&issuer={encIssuer}&algorithm=SHA1&digits=6&period=30";
    }

    public bool VerifyCode(string base32Secret, string code, int windowSteps = 1)
    {
        var cleaned = (code ?? string.Empty).Trim().Replace(" ", "");
        if (cleaned.Length != 6 || !cleaned.All(char.IsDigit))
            return false;

        var key = FromBase32(base32Secret);
        var currentStep = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 30;

        for (var offset = -windowSteps; offset <= windowSteps; offset++)
        {
            if (ComputeTotp(key, currentStep + offset) == cleaned)
                return true;
        }
        return false;
    }

    private static string ComputeTotp(byte[] key, long timestep)
    {
        var counterBytes = BitConverter.GetBytes(timestep);
        if (BitConverter.IsLittleEndian) Array.Reverse(counterBytes);

        using var hmac = new HMACSHA1(key);
        var hash = hmac.ComputeHash(counterBytes);
        var offset = hash[^1] & 0x0F;
        var binary =
            ((hash[offset] & 0x7F) << 24) |
            ((hash[offset + 1] & 0xFF) << 16) |
            ((hash[offset + 2] & 0xFF) << 8) |
            (hash[offset + 3] & 0xFF);

        return (binary % 1_000_000).ToString("D6");
    }

    private static string ToBase32(byte[] data)
    {
        var chars = new List<char>();
        int buffer = 0, bitsLeft = 0;
        foreach (var b in data)
        {
            buffer = (buffer << 8) | b;
            bitsLeft += 8;
            while (bitsLeft >= 5)
            {
                chars.Add(Base32Alphabet[(buffer >> (bitsLeft - 5)) & 31]);
                bitsLeft -= 5;
            }
        }
        if (bitsLeft > 0)
            chars.Add(Base32Alphabet[(buffer << (5 - bitsLeft)) & 31]);
        return new string(chars.ToArray());
    }

    private static byte[] FromBase32(string base32)
    {
        var cleaned = base32.Trim().TrimEnd('=').ToUpperInvariant();
        var bytes = new List<byte>();
        int buffer = 0, bitsLeft = 0;
        foreach (var c in cleaned)
        {
            var val = Base32Alphabet.IndexOf(c);
            if (val < 0) continue;
            buffer = (buffer << 5) | val;
            bitsLeft += 5;
            if (bitsLeft >= 8)
            {
                bytes.Add((byte)((buffer >> (bitsLeft - 8)) & 0xFF));
                bitsLeft -= 8;
            }
        }
        return bytes.ToArray();
    }
}
