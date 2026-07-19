using System.Linq;
using System.Text;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.Merkle;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class MerkleTests
    {
        [Fact]
        public void ProveAndVerify_Succeeds()
        {
            var leaves = Enumerable.Range(0, 8)
                .Select(i => MerkleTree.LeafFromUtf8($"cell-{i}:ship"))
                .ToList();
            var root = MerkleTree.RootHex(leaves);
            for (int i = 0; i < leaves.Count; i++)
            {
                var proof = MerkleTree.Prove(leaves, i);
                Assert.True(MerkleTree.Verify(leaves[i], proof, root));
            }
        }

        [Fact]
        public void TamperedLeaf_Fails()
        {
            var leaves = Enumerable.Range(0, 4)
                .Select(i => MerkleTree.LeafFromUtf8($"cell-{i}"))
                .ToList();
            var root = MerkleTree.RootHex(leaves);
            var proof = MerkleTree.Prove(leaves, 1);
            var bad = MerkleTree.LeafFromUtf8("cell-1-tampered");
            Assert.False(MerkleTree.Verify(bad, proof, root));
        }
    }
}
