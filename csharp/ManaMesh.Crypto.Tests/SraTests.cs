using System.Linq;
using ManaMesh.Crypto.Keychain;
using ManaMesh.Crypto.MentalPoker;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class SraTests
    {
        [Fact]
        public void MultiParty_EncryptPeel_RoundTrip()
        {
            var ids = new[] { "AS", "KH", "QD", "JC" };
            var lookup = Sra.BuildLookup(ids);
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();

            var deck = Sra.EncryptDeck(ids, a.PrivateKey, lookup);
            deck = Sra.ReencryptDeck(deck, b.PrivateKey).ToList();
            Assert.All(deck, c => Assert.Equal(2, c.Layers));

            var peeledB = Sra.PeelDeck(deck, b.PrivateKey);
            Assert.All(peeledB, c => Assert.Equal(1, c.Layers));

            var recovered = peeledB.Select(c => Sra.PeelToPayloadId(c, a.PrivateKey, lookup)).ToList();
            Assert.Equal(ids.OrderBy(x => x), recovered.OrderBy(x => x!));
        }

        [Fact]
        public void Commutative_Property_Holds()
        {
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            Assert.True(Sra.VerifyCommutative("AS", a, b));
        }

        [Fact]
        public void PeelOrder_CanBeEitherSequence()
        {
            var lookup = Sra.BuildLookup(new[] { "10C" });
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            var c = Sra.Encrypt("10C", a.PrivateKey, lookup);
            c = Sra.Encrypt(c, b.PrivateKey);
            var p1 = Sra.Peel(Sra.Peel(c, a.PrivateKey), b.PrivateKey);
            var p2 = Sra.Peel(Sra.Peel(c, b.PrivateKey), a.PrivateKey);
            Assert.Equal(0, p1.Layers);
            Assert.Equal(0, p2.Layers);
            Assert.Equal(p1.Ciphertext, p2.Ciphertext, ignoreCase: true);
            Assert.True(lookup.TryGetId(p1.Ciphertext, out var id));
            Assert.Equal("10C", id);
        }
    }
}
