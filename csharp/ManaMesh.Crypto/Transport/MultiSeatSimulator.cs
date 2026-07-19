using System;
using System.Collections.Generic;
using ManaMesh.Crypto.Wire;

namespace ManaMesh.Crypto.Transport
{
    /// <summary>
    /// In-process multi-seat message bus for samples and tests.
    /// Not a netcode product — implements the same adapter surfaces developers wire to RPCs.
    /// </summary>
    public sealed class MultiSeatSimulator : IFairplayMessageSink, IFairplayMessageSource, IFairplayTransportFactory
    {
        readonly object _gate = new object();
        readonly List<FairplayEnvelope> _log = new List<FairplayEnvelope>();

        public event Action<FairplayEnvelope>? MessageReceived;

        public IReadOnlyList<FairplayEnvelope> Log
        {
            get { lock (_gate) return _log.ToArray(); }
        }

        public void Broadcast(FairplayEnvelope envelope)
        {
            if (envelope is null) throw new ArgumentNullException(nameof(envelope));
            if (FairplayEnvelope.PayloadLooksLikePrivateKey(envelope.PayloadJson))
                throw new InvalidOperationException("Refusing to send payload that looks like a private key.");
            lock (_gate) _log.Add(envelope);
            MessageReceived?.Invoke(envelope);
        }

        public void SendTo(string participantId, FairplayEnvelope envelope)
        {
            if (string.IsNullOrEmpty(participantId)) throw new ArgumentNullException(nameof(participantId));
            // Same in-process path; real adapters would unicast.
            Broadcast(new FairplayEnvelope(envelope.Type, envelope.FromParticipantId, envelope.PayloadJson, participantId));
        }

        public (IFairplayMessageSink Sink, IFairplayMessageSource Source) Create() => (this, this);

        public void Clear()
        {
            lock (_gate) _log.Clear();
        }
    }
}
