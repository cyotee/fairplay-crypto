using System;
using ManaMesh.Crypto.Hashing;

namespace ManaMesh.Crypto.Commitment
{
    public sealed class ByteCommitment
    {
        public string CommitmentHex { get; }
        public byte[] Nonce { get; }
        public byte[] Message { get; }

        public ByteCommitment(string commitmentHex, byte[] nonce, byte[] message)
        {
            CommitmentHex = commitmentHex;
            Nonce = nonce;
            Message = message;
        }
    }

    public static class Commitments
    {
        public static ByteCommitment Commit(byte[] message, byte[]? nonce = null)
        {
            nonce ??= Sha256Util.RandomBytes(32);
            var digest = Sha256Util.HashConcat(message, nonce);
            return new ByteCommitment(HexUtil.ToHex(digest), nonce, message);
        }

        public static bool Verify(string commitmentHex, byte[] message, byte[] nonce)
        {
            var digest = Sha256Util.HashConcat(message, nonce);
            return string.Equals(HexUtil.ToHex(digest), commitmentHex, StringComparison.OrdinalIgnoreCase);
        }

        public static string CommitHex(byte[] message, byte[] nonce) =>
            HexUtil.ToHex(Sha256Util.HashConcat(message, nonce));
    }
}
