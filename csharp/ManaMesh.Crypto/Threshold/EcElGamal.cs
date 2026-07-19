using System;
using ManaMesh.Crypto.Secp256k1;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Threshold
{
    /// <summary>Exponential EC ElGamal: (R=g^r, C=mG + r*PK) for small m, or message-as-point.</summary>
    public sealed class ElGamalCiphertext
    {
        public string R { get; }
        public string C { get; }
        public ElGamalCiphertext(string r, string c) { R = r; C = c; }
    }

    public static class EcElGamal
    {
        public static ElGamalCiphertext EncryptPoint(string recipientPubHex, ECPubKey messagePoint, byte[]? randomness = null)
        {
            if (!Secp.TryParsePubKey(recipientPubHex, out var pk) || pk is null)
                throw new ArgumentException("Invalid recipient key");
            var r = randomness ?? Secp.RandomScalar32();
            var R = Secp.BasePointMul(r);
            var rPk = Secp.MultiplyPoint(pk, r);
            var C = Secp.PointAdd(messagePoint, rPk);
            return new ElGamalCiphertext(Secp.PubKeyToCompressedHex(R), Secp.PubKeyToCompressedHex(C));
        }

        public static ECPubKey DecryptPoint(string privateKeyHex, ElGamalCiphertext ct)
        {
            if (!Secp.TryParsePubKey(ct.R, out var R) || R is null)
                throw new ArgumentException("Invalid R");
            if (!Secp.TryParsePubKey(ct.C, out var C) || C is null)
                throw new ArgumentException("Invalid C");
            var sk = Secp.PrivKeyFromHex(privateKeyHex);
            var skR = Secp.MultiplyPointByPriv(R, sk);
            // M = C - skR = C + (-skR)
            var neg = skR.Negate();
            return Secp.PointAdd(C, neg);
        }
    }
}
