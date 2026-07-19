using System;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.Secp256k1;
using NBitcoin.Secp256k1;

namespace ManaMesh.Crypto.Threshold
{
    public static class EcdsaUtil
    {
        public static string SignHex(string privateKeyHex, ReadOnlySpan<byte> message)
        {
            var sk = Secp.PrivKeyFromHex(privateKeyHex);
            var hash = Sha256Util.Hash(message);
            if (!sk.TrySignECDSA(hash, out var sig) || sig is null)
                throw new InvalidOperationException("ECDSA sign failed");
            // compact 64-byte r||s
            Span<byte> buf = stackalloc byte[64];
            sig.WriteCompactToSpan(buf);
            return HexUtil.ToHex(buf);
        }

        public static bool Verify(string publicKeyHex, ReadOnlySpan<byte> message, string signatureHex)
        {
            if (!Secp.TryParsePubKey(publicKeyHex, out var pub) || pub is null) return false;
            var hash = Sha256Util.Hash(message);
            var sigBytes = HexUtil.FromHex(signatureHex);
            if (sigBytes.Length != 64) return false;
            if (!SecpECDSASignature.TryCreateFromCompact(sigBytes, out var sig) || sig is null)
                return false;
            return pub.SigVerify(sig, hash);
        }
    }
}
