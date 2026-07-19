using System;
using System.Collections.Generic;
using System.Linq;
using ManaMesh.Crypto.Secp256k1;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.MentalPoker
{
    /// <summary>SRA commutative encryption on secp256k1 (point * scalar layers).</summary>
    public static class Sra
    {
        public static CryptoKeyPair GenerateKeyPair()
        {
            var sk = Secp.GeneratePrivKey();
            var pk = sk.CreatePubKey();
            return new CryptoKeyPair(Secp.PubKeyToCompressedHex(pk), Secp.PrivKeyToHex(sk));
        }

        public static CryptoKeyPair GenerateKeyPair(ReadOnlySpan<byte> seed32)
        {
            if (seed32.Length != 32) throw new ArgumentException("seed must be 32 bytes");
            var sk = ECPrivKey.Create(seed32.ToArray(), Secp.Ctx);
            return new CryptoKeyPair(Secp.PubKeyToCompressedHex(sk.CreatePubKey()), Secp.PrivKeyToHex(sk));
        }

        public static PayloadPointLookup BuildLookup(IEnumerable<string> payloadIds)
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var id in payloadIds)
            {
                var pt = Secp.HashToPoint(id);
                map[id] = Secp.PointToCompressedHex(pt);
            }
            return new PayloadPointLookup(map);
        }

        public static LayeredCiphertext Encrypt(
            string payloadId,
            string privateKeyHex,
            PayloadPointLookup? lookup = null)
        {
            ECPubKey point;
            if (lookup != null && lookup.TryGetPoint(payloadId, out var ph))
            {
                if (!Secp.TryParsePubKey(ph, out var p) || p is null)
                    throw new ArgumentException("Invalid lookup point.");
                point = p;
            }
            else
            {
                point = Secp.HashToPoint(payloadId);
            }

            var sk = Secp.PrivKeyFromHex(privateKeyHex);
            var enc = Secp.MultiplyPointByPriv(point, sk);
            return new LayeredCiphertext(Secp.PointToCompressedHex(enc), 1);
        }

        public static LayeredCiphertext Encrypt(
            LayeredCiphertext card,
            string privateKeyHex)
        {
            if (card.Layers < 0) throw new ArgumentException("Invalid layers");
            if (!Secp.TryParsePubKey(card.Ciphertext, out var point) || point is null)
                throw new ArgumentException("Invalid ciphertext point.");
            var sk = Secp.PrivKeyFromHex(privateKeyHex);
            var enc = Secp.MultiplyPointByPriv(point, sk);
            return new LayeredCiphertext(Secp.PointToCompressedHex(enc), card.Layers + 1);
        }

        public static LayeredCiphertext Peel(LayeredCiphertext card, string privateKeyHex)
        {
            if (card.Layers <= 0)
                throw new InvalidOperationException("Cannot peel a plaintext card.");
            if (!Secp.TryParsePubKey(card.Ciphertext, out var point) || point is null)
                throw new ArgumentException("Invalid ciphertext point.");

            var skBytes = HexUtil.FromHex(privateKeyHex.StartsWith("0x") ? privateKeyHex.Substring(2) : privateKeyHex);
            if (skBytes.Length != 32) throw new ArgumentException("Private key must be 32 bytes.");
            var inv = Secp.InverseModN(skBytes);
            var peeled = Secp.MultiplyPoint(point, inv);
            return new LayeredCiphertext(Secp.PointToCompressedHex(peeled), card.Layers - 1);
        }

        public static string? PeelToPayloadId(
            LayeredCiphertext card,
            string privateKeyHex,
            PayloadPointLookup lookup)
        {
            if (card.Layers != 1)
                throw new InvalidOperationException($"Expected 1 layer, got {card.Layers}");
            var peeled = Peel(card, privateKeyHex);
            if (peeled.Layers != 0) return null;
            return lookup.TryGetId(peeled.Ciphertext, out var id) ? id : null;
        }

        public static IReadOnlyList<LayeredCiphertext> EncryptDeck(
            IReadOnlyList<string> payloadIds,
            string privateKeyHex,
            PayloadPointLookup? lookup = null)
        {
            return payloadIds.Select(id => Encrypt(id, privateKeyHex, lookup)).ToList();
        }

        public static IReadOnlyList<LayeredCiphertext> ReencryptDeck(
            IReadOnlyList<LayeredCiphertext> deck,
            string privateKeyHex)
        {
            return deck.Select(c => Encrypt(c, privateKeyHex)).ToList();
        }

        public static IReadOnlyList<LayeredCiphertext> PeelDeck(
            IReadOnlyList<LayeredCiphertext> deck,
            string privateKeyHex)
        {
            return deck.Select(c => Peel(c, privateKeyHex)).ToList();
        }

        public static bool VerifyCommutative(string payloadId, CryptoKeyPair a, CryptoKeyPair b)
        {
            var lookup = BuildLookup(new[] { payloadId });
            var encA = Encrypt(payloadId, a.PrivateKey, lookup);
            var encAB = Encrypt(encA, b.PrivateKey);
            var decA = Peel(encAB, a.PrivateKey);
            var decAB = Peel(decA, b.PrivateKey);
            var decB = Peel(encAB, b.PrivateKey);
            var decBA = Peel(decB, a.PrivateKey);
            lookup.TryGetPoint(payloadId, out var original);
            return string.Equals(decAB.Ciphertext, original, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(decBA.Ciphertext, original, StringComparison.OrdinalIgnoreCase);
        }
    }
}
