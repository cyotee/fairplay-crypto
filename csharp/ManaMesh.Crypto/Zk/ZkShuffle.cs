using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.MentalPoker;
using ManaMesh.Crypto.Secp256k1;
using ManaMesh.Crypto.Shuffle;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Zk
{
    /// <summary>
    /// Cut-and-choose verifiable re-encryption shuffle (Milestone B).
    /// Does not reveal the official permutation: challenge opens k-1 candidates;
    /// the remaining candidate is the output. Soundness ≈ 1/k per trial for a
    /// cheater who prepares a single valid shuffle among k candidates.
    /// </summary>
    public static class ZkShuffle
    {
        public sealed class Proof
        {
            public IReadOnlyList<IReadOnlyList<LayeredCiphertext>> Candidates { get; }
            public int OfficialIndex { get; }
            public IReadOnlyList<int> OpenedIndices { get; }
            public IReadOnlyList<int[]> OpenedPermutations { get; }
            public IReadOnlyList<IReadOnlyList<byte[]>> OpenedRandomizers { get; }

            public Proof(
                IReadOnlyList<IReadOnlyList<LayeredCiphertext>> candidates,
                int officialIndex,
                IReadOnlyList<int> openedIndices,
                IReadOnlyList<int[]> openedPermutations,
                IReadOnlyList<IReadOnlyList<byte[]>> openedRandomizers)
            {
                Candidates = candidates;
                OfficialIndex = officialIndex;
                OpenedIndices = openedIndices;
                OpenedPermutations = openedPermutations;
                OpenedRandomizers = openedRandomizers;
            }
        }

        public static (IReadOnlyList<LayeredCiphertext> Output, Proof Proof) Prove(
            IReadOnlyList<LayeredCiphertext> input,
            int candidates = 16)
        {
            if (candidates < 2) throw new ArgumentException("candidates >= 2");
            var all = new List<IReadOnlyList<LayeredCiphertext>>();
            var perms = new List<int[]>();
            var rands = new List<IReadOnlyList<byte[]>>();

            for (int c = 0; c < candidates; c++)
            {
                var perm = ShuffleProof.GeneratePermutation(input.Count);
                var rs = new List<byte[]>();
                for (int i = 0; i < input.Count; i++)
                    rs.Add(Secp.RandomScalar32());
                var shuffled = ReencryptPermute(input, perm, rs);
                all.Add(shuffled);
                perms.Add(perm);
                rands.Add(rs);
            }

            int official = DeriveOfficialIndex(input, all, candidates);
            var openedIdx = new List<int>();
            var openedPerms = new List<int[]>();
            var openedR = new List<IReadOnlyList<byte[]>>();
            for (int i = 0; i < candidates; i++)
            {
                if (i == official) continue;
                openedIdx.Add(i);
                openedPerms.Add(perms[i]);
                openedR.Add(rands[i]);
            }

            var proof = new Proof(all, official, openedIdx, openedPerms, openedR);
            return (all[official], proof);
        }

        public static bool Verify(IReadOnlyList<LayeredCiphertext> input, IReadOnlyList<LayeredCiphertext> output, Proof proof)
        {
            if (proof.Candidates.Count < 2) return false;
            int official = DeriveOfficialIndex(input, proof.Candidates, proof.Candidates.Count);
            if (official != proof.OfficialIndex) return false;
            if (proof.OpenedIndices.Count != proof.Candidates.Count - 1) return false;

            // Official output must match claimed output
            var off = proof.Candidates[official];
            if (off.Count != output.Count) return false;
            for (int i = 0; i < off.Count; i++)
            {
                if (!string.Equals(off[i].Ciphertext, output[i].Ciphertext, StringComparison.OrdinalIgnoreCase)
                    || off[i].Layers != output[i].Layers)
                    return false;
            }

            for (int t = 0; t < proof.OpenedIndices.Count; t++)
            {
                int idx = proof.OpenedIndices[t];
                if (idx == official) return false;
                var expected = ReencryptPermute(input, proof.OpenedPermutations[t], proof.OpenedRandomizers[t]);
                var cand = proof.Candidates[idx];
                if (expected.Count != cand.Count) return false;
                for (int i = 0; i < expected.Count; i++)
                {
                    if (!string.Equals(expected[i].Ciphertext, cand[i].Ciphertext, StringComparison.OrdinalIgnoreCase)
                        || expected[i].Layers != cand[i].Layers)
                        return false;
                }
            }
            return true;
        }

        public static IReadOnlyList<LayeredCiphertext> ReencryptPermute(
            IReadOnlyList<LayeredCiphertext> input,
            IReadOnlyList<int> permutation,
            IReadOnlyList<byte[]> randomizers)
        {
            if (input.Count != permutation.Count || input.Count != randomizers.Count)
                throw new ArgumentException("Length mismatch");
            if (!ShuffleProof.IsValidPermutation(permutation))
                throw new ArgumentException("Invalid permutation");

            var result = new LayeredCiphertext[input.Count];
            for (int i = 0; i < input.Count; i++)
            {
                var src = input[permutation[i]];
                if (!Secp.TryParsePubKey(src.Ciphertext, out var pt) || pt is null)
                    throw new ArgumentException("Bad ciphertext");
                var re = Secp.MultiplyPoint(pt, randomizers[i]);
                // Re-encryption multiplies by random — layers unchanged (same semantic layers)
                result[i] = new LayeredCiphertext(Secp.PointToCompressedHex(re), src.Layers);
            }
            return result;
        }

        static int DeriveOfficialIndex(
            IReadOnlyList<LayeredCiphertext> input,
            IReadOnlyList<IReadOnlyList<LayeredCiphertext>> candidates,
            int k)
        {
            var sb = new StringBuilder();
            sb.Append(ShuffleProof.HashDeck(input));
            foreach (var c in candidates)
                sb.Append(ShuffleProof.HashDeck(c));
            var h = Sha256Util.Hash(Encoding.UTF8.GetBytes(sb.ToString()));
            uint v = BitConverter.ToUInt32(h, 0);
            return (int)(v % (uint)k);
        }
    }
}
