using NUnit.Framework;

namespace AquaVex.Networking.Tests
{
    public sealed class LobbyRulesTests
    {
        /// <summary>Checks limits by total occupancy and by team.</summary>
        [TestCase(1, 2, 2, 1, 1, LobbyBlock.None)]
        [TestCase(3, 2, 4, 2, 2, LobbyBlock.None)]
        [TestCase(3, 2, 5, 2, 2, LobbyBlock.RoomCapacity)]
        [TestCase(3, 2, 4, 3, 1, LobbyBlock.TeamCapacity)]
        [TestCase(3, 2, 4, 1, 3, LobbyBlock.TeamCapacity)]
        [TestCase(2, 2, 4, 2, 2, LobbyBlock.CurrentMode)]
        [TestCase(2, 0, 4, 2, 2, LobbyBlock.InvalidMode)]
        [TestCase(2, 4, 4, 2, 2, LobbyBlock.InvalidMode)]
        public void RequestedMode_ReturnsExpectedBlock(int current, int requested, int occupied,
            int teamA, int teamB, LobbyBlock expected)
        {
            LobbyBlock result = LobbyRules.GetModeBlock(current, requested, occupied, teamA, teamB);

            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>Checks rejection of invalid, full or unchanged team requests.</summary>
        [TestCase(0, 1, 0, LobbyBlock.None)]
        [TestCase(1, 2, 0, LobbyBlock.None)]
        [TestCase(1, 1, 1, LobbyBlock.TeamUnchanged)]
        [TestCase(1, 2, 1, LobbyBlock.TeamCapacity)]
        [TestCase(1, 0, 0, LobbyBlock.InvalidTeam)]
        [TestCase(1, 3, 0, LobbyBlock.InvalidTeam)]
        public void RequestedTeam_ReturnsExpectedBlock(int current, int requested, int occupied, LobbyBlock expected)
        {
            LobbyBlock result = LobbyRules.GetTeamBlock(current, requested, occupied, 1);

            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>Allows readiness only after joining a valid team.</summary>
        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase(2, true)]
        public void Readiness_RequiresTeam(int team, bool expected)
        {
            bool result = LobbyRules.CanSetReady(team);

            Assert.That(result, Is.EqualTo(expected));
        }

        /// <summary>Checks all combined start requirements for the configured mode.</summary>
        [TestCase(1, 2, 1, 1, 2, true, LobbyBlock.None)]
        [TestCase(2, 4, 2, 2, 4, true, LobbyBlock.None)]
        [TestCase(3, 6, 3, 3, 6, true, LobbyBlock.None)]
        [TestCase(1, 2, 1, 1, 2, false, LobbyBlock.SynchronizingPlayers)]
        [TestCase(2, 3, 1, 2, 3, true, LobbyBlock.MissingPlayers)]
        [TestCase(2, 4, 2, 1, 3, true, LobbyBlock.UnbalancedTeams)]
        [TestCase(2, 4, 1, 3, 4, true, LobbyBlock.UnbalancedTeams)]
        [TestCase(3, 6, 3, 3, 5, true, LobbyBlock.PlayersNotReady)]
        public void MatchStart_ReturnsExpectedBlock(int mode, int members, int teamA, int teamB,
            int ready, bool synchronized, LobbyBlock expected)
        {
            LobbyBlock result = LobbyRules.GetStartBlock(mode, members, teamA, teamB, ready, synchronized);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
