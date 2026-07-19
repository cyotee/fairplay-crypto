using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.Secp256k1;

namespace ManaMesh.Crypto.Shamir
{
    /// <summary>Shamir secret sharing over secp256k1 scalar field.</summary>
    public static class ShamirSecretSharing
    {
        static readonly BigInteger Prime = Secp.BigIntFromBe(Secp.OrderN);

        public sealed class Share
        {
            public int Index { get; } // x coordinate 1..n
            public string ValueHex { get; } // 32-byte big-endian

            public Share(int index, string valueHex)
            {
                Index = index;
                ValueHex = valueHex;
            }
        }

        public static IReadOnlyList<Share> Split(string secretHex32, int threshold, int totalShares)
        {
            if (threshold < 2) throw new ArgumentException("Threshold must be >= 2");
            if (totalShares < threshold) throw new ArgumentException("totalShares >= threshold");
            if (totalShares > 255) throw new ArgumentException("Max 255 shares");

            var secret = Secp.BigIntFromBe(HexUtil.FromHex(secretHex32));
            if (secret >= Prime) throw new ArgumentException("Secret too large for field");

            var coeffs = new BigInteger[threshold];
            coeffs[0] = secret;
            for (int i = 1; i < threshold; i++)
                coeffs[i] = Secp.BigIntFromBe(Secp.RandomScalar32());

            var shares = new List<Share>();
            for (int x = 1; x <= totalShares; x++)
            {
                var y = Eval(coeffs, x);
                shares.Add(new Share(x, HexUtil.ToHex(Secp.BigIntToBe32(y))));
            }
            return shares;
        }

        public static string Reconstruct(IReadOnlyList<Share> shares, int threshold)
        {
            if (shares.Count < threshold)
                throw new ArgumentException("Not enough shares");
            var pts = shares.Take(threshold).ToList();
            // Lagrange at x=0
            BigInteger secret = 0;
            for (int i = 0; i < pts.Count; i++)
            {
                var xi = (BigInteger)pts[i].Index;
                var yi = Secp.BigIntFromBe(HexUtil.FromHex(pts[i].ValueHex));
                BigInteger num = 1;
                BigInteger den = 1;
                for (int j = 0; j < pts.Count; j++)
                {
                    if (i == j) continue;
                    var xj = (BigInteger)pts[j].Index;
                    num = Mod(num * (0 - xj));
                    den = Mod(den * (xi - xj));
                }
                var li = Mod(num * Secp.ModInverse(den, Prime));
                secret = Mod(secret + yi * li);
            }
            return HexUtil.ToHex(Secp.BigIntToBe32(secret));
        }

        static BigInteger Eval(BigInteger[] coeffs, int x)
        {
            BigInteger result = 0;
            BigInteger xp = 1;
            var xb = (BigInteger)x;
            foreach (var c in coeffs)
            {
                result = Mod(result + c * xp);
                xp = Mod(xp * xb);
            }
            return result;
        }

        static BigInteger Mod(BigInteger v)
        {
            var r = v % Prime;
            if (r < 0) r += Prime;
            return r;
        }
    }
}
