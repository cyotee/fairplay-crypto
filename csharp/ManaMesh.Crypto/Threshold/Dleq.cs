using System;
using System.Numerics;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.Secp256k1;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Threshold
{
    /// <summary>
    /// Chaum-Pedersen style DLEQ proof: prove log_g(A) = log_h(B) without revealing the scalar.
    /// Fiat-Shamir: c = H(A,H,B,T1,T2) recomputed by the verifier (never trusted from the proof alone).
    /// </summary>
    public sealed class DleqProofData
    {
        public string CommitmentA { get; }
        public string CommitmentB { get; }
        /// <summary>Included for serialization; Verify recomputes and must match.</summary>
        public string ChallengeHex { get; }
        public string ResponseHex { get; }

        public DleqProofData(string commitmentA, string commitmentB, string challengeHex, string responseHex)
        {
            CommitmentA = commitmentA;
            CommitmentB = commitmentB;
            ChallengeHex = challengeHex;
            ResponseHex = responseHex;
        }
    }

    public static class Dleq
    {
        /// <summary>
        /// Prove that A = g^x and B = h^x for the same x (x is private key of A w.r.t G, and B = x*H).
        /// </summary>
        public static DleqProofData Prove(string privateKeyHex, string hPointHex)
        {
            var sk = Secp.PrivKeyFromHex(privateKeyHex);
            var A = sk.CreatePubKey();
            if (!Secp.TryParsePubKey(hPointHex, out var H) || H is null)
                throw new ArgumentException("Invalid H");
            var B = Secp.MultiplyPointByPriv(H, sk);

            // Sigma: w random, T1=wG, T2=wH, c=H(A,H,B,T1,T2), s = w + c*x
            var w = Secp.RandomScalar32();
            var T1 = Secp.BasePointMul(w);
            var T2 = Secp.MultiplyPoint(H, w);
            var c = DeriveChallenge(A, H, B, T1, T2);

            var xHex = privateKeyHex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? privateKeyHex.Substring(2)
                : privateKeyHex;
            var x = Secp.BigIntFromBe(HexUtil.FromHex(xHex));
            var wb = Secp.BigIntFromBe(w);
            var cb = Secp.BigIntFromBe(c);
            var n = Secp.BigIntFromBe(Secp.OrderN);
            var s = (wb + cb * x) % n;
            if (s < 0) s += n;

            return new DleqProofData(
                Secp.PubKeyToCompressedHex(T1),
                Secp.PubKeyToCompressedHex(T2),
                HexUtil.ToHex(c),
                HexUtil.ToHex(Secp.BigIntToBe32(s)));
        }

        public static bool Verify(string aHex, string hHex, string bHex, DleqProofData proof)
        {
            try
            {
                if (!Secp.TryParsePubKey(aHex, out var A) || A is null) return false;
                if (!Secp.TryParsePubKey(hHex, out var H) || H is null) return false;
                if (!Secp.TryParsePubKey(bHex, out var B) || B is null) return false;
                if (!Secp.TryParsePubKey(proof.CommitmentA, out var T1) || T1 is null) return false;
                if (!Secp.TryParsePubKey(proof.CommitmentB, out var T2) || T2 is null) return false;

                // Fiat-Shamir: always recompute c from the public transcript.
                var c = DeriveChallenge(A, H, B, T1, T2);
                if (!FixedTimeEqualsHex(HexUtil.ToHex(c), proof.ChallengeHex))
                    return false;

                var s = HexUtil.FromHex(proof.ResponseHex);
                if (s.Length != 32) return false;

                // Check sG == T1 + cA  and sH == T2 + cB
                var sG = Secp.BasePointMul(s);
                var cA = Secp.MultiplyPoint(A, c);
                var rhs1 = Secp.PointAdd(T1, cA);
                if (!string.Equals(
                        Secp.PubKeyToCompressedHex(sG),
                        Secp.PubKeyToCompressedHex(rhs1),
                        StringComparison.OrdinalIgnoreCase))
                    return false;

                var sH = Secp.MultiplyPoint(H, s);
                var cB = Secp.MultiplyPoint(B, c);
                var rhs2 = Secp.PointAdd(T2, cB);
                return string.Equals(
                    Secp.PubKeyToCompressedHex(sH),
                    Secp.PubKeyToCompressedHex(rhs2),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Deterministic Fiat-Shamir challenge in (0, n): SHA-256 transcript reduced mod n.
        /// Never falls back to random — that would desync Prove/Verify and break soundness.
        /// </summary>
        internal static byte[] DeriveChallenge(ECPubKey A, ECPubKey H, ECPubKey B, ECPubKey T1, ECPubKey T2)
        {
            var digest = Sha256Util.HashConcat(
                A.ToBytes(true),
                H.ToBytes(true),
                B.ToBytes(true),
                T1.ToBytes(true),
                T2.ToBytes(true));

            var n = Secp.BigIntFromBe(Secp.OrderN);
            for (int i = 0; i < 256; i++)
            {
                var cand = i == 0
                    ? digest
                    : Sha256Util.HashConcat(digest, new[] { (byte)i });
                var x = Secp.BigIntFromBe(cand) % n;
                if (x < 0) x += n;
                if (x != 0)
                    return Secp.BigIntToBe32(x);
            }

            throw new InvalidOperationException("Failed to derive non-zero Fiat-Shamir challenge.");
        }

        static bool FixedTimeEqualsHex(string a, string b)
        {
            if (a is null || b is null) return false;
            a = a.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? a.Substring(2) : a;
            b = b.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ? b.Substring(2) : b;
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= char.ToLowerInvariant(a[i]) ^ char.ToLowerInvariant(b[i]);
            return diff == 0;
        }
    }
}
