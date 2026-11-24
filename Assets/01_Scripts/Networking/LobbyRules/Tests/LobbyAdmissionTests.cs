using System;
using NUnit.Framework;

namespace AquaVex.Networking.Tests
{
    public sealed class LobbyAdmissionTests
    {
        /// <summary>Reserves the remaining seats and rejects the next attempt at each limit.</summary>
        [TestCase(1, 2)]
        [TestCase(2, 4)]
        [TestCase(3, 6)]
        public void PendingJoins_RespectCapacityIncludingHost(int teamSize, int expectedCapacity)
        {
            LobbyAdmission admission = new LobbyAdmission();
            int capacity = LobbyRules.GetCapacity(teamSize);

            Assert.That(capacity, Is.EqualTo(expectedCapacity));
            for (int index = 1; index < expectedCapacity; index++)
            {
                Assert.That(admission.TryReserve(Guid.NewGuid(), "client-" + index, 1, capacity, 0, 10), Is.True);
            }
            Assert.That(admission.TryReserve(Guid.NewGuid(), "extra", 1, capacity, 0, 10), Is.False);
        }

        /// <summary>Accepts retransmission once and refuses a different address reusing the token.</summary>
        [Test]
        public void RepeatedRequest_DoesNotUseAnotherSeat()
        {
            LobbyAdmission admission = new LobbyAdmission();
            Guid token = Guid.NewGuid();
            admission.TryReserve(token, "client", 1, 2, 0, 10);

            Assert.That(admission.TryReserve(token, "client", 1, 2, 1, 10), Is.True);
            Assert.That(admission.TryReserve(token, "other", 1, 2, 1, 10), Is.False);
            Assert.That(admission.GetPendingCount(1), Is.EqualTo(1));
            Assert.That(admission.TryConsume(token, 1), Is.True);
            Assert.That(admission.TryConsume(token, 1), Is.False);
        }

        /// <summary>Reclaims a failed handshake and refuses its delayed completion.</summary>
        [Test]
        public void ExpiredRequest_FreesSeatAndRejectsLateCompletion()
        {
            LobbyAdmission admission = new LobbyAdmission();
            Guid expired = Guid.NewGuid();
            Guid replacement = Guid.NewGuid();
            admission.TryReserve(expired, "failed", 1, 2, 0, 10);

            Assert.That(admission.TryReserve(replacement, "replacement", 1, 2, 10, 10), Is.True);
            Assert.That(admission.TryConsume(expired, 10), Is.False);
            Assert.That(admission.TryConsume(replacement, 10), Is.True);
        }

        /// <summary>Transfers a seat from pending to registered without counting it twice.</summary>
        [Test]
        public void CompletingRequest_PreservesTheNextFreeSeat()
        {
            LobbyAdmission admission = new LobbyAdmission();
            Guid first = Guid.NewGuid();
            Guid second = Guid.NewGuid();
            Guid third = Guid.NewGuid();
            admission.TryReserve(first, "first", 1, 4, 0, 10);
            admission.TryReserve(second, "second", 1, 4, 0, 10);

            Assert.That(admission.TryConsume(first, 1), Is.True);
            Assert.That(admission.TryReserve(third, "third", 2, 4, 1, 10), Is.True);
            Assert.That(admission.GetPendingCount(1), Is.EqualTo(2));
        }

        /// <summary>Clears reservations when the current session ends.</summary>
        [Test]
        public void SessionClosed_ReleasesPendingSeats()
        {
            LobbyAdmission admission = new LobbyAdmission();
            Guid token = Guid.NewGuid();
            admission.TryReserve(token, "client", 1, 2, 0, 10);

            admission.Clear();

            Assert.That(admission.GetPendingCount(0), Is.Zero);
            Assert.That(admission.TryConsume(token, 0), Is.False);
        }
    }
}
