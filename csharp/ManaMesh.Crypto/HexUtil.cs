using System;
using System.Text;

namespace ManaMesh.Crypto
{
    /// <summary>Hex encode/decode helpers (lowercase, no 0x).</summary>
    public static class HexUtil
    {
        public static string ToHex(ReadOnlySpan<byte> data)
        {
            var sb = new StringBuilder(data.Length * 2);
            for (int i = 0; i < data.Length; i++)
                sb.Append(data[i].ToString("x2"));
            return sb.ToString();
        }

        public static byte[] FromHex(string hex)
        {
            if (hex is null) throw new ArgumentNullException(nameof(hex));
            if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                hex = hex.Substring(2);
            if (hex.Length % 2 != 0)
                throw new FormatException("Hex length must be even.");
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }

        public static bool TryFromHex(string hex, out byte[] bytes)
        {
            try
            {
                bytes = FromHex(hex);
                return true;
            }
            catch
            {
                bytes = Array.Empty<byte>();
                return false;
            }
        }
    }
}
