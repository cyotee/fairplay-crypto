using System;
using System.Collections.Generic;
using System.Linq;
using ManaMesh.Crypto.Hashing;
using ManaMesh.Crypto.Secp256k1;

namespace ManaMesh.Crypto.Keychain
{
    public sealed class KeychainPolicy
    {
        public bool RequireValidCurve { get; set; } = true;
        public bool RejectInfinity { get; set; } = true;
        public bool Normalize { get; set; } = true;
        public bool UniqueIds { get; set; } = true;
        public bool AllowReplace { get; set; } = false;
        public bool UniquePublicKeys { get; set; } = true;

        public static KeychainPolicy Strict { get; } = new KeychainPolicy();
        public static KeychainPolicy MentalPoker { get; } = Strict;
        public static KeychainPolicy Permissive { get; } = new KeychainPolicy
        {
            AllowReplace = true,
            UniquePublicKeys = false,
        };
    }

    public sealed class KeyEntry
    {
        public string OwnerId { get; }
        public string PublicKey { get; }
        public string Fingerprint { get; }

        public KeyEntry(string ownerId, string publicKey, string fingerprint)
        {
            OwnerId = ownerId;
            PublicKey = publicKey;
            Fingerprint = fingerprint;
        }
    }

    public sealed class KeychainState
    {
        public IReadOnlyDictionary<string, KeyEntry> Entries { get; }

        public KeychainState(IReadOnlyDictionary<string, KeyEntry> entries)
        {
            Entries = entries;
        }

        public static KeychainState Empty { get; } =
            new KeychainState(new Dictionary<string, KeyEntry>());
    }

    public enum KeychainRejectReason
    {
        Ok,
        InvalidCurve,
        Infinity,
        DuplicateId,
        DuplicateKey,
        ReplaceForbidden,
        EmptyId,
        EmptyKey,
    }

    public readonly struct KeychainAddResult
    {
        public bool Ok { get; }
        public KeychainRejectReason Reason { get; }
        public KeyEntry? Entry { get; }
        public KeychainState Keychain { get; }

        public KeychainAddResult(bool ok, KeychainRejectReason reason, KeyEntry? entry, KeychainState keychain)
        {
            Ok = ok;
            Reason = reason;
            Entry = entry;
            Keychain = keychain;
        }
    }

    public static class KeyRegistry
    {
        public static KeychainState FromRecord(IReadOnlyDictionary<string, string> publicKeys, KeychainPolicy? policy = null)
        {
            policy ??= KeychainPolicy.MentalPoker;
            var state = KeychainState.Empty;
            foreach (var kv in publicKeys)
            {
                var r = Add(state, kv.Key, kv.Value, policy);
                if (!r.Ok) throw new InvalidOperationException("keychain_reject:" + r.Reason);
                state = r.Keychain;
            }
            return state;
        }

        public static KeychainAddResult Add(
            KeychainState prior,
            string ownerId,
            string publicKey,
            KeychainPolicy? policy = null)
        {
            policy ??= KeychainPolicy.MentalPoker;
            if (string.IsNullOrWhiteSpace(ownerId))
                return Fail(prior, KeychainRejectReason.EmptyId);
            if (string.IsNullOrWhiteSpace(publicKey))
                return Fail(prior, KeychainRejectReason.EmptyKey);

            if (policy.RejectInfinity &&
                (publicKey == "00" || publicKey.Equals("0x00", StringComparison.OrdinalIgnoreCase)))
                return Fail(prior, KeychainRejectReason.Infinity);

            if (policy.RequireValidCurve && !Secp.IsValidPublicKey(publicKey))
                return Fail(prior, KeychainRejectReason.InvalidCurve);

            string normalized;
            try
            {
                normalized = policy.Normalize ? Secp.NormalizePublicKey(publicKey) : publicKey;
            }
            catch
            {
                return Fail(prior, KeychainRejectReason.InvalidCurve);
            }

            var map = prior.Entries.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal);
            if (map.ContainsKey(ownerId))
            {
                if (!policy.AllowReplace)
                    return Fail(prior, KeychainRejectReason.DuplicateId);
            }

            if (policy.UniquePublicKeys)
            {
                foreach (var e in map.Values)
                {
                    if (string.Equals(e.PublicKey, normalized, StringComparison.OrdinalIgnoreCase)
                        && e.OwnerId != ownerId)
                        return Fail(prior, KeychainRejectReason.DuplicateKey);
                }
            }

            var fp = Sha256Util.HashHex(HexUtil.FromHex(normalized));
            var entry = new KeyEntry(ownerId, normalized, fp);
            map[ownerId] = entry;
            return new KeychainAddResult(true, KeychainRejectReason.Ok, entry,
                new KeychainState(map));
        }

        public static bool RequirePrivateKeyMatchesPublished(string? privateKeyHex, string? publishedPublicKey) =>
            !string.IsNullOrEmpty(privateKeyHex)
            && !string.IsNullOrEmpty(publishedPublicKey)
            && Secp.PrivateMatchesPublic(privateKeyHex!, publishedPublicKey!);

        static KeychainAddResult Fail(KeychainState prior, KeychainRejectReason reason) =>
            new KeychainAddResult(false, reason, null, prior);
    }
}
