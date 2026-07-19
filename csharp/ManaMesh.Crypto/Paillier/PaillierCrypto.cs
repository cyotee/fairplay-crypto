using System;
using System.Numerics;
using System.Security.Cryptography;
using ManaMesh.Crypto.Hashing;

namespace ManaMesh.Crypto.Paillier
{
    /// <summary>
    /// Paillier cryptosystem (product bar for Milestone B).
    /// Default key size 1024-bit n (demo/mobile friendly). Documented limits in docs.
    /// Not a drop-in for high-value adversarial production without larger keys.
    /// </summary>
    public sealed class PaillierPublicKey
    {
        public BigInteger N { get; }
        public BigInteger N2 { get; }
        public PaillierPublicKey(BigInteger n)
        {
            N = n;
            N2 = n * n;
        }
    }

    public sealed class PaillierPrivateKey
    {
        public BigInteger Lambda { get; }
        public BigInteger Mu { get; }
        public PaillierPrivateKey(BigInteger lambda, BigInteger mu)
        {
            Lambda = lambda;
            Mu = mu;
        }
    }

    public sealed class PaillierKeyPair
    {
        public PaillierPublicKey PublicKey { get; }
        public PaillierPrivateKey PrivateKey { get; }
        public PaillierKeyPair(PaillierPublicKey pub, PaillierPrivateKey priv)
        {
            PublicKey = pub;
            PrivateKey = priv;
        }
    }

    public static class PaillierCrypto
    {
        /// <param name="primeBits">Bits per prime p,q (n ≈ 2*primeBits). Product bar default 512 → 1024-bit n.</param>
        public static PaillierKeyPair GenerateKeyPair(int primeBits = 512)
        {
            if (primeBits < 256) throw new ArgumentException("primeBits too small for product bar");
            BigInteger p = RandomPrime(primeBits);
            BigInteger q = RandomPrime(primeBits);
            while (q == p) q = RandomPrime(primeBits);
            var n = p * q;
            var lambda = Lcm(p - 1, q - 1);
            // g = n+1 ⇒ L(g^λ mod n²) = λ, μ = λ^{-1} mod n
            var mu = ModInverse(lambda, n);
            return new PaillierKeyPair(new PaillierPublicKey(n), new PaillierPrivateKey(lambda, mu));
        }

        public static BigInteger Encrypt(PaillierPublicKey pub, BigInteger plaintext)
        {
            if (plaintext < 0 || plaintext >= pub.N)
                throw new ArgumentOutOfRangeException(nameof(plaintext));
            var r = RandomCoprime(pub.N);
            // c = (n+1)^m * r^n mod n² = (1 + n*m) * r^n mod n²
            var gm = (1 + pub.N * plaintext) % pub.N2;
            var rn = BigInteger.ModPow(r, pub.N, pub.N2);
            return (gm * rn) % pub.N2;
        }

        public static BigInteger Decrypt(PaillierPublicKey pub, PaillierPrivateKey priv, BigInteger ciphertext)
        {
            var u = BigInteger.ModPow(ciphertext, priv.Lambda, pub.N2);
            var l = L(u, pub.N);
            return (l * priv.Mu) % pub.N;
        }

        public static BigInteger AddCiphertexts(PaillierPublicKey pub, BigInteger c1, BigInteger c2) =>
            (c1 * c2) % pub.N2;

        static BigInteger L(BigInteger u, BigInteger n) => (u - 1) / n;

        static BigInteger Lcm(BigInteger a, BigInteger b) => BigInteger.Abs(a / BigInteger.GreatestCommonDivisor(a, b) * b);

        static BigInteger ModInverse(BigInteger a, BigInteger mod)
        {
            BigInteger t = 0, newT = 1;
            BigInteger r = mod, newR = ((a % mod) + mod) % mod;
            while (newR != 0)
            {
                var q = r / newR;
                (t, newT) = (newT, t - q * newT);
                (r, newR) = (newR, r - q * newR);
            }
            if (r > 1) throw new ArithmeticException("not invertible");
            if (t < 0) t += mod;
            return t;
        }

        static BigInteger RandomCoprime(BigInteger n)
        {
            while (true)
            {
                var r = RandomBelow(n);
                if (r > 1 && BigInteger.GreatestCommonDivisor(r, n) == 1)
                    return r;
            }
        }

        static BigInteger RandomBelow(BigInteger max)
        {
            var bytes = max.ToByteArray();
            while (true)
            {
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(bytes);
                bytes[bytes.Length - 1] &= 0x7F;
                var v = new BigInteger(bytes);
                if (v >= 0 && v < max) return v;
            }
        }

        static BigInteger RandomPrime(int bits)
        {
            while (true)
            {
                var bytes = new byte[bits / 8];
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(bytes);
                bytes[0] |= 0x80;
                bytes[bytes.Length - 1] |= 1;
                // BigInteger little-endian with sign
                var le = new byte[bytes.Length + 1];
                for (int i = 0; i < bytes.Length; i++)
                    le[i] = bytes[bytes.Length - 1 - i];
                var cand = new BigInteger(le);
                if (cand < 3) continue;
                if (IsProbablePrime(cand, 16)) return cand;
            }
        }

        static bool IsProbablePrime(BigInteger n, int rounds)
        {
            if (n < 2) return false;
            if (n == 2 || n == 3) return true;
            if (n % 2 == 0) return false;
            BigInteger d = n - 1;
            int s = 0;
            while (d % 2 == 0) { d /= 2; s++; }
            for (int i = 0; i < rounds; i++)
            {
                var a = RandomBelow(n - 3) + 2;
                var x = BigInteger.ModPow(a, d, n);
                if (x == 1 || x == n - 1) continue;
                bool cont = false;
                for (int r = 1; r < s; r++)
                {
                    x = BigInteger.ModPow(x, 2, n);
                    if (x == n - 1) { cont = true; break; }
                }
                if (cont) continue;
                return false;
            }
            return true;
        }
    }
}
