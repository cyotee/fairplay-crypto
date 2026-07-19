using System;
using System.Security.Cryptography;
using ManaMesh.Crypto.Hashing;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Secp256k1
{
    /// <summary>Managed secp256k1 helpers via NBitcoin.Secp256k1.</summary>
    public static class Secp
    {
        public static readonly Context Ctx = Context.Instance;

        public static readonly byte[] OrderN = HexUtil.FromHex(
            "fffffffffffffffffffffffffffffffebaaedce6af48a03bbfd25e8cd0364141");

        public static ECPrivKey GeneratePrivKey()
        {
            Span<byte> sk = stackalloc byte[32];
            while (true)
            {
                RandomNumberGenerator.Fill(sk);
                if (ECPrivKey.TryCreate(sk, Ctx, out var key) && key != null)
                    return key;
            }
        }

        public static ECPrivKey PrivKeyFromHex(string hex)
        {
            var h = hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? hex.Substring(2) : hex;
            var bytes = HexUtil.FromHex(h);
            if (bytes.Length != 32)
                throw new ArgumentException("Private key must be 32 bytes.", nameof(hex));
            if (!ECPrivKey.TryCreate(bytes, Ctx, out var key) || key is null)
                throw new ArgumentException("Invalid private key scalar.", nameof(hex));
            return key;
        }

        public static string PrivKeyToHex(ECPrivKey key)
        {
            Span<byte> buf = stackalloc byte[32];
            key.WriteToSpan(buf);
            return HexUtil.ToHex(buf);
        }

        public static string PubKeyToCompressedHex(ECPubKey pub) => HexUtil.ToHex(pub.ToBytes(true));

        public static bool TryParsePubKey(string hex, out ECPubKey? pub)
        {
            pub = null;
            if (string.IsNullOrWhiteSpace(hex)) return false;
            if (!HexUtil.TryFromHex(hex, out var bytes)) return false;
            if (bytes.Length == 1 && bytes[0] == 0) return false;
            return Ctx.TryCreatePubKey(bytes, out pub) && pub != null;
        }

        public static bool IsValidPublicKey(string hex) => TryParsePubKey(hex, out _);

        public static string NormalizePublicKey(string hex)
        {
            if (!TryParsePubKey(hex, out var pub) || pub is null)
                throw new ArgumentException("Invalid public key.", nameof(hex));
            return PubKeyToCompressedHex(pub);
        }

        public static bool PrivateMatchesPublic(string privateKeyHex, string publicKeyHex)
        {
            try
            {
                var sk = PrivKeyFromHex(privateKeyHex);
                var derived = PubKeyToCompressedHex(sk.CreatePubKey());
                if (!TryParsePubKey(publicKeyHex, out var expected) || expected is null) return false;
                return string.Equals(derived, PubKeyToCompressedHex(expected), StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        public static ECPubKey MultiplyPoint(ECPubKey point, ReadOnlySpan<byte> scalar32) =>
            point.TweakMul(scalar32);

        public static ECPubKey MultiplyPointByPriv(ECPubKey point, ECPrivKey priv)
        {
            Span<byte> sk = stackalloc byte[32];
            priv.WriteToSpan(sk);
            return point.TweakMul(sk);
        }

        public static byte[] InverseModN(ReadOnlySpan<byte> scalar32)
        {
            var n = BigIntFromBe(OrderN);
            var x = BigIntFromBe(scalar32);
            if (x <= 0 || x >= n)
                throw new ArgumentException("Scalar out of range.");
            return BigIntToBe32(ModInverse(x, n));
        }

        public static ECPubKey HashToPoint(string payloadId)
        {
            var data = System.Text.Encoding.UTF8.GetBytes(payloadId ?? throw new ArgumentNullException(nameof(payloadId)));
            for (int counter = 0; counter < 256; counter++)
            {
                var input = new byte[data.Length + 1];
                Buffer.BlockCopy(data, 0, input, 0, data.Length);
                input[data.Length] = (byte)counter;
                var hash = Sha256Util.Hash(input);
                if (!FE.TryCreate(hash, out FE x)) continue;
                if (GE.TryCreateXOVariable(x, false, out GE ge) && ge.IsValidVariable)
                    return new ECPubKey(ge, Ctx);
                if (GE.TryCreateXOVariable(x, true, out ge) && ge.IsValidVariable)
                    return new ECPubKey(ge, Ctx);
            }
            throw new InvalidOperationException("Failed to hash payload to curve point: " + payloadId);
        }

        public static string PointToCompressedHex(ECPubKey pub) => PubKeyToCompressedHex(pub);

        public static ECPubKey BasePointMul(ReadOnlySpan<byte> scalar32) =>
            ECPrivKey.Create(scalar32.ToArray(), Ctx).CreatePubKey();

        public static ECPubKey PointAdd(ECPubKey a, ECPubKey b)
        {
            if (!ECPubKey.TryCombine(Ctx, new[] { a, b }, out var sum) || sum is null)
                throw new InvalidOperationException("Point add failed.");
            return sum;
        }

        public static System.Numerics.BigInteger BigIntFromBe(ReadOnlySpan<byte> be)
        {
            // BigInteger expects little-endian with optional sign byte
            var le = new byte[be.Length + 1];
            for (int i = 0; i < be.Length; i++)
                le[i] = be[be.Length - 1 - i];
            le[be.Length] = 0;
            return new System.Numerics.BigInteger(le);
        }

        public static byte[] BigIntToBe32(System.Numerics.BigInteger v)
        {
            if (v.Sign < 0) throw new ArgumentOutOfRangeException(nameof(v));
            var le = v.ToByteArray(); // LE, may include sign byte
            var be = new byte[32];
            int n = le.Length;
            if (n > 0 && le[n - 1] == 0) n--;
            for (int i = 0; i < n && i < 32; i++)
                be[31 - i] = le[i];
            return be;
        }

        public static System.Numerics.BigInteger ModInverse(System.Numerics.BigInteger a, System.Numerics.BigInteger mod)
        {
            var t = System.Numerics.BigInteger.Zero;
            var newT = System.Numerics.BigInteger.One;
            var r = mod;
            var newR = ((a % mod) + mod) % mod;
            while (newR != 0)
            {
                var q = r / newR;
                (t, newT) = (newT, t - q * newT);
                (r, newR) = (newR, r - q * newR);
            }
            if (r > 1) throw new ArithmeticException("Not invertible");
            if (t < 0) t += mod;
            return t;
        }

        public static byte[] RandomScalar32()
        {
            using var pk = GeneratePrivKey();
            Span<byte> b = stackalloc byte[32];
            pk.WriteToSpan(b);
            return b.ToArray();
        }
    }
}
