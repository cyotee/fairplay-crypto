using System;
using System.Text;

namespace ManaMesh.Crypto.Wire
{
    /// <summary>
    /// Transport-agnostic message envelope. Never carries private keys.
    /// Serialize with ToUtf8Json-like simple format for BYO netcode.
    /// </summary>
    public sealed class FairplayEnvelope
    {
        public string Type { get; }
        public string FromParticipantId { get; }
        public string? ToParticipantId { get; }
        public string PayloadJson { get; }

        public FairplayEnvelope(string type, string fromParticipantId, string payloadJson, string? toParticipantId = null)
        {
            Type = type ?? throw new ArgumentNullException(nameof(type));
            FromParticipantId = fromParticipantId ?? throw new ArgumentNullException(nameof(fromParticipantId));
            PayloadJson = payloadJson ?? throw new ArgumentNullException(nameof(payloadJson));
            ToParticipantId = toParticipantId;
        }

        public const string TypePublicKey = "public_key";
        public const string TypeLayeredDeck = "layered_deck";
        public const string TypePeelShare = "peel_share";
        public const string TypeShuffleCommit = "shuffle_commit";
        public const string TypeShuffleOpen = "shuffle_open";
        public const string TypeMerkleRoot = "merkle_root";
        public const string TypeMerkleOpen = "merkle_open";

        /// <summary>Minimal JSON object (no dependency on System.Text.Json for netstandard2.1 simplicity).</summary>
        public string ToWireString()
        {
            string Esc(string s) => s.Replace("\\", "\\\\").Replace("\"", "\\\"");
            var to = ToParticipantId is null ? "null" : $"\"{Esc(ToParticipantId)}\"";
            return $"{{\"type\":\"{Esc(Type)}\",\"from\":\"{Esc(FromParticipantId)}\",\"to\":{to},\"payload\":{PayloadJson}}}";
        }

        public static bool PayloadLooksLikePrivateKey(string payloadJson)
        {
            if (string.IsNullOrEmpty(payloadJson)) return false;
            var lower = payloadJson.ToLowerInvariant();
            return lower.Contains("privatekey") || lower.Contains("private_key") || lower.Contains("\"sk\"");
        }
    }
}
