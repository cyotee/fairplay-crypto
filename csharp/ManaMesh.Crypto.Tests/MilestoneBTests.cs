using System.Linq;
using System.Text;
using ManaMesh.Crypto;
using ManaMesh.Crypto.MentalPoker;
using ManaMesh.Crypto.Paillier;
using ManaMesh.Crypto.Secp256k1;
using ManaMesh.Crypto.Shamir;
using ManaMesh.Crypto.Threshold;
using ManaMesh.Crypto.Zk;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class MilestoneBTests
    {
        [Fact]
        public void Shamir_SplitReconstruct()
        {
            var secret = Secp.PrivKeyToHex(Secp.GeneratePrivKey());
            var shares = ShamirSecretSharing.Split(secret, threshold: 3, totalShares: 5);
            var subset = shares.Take(3).ToList();
            var rec = ShamirSecretSharing.Reconstruct(subset, 3);
            Assert.Equal(secret, rec, ignoreCase: true);
        }

        [Fact]
        public void FeldmanDkg_VerifyShare()
        {
            var dealer = FeldmanDkg.MakeDealerSecrets(threshold: 2);
            var share = FeldmanDkg.EvaluateShare(dealer, x: 1);
            Assert.True(FeldmanDkg.VerifyShare(dealer.Commitment, 1, share));
            share[0] ^= 1;
            Assert.False(FeldmanDkg.VerifyShare(dealer.Commitment, 1, share));
        }

        [Fact]
        public void EcElGamal_RoundTrip()
        {
            var kp = Sra.GenerateKeyPair();
            var msg = Secp.HashToPoint("payload");
            var ct = EcElGamal.EncryptPoint(kp.PublicKey, msg);
            var dec = EcElGamal.DecryptPoint(kp.PrivateKey, ct);
            Assert.Equal(Secp.PointToCompressedHex(msg), Secp.PointToCompressedHex(dec), ignoreCase: true);
        }

        [Fact]
        public void Dleq_ProveVerify()
        {
            var kp = Sra.GenerateKeyPair();
            var h = Secp.HashToPoint("generator-h");
            var hHex = Secp.PointToCompressedHex(h);
            var proof = Dleq.Prove(kp.PrivateKey, hHex);
            var A = kp.PublicKey;
            var B = Secp.PointToCompressedHex(Secp.MultiplyPointByPriv(h, Secp.PrivKeyFromHex(kp.PrivateKey)));
            Assert.True(Dleq.Verify(A, hHex, B, proof));
        }

        /// <summary>
        /// Classic simulation attack: pick free (c,s), set T1=sG-cA, T2=sH-cB.
        /// Must fail once Verify recomputes c from the transcript (not trust proof.ChallengeHex).
        /// </summary>
        [Fact]
        public void Dleq_ForgedTranscriptUnboundProof_Rejected()
        {
            var kp = Sra.GenerateKeyPair();
            var h = Secp.HashToPoint("generator-h");
            var hHex = Secp.PointToCompressedHex(h);
            if (!Secp.TryParsePubKey(kp.PublicKey, out var A) || A is null)
                throw new InvalidOperationException("bad A");
            if (!Secp.TryParsePubKey(hHex, out var H) || H is null)
                throw new InvalidOperationException("bad H");
            // B with no known relation required for the algebraic forge equations
            var B = Secp.HashToPoint("unrelated-B");
            var bHex = Secp.PointToCompressedHex(B);

            var s = Secp.RandomScalar32();
            var c = Secp.RandomScalar32();
            // Ensure c is non-zero mod n
            if (Secp.BigIntFromBe(c) == 0)
                c[31] = 1;

            var sG = Secp.BasePointMul(s);
            var cA = Secp.MultiplyPoint(A, c);
            var T1 = Secp.PointAdd(sG, cA.Negate());

            var sH = Secp.MultiplyPoint(H, s);
            var cB = Secp.MultiplyPoint(B, c);
            var T2 = Secp.PointAdd(sH, cB.Negate());

            var forged = new DleqProofData(
                Secp.PubKeyToCompressedHex(T1),
                Secp.PubKeyToCompressedHex(T2),
                HexUtil.ToHex(c),
                HexUtil.ToHex(s));

            // Without challenge rebinding this would verify; with correct Verify it must fail.
            Assert.False(Dleq.Verify(kp.PublicKey, hHex, bHex, forged));
        }

        [Fact]
        public void Ecdsa_SignVerify()
        {
            var kp = Sra.GenerateKeyPair();
            var msg = Encoding.UTF8.GetBytes("hello fairplay");
            var sig = EcdsaUtil.SignHex(kp.PrivateKey, msg);
            Assert.True(EcdsaUtil.Verify(kp.PublicKey, msg, sig));
            Assert.False(EcdsaUtil.Verify(kp.PublicKey, Encoding.UTF8.GetBytes("tamper"), sig));
        }

        [Fact]
        public void Paillier_EncryptDecryptAdd()
        {
            // Smaller primes for test speed in CI (256-bit primes → 512-bit n)
            var kp = PaillierCrypto.GenerateKeyPair(primeBits: 256);
            var c1 = PaillierCrypto.Encrypt(kp.PublicKey, 21);
            var c2 = PaillierCrypto.Encrypt(kp.PublicKey, 21);
            var sum = PaillierCrypto.AddCiphertexts(kp.PublicKey, c1, c2);
            var plain = PaillierCrypto.Decrypt(kp.PublicKey, kp.PrivateKey, sum);
            Assert.Equal(42, (int)plain);
        }

        [Fact]
        public void ZkShuffle_ProveVerify()
        {
            var ids = new[] { "A", "B", "C", "D" };
            var lookup = Sra.BuildLookup(ids);
            var kp = Sra.GenerateKeyPair();
            var deck = Sra.EncryptDeck(ids, kp.PrivateKey, lookup);
            var (output, proof) = ZkShuffle.Prove(deck, candidates: 8);
            Assert.True(ZkShuffle.Verify(deck, output, proof));
            // Tamper output
            var bad = output.ToList();
            if (bad.Count > 1)
                (bad[0], bad[1]) = (bad[1], bad[0]);
            Assert.False(ZkShuffle.Verify(deck, bad, proof));
        }
    }
}
