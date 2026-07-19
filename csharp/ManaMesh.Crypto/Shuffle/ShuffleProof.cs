using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ManaMesh.Crypto.Commitment;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.MentalPoker;

namespace ManaMesh.Crypto.Shuffle
{
    /// <summary>
    /// Commit–reveal shuffle integrity (Milestone A anti-cheat).
    /// Detects changing the permutation after commitment.
    /// Not a zero-knowledge shuffle (see ManaMesh.Crypto.Zk).
    /// </summary>
    public static class ShuffleProof
    {
        public static int[] GeneratePermutation(int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            var perm = Enumerable.Range(0, length).ToArray();
            for (int i = length - 1; i > 0; i--)
            {
                int j = RandomBelow(i + 1);
                (perm[i], perm[j]) = (perm[j], perm[i]);
            }
            return perm;
        }

        public static bool IsValidPermutation(IReadOnlyList<int> permutation)
        {
            int n = permutation.Count;
            var seen = new bool[n];
            foreach (var p in permutation)
            {
                if (p < 0 || p >= n || seen[p]) return false;
                seen[p] = true;
            }
            return true;
        }

        public static IReadOnlyList<LayeredCiphertext> ApplyPermutation(
            IReadOnlyList<LayeredCiphertext> deck,
            IReadOnlyList<int> permutation)
        {
            if (deck.Count != permutation.Count)
                throw new ArgumentException("Deck and permutation length mismatch.");
            if (!IsValidPermutation(permutation))
                throw new ArgumentException("Invalid permutation.");
            var result = new LayeredCiphertext[deck.Count];
            for (int i = 0; i < deck.Count; i++)
                result[i] = deck[permutation[i]];
            return result;
        }

        public static byte[] SerializePermutation(IReadOnlyList<int> permutation)
        {
            // Stable: comma-separated
            return Encoding.UTF8.GetBytes(string.Join(",", permutation));
        }

        public static int[] DeserializePermutation(byte[] bytes)
        {
            var s = Encoding.UTF8.GetString(bytes);
            if (string.IsNullOrEmpty(s)) return Array.Empty<int>();
            return s.Split(',').Select(int.Parse).ToArray();
        }

        public static string HashDeck(IReadOnlyList<LayeredCiphertext> deck)
        {
            var parts = new List<byte>();
            foreach (var c in deck)
            {
                var ct = Encoding.UTF8.GetBytes(c.Ciphertext.ToLowerInvariant());
                parts.AddRange(ct);
                parts.Add((byte)'|');
                parts.Add((byte)c.Layers);
                parts.Add((byte)';');
            }
            return Sha256Util.HashHex(parts.ToArray());
        }

        public sealed class CommitRevealProof
        {
            public string CommitmentHex { get; }
            public string InputDeckHash { get; }
            public string OutputDeckHash { get; }
            public byte[] Nonce { get; }
            public int[] Permutation { get; }

            public CommitRevealProof(
                string commitmentHex,
                string inputDeckHash,
                string outputDeckHash,
                byte[] nonce,
                int[] permutation)
            {
                CommitmentHex = commitmentHex;
                InputDeckHash = inputDeckHash;
                OutputDeckHash = outputDeckHash;
                Nonce = nonce;
                Permutation = permutation;
            }
        }

        /// <summary>Commit to permutation, apply it, return proof materials (nonce held for open).</summary>
        public static (IReadOnlyList<LayeredCiphertext> Output, CommitRevealProof Proof) ShuffleWithProof(
            IReadOnlyList<LayeredCiphertext> inputDeck,
            int[]? permutation = null,
            byte[]? nonce = null)
        {
            permutation ??= GeneratePermutation(inputDeck.Count);
            if (!IsValidPermutation(permutation))
                throw new ArgumentException("Invalid permutation.");
            nonce ??= Sha256Util.RandomBytes(32);

            var permBytes = SerializePermutation(permutation);
            var commitmentHex = Commitments.CommitHex(permBytes, nonce);
            var output = ApplyPermutation(inputDeck, permutation);
            var proof = new CommitRevealProof(
                commitmentHex,
                HashDeck(inputDeck),
                HashDeck(output),
                nonce,
                (int[])permutation.Clone());
            return (output, proof);
        }

        /// <summary>
        /// Verify commit–reveal: commitment matches opened permutation+nonce,
        /// and applying permutation to input yields output multiset/order.
        /// </summary>
        public static bool Verify(
            IReadOnlyList<LayeredCiphertext> inputDeck,
            IReadOnlyList<LayeredCiphertext> outputDeck,
            string commitmentHex,
            int[] openedPermutation,
            byte[] openedNonce)
        {
            if (!IsValidPermutation(openedPermutation)) return false;
            if (inputDeck.Count != outputDeck.Count || inputDeck.Count != openedPermutation.Length)
                return false;

            var permBytes = SerializePermutation(openedPermutation);
            if (!Commitments.Verify(commitmentHex, permBytes, openedNonce))
                return false;

            var expected = ApplyPermutation(inputDeck, openedPermutation);
            for (int i = 0; i < expected.Count; i++)
            {
                if (!string.Equals(expected[i].Ciphertext, outputDeck[i].Ciphertext, StringComparison.OrdinalIgnoreCase)
                    || expected[i].Layers != outputDeck[i].Layers)
                    return false;
            }
            return true;
        }

        static int RandomBelow(int n)
        {
            // Rejection sampling
            var bytes = Sha256Util.RandomBytes(4);
            uint v = BitConverter.ToUInt32(bytes, 0);
            uint limit = uint.MaxValue - (uint.MaxValue % (uint)n);
            while (v >= limit)
            {
                bytes = Sha256Util.RandomBytes(4);
                v = BitConverter.ToUInt32(bytes, 0);
            }
            return (int)(v % (uint)n);
        }
    }
}
