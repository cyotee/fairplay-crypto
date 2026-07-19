using System.Collections.Generic;
using System.Linq;
using System.Text;
using ManaMesh.Crypto.Keychain;
using ManaMesh.Crypto.MentalPoker;
using ManaMesh.Crypto.Merkle;
using ManaMesh.Crypto.Shuffle;
using ManaMesh.Crypto.Transport;
using ManaMesh.Crypto.Wire;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    /// <summary>
    /// End-to-end scenarios for the three Unity samples, driven via MultiSeatSimulator
    /// (no Unity Editor / no netcode product).
    /// </summary>
    public class SampleScenariosTests
    {
        [Fact]
        public void MentalPokerLoop_ViaSimulator()
        {
            var sim = new MultiSeatSimulator();
            var seats = new[] { "0", "1" };
            var keys = seats.Select(_ => Sra.GenerateKeyPair()).ToArray();
            var state = KeychainState.Empty;
            for (int i = 0; i < seats.Length; i++)
            {
                var r = KeyRegistry.Add(state, seats[i], keys[i].PublicKey);
                Assert.True(r.Ok);
                state = r.Keychain;
                sim.Broadcast(new FairplayEnvelope(
                    FairplayEnvelope.TypePublicKey,
                    seats[i],
                    "{\"publicKey\":\"" + keys[i].PublicKey + "\"}"));
            }

            var ids = new[] { "AS", "KH", "QD", "JC" };
            var lookup = Sra.BuildLookup(ids);
            IReadOnlyList<LayeredCiphertext> deck = Sra.EncryptDeck(ids, keys[0].PrivateKey, lookup);
            deck = Sra.ReencryptDeck(deck, keys[1].PrivateKey);
            var (shuffled, proof) = ShuffleProof.ShuffleWithProof(deck);
            Assert.True(ShuffleProof.Verify(deck, shuffled, proof.CommitmentHex, proof.Permutation, proof.Nonce));

            sim.Broadcast(new FairplayEnvelope(
                FairplayEnvelope.TypeShuffleCommit,
                "0",
                "{\"commitment\":\"" + proof.CommitmentHex + "\"}"));

            var after1 = Sra.PeelDeck(shuffled, keys[1].PrivateKey);
            var recovered = after1.Select(c => Sra.PeelToPayloadId(c, keys[0].PrivateKey, lookup)!).OrderBy(x => x).ToArray();
            Assert.Equal(ids.OrderBy(x => x), recovered);
            Assert.True(sim.Log.Count >= 3);
            Assert.All(sim.Log, e => Assert.False(FairplayEnvelope.PayloadLooksLikePrivateKey(e.PayloadJson)));
        }

        [Fact]
        public void PokerShaped_DealZones()
        {
            // Simplified: encrypt 9 cards, shuffle, "deal" 2 hole + 5 community still layered
            var ids = Enumerable.Range(0, 9).Select(i => "C" + i).ToArray();
            var lookup = Sra.BuildLookup(ids);
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            var deck = Sra.EncryptDeck(ids, a.PrivateKey, lookup);
            deck = Sra.ReencryptDeck(deck, b.PrivateKey);
            var (shuffled, proof) = ShuffleProof.ShuffleWithProof(deck);
            Assert.True(ShuffleProof.Verify(deck, shuffled, proof.CommitmentHex, proof.Permutation, proof.Nonce));

            var hole0 = shuffled.Take(2).ToList();
            var hole1 = shuffled.Skip(2).Take(2).ToList();
            var board = shuffled.Skip(4).Take(5).ToList();
            Assert.Equal(2, hole0.Count);
            Assert.Equal(2, hole1.Count);
            Assert.Equal(5, board.Count);
            Assert.All(hole0.Concat(hole1).Concat(board), c => Assert.Equal(2, c.Layers));
        }

        [Fact]
        public void MerkleBattleship_CommitOpen()
        {
            // 4x4 board: some cells ship, some water
            var cells = new List<string>();
            for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                cells.Add(r == 0 && c < 3 ? $"ship@{r},{c}" : $"water@{r},{c}");

            var leaves = cells.Select(MerkleTree.LeafFromUtf8).ToList();
            var root = MerkleTree.RootHex(leaves);
            int challenge = 1; // ship@0,1
            var proof = MerkleTree.Prove(leaves, challenge);
            Assert.True(MerkleTree.Verify(leaves[challenge], proof, root));
            Assert.False(MerkleTree.Verify(MerkleTree.LeafFromUtf8("water@0,1"), proof, root));

            var sim = new MultiSeatSimulator();
            sim.Broadcast(new FairplayEnvelope(
                FairplayEnvelope.TypeMerkleRoot,
                "defender",
                "{\"root\":\"" + root + "\"}"));
            Assert.Single(sim.Log);
        }
    }
}
