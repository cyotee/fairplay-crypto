using System;
using System.Collections.Generic;

namespace ManaMesh.Crypto.MentalPoker
{
    /// <summary>Layered ciphertext (SRA). No private keys.</summary>
    public sealed class LayeredCiphertext
    {
        public string Ciphertext { get; }
        public int Layers { get; }

        public LayeredCiphertext(string ciphertext, int layers)
        {
            Ciphertext = ciphertext ?? throw new ArgumentNullException(nameof(ciphertext));
            Layers = layers;
        }
    }

    public sealed class CryptoKeyPair
    {
        public string PublicKey { get; }
        public string PrivateKey { get; }

        public CryptoKeyPair(string publicKey, string privateKey)
        {
            PublicKey = publicKey;
            PrivateKey = privateKey;
        }
    }

    public sealed class PayloadPointLookup
    {
        readonly Dictionary<string, string> _idToPoint;
        readonly Dictionary<string, string> _pointToId;

        public PayloadPointLookup(IDictionary<string, string> idToPoint)
        {
            _idToPoint = new Dictionary<string, string>(idToPoint, StringComparer.Ordinal);
            _pointToId = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in _idToPoint)
                _pointToId[kv.Value] = kv.Key;
        }

        public bool TryGetPoint(string id, out string point) => _idToPoint.TryGetValue(id, out point!);
        public bool TryGetId(string point, out string id) => _pointToId.TryGetValue(point, out id!);
        public IReadOnlyDictionary<string, string> IdToPoint => _idToPoint;
    }
}
