using System;
using ManaMesh.Crypto.Wire;

namespace ManaMesh.Crypto.Transport
{
    /// <summary>BYO-netcode sink: deliver envelopes to peers via any stack.</summary>
    public interface IFairplayMessageSink
    {
        void Broadcast(FairplayEnvelope envelope);
        void SendTo(string participantId, FairplayEnvelope envelope);
    }

    /// <summary>BYO-netcode source: receive envelopes from the network layer.</summary>
    public interface IFairplayMessageSource
    {
        event Action<FairplayEnvelope> MessageReceived;
    }

    /// <summary>Factory for sample / custom transports.</summary>
    public interface IFairplayTransportFactory
    {
        (IFairplayMessageSink Sink, IFairplayMessageSource Source) Create();
    }
}
