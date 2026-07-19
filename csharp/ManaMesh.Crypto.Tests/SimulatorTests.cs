using ManaMesh.Crypto.Transport;
using ManaMesh.Crypto.Wire;
using Xunit;

namespace ManaMesh.Crypto.Tests
{
    public class SimulatorTests
    {
        [Fact]
        public void MultiSeatSimulator_BroadcastsWithoutPrivateKeys()
        {
            var sim = new MultiSeatSimulator();
            FairplayEnvelope? got = null;
            sim.MessageReceived += e => got = e;
            var env = new FairplayEnvelope(
                FairplayEnvelope.TypePublicKey,
                "0",
                "{\"publicKey\":\"02abc\"}");
            sim.Broadcast(env);
            Assert.NotNull(got);
            Assert.Equal("0", got!.FromParticipantId);
            Assert.Single(sim.Log);
        }

        [Fact]
        public void MultiSeatSimulator_RejectsPrivateKeyPayload()
        {
            var sim = new MultiSeatSimulator();
            var env = new FairplayEnvelope("bad", "0", "{\"privateKey\":\"deadbeef\"}");
            Assert.Throws<InvalidOperationException>(() => sim.Broadcast(env));
        }
    }
}
