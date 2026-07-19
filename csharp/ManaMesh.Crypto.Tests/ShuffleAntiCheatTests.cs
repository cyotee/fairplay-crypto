using System.Linq;
using ManaMesh.Crypto.MentalPoker;
using ManaMesh.Crypto.Shuffle;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class ShuffleAntiCheatTests
    {
        [Fact]
        public void HonestOpen_Succeeds()
        {
            var ids = new[] { "A", "B", "C", "D", "E" };
            var lookup = Sra.BuildLookup(ids);
            var kp = Sra.GenerateKeyPair();
            var deck = Sra.EncryptDeck(ids, kp.PrivateKey, lookup);
            var (output, proof) = ShuffleProof.ShuffleWithProof(deck);
            Assert.True(ShuffleProof.Verify(
                deck, output, proof.CommitmentHex, proof.Permutation, proof.Nonce));
        }

        [Fact]
        public void TamperPermutationAfterCommit_Fails()
        {
            var ids = new[] { "A", "B", "C", "D" };
            var lookup = Sra.BuildLookup(ids);
            var kp = Sra.GenerateKeyPair();
            var deck = Sra.EncryptDeck(ids, kp.PrivateKey, lookup);
            var (output, proof) = ShuffleProof.ShuffleWithProof(deck);

            // Attacker applies different permutation but tries to open original commitment
            var evilPerm = ShuffleProof.GeneratePermutation(deck.Count);
            // Ensure different
            if (evilPerm.SequenceEqual(proof.Permutation))
                (evilPerm[0], evilPerm[1]) = (evilPerm[1], evilPerm[0]);
            var evilOut = ShuffleProof.ApplyPermutation(deck, evilPerm);

            Assert.False(ShuffleProof.Verify(
                deck, evilOut, proof.CommitmentHex, proof.Permutation, proof.Nonce));
            // Opening the evil perm against original commitment also fails
            Assert.False(ShuffleProof.Verify(
                deck, evilOut, proof.CommitmentHex, evilPerm, proof.Nonce));
        }

        [Fact]
        public void WrongNonce_Fails()
        {
            var ids = new[] { "A", "B", "C" };
            var lookup = Sra.BuildLookup(ids);
            var kp = Sra.GenerateKeyPair();
            var deck = Sra.EncryptDeck(ids, kp.PrivateKey, lookup);
            var (output, proof) = ShuffleProof.ShuffleWithProof(deck);
            var badNonce = (byte[])proof.Nonce.Clone();
            badNonce[0] ^= 0xFF;
            Assert.False(ShuffleProof.Verify(
                deck, output, proof.CommitmentHex, proof.Permutation, badNonce));
        }
    }
}
