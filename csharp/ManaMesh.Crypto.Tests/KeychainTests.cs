using System.Collections.Generic;
using ManaMesh.Crypto.Keychain;
using ManaMesh.Crypto.MentalPoker;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class KeychainTests
    {
        [Fact]
        public void Admit_ValidKeys()
        {
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            var s = KeychainState.Empty;
            var r1 = KeyRegistry.Add(s, "0", a.PublicKey);
            Assert.True(r1.Ok);
            var r2 = KeyRegistry.Add(r1.Keychain, "1", b.PublicKey);
            Assert.True(r2.Ok);
            Assert.Equal(2, r2.Keychain.Entries.Count);
        }

        [Fact]
        public void Reject_InvalidCurve()
        {
            var r = KeyRegistry.Add(KeychainState.Empty, "0", "not-a-point");
            Assert.False(r.Ok);
            Assert.Equal(KeychainRejectReason.InvalidCurve, r.Reason);
        }

        [Fact]
        public void Reject_DuplicatePublicKey()
        {
            var a = Sra.GenerateKeyPair();
            var s = KeyRegistry.Add(KeychainState.Empty, "0", a.PublicKey).Keychain;
            var r = KeyRegistry.Add(s, "1", a.PublicKey);
            Assert.False(r.Ok);
            Assert.Equal(KeychainRejectReason.DuplicateKey, r.Reason);
        }

        [Fact]
        public void Reject_DuplicateId()
        {
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            var s = KeyRegistry.Add(KeychainState.Empty, "0", a.PublicKey).Keychain;
            var r = KeyRegistry.Add(s, "0", b.PublicKey);
            Assert.False(r.Ok);
            Assert.Equal(KeychainRejectReason.DuplicateId, r.Reason);
        }

        [Fact]
        public void RequirePrivateKeyMatchesPublished()
        {
            var a = Sra.GenerateKeyPair();
            var b = Sra.GenerateKeyPair();
            Assert.True(KeyRegistry.RequirePrivateKeyMatchesPublished(a.PrivateKey, a.PublicKey));
            Assert.False(KeyRegistry.RequirePrivateKeyMatchesPublished(a.PrivateKey, b.PublicKey));
        }
    }
}
