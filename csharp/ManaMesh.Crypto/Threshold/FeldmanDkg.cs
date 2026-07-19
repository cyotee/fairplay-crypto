using System;
using System.Collections.Generic;
using System.Numerics;
using ManaMesh.Crypto.Secp256k1;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Threshold
{
    public sealed class DkgCommitment
    {
        public IReadOnlyList<string> CoefficientPoints { get; }
        public DkgCommitment(IReadOnlyList<string> coefficientPoints) => CoefficientPoints = coefficientPoints;
    }

    public sealed class DkgDealerSecrets
    {
        public IReadOnlyList<byte[]> Coefficients { get; } // 32-byte scalars
        public DkgCommitment Commitment { get; }

        public DkgDealerSecrets(IReadOnlyList<byte[]> coefficients, DkgCommitment commitment)
        {
            Coefficients = coefficients;
            Commitment = commitment;
        }
    }

    public static class FeldmanDkg
    {
        public static DkgDealerSecrets MakeDealerSecrets(int threshold = 2)
        {
            if (threshold < 2) throw new ArgumentException("threshold >= 2");
            var coeffs = new List<byte[]>();
            var points = new List<string>();
            for (int i = 0; i < threshold; i++)
            {
                var a = Secp.RandomScalar32();
                coeffs.Add(a);
                points.Add(Secp.PubKeyToCompressedHex(Secp.BasePointMul(a)));
            }
            return new DkgDealerSecrets(coeffs, new DkgCommitment(points));
        }

        public static byte[] EvaluateShare(DkgDealerSecrets dealer, int x)
        {
            // f(x) = sum a_j * x^j mod n
            BigInteger result = 0;
            BigInteger xPow = 1;
            var xb = (BigInteger)x;
            var n = Secp.BigIntFromBe(Secp.OrderN);
            foreach (var a in dealer.Coefficients)
            {
                var aj = Secp.BigIntFromBe(a);
                result = (result + aj * xPow) % n;
                xPow = (xPow * xb) % n;
            }
            if (result < 0) result += n;
            return Secp.BigIntToBe32(result);
        }

        public static bool VerifyShare(DkgCommitment commitment, int x, byte[] share32)
        {
            try
            {
                // g^share == prod c_j^(x^j)
                var left = Secp.BasePointMul(share32);
                ECPubKey? rhs = null;
                BigInteger xPow = 1;
                var xb = (BigInteger)x;
                var n = Secp.BigIntFromBe(Secp.OrderN);
                foreach (var cHex in commitment.CoefficientPoints)
                {
                    if (!Secp.TryParsePubKey(cHex, out var c) || c is null) return false;
                    var exp = Secp.BigIntToBe32(xPow);
                    var term = Secp.MultiplyPoint(c, exp);
                    rhs = rhs is null ? term : Secp.PointAdd(rhs, term);
                    xPow = (xPow * xb) % n;
                }
                if (rhs is null) return false;
                return string.Equals(
                    Secp.PubKeyToCompressedHex(left),
                    Secp.PubKeyToCompressedHex(rhs),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }
}
