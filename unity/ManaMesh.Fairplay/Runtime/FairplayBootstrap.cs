// Unity commercial package entry helpers.
// Open-core types live in ManaMesh.Crypto (precompiled Plugins).
// This file is Editor/Player-safe C#; MultiSeatSimulator is provided by the core assembly.

namespace ManaMesh.Fairplay
{
    /// <summary>
    /// Documentation anchor for Unity users. Prefer ManaMesh.Crypto APIs directly:
    /// MentalPoker.Sra, Keychain.KeyRegistry, Shuffle.ShuffleProof, Merkle.MerkleTree,
    /// Transport.MultiSeatSimulator, Wire.FairplayEnvelope.
    /// </summary>
    public static class FairplayBootstrap
    {
        public const string PackageId = "com.manamesh.fairplay";
        public const string DisplayName = "ManaMesh Fairplay";
        public const string Positioning =
            "Cryptography for securing secrets and verifying fairness among untrusted peers. Not a gambling or cryptocurrency product.";
    }
}
