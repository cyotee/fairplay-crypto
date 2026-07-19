using System;
using System.Security.Cryptography;
using System.Text;

namespace ManaMesh.Crypto.Hashing
{
    public static class Sha256Util
    {
        public static byte[] Hash(ReadOnlySpan<byte> data)
        {
            var arr = data.ToArray();
            using (var sha = SHA256.Create())
                return sha.ComputeHash(arr);
        }

        public static byte[] HashConcat(params byte[][] parts)
        {
            int len = 0;
            foreach (var p in parts) len += p.Length;
            var buf = new byte[len];
            int o = 0;
            foreach (var p in parts)
            {
                Buffer.BlockCopy(p, 0, buf, o, p.Length);
                o += p.Length;
            }
            return Hash((ReadOnlySpan<byte>)buf);
        }

        public static string HashHex(ReadOnlySpan<byte> data) => HexUtil.ToHex(Hash(data));

        public static string HashHexUtf8(string s) =>
            HashHex(Encoding.UTF8.GetBytes(s ?? throw new ArgumentNullException(nameof(s))));

        public static byte[] RandomBytes(int count)
        {
            var b = new byte[count];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(b);
            return b;
        }
    }
}
