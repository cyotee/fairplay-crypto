using System;
using System.Collections.Generic;
using ManaMesh.Crypto.Hashing;

namespace ManaMesh.Crypto.Merkle
{
    public enum MerkleSide
    {
        Left,
        Right,
    }

    public sealed class MerkleProofStep
    {
        public MerkleSide Side { get; }
        public string HashHex { get; }

        public MerkleProofStep(MerkleSide side, string hashHex)
        {
            Side = side;
            HashHex = hashHex;
        }
    }

    public static class MerkleTree
    {
        static byte[] HashPair(byte[] left, byte[] right) =>
            Sha256Util.HashConcat(left, right);

        public static byte[] Root(IReadOnlyList<byte[]> leaves)
        {
            if (leaves.Count == 0)
                return Sha256Util.Hash(Array.Empty<byte>());

            var level = new List<byte[]>(leaves);
            while (level.Count > 1)
            {
                var next = new List<byte[]>();
                for (int i = 0; i < level.Count; i += 2)
                {
                    var left = level[i];
                    var right = i + 1 < level.Count ? level[i + 1] : level[i];
                    next.Add(HashPair(left, right));
                }
                level = next;
            }
            return level[0];
        }

        public static string RootHex(IReadOnlyList<byte[]> leaves) => HexUtil.ToHex(Root(leaves));

        public static IReadOnlyList<MerkleProofStep> Prove(IReadOnlyList<byte[]> leaves, int leafIndex)
        {
            if (leafIndex < 0 || leafIndex >= leaves.Count)
                throw new ArgumentOutOfRangeException(nameof(leafIndex));
            if (leaves.Count == 0) return Array.Empty<MerkleProofStep>();

            int index = leafIndex;
            var level = new List<byte[]>(leaves);
            var proof = new List<MerkleProofStep>();

            while (level.Count > 1)
            {
                bool isRight = index % 2 == 1;
                int siblingIndex = isRight ? index - 1 : index + 1;
                var sibling = siblingIndex < level.Count ? level[siblingIndex] : level[index];
                proof.Add(new MerkleProofStep(isRight ? MerkleSide.Left : MerkleSide.Right, HexUtil.ToHex(sibling)));

                var next = new List<byte[]>();
                for (int i = 0; i < level.Count; i += 2)
                {
                    var left = level[i];
                    var right = i + 1 < level.Count ? level[i + 1] : level[i];
                    next.Add(HashPair(left, right));
                }
                level = next;
                index /= 2;
            }
            return proof;
        }

        public static bool Verify(byte[] leaf, IReadOnlyList<MerkleProofStep> proof, string rootHex)
        {
            var acc = leaf;
            foreach (var step in proof)
            {
                var sibling = HexUtil.FromHex(step.HashHex);
                acc = step.Side == MerkleSide.Left
                    ? HashPair(sibling, acc)
                    : HashPair(acc, sibling);
            }
            return string.Equals(HexUtil.ToHex(acc), rootHex, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Leaf from UTF-8 payload (e.g. board cell commitment).</summary>
        public static byte[] LeafFromUtf8(string s) =>
            Sha256Util.Hash(System.Text.Encoding.UTF8.GetBytes(s));
    }
}
