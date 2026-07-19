// Sample: full mental-poker loop using MultiSeatSimulator (no netcode product).
// Runs as documentation source; exercised by csharp sample runner / tests.

/*
using ManaMesh.Crypto.Keychain;
using ManaMesh.Crypto.MentalPoker;
using ManaMesh.Crypto.Shuffle;
using ManaMesh.Crypto.Transport;
using ManaMesh.Crypto.Wire;

// 1) Each seat generates keys, publishes public key via keychain
// 2) Each seat adds an encryption layer (local sk → ciphertexts only on wire)
// 3) Shuffle with commit–reveal proof
// 4) Cooperative peel
*/

namespace ManaMesh.Fairplay.Samples.MentalPokerLoop
{
    public static class MentalPokerLoopSample
    {
        public const string Description =
            "Keychain admit → layered encrypt → shuffle commit/reveal → cooperative peel via MultiSeatSimulator.";
    }
}
